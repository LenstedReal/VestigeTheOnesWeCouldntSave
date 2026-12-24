using UnityEngine;
namespace Vestige
{
    public sealed partial class NightShift
    {
        bool large,toggle,resume;
        string origin="menu";
        float volume;
        static readonly Color paper=new Color(.96f,.92f,.83f);
        static readonly Color ember=new Color(1,.49f,.25f);
        static readonly Color ink=new Color(.016f,.036f,.051f,.92f);
        GUIStyle style;
        Texture2D shiftPhoto;
        void Box(float x,float y,float w,float h,Color color)
        {
            GUI.color=color;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
        }
        void Label(string text,float x,float y,float w,float h,int size,Color color,bool center=false)
        {
            style.fontSize=large && size<26?size+3:size;
            style.normal.textColor=color;
            style.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            GUI.Label(new Rect(x,y,w,h),text,style);
        }
        bool ActionButton(string label,float x,float y,float width=316,bool enabled=true)
        {
            var rect=new Rect(x,y,width,50);
            bool over=rect.Contains(Event.current.mousePosition) && enabled;
            Box(x,y,width,50,over?new Color(.52f,.134f,.073f):new Color(.09f,.133f,.157f,.9f));
            Box(x,y,3,50,over?ember:Color.gray);
            Label(label,x+17,y,width-24,50,18,enabled?paper:Color.gray);
            return enabled && GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }
        void Options()
        {
            ViewOptions();
            if(ActionButton(english?"English   /   Türkçe":"Türkçe   /   English",472,200)){
                english=!english;PlayerPrefs.SetInt("EN",english?1:0);
            }
            if(ActionButton(Pick("Büyük yazı","Large type")+(large?"   +":"   –"),472,257)){
                large=!large;PlayerPrefs.SetInt("large",large?1:0);
            }
            if(ActionButton(Pick("Kaset tek basış","One-touch tape")+(toggle?"   +":"   –"),472,314)){
                toggle=!toggle;PlayerPrefs.SetInt("toggle",toggle?1:0);
            }
            Label(Pick("Ses","Audio"),472,371,316,30,18,paper);
            volume=GUI.HorizontalSlider(new Rect(474,407,311,30),volume,0,1);
            AudioListener.volume=volume;
            if(ActionButton(T("back"),472,460)){
                StoreView();panel=origin;
            }
        }
        void Choose()
        {
            string q=T(s.step.ToString()),a="",b="";bool enabled=true;
            switch(s.step){
                case Step.Wardrobe:a=T("workcoat");b=T("fieldcoat");break;
                case Step.Transmit:q=T("readback");a=T("tell");b=T("withhold");break;
                case Step.Credit:a=T("heat");b=T("charge");break;
                case Step.Seal:a="VF-1730";b=Shift.SealCode;break;
                case Step.Sign:a="03";b="04";break;
                case Step.Rest:q=T("radio");a=T("rest");b=T("go");break;
                case Step.Monitor:q=T("film");a=T("keep");b=T("close");break;
                case Step.Relay:a=T("send");b=T("skip");enabled=s.camera;break;
                case Step.Decision:q=T("alert");a=T("answer");b=T("cut");break;
            }
            Box(246,216,788,245,ink);Box(246,216,788,3,ember);
            Label(q,294,234,692,100,23,paper,true);
            if(ActionButton(a,297,363,331,enabled))Advance(true,a);
            else if(ActionButton(b,652,363,331))Advance(false,b);
        }
        void MenuUI()
        {
            for(int j=0;j<64;j++)Box(0,0,430+j*9,720,new Color(.009f,.025f,.038f,.039f));
            Label("LENSTEDREAL    /    STUDIO",82,96,520,42,15,ember);
            Label("VESTIGE:",76,123,680,108,74,paper);
            Label("The Ones We COULDN'T Save",82,214,620,40,16,paper);
            Box(83,273,53,3,ember);
            if(ActionButton(T("resume"),82,326,316,resume))Restore(vault.Load());
            else if(ActionButton(T("new"),82,385)){
                if(resume)panel="confirm";
                else {Restore(new Shift());Save();}
            }
            else if(ActionButton(T("settings"),82,444)){origin="menu";panel="options";}
            else if(ActionButton(T("cast"),82,503))OpenStudio();
            else if(ActionButton(T("quit"),82,561))Application.Quit();
            Label("R 17      /      02:17      •      0.1     PROTOTYPE",82,627,640,32,14,Color.gray);
        }
        void Dash()
        {
            DrawMirror();
            Label(T("viewtips"),358,622,625,37,16,paper,true);
            Box(28,525,326,131,ink);Box(28,525,5,131,ember);
            Label($"{speed*3.6f:00}   km/h",49,531,222,58,34,paper);
            Label(s.parked?"P":s.reverse?"R":"D",291,531,57,58,34,ember);
            Label($"{s.distance/1000:0.00} km      {s.fuel:0.00} L     {(Route.Ice(s.z)?"ICE":"–")}",49,587,304,31,16,paper);
            Label($"R17     {Route.Stop-s.z:0} m    /    {s.x:+0.0;-0.0;0} m",49,617,304,27,16,ember);
            Box(1002,520,237,136,ink);
            for(int j=0;j<22;j++){
                float xx=1120+(Route.Centre(s.z+j*5)-s.x)*4;
                Box(xx,636-j*5,4,5,j==0?ember:paper);
            }
            Box(1115,637,13,6,ember);
            if(Route.Stop-s.z<44)Label(T("park"),330,414,620,66,21,paper,true);
        }
        void OnGUI()
        {
            if(s==null || !eye)return;
            if(style==null)style=new GUIStyle(GUI.skin.label){wordWrap=true};
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
            if(panel=="menu")MenuUI();
            else if(panel=="studio")StudioUI();
            else if(panel=="choose")Choose();
            else if(panel!=""){
                Box(0,0,1280,720,new Color(.008f,.017f,.027f,.86f));
                if(panel=="options")Options();
                if(panel=="confirm"){
                    Label(Pick("Mevcut kaydın üzerine yazılsın mı?","Replace the current save?"),300,199,680,100,26,paper,true);
                    if(ActionButton(T("new"),472,318)){Restore(new Shift());Save();}
                    else if(ActionButton(T("back"),472,380))panel="menu";
                }
                if(panel=="end"){
                    Label(T(s.endingId),222,153,836,234,32,paper,true);
                    Label("VESTIGE    /    LENSTEDREAL STUDIO",300,410,680,55,18,ember,true);
                    if(ActionButton(T("back"),472,493))Menu();
                }
                if(panel=="journal"){
                    Label(T("journal")+"      VF-1703    /    03",172,65,956,64,27,ember);
                    string body="";
                    if(s.step>Step.Credit)body+=T(s.heat?"voice":"live")+"\n\n";
                    if(s.step>Step.Cups)body+=T("cups")+"\n\n";
                    if(s.step>Step.Rest)body+=T(s.rested?"still":"signal")+"\n\n";
                    if(s.camera)body+=T("film")+"\n\n";
                    if(s.step>Step.Transmit)body+=T(s.warned?"warned":"silent")+"\n\n";
                    if(s.tape)body+=T("a")+"  "+T("b");
                    if(s.step>Step.Watch){
                        if(!shiftPhoto)shiftPhoto=Resources.Load<Texture2D>("Haul/shiftphoto");
                        Box(690,180,484,341,paper);
                        GUI.DrawTexture(new Rect(698,188,468,312),shiftPhoto,ScaleMode.ScaleAndCrop);
                        Label("Ronan E. Kearney   /   Daniel F. Veylor   /   Maeve L. Doyle",684,523,498,55,14,paper,true);
                    }
                    Label(body,172,128,s.step>Step.Watch?483:930,452,18,paper);
                    if(ActionButton(T("resume"),172,593))panel="";
                }
                if(panel=="pause"){
                    if(ActionButton(T("resume"),472,148))panel="";
                    else if(ActionButton(T("save"),472,205,316,speed==0 && s.parked && s.step!=Step.Runout)){Save();panel="";}
                    else if(ActionButton(T("load"),472,262,316,resume))Restore(vault.Load());
                    else if(ActionButton(T("retry"),472,319))ResetPosition();
                    else if(ActionButton(T("settings"),472,376)){origin="pause";panel="options";}
                    else if(ActionButton(T("back"),472,433))Menu();
                }
            }else{
                Box(34,33,550,82,ink);Box(34,33,4,82,ember);
                Label(s.Laura?"LAURA E. VENSLEY     /     02:17":$"ROUTE 17     /     0{s.loopIndex}      •      {(s.loopIndex>1?"02:17":"01:48")}",51,38,490,26,13,ember);
                Label(T(s.step.ToString()),51,64,525,45,20,paper);
                if(s.driving)Dash();
                else{
                    Box(638,358,4,4,paper);
                    var local=eye.transform.InverseTransformPoint(target);
                    var angle=Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg;
                    Label((angle< -23?"◀  ":angle>23?"▶  ":"")+$"{local.magnitude:0.0} m",1062,38,180,43,20,ember,true);
                    if(inRange && s.step!=Step.Runout)Label(s.IsRoad?T("enter"):"[ E ]   "+T(s.step.ToString()),255,397,770,62,22,paper,true);
                    if(s.step==Step.Runout)Label($"{EscapeLimit-escapeTime:0.0}",490,121,300,65,37,ember,true);
                    if(playing)Box(489,464,tapeTime*50,4,ember);
                }
                Box(0,668,1280,52,ink);Label(T(s.driving?"controls":"walk"),15,668,1250,52,16,paper,true);
            }
            if(speechTime>0 && (panel==""||panel=="choose")){
                Box(231,467,818,86,ink);Label(speech,246,469,788,82,19,paper,true);
            }
            if(fade>0)Box(0,0,1280,720,new Color(.006f,.01f,.018f,fade));
            GUI.matrix=old;
        }
    }
}
