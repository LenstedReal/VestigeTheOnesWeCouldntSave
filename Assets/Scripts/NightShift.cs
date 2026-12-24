using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.HighDefinition;

namespace Vestige
{
    public sealed partial class NightShift : MonoBehaviour
    {
        Shift s;
        Vault vault;
        Winter kit;
        HaulRig rig;
        Camera eye;
        CharacterController feet;
        Transform cab,trailer,site,marker;
        Light torch,left,right;
        float pitch,speed,steer,tapeTime,escapeTime,fade,bob;
        int region=-1;
        Scene section;
        Vector3 target;
        bool inRange,indoor,english;
        readonly Dictionary<string,string[]> words=new Dictionary<string,string[]>();
        readonly Color amber=new Color(1,.57f,.245f),cold=new Color(.42f,.64f,1);
        string panel="menu",speech="";
        float speechTime;
        string T(string id)=>words.TryGetValue(id,out var row)?row[english?2:1]:id;
        string Pick(string tr,string en)=>english?en:tr;
        static bool Key(KeyCode key)=>Input.GetKeyDown(key);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartShift()
        {
            if (SceneManager.GetActiveScene().name=="Bootstrap" && !FindFirstObjectByType<NightShift>())
                new GameObject("VESTIGE").AddComponent<NightShift>();
        }
        void Awake()
        {
            foreach(var line in Resources.Load<TextAsset>("shift").text.Split('\n')){
                var cells=line.Trim().Replace("\\n","\n").Split('|');
                if(cells.Length==3)words.Add(cells[0],cells);
            }
            ReadView();
            english=PlayerPrefs.GetInt("EN")==1;
            nightBlue=PlayerPrefs.GetInt("vanessa.blue")==1;
            large=PlayerPrefs.GetInt("large")==1;
            toggle=PlayerPrefs.GetInt("toggle")==1;
            volume=PlayerPrefs.GetFloat("mix",.65f);
            AudioListener.volume=volume;
            vault=new Vault(Path.Combine(Application.persistentDataPath,"night.json"),a=>JsonUtility.ToJson(a),a=>JsonUtility.FromJson<Shift>(a));
            var body=new GameObject("Daniel");
            feet=body.AddComponent<CharacterController>();
            feet.height=1.8f;feet.center=Vector3.up*.91f;feet.radius=.29f;feet.stepOffset=.19f;
            var go=new GameObject("POV");go.tag="MainCamera";eye=go.AddComponent<Camera>();
            eye.nearClipPlane=.025f;eye.farClipPlane=330;eye.fieldOfView=72;
            if(!go.GetComponent<HDAdditionalCameraData>())go.AddComponent<HDAdditionalCameraData>();
            go.AddComponent<AudioListener>();
            torch=Winter.Lamp(go.transform,new Vector3(.16f,-.2f,0),Color.white,360,20,LightType.Spot);
            torch.spotAngle=50;torch.enabled=false;
            kit=new Winter(gameObject);
            rig=new HaulRig();
            InitSound();
            Menu();
        }
        Transform Node(string id,Transform parent){
            var t=new GameObject(id).transform;
            t.SetParent(parent,false);return t;
        }
        void Menu(){
            torch.enabled=false;playing=false;speed=steer=0;s=new Shift();panel="menu";speechTime=0;Build(2);feet.enabled=false;
            resume=vault.Load()!=null;
        }
        void Build(int id)
        {
            ClearMirror();rearView=null;exterior=false;
            if(site){
                site.gameObject.SetActive(false);
                SceneManager.SetActiveScene(gameObject.scene);
                SceneManager.UnloadSceneAsync(section);
            }
            region=id;
            section=SceneManager.CreateScene("Route17-"+id+"-"+Time.frameCount);
            SceneManager.SetActiveScene(section);
            site=Node("Set",null);cab=Node("VF-780",site);trailer=Node("Trailer",site);
            rig.Mount(cab,trailer,s.Small||id==7,id==1||id==2||id==7);
            indoor=id==0||id==4||id==8||id==10;
            feet.name=s.Laura?"Laura":"Daniel";
            var plan=new Layout(id,s.Small||id==7);
            gaps.Clear();
            foreach(var p in plan.parts){
                Transform part=kit.Shape(site,p);
                if(id==2 && p.paint=="ivory" && p.z>327 && p.z<400)gaps.Add(part);
            }
            Populate(id);
            SnowSetup();
            marker=kit.Shape(site,new Part{paint="hot",kind="orb",w=.082,h=.082,d=.082});
            kit.Weather(s.loopIndex,s.step==Step.End && s.endingId!="RED");
            if(indoor){
                Winter.Lamp(site,new Vector3(0,2.16f,2),amber,106,7);
                Winter.Lamp(site,new Vector3(-4,2,1),cold,70,7);
                Winter.Lamp(site,new Vector3(3,2,-2),id==4?Color.red:amber,45,6);
            }else{
                var moon=Winter.Lamp(site,Vector3.up*22,cold,3,50,LightType.Directional);
                moon.transform.rotation=Quaternion.Euler(43,-40,0);moon.shadows=LightShadows.Soft;
                for(int i=0;i<=(id==2?480:40);i+=40)
                    Winter.Lamp(site,new Vector3(Route.Centre(i)-4,6.45f,i),amber,850,19);
                if(id!=2)Winter.Lamp(site,new Vector3(7,4,0),amber,680,16);
            }
            left=Beam(-1);right=Beam(1);left.enabled=right.enabled=id==2 && s.lights;
            if(id!=2){cab.localPosition=new Vector3(-4.75f,0,1);trailer.localPosition=cab.localPosition-Vector3.forward*3;}
            else trailer.localPosition=Vector3.back*3;
            rig.Doors(s,1);
            Physics.SyncTransforms();
            fade=1;
        }
        Light Beam(int side)
        {
            var beam=Winter.Lamp(cab,new Vector3(.93f*side,.89f,s.Small?2.1f:1.45f),new Color(1,.91f,.74f),6800,70,LightType.Spot);
            beam.spotAngle=51;beam.transform.localRotation=Quaternion.Euler(6,0,0);return beam;
        }
        void Restore(Shift state)
        {
            if(state==null)return;
            s=state;speed=steer=0;pitch=0;torch.enabled=false;tapeTime=escapeTime=0;playing=false;speechTime=0;
            panel=s.step==Step.End?"end":"";
            Build(s.Zone);
            Place();
        }
        void Place()
        {
            feet.enabled=false;
            feet.transform.position=new Vector3(s.footX,.03f,s.footZ);
            if(s.IsRoad)Pose();
            Physics.SyncTransforms();feet.enabled=!s.driving;
            target=Point();
            inRange=false;
        }
        void Save()
        {
            try{vault.Save(s);resume=true;}
            catch(Exception e){Debug.LogException(e);Say("lost");}
        }
        void Say(string id,float duration=5){speech=T(id);speechTime=duration;}
        void Advance(bool answer=false,string code=null)
        {
            var old=s.step;
            if(!s.Advance(old,answer,code)){Say("wrong");return;}
            panel="";speechTime=0;
            if(old==Step.Credit)Say(s.heat?"voice":"live",7);
            if(old==Step.Gate)Say("crew",7);
            if(old==Step.Sign)Say("paid");
            if(old==Step.Cups)Say("cups");
            if(old==Step.Rest)Say(s.rested?"still":"signal",7);
            if(old==Step.Return)Say("again",8);
            if(old==Step.Receipt)Say("receipt");
            if(old==Step.Crates)Say("scratches");
            if(old==Step.Telephone)Say("firstline");
            if(old==Step.LineTwo)Say(s.camera?"line":"log");
            if(old==Step.Breaker)Say("caretaker");
            if(old==Step.Register)Say("handwriting");
            if(old==Step.Transmit)Say(s.warned?"warned":"silent",8);
            if(old==Step.Escape)Say("near");
            if(old==Step.Runout)Say(s.warned?"stillhere":"secondchance",7);
            if(old==Step.Watch)Say("time");
            if(old==Step.LastRun)Say("alert");
            if(s.Zone!=region || s.step==Step.End){
                speed=0;pitch=0;steer=0;torch.enabled=false;
                Build(s.Zone);Place();
            }
            if(s.step==Step.End)panel="end";
            target=Point();inRange=false;Save();
        }
        Vector3 Point()
        {
            if(s.IsRoad)return cab.position+cab.right*-1.35f+Vector3.up*1.42f;
            var q=Spot.For(s.step);
            return new Vector3(q.x,q.y,q.z);
        }
        void Pose()
        {
            cab.SetPositionAndRotation(new Vector3(s.x,0,s.z),Quaternion.Euler(0,s.yaw,0));
            trailer.SetPositionAndRotation(cab.position-cab.forward*3,Quaternion.Euler(0,s.trailerYaw,0));

            left.enabled=right.enabled=s.lights;
        }
        void Interact()
        {
            if(s.IsRoad){
                if(s.driving){
                    if(speed>.01f || !s.parked){Say("park");return;}
                    if(Mathf.Abs(s.z-Route.Stop)<=6 && Mathf.Abs(s.x)<=3){Advance();return;}
                    Vector3 exit=cab.position-cab.right*2.15f;
                    if(Physics.CheckCapsule(exit+Vector3.up*.39f,exit+Vector3.up*1.63f,.32f) ||
                       Mathf.Abs(exit.x-Route.Centre(exit.z))>6.55f){Say("wrong");return;}
                    exterior=false;ClearMirror();s.footX=exit.x;s.footZ=exit.z;s.look=s.yaw+90;s.driving=false;Place();
                }else if(inRange){
                    s.driving=true;s.look=0;pitch=0;feet.enabled=false;torch.enabled=false;
                }
                return;
            }
            if(!inRange || s.step==Step.Runout)return;
            switch(s.step){
                case Step.Wardrobe:case Step.Transmit:case Step.Credit:case Step.Seal:case Step.Sign:case Step.Rest:case Step.Monitor:
                case Step.Relay:case Step.Decision:panel="choose";break;
                case Step.Tape:playing=true;break;
                default:Advance();break;
            }
        }
        bool playing;
        void Update()
        {
            float dt=Mathf.Min(.08f,Time.deltaTime);
            fade=Mathf.Max(0,fade-dt*1.6f);
            if(Key(KeyCode.F12))ScreenCapture.CaptureScreenshot(Path.Combine(Application.persistentDataPath,"Route17-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"));
            if(panel!="studio")eye.fieldOfView=viewAngle;
            if(panel!="" || !s.driving)ClearMirror();
            if(panel=="options" && Key(KeyCode.Escape))StoreView();
            if(panel=="studio"){
                if(Key(KeyCode.Escape)){LeaveStudio();return;}
                float spin=(Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0);
                if(spin!=0)turntable=Mathf.Repeat(turntable+180+dt*spin*70,360)-180;
                FrameStudio();
            }
            if(Key(KeyCode.Escape) && panel!="menu" && panel!="end")
                panel=panel==""?"pause":panel=="options"?origin:"";
            if(Key(KeyCode.J) && (panel==""||panel=="journal"))panel=panel==""?"journal":"";
            Cursor.lockState=panel==""?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=panel!="";
            marker.gameObject.SetActive(panel=="" && !s.driving);
            if(panel=="menu" || panel=="options" && origin=="menu"){
                eye.transform.position=new Vector3(-5+(reduceMotion?0:Mathf.Sin(Time.time*.12f)*.47f),1.36f,7);
                eye.transform.LookAt(new Vector3(2.5f,1.82f,-2.5f));
                left.enabled=right.enabled=true;
            }
            if(panel=="" && region==1)rig.Doors(s,dt);
            if(panel=="" && s.IsRoad)rig.Animate(dt,speed,steer,s.reverse,s.wipers && s.driving,s.lights,s.driving);
            Mix(dt);
            if(panel!="")return;
            speechTime-=dt;
            if(Key(KeyCode.F9)){Restore(vault.Load());return;}
            if(Key(KeyCode.F5) && speed==0 && s.parked && s.step!=Step.Runout)Save();
            float move=(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0);
            float side=(Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0);
            s.look+=Input.GetAxisRaw("Mouse X")*2.2f*sense;
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2*sense,-73,78);
            if(s.driving){
                s.look=Mathf.Clamp(s.look,-112,112);
                if(Key(KeyCode.L))s.lights=!s.lights;
                if(Key(KeyCode.V))s.wipers=!s.wipers;
                if(Key(KeyCode.P))s.parked=!s.parked;
                if(Key(KeyCode.R) && speed==0)s.reverse=!s.reverse;
                steer=Mathf.MoveTowards(steer,side,dt*4);
                Route.Drive(s,ref speed,Mathf.Max(0,move),Mathf.Max(0,-move),steer,dt);
                Pose();
                DrivingView();
            }else{
                if(Key(KeyCode.F))torch.enabled=!torch.enabled;
                bool crouch=Input.GetKey(KeyCode.LeftControl);
                Vector3 dir=Quaternion.Euler(0,s.look,0)*Vector3.ClampMagnitude(new Vector3(side,0,move),1);
                float walk=crouch?1.3f:Input.GetKey(KeyCode.LeftShift)?4.7f:2.65f;
                if(!indoor && (feet.transform.position+dir*walk*dt).z < -22)dir.z=Mathf.Max(0,dir.z);
                if(!indoor && (feet.transform.position+dir*walk*dt).z > (s.IsRoad?500:20))dir.z=Mathf.Min(0,dir.z);
                if(!indoor && Mathf.Abs(feet.transform.position.x)>24 && dir.x*feet.transform.position.x>0)dir.x=0;
                feet.height=crouch?1.22f:1.8f;feet.center=Vector3.up*feet.height*.5f;
                feet.Move((dir*walk-Vector3.up*2)*dt);
                s.footX=feet.transform.position.x;s.footZ=feet.transform.position.z;
                bob+=new Vector2(feet.velocity.x,feet.velocity.z).magnitude*dt*3.6f;
                eye.transform.position=feet.transform.position+Vector3.up*(feet.height-.14f+(reduceMotion?0:.019f*Mathf.Sin(bob)));
                eye.transform.rotation=Quaternion.Euler(pitch,s.look,0);
                marker.position=target+Vector3.up*(.055f*Mathf.Sin(Time.time*3));
                Vector3 delta=target-eye.transform.position;
                inRange=delta.magnitude<2.72f && Vector3.Dot(delta.normalized,eye.transform.forward)>.72f &&
                    !Physics.Raycast(eye.transform.position,delta.normalized,Mathf.Max(.01f,delta.magnitude-.06f));
            }
            if(Key(KeyCode.E))Interact();
            if(s.step==Step.Tape && playing){
                if(!inRange || !toggle && !Input.GetKey(KeyCode.E))playing=false;
                else{
                    tapeTime+=dt;
                    Say(tapeTime<3?"a":"b",.5f);
                    if(tapeTime>=6){playing=false;tapeTime=0;Advance();}
                }
            }
            TickEncounter(dt);
        }
        void ResetPosition()
        {
            s.driving=false;s.parked=true;s.reverse=false;s.x=s.z=s.yaw=s.trailerYaw=0;
            s.footX=s.IsRoad?-2.5f:0;s.footZ=s.look=0;
            if(s.IsRoad)s.fuel=Mathf.Max(1,s.fuel);
            speed=0;pitch=0;escapeTime=0;panel="";Place();
        }
    }
}
