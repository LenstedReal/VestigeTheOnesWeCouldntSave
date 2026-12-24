using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using System.Collections.Generic;

namespace Vestige
{
    public sealed class Winter
    {
        readonly Dictionary<string,Material> palette = new Dictionary<string,Material>();
        readonly Dictionary<string,Mesh> meshes = new Dictionary<string,Mesh>();
        readonly Fog fog;
        readonly GradientSky sky;
        readonly Exposure exposure;
        public Winter(GameObject root)
        {
            var v=root.AddComponent<Volume>();
            v.isGlobal=true;
            v.priority=100;
            var p=ScriptableObject.CreateInstance<VolumeProfile>();
            v.sharedProfile=p;
            var env=p.Add<VisualEnvironment>();
            env.skyType.Override((int)SkyType.Gradient);
            env.skyAmbientMode.Override(SkyAmbientMode.Dynamic);
            sky=p.Add<GradientSky>();
            sky.top.Override(new Color(.012f,.029f,.055f));
            sky.bottom.Override(new Color(.1f,.13f,.16f));
            fog=p.Add<Fog>();
            fog.enabled.Override(true);
            fog.colorMode.Override(FogColorMode.ConstantColor);
            fog.baseHeight.Override(0);fog.maximumHeight.Override(52);
            fog.enableVolumetricFog.Override(true);
            exposure=p.Add<Exposure>();
            exposure.mode.Override(ExposureMode.Fixed);
            p.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            p.Add<Bloom>().intensity.Override(.18f);
            Weather(1,false);
            foreach(var name in new[]{"box","round","orb"})
            {
                var sample=GameObject.CreatePrimitive(name=="box"?PrimitiveType.Cube:name=="round"?PrimitiveType.Cylinder:PrimitiveType.Sphere);
                meshes[name]=sample.GetComponent<MeshFilter>().sharedMesh;
                sample.SetActive(false); Object.Destroy(sample);
            }
            foreach(var pair in Form.Make()){
                var mesh=new Mesh();mesh.name=pair.Key;
                mesh.vertices=pair.Value.v.ConvertAll(q=>new Vector3(q.X,q.Y,q.Z)).ToArray();
                mesh.triangles=pair.Value.f.ToArray(); mesh.RecalculateNormals(); meshes[pair.Key]=mesh;
            }
        }
        public void Weather(int loop,bool dawn)
        {
            Color mid=dawn?new Color(.99f,.56f,.31f):new Color(.17f,.26f,.36f);
            fog.color.Override(mid); sky.middle.Override(mid);
            fog.meanFreePath.Override(dawn?180:105-13*loop);
            exposure.fixedExposure.Override(dawn?1:1.35f);
        }
        public Material Paint(string name)
        {
            if(palette.TryGetValue(name,out var m))return m;
            ColorUtility.TryParseHtmlString("#"+Layout.Palette[name],out var c);
            string tex=name=="oak"||name=="walnut"?"grain":name=="mud"||name=="snow"||name=="road"?name:null;
            var template=Resources.Load<Material>(tex!=null?"Relief":"HighwayLit");
            m=template?new Material(template):new Material(Shader.Find("HDRP/Lit"));
            m.name=name;
            m.SetColor("_BaseColor",c);
            m.SetFloat("_Metallic",name=="chrome" || name=="steel" || name=="iron" ? .66f:0);
            m.SetFloat("_Smoothness",name=="road" || name=="glass" || name=="black" ? .72f:.38f);
            if(name=="tail" || name=="hot" || name=="ice"){
                m.SetColor("_EmissiveColor",c.linear*14);
                m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            if(tex!=null){
                m.SetTexture("_BaseColorMap",Resources.Load<Texture2D>(tex));
                m.SetTexture("_NormalMap",Resources.Load<Texture2D>("Haul/"+tex+"Normal"));
                m.SetFloat("_NormalScale",name=="snow"?.35f:.73f);
                if(name=="road")m.SetTextureScale("_BaseColorMap",new Vector2(4,1.5f));
                if(name=="snow")m.SetColor("_BaseColor",Color.white);
            }
            if(name=="poster"||name=="photo")m.SetTexture("_BaseColorMap",Resources.Load<Texture2D>("Haul/"+(name=="poster"?"coldwater":"shiftphoto")));
            palette.Add(name,m);return m;
        }
        public Transform Shape(Transform parent,Part p)
        {
            var g=new GameObject(p.paint);
            Transform t=g.transform;t.SetParent(parent,false);
            t.localPosition=new Vector3((float)p.x,(float)p.y,(float)p.z);
            t.localScale=new Vector3((float)p.w,(float)p.h*(p.kind=="round" ? .5f:1),(float)p.d);
            t.localRotation=Quaternion.Euler((float)p.rx,(float)p.ry,(float)p.rz);
            g.AddComponent<MeshFilter>().sharedMesh=meshes[p.kind];
            g.AddComponent<MeshRenderer>().sharedMaterial=Paint(p.paint);
            if(p.solid){
                var box=g.AddComponent<BoxCollider>();
                if(p.w>=9 && p.h<.5 && p.y<0){
                    g.layer=8;
                    if(p.paint=="snow")box.center=Vector3.up*(.05f/(float)p.h);
                }
            }
            return t;
        }
        public static Light Lamp(Transform parent,Vector3 pos,Color color,float power,float radius,LightType type=LightType.Point)
        {
            var obj=new GameObject("Luminaire");
            obj.transform.SetParent(parent,false);obj.transform.localPosition=pos;
            Light l=obj.AddComponent<Light>();l.type=type;
            if(!obj.GetComponent<HDAdditionalLightData>())obj.AddComponent<HDAdditionalLightData>();
            l.color=color;l.intensity=power;l.range=radius;
            return l;
        }
    }
}
