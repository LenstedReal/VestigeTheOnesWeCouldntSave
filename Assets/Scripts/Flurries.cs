using UnityEngine;

namespace Vestige
{
    // A single dynamic mesh follows the camera. Each flake wraps in world space.
    public sealed partial class NightShift
    {
        Mesh flakes;
        Transform squall;
        Vector3[] flakeVertices,origins;
        float stormTime;
        void SnowSetup(){
            if(indoor || region==6)return;
            if(!flakes){
                const int count=1450;
                var rng=new System.Random(1703);
                origins=new Vector3[count];flakeVertices=new Vector3[count*3];
                var indices=new int[count*6];var normals=new Vector3[count*3];
                for(int i=0;i<count;i++){
                    origins[i]=new Vector3((float)rng.NextDouble()*24,(float)rng.NextDouble()*10,(float)rng.NextDouble()*24);
                    for(int j=0;j<3;j++){
                        indices[6*i+j]=indices[6*i+5-j]=3*i+j;
                        normals[3*i+j]=Vector3.up;
                    }
                }
                flakes=new Mesh{name="Crosswind"};
                flakes.MarkDynamic();flakes.vertices=flakeVertices;flakes.normals=normals;flakes.triangles=indices;
                flakes.bounds=new Bounds(Vector3.zero,new Vector3(25,11,25));
            }
            squall=Node("Wind",site);
            squall.gameObject.AddComponent<MeshFilter>().sharedMesh=flakes;
            var renderer=squall.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=kit.Paint("ivory");
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        void LateUpdate(){
            if(!squall || panel=="studio")return;
            if(panel=="" || panel=="menu")stormTime+=Time.deltaTime;
            Vector3 focus=eye.transform.position;
            squall.position=focus;
            float wind=(reduceMotion?.52f:1)*(1.13f+.63f*s.loopIndex);
            var rightAxis=eye.transform.right;
            for(int i=0;i<origins.Length;i++){
                int a=i*3;
                Vector3 p=origins[i];
                float fall=1.14f+(i%11)*.22f;
                p.x=Mathf.Repeat(p.x-focus.x+wind*stormTime+12,24)-12;
                p.y=Mathf.Repeat(p.y-focus.y-fall*stormTime+5,10)-5;
                p.z=Mathf.Repeat(p.z-focus.z+12,24)-12;
                if(p.sqrMagnitude<(s.driving?3.5f:.25f) || (reduceMotion && i%3!=0)){
                    flakeVertices[a]=flakeVertices[a+1]=flakeVertices[a+2]=Vector3.zero;continue;
                }
                float size=.004f+.0013f*(i%6);
                flakeVertices[a]=p-rightAxis*size;
                flakeVertices[a+1]=p+rightAxis*size;
                flakeVertices[a+2]=p+new Vector3(-wind,fall,0)*size;
            }
            flakes.vertices=flakeVertices;
        }
    }
}
