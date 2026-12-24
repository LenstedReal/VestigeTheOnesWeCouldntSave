using System;
using System.IO;
using System.Collections.Generic;

namespace Vestige
{
    public enum Step
    {
        Credit, Phone, Wardrobe, Leave, Gate, Manifest, Inspect, Hitch, Load, Shut, Seal,
        Alderwick, Sign, ToCafe, Cups, Rest, Return, Receipt, Pinecross, Crates, Monitor,
        Tunnel, Telephone, LineTwo, Breaker, Register, Transmit, Greyline, Transfer, Archive, Watch, Tape, Escape, Runout,
        Again, LastRun, Relay, Decision, End
    }

    [Serializable]
    public sealed class Shift
    {
        public int schemaVersion = 2, loopIndex = 1;
        public string runId = Guid.NewGuid().ToString("N"), endingId = "";
        public Step step;
        public bool heat, rested, camera, tape, sent;
        public int payments;
        public bool highVis, warned;
        public bool Laura => step>=Step.Breaker && step<=Step.Transmit;
        public float fuel = 180, distance, x, z, yaw, trailerYaw, footX, footZ, look;
        public bool driving, parked = true, reverse, lights = true, wipers = true;
        public List<string> events = new List<string>();
        public const string SealCode = "VF-1703";
        public bool IsRoad => step == Step.Alderwick || step == Step.ToCafe || step == Step.Return ||
            step == Step.Pinecross || step == Step.Tunnel || step == Step.Greyline ||
            step == Step.Archive || step == Step.LastRun;
        public bool Small => step >= Step.Archive && step <= Step.Escape;
        public int Zone => step <= Step.Leave ? 0 : step <= Step.Seal ? 1 : IsRoad ? 2 :
            step == Step.Sign ? 3 : step == Step.Cups || step == Step.Rest || step == Step.Receipt ? 4 :
            step == Step.Crates || step == Step.Monitor ? 5 : step == Step.Telephone || step==Step.LineTwo ? 6 :
            Laura ? 10 : step==Step.Runout ? 11 :
            step == Step.Transfer ? 7 : Small ? 8 : step == Step.Again ? 1 : 9;

        public bool Valid()
        {
            if (schemaVersion != 2 || !Guid.TryParseExact(runId,"N",out _) || events == null ||
                !Enum.IsDefined(typeof(Step),step) || loopIndex != (step<Step.Receipt?1:step<Step.Transfer?2:step<Step.Again?3:4)
                || events.Count != (int)step || payments != (step > Step.Sign ? 1:0) ||
                highVis && step<=Step.Wardrobe || warned && step<=Step.Transmit ||
                camera && step<=Step.Monitor || tape!=(step>Step.Tape) || sent && step<=Step.Relay ||
                rested && step<=Step.Rest || heat && step<=Step.Credit ||
                driving && !IsRoad || !driving && !parked || sent && !(camera && tape) ||
                !(fuel >= 0 && fuel <= 180 && distance >= 0 && distance < 1e8f)) return false;
            for (int i=0;i<events.Count;i++)
                if (events[i] != Key((Step)i)) return false;
            foreach (float v in new[]{x,z,yaw,trailerYaw,footX,footZ,look})
                if (!(Math.Abs(v) < 100000)) return false;
            if(IsRoad && (z< -4 || z>Route.Stop+10 || Math.Abs(x-Route.Centre(z))>5.01f || Math.Abs(yaw)>50.01f || Math.Abs(yaw-trailerYaw)>45.01f))return false;
            return step==Step.End ? endingId=="RED" || endingId==(sent?"TANIK":"SABAH") : endingId=="";
        }

        string Key(Step s) => runId+"/"+(s<Step.Receipt?1:s<Step.Transfer?2:s<Step.Again?3:4)+"/"+s;
        // Alternate chooses heat, a rest, retaining CCTV, sending evidence or answering the call.
        public bool Advance(Step expected, bool alternate=false, string code=null)
        {
            if (step != expected || step == Step.End || events.Contains(Key(step)) ||
                step==Step.Seal && code != SealCode || step==Step.Sign && code!="03" ||
                IsRoad && (!parked || !driving || z < Route.Stop-6 || z > Route.Stop+6 || Math.Abs(x)>3) ||
                step==Step.Relay && alternate && !(camera && tape)) return false;
            int previous=Zone;
            switch (step)
            {
                case Step.Credit: heat=alternate; break;
                case Step.Sign: payments++; break;
                case Step.Rest: rested=alternate; break;
                case Step.Return: loopIndex=2; break;
                case Step.Monitor: camera=alternate; break;
                case Step.Greyline: loopIndex=3; break;
                case Step.Tape: tape=true; break;
                case Step.Wardrobe: highVis=alternate; break;
                case Step.Transmit: warned=alternate; break;
                case Step.Runout: loopIndex=4; break;
                case Step.Relay: sent=alternate; break;
                case Step.Decision: endingId=!alternate?"RED":sent?"TANIK":"SABAH"; break;
            }
            events.Add(Key(step));
            step++;
            if (Zone != previous || IsRoad)
            {
                x=z=yaw=trailerYaw=look=footX=footZ=0;
                parked=true;
                driving=reverse=false;
                if (IsRoad) footX=-2.5f;
            }
            return true;
        }
    }

    public static class Route
    {
        public const float Stop=480;
        public static float Centre(float z) => z<=40 || z>=440 ? 0 :
            (float)(14*Math.Sin((z-40)*Math.PI/200)*Math.Sin((z-40)*Math.PI/400));
        public static float Brake(bool ice,bool loaded) => (ice?3.1f:7.6f)*(loaded ? .78f:1);
        public static bool Ice(float z) => z>190 && z<315;
        public static void Drive(Shift s,ref float speed,float gas,float brake,float turn,float dt)
        {
            if (!s.IsRoad || !s.driving || dt<=0) return;
            bool icy=Ice(s.z), heavy=s.step==Step.Alderwick || s.step==Step.LastRun;
            float resistance=s.parked?10:brake>0?Brake(icy,heavy):.45f;
            speed=Math.Max(0,speed-dt*resistance);
            if (!s.parked && brake==0 && s.fuel>0)
                speed=Math.Min(s.reverse?4:s.Small?25:21,speed+gas*dt*(heavy?2.4f:3.9f));
            float move=speed*dt*(s.reverse?-1:1);
            s.yaw=Math.Clamp(s.yaw+turn*move*(icy?1.4f:3.5f),-50,50);
            float rad=s.yaw*.017453293f;
            float nz=s.z+move*(float)Math.Cos(rad);
            float nx=s.x+move*(float)Math.Sin(rad);
            if (nz< -4 || nz>Stop+10) {speed=0;return;}
            float c=Centre(nz);
            if (Math.Abs(nx-c)>5)
            {
                speed*=.9f;
                nx=c+Math.Sign(nx-c)*5;
                s.yaw=(Centre(nz+1)-c)*57.3f;
            }
            s.x=nx; s.z=nz;
            s.trailerYaw=s.yaw+Math.Clamp((s.trailerYaw-s.yaw)*(1-move/8),-45,45);
            s.distance+=Math.Abs(move);
            s.fuel=Math.Max(0,s.fuel-Math.Abs(move)*(heavy ? .00055f:.00036f));
        }
    }

    public sealed class Vault
    {
        readonly string path;
        readonly Func<Shift,string> encode;
        readonly Func<string,Shift> decode;
        public Vault(string path,Func<Shift,string> encode,Func<string,Shift> decode)
        { this.path=path; this.encode=encode; this.decode=decode; }
        Shift Read(string p)
        {
            try {
                if (!File.Exists(p)) return null;
                var save=decode(File.ReadAllText(p));
                return save!=null && save.Valid()?save:null;
            } catch (Exception) { return null; }
        }
        public Shift Load() => Read(path) ?? Read(path+".bak") ?? Read(path+".tmp");
        public void Save(Shift s)
        {
            if (!s.Valid()) throw new InvalidDataException("Invalid checkpoint");
            var tmp=path+".tmp";
            File.WriteAllText(tmp,encode(s));
            var check=Read(tmp);
            if (check==null || check.runId!=s.runId || check.step!=s.step)
                throw new InvalidDataException("Checkpoint failed verification");
            if (!File.Exists(path)) File.Move(tmp,path);
            else File.Replace(tmp,path,Read(path)!=null?path+".bak":null);
        }
    }
}
