using UnityEngine;

namespace Vestige
{
    public sealed partial class NightShift
    {
        string[] ModelKeys,ModelNames;
        float[] ModelHeights;
        void ReadCast(){
            string[] lines=Resources.Load<TextAsset>("Haul/roster").text.Trim().Split('\n');
            ModelKeys=new string[lines.Length];ModelNames=new string[lines.Length];ModelHeights=new float[lines.Length];
            for(int i=0;i<lines.Length;i++){
                var parts=lines[i].Trim().Split('|');
                ModelKeys[i]=parts[0];ModelNames[i]=parts[1];
                ModelHeights[i]=float.Parse(parts[2],System.Globalization.CultureInfo.InvariantCulture);
            }
        }
        Transform studio,subject;
        int castIndex;
        float turntable=18;
        bool closeUp,nightBlue;
        void OpenStudio(){
            if(ModelKeys==null)ReadCast();
            if(!studio){
                studio=Node("Costume fitting",site);
                studio.localPosition=new Vector3(256,0,0);
                kit.Shape(studio,new Part{kind="box",paint="black",w=20,h=.07,d=20,y=-.035});
                kit.Shape(studio,new Part{kind="box",paint="iron",w=20,h=12,d=.1,y=4,z=-2});
                Winter.Lamp(studio,new Vector3(1.2f,2.33f,1.89f),new Color(1,.83f,.69f),105,5);
                Winter.Lamp(studio,new Vector3(-1.1f,1.84f,-1.05f),cold,158,5);
                Winter.Lamp(studio,new Vector3(-1,.9f,1.4f),Color.white,24,4);
            }
            panel="studio";studio.gameObject.SetActive(true);ShowCast(0);
        }
        void ShowCast(int delta){
            castIndex=(castIndex+delta+ModelKeys.Length)%ModelKeys.Length;
            if(subject){subject.gameObject.SetActive(false);Destroy(subject.gameObject);}
            subject=rig.Model(ModelKeys[castIndex],studio,Vector3.zero,0);
            rig.Dress(subject,nightBlue);
            FrameStudio();
        }
        void FrameStudio(){
            float height=ModelHeights[castIndex];
            eye.fieldOfView=32;
            float dist=closeUp?.91f:height*2.02f;
            eye.transform.position=studio.position+new Vector3(-dist*.18f,closeUp?height-.133f:height*.54f,dist);
            eye.transform.rotation=Quaternion.Euler(closeUp?2:1,180,0);
            subject.localRotation=Quaternion.Euler(0,turntable,0);
        }
        void LeaveStudio(){
            if(studio)studio.gameObject.SetActive(false);
            eye.fieldOfView=72;panel="menu";
        }
        void StudioUI(){
            Box(44,85,415,555,ink);Box(44,85,415,3,ember);
            Label(T("cast"),70,105,355,45,16,ember);
            Label(ModelNames[castIndex],70,150,375,57,30,paper);
            if(ActionButton("◀",70,219,80))ShowCast(-1);
            if(ActionButton("▶",345,219,80))ShowCast(1);
            Label($"{castIndex+1:00}  /  {ModelKeys.Length:00}",155,217,185,50,19,paper,true);
            Label(T("rotate"),70,276,365,38,16,paper);
            turntable=GUI.HorizontalSlider(new Rect(71,322,353,30),turntable,-180,180);
            if(ActionButton(T(closeUp?"full":"closeup"),70,365,354))closeUp=!closeUp;
            if(castIndex==0 && ActionButton(T(nightBlue?"toVelvet":"toPearls"),70,429,354)){
                nightBlue=!nightBlue;
                PlayerPrefs.SetInt("vanessa.blue",nightBlue?1:0);PlayerPrefs.Save();
                rig.Dress(subject,nightBlue);
            }
            if(ActionButton(T("back"),70,551,354))LeaveStudio();
        }
    }
}
