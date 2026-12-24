using System;
using System.IO;
using System.Text.Json;
using Vestige;
class Program
{
    static int checks;
    static void Expect(bool b,string label) { if(!b) throw new Exception(label); checks++; }
    static void Main(string[] args)
    {
        GaitCheck.Run(args.Length==1?args[0]:null);
        if(args.Length==1) {File.WriteAllText(Path.Combine(args[0],"forms.json"), JsonSerializer.Serialize(Form.Make(),new JsonSerializerOptions{IncludeFields=true}));foreach(int id in new[]{0,1,2,3,4,5,6,7,8,9,10,11,12}) File.WriteAllText(Path.Combine(args[0],id+".json"),JsonSerializer.Serialize(new Layout(id==12?2:id,id==12).parts,new JsonSerializerOptions{IncludeFields=true}));return;}
        Reach.Test();
        string dir=Directory.CreateTempSubdirectory().FullName;
        var opt=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        try {
            for(int branch=0;branch<128;branch++){
                var s=new Shift();
                string path=Path.Combine(dir,"s"+branch);
                var store=new Vault(path,t=>JsonSerializer.Serialize(t,opt),v=>JsonSerializer.Deserialize<Shift>(v,opt));
                while(s.step!=Step.End) {
                    var current=s.step;
                    Expect(!s.Advance(Step.End),"skip");
                    if(s.IsRoad){
                        Expect(!s.Advance(current),"early arrival");
                        s.driving=true; s.parked=false;
                        float speed=0;
                        for(int j=0;j<6000;j++) {
                            float target=Route.Centre(s.z+10);
                            float turn=Math.Clamp(((target-s.x)*5.7f-s.yaw)*.2f,-1,1);
                            bool stop=Route.Stop-s.z < speed*speed/20+1;
                            if(stop) s.parked=true;
                            Route.Drive(s,ref speed,1,0,turn,.02f);
                            if(s.parked && speed==0)break;
                        }
                        Expect(Math.Abs(s.z-Route.Stop)<3 && Math.Abs(s.x)<3,"road");
                    }
                    if(current==Step.Seal || current==Step.Sign)Expect(!s.Advance(current,false,"04"),"wrong paperwork");
                    Expect(s.Laura==(s.Zone==10),"perspective");
                    bool alt=current==Step.Transmit?(branch&32)>0:current==Step.Wardrobe?(branch&64)>0:current==Step.Credit?(branch&1)>0:current==Step.Rest?(branch&2)>0:
                        current==Step.Monitor?(branch&4)>0:current==Step.Relay?s.camera && (branch&8)>0:
                        current==Step.Decision && (branch&16)>0;
                    if(current==Step.Relay && !s.camera)Expect(!s.Advance(current,true),"missing CCTV");
                    store.Save(s);s=store.Load();
                    Expect(s.Advance(current,alt,current==Step.Sign?"03":Shift.SealCode),"advance "+current);
                    Expect(!s.Advance(current),"duplicate");
                    store.Save(s);s=store.Load();
                    Expect(s!=null && s.Valid(),"load");
                }
                Expect(s.endingId==((branch&16)==0?"RED":(branch&12)==12?"TANIK":"SABAH"),"ending");
                Expect(s.highVis==((branch&64)>0) && s.warned==((branch&32)>0),"clothing and call");
                Expect(s.payments==1 && s.rested==((branch&2)>0) && s.heat==((branch&1)>0),"history");
                File.WriteAllText(path,"{");Expect(store.Load().step==Step.Decision,"recover");
                store.Save(s);Expect(store.Load().step==Step.End,"repair");
                Expect(!s.Advance(Step.End) && s.loopIndex==4,"no fifth");
            }
            Expect(Route.Brake(true,true)<Route.Brake(false,true),"ice");
            Console.WriteLine($"{checks} assertions passed across 128 routes");
        } finally {Directory.Delete(dir,true);}
    }
}
