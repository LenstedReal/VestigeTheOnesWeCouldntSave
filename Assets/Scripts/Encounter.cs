using System.Collections.Generic;
using UnityEngine;

namespace Vestige
{
    public sealed partial class NightShift
    {
        readonly List<Transform> people=new List<Transform>();
        readonly List<WalkCycle> walkers=new List<WalkCycle>();
        readonly List<Transform> gaps=new List<Transform>();
        Transform firstTruck,secondTruck,echo;
        Light exitLight,workLight;
        bool startled;
        float EscapeLimit=>s.warned?13:11;
        Transform Person(string name,Transform parent,Vector3 at,float yaw,bool seated=false){
            var t=rig.Model(name,parent,at,yaw,seated);
            people.Add(t);
            if(!seated){
                var c=t.gameObject.AddComponent<CapsuleCollider>();
                c.height=1.73f;c.center=Vector3.up*.865f;c.radius=.255f;
            }
            return t;
        }
        void Populate(int area){
            walkers.Clear();people.Clear();firstTruck=secondTruck=echo=null;
            escapeTime=0;startled=false;
            rig.Jacket(s.highVis);
            switch(area){
                case 1:
                    walkers.Add(new WalkCycle(Person("Ronan",site,new Vector3(-1.38f,0,2.19f),161),2.23f));
                    walkers.Add(new WalkCycle(Person("Maeve",site,new Vector3(1.42f,0,1.84f),-155),2.04f));
                    break;
                case 2:
                    if(!s.Small && s.IsRoad && s.loopIndex<4)
                        Person(s.loopIndex==1?"Maeve":"Ronan",cab,new Vector3(.61f,s.loopIndex==1?1.121f:1.002f,-.22f),-9,true);
                    break;
                case 3:Person("Mason",site,new Vector3(-.36f,0,3.46f),174);break;
                case 4:
                    rig.Dress(Person("Vanessa",site,new Vector3(2.58f,0,3.57f),-146),nightBlue);
                    if(s.step!=Step.Receipt){
                        Person("Maeve",site,new Vector3(-1.53f,-.244f,2.26f),92,true);
                        Person("Ronan",site,new Vector3(1.52f,-.36f,2.24f),-90,true);
                    }
                    break;
                case 5:break;
                case 7:Person("Laura",site,new Vector3(-2.18f,0,2.46f),146);break;
                case 8:
                    exitLight=Winter.Lamp(site,new Vector3(-3.44f,2.1f,4.29f),new Color(.32f,.9f,.56f),65,3);
                    break;
                case 10:
                    workLight=Winter.Lamp(site,new Vector3(-2,2.34f,3.22f),amber,165,5);
                    workLight.enabled=s.step!=Step.Breaker;break;
                case 11:
                    firstTruck=rig.Model("VF780",site,new Vector3(-1.84f,0,43),180);
                    secondTruck=rig.Model("VF780",site,new Vector3(1.84f,0,45),180);
                    foreach(Transform truck in new[]{firstTruck,secondTruck}){
                        foreach(int side in new[]{-1,1}){
                            var l=Winter.Lamp(truck,new Vector3(side*.99f,.88f,1.53f),Color.white,4200,55,LightType.Spot);
                            l.spotAngle=26;
                        }
                    }
                    exitLight=Winter.Lamp(site,new Vector3(-5.4f,2.18f,7.14f),new Color(.3f,1,.58f),620,5);
                    echo=rig.Model("Ronan",site,new Vector3(-3.96f,0,7.94f),156);
                    break;
            }
        }
        void TickEncounter(float dt){
            foreach(var walk in walkers)walk.Tick(dt,feet.transform.position);
            for(int i=0;i<people.Count;i++){
                var actor=people[i];var head=actor.Find("head");
                if(!head)continue;
                var dir=actor.InverseTransformDirection(eye.transform.position-head.position);
                float angle=Mathf.Clamp(Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg,-32,32);
                head.localRotation=Quaternion.Slerp(head.localRotation,Quaternion.Euler(2*Mathf.Sin(Time.time+i),angle,1.4f*Mathf.Cos(Time.time+i)),dt*3);
            }
            if(region==10)workLight.enabled=s.step!=Step.Breaker;
            if(region==8)exitLight.enabled=s.step==Step.Escape;
            if(s.IsRoad && s.loopIndex>1 && s.z>321 && !startled){
                startled=true;
                foreach(var g in gaps)g.gameObject.SetActive(false);
                Say("deadAir",4);
            }
            if(s.step!=Step.Runout)return;
            escapeTime+=dt;
            float t=escapeTime/EscapeLimit;
            firstTruck.localPosition=new Vector3(-1.84f,0,43-49*t*t);
            secondTruck.localPosition=new Vector3(1.84f,0,45-49*t*t);
            echo.gameObject.SetActive(t<.54f);
            if(t>.54f && !startled){
                startled=true;fx.PlayOneShot(brake,.73f);Say("near",2);
            }
            if(s.footX < -4.94f && s.footZ>5.15f && s.footZ<8.94f){Advance();return;}
            if(t>=1 || (Mathf.Abs(s.footX)<3.2f && s.footZ>=firstTruck.position.z-1.7f)){
                fx.PlayOneShot(brake,.85f);
                ResetPosition();Say("impact",3);fade=1;escapeTime=0;startled=false;
                firstTruck.localPosition=new Vector3(-1.84f,0,43);
                secondTruck.localPosition=new Vector3(1.84f,0,45);
            }
        }
    }
}
