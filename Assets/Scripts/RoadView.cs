using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Vestige
{
    public sealed partial class NightShift
    {
        Camera rearView;
        RenderTexture mirror;
        int mirrorSide;
        bool exterior,reduceMotion;
        float sense,viewAngle;
        void ReadView(){
            reduceMotion=PlayerPrefs.GetInt("comfort")==1;
            sense=Mathf.Clamp(PlayerPrefs.GetFloat("sensitivity",1),.25f,2);
            viewAngle=Mathf.Clamp(PlayerPrefs.GetFloat("fov",72),55,95);
        }
        void StoreView(){
            PlayerPrefs.SetInt("comfort",reduceMotion?1:0);
            PlayerPrefs.SetFloat("sensitivity",sense);
            PlayerPrefs.SetFloat("fov",viewAngle);
            PlayerPrefs.SetFloat("mix",volume);
            PlayerPrefs.Save();
        }
        void ClearMirror(){
            mirrorSide=0;
            if(rearView)rearView.enabled=false;
        }
        void OnDestroy(){
            if(flakes)Destroy(flakes);
            if(mirror){mirror.Release();Destroy(mirror);}
        }
        void DrivingView(){
            if(Key(KeyCode.C) && s.parked && speed==0)exterior=!exterior;
            if(!s.parked || speed>0)exterior=false;
            if(exterior){
                ClearMirror();
                Vector3 focus=cab.TransformPoint(new Vector3(0,s.Small?1.1f:1.98f,-.3f));
                Vector3 offset=Quaternion.Euler(Mathf.Clamp(pitch,-40,15),s.look+s.yaw-45,0)*new Vector3(0,1.13f,s.Small?5:7);
                var pos=focus+offset;pos.y=Mathf.Max(.49f,pos.y);
                eye.transform.position=pos;eye.transform.LookAt(focus);
                return;
            }
            eye.transform.position=cab.TransformPoint(s.Small?new Vector3(-.42f,1.68f,-.35f):new Vector3(-.61f,2.42f,-.17f));
            eye.transform.rotation=Quaternion.Euler(pitch+12,s.yaw+s.look,0);
            int side=Input.GetKey(KeyCode.Q)?-1:Input.GetKey(KeyCode.X)?1:0;
            if(side==0){ClearMirror();return;}
            if(!mirror){
                mirror=new RenderTexture(360,420,24,RenderTextureFormat.ARGB32){name="R17 sightline"};
                mirror.Create();
            }
            if(!rearView){
                var o=Node("Mirror",cab).gameObject;
                rearView=o.AddComponent<Camera>();
                if(!o.GetComponent<HDAdditionalCameraData>())o.AddComponent<HDAdditionalCameraData>();
                rearView.nearClipPlane=.07f;rearView.farClipPlane=135;
                rearView.fieldOfView=57;rearView.targetTexture=mirror;
            }
            rearView.transform.localPosition=s.Small?new Vector3(side*1.16f,1.55f,.16f):new Vector3(side*1.57f,2.52f,.658f);
            rearView.transform.localRotation=Quaternion.Euler(11,180-side*9,0);
            rearView.enabled=true;mirrorSide=side;
        }
        void DrawMirror(){
            if(!mirror || mirrorSide==0)return;
            float x=mirrorSide<0?36:1028;
            Box(x-4,145,224,260,ink);
            GUI.DrawTextureWithTexCoords(new Rect(x,149,216,252),mirror,new Rect(1,0,-1,1));
            Label(mirrorSide<0?T("mirrorL"):T("mirrorR"),x,409,216,30,16,paper,true);
        }
        void ViewOptions(){
            Label(T("sensitivity")+"   "+sense.ToString("0.00"),823,197,345,42,18,paper);
            sense=GUI.HorizontalSlider(new Rect(825,245,285,20),sense,.25f,2);
            Label(T("fov")+"   "+viewAngle.ToString("0")+"°",823,273,345,42,18,paper);
            viewAngle=GUI.HorizontalSlider(new Rect(825,317,285,20),viewAngle,55,95);
            if(ActionButton(T("comfort")+(reduceMotion?"   +":"   –"),823,366,289))reduceMotion=!reduceMotion;
        }
    }
}
