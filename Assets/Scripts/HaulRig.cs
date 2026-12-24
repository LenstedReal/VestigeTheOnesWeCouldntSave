using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Vestige
{
    // Mesh data lives across stops. Only the transforms belong to the additive scene.
    public sealed class HaulRig
    {
        [Serializable] class Finish { public string key,color; public float metal,rough,emit; }
        [Serializable] class Catalog { public Finish[] items; }
        class Batch { public string group,paint; public Mesh mesh; public Vector3 pivot; }
        readonly Dictionary<string,List<Batch>> models=new Dictionary<string,List<Batch>>();
        readonly Dictionary<string,Material> paint=new Dictionary<string,Material>();
        readonly Dictionary<string,Transform> joints=new Dictionary<string,Transform>();
        float roll,sweep;
        Vector3 leftWrist,rightWrist;
        void Arm(string hand,string sleeve,Vector3 wrist,float side,bool seated){
            Transform hub=joints["steering"],glove=joints[hand],arm=joints[sleeve];
            if(glove.gameObject.activeSelf!=seated){
                glove.gameObject.SetActive(seated);arm.gameObject.SetActive(seated);
            }
            if(!seated)return;
            glove.localRotation=hub.localRotation;
            arm.localPosition=hub.localPosition+hub.localRotation*(wrist-hub.localPosition);
            Vector3 elbow=hub.localPosition+new Vector3(side*.29f,-.19f,-.48f);
            Vector3 line=elbow-arm.localPosition;
            arm.localRotation=Quaternion.LookRotation(line,Vector3.up);
            arm.localScale=new Vector3(1,1,line.magnitude/.38f);
        }
        static Vector3 V(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        static T Asset<T>(string name) where T:UnityEngine.Object => Resources.Load<T>("Haul/"+name);
        public HaulRig(){
            foreach(var f in JsonUtility.FromJson<Catalog>(Asset<TextAsset>("finishes").text).items){
                ColorUtility.TryParseHtmlString("#"+f.color,out Color c);
                var m=new Material(Resources.Load<Material>(f.key=="pane"?"Windscreen":f.emit>0 && f.key.StartsWith("print")?"Instrument":"HighwayLit")){name=f.key};
                if(f.key=="pane")c.a=.21f;
                m.SetColor("_BaseColor",c);
                m.SetFloat("_Metallic",f.metal);
                m.SetFloat("_Smoothness",1-f.rough);
                if(f.key=="vanFace")m.SetTexture("_BaseColorMap",Asset<Texture2D>("evening"));
                if(f.key.StartsWith("atlas"))m.SetTexture("_BaseColorMap",Asset<Texture2D>("faces"));
                if(f.key.StartsWith("print")){
                    var map=Asset<Texture2D>(f.key);
                    m.SetTexture("_BaseColorMap",map);
                    if(f.emit>0){m.SetTexture("_EmissiveColorMap",map);m.EnableKeyword("_EMISSIVE_COLOR_MAP");}
                }
                if(f.emit>0)m.SetColor("_EmissiveColor",c.linear*f.emit);
                paint.Add(f.key,m);
            }
        }
        List<Batch> Read(string key){
            if(models.TryGetValue(key,out var cached))return cached;
            var batches=new List<Batch>();
            using(var r=new BinaryReader(new MemoryStream(Asset<TextAsset>(key).bytes))){
                if(r.ReadUInt32()!=0x31484656)throw new InvalidDataException(key);
                int count=r.ReadInt32();
                for(int i=0;i<count;i++){
                    var b=new Batch{group=r.ReadString(),paint=r.ReadString(),pivot=V(r)};
                    int n=r.ReadInt32(),k=r.ReadInt32()*3;
                    var v=new Vector3[n];var normals=new Vector3[n];var uv=new Vector2[n];var indices=new int[k];
                    for(int j=0;j<n;j++){
                        v[j]=V(r);normals[j]=V(r);uv[j]=new Vector2(r.ReadSingle(),r.ReadSingle());
                    }
                    for(int j=0;j<k;j++)indices[j]=r.ReadInt32();
                    var mesh=new Mesh{name=b.group+"."+b.paint,indexFormat=n>65535?IndexFormat.UInt32:IndexFormat.UInt16};
                    mesh.vertices=v;mesh.normals=normals;mesh.uv=uv;mesh.triangles=indices;
                    mesh.RecalculateTangents();mesh.UploadMeshData(true);
                    b.mesh=mesh;batches.Add(b);
                }
            }
            models.Add(key,batches);return batches;
        }
        void Fit(string key,Transform root){
            foreach(var b in Read(key)){
                if(!joints.TryGetValue(b.group,out var bone)){
                    bone=new GameObject(b.group).transform;bone.SetParent(root,false);
                    bone.localPosition=b.pivot;joints.Add(b.group,bone);
                }
                var obj=new GameObject(b.paint);obj.transform.SetParent(bone,false);
                obj.AddComponent<MeshFilter>().sharedMesh=b.mesh;
                obj.AddComponent<MeshRenderer>().sharedMaterial=paint[b.paint];
            }
        }
        public void Jacket(bool amber){
            ColorUtility.TryParseHtmlString(amber?"#B56826":"#272F37",out Color c);
            paint["coat"].SetColor("_BaseColor",c);
        }
        public Transform Model(string name,Transform parent,Vector3 at,float yaw,bool seated=false){
            var root=new GameObject(name).transform;
            root.SetParent(parent,false);root.localPosition=at;root.localRotation=Quaternion.Euler(0,yaw,0);
            foreach(var b in Read(name)){
                if(b.group.StartsWith("grip")||b.group.StartsWith("sleeve"))continue;
                var joint=root.Find(b.group);
                if(!joint){
                    joint=new GameObject(b.group).transform;
                    joint.SetParent(root,false);joint.localPosition=b.pivot;
                    if(seated && b.group.StartsWith("thigh"))joint.localRotation=Quaternion.Euler(-79,0,0);
                    if(seated && (b.group.StartsWith("shin")||b.group.StartsWith("boot"))){
                        float leg=Read(name).Find(a=>a.group=="thigh1").pivot.y/.475f*.217f;
                        joint.localPosition+=new Vector3(0,leg*.8092f,leg*.9816f);
                    }
                }
                var obj=new GameObject(b.paint);obj.transform.SetParent(joint,false);
                obj.AddComponent<MeshFilter>().sharedMesh=b.mesh;
                obj.AddComponent<MeshRenderer>().sharedMaterial=paint[b.paint];
            }
            return root;
        }
        public void Dress(Transform actor,bool blue){
            var pearls=actor.Find("pearls");
            if(!pearls)return;
            pearls.gameObject.SetActive(blue);
            foreach(var r in actor.GetComponentsInChildren<MeshRenderer>())
                if(r.name=="velvet" || r.name=="trim")
                    r.sharedMaterial=paint[blue?"night":r.name];
        }
        static void Solid(Transform parent,Vector3 centre,Vector3 size){
            var box=parent.gameObject.AddComponent<BoxCollider>();box.center=centre;box.size=size;
        }
        public void Mount(Transform cab,Transform trailer,bool small,bool present){
            joints.Clear();roll=sweep=0;
            if(!present)return;
            Fit(small?"Service":"VF780",cab);
            if(small)Solid(cab,new Vector3(0,1,-.1f),new Vector3(2.08f,2,4.62f));
            else{
                Solid(cab,new Vector3(0,1.85f,.12f),new Vector3(2.48f,3.7f,2.74f));
                Solid(cab,new Vector3(0,.63f,-3),new Vector3(2.47f,1.26f,3.95f));
                Fit("Trailer",trailer);
                Solid(trailer,new Vector3(0,2,-5.72f),new Vector3(2.54f,3.94f,12.8f));
            }
            leftWrist=joints["sleeveL"].localPosition;
            rightWrist=joints["sleeveR"].localPosition;
            Animate(0,0,0,false,false,true,false);
        }
        public void Doors(Shift state,float dt){
            if(!joints.TryGetValue("doorL",out Transform l))return;
            bool open=state.step>=Step.Hitch && state.step<=Step.Shut;
            var to=Quaternion.Euler(0,open?102:0,0);
            l.localRotation=Quaternion.RotateTowards(l.localRotation,to,dt*113);
            joints["doorR"].localRotation=Quaternion.Inverse(l.localRotation);
            joints["seal"].gameObject.SetActive(state.step>Step.Seal);
        }
        public void Animate(float dt,float speed,float turn,bool reverse,bool wipe,bool lights,bool seated){
            if(joints.Count==0)return;
            roll+=speed*dt*Mathf.Rad2Deg*(reverse?-1:1);
            sweep=wipe?(sweep+dt*3.927f)%(2*Mathf.PI):Mathf.MoveTowards(sweep,sweep>Mathf.PI?2*Mathf.PI:0,dt*5);
            float arc=38*(1-Mathf.Cos(sweep));
            foreach(var entry in joints){
                string g=entry.Key;var t=entry.Value;
                if(g.StartsWith("axle")||g.StartsWith("rear"))
                    t.localRotation=Quaternion.Euler(0,g.StartsWith("axle0")?turn*29:0,0)*Quaternion.Euler(roll/t.localPosition.y,0,0);
            }
            joints["wipeL"].localRotation=joints["wipeR"].localRotation=Quaternion.Euler(0,0,arc);
            joints["speed"].localRotation=Quaternion.Euler(0,0,130-speed*7.8f);
            joints["tach"].localRotation=Quaternion.Euler(0,0,82-speed*5);
            joints["steering"].localRotation=Quaternion.Euler(0,0,-turn*48);
            Arm("gripL","sleeveL",leftWrist,-1,seated);
            Arm("gripR","sleeveR",rightWrist,1,seated);
            paint["led"].SetColor("_EmissiveColor",lights?new Color(6,5,4):Color.black);
        }
    }
}
