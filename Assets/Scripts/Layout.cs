using System;
using System.Collections.Generic;
namespace Vestige
{
    // Dimensions are in metres. Z is forward. Cylinders use full height, not half-height.
    public sealed class Part
    {
        public string kind,paint,group;
        public double x,y,z,w,h,d,rx,ry,rz;
        public bool solid;
    }
    public sealed partial class Layout
    {
        public readonly List<Part> parts=new List<Part>();
        public static readonly Dictionary<string,string> Palette=new Dictionary<string,string> {
            {"iron","303940"},{"black","10171D"},{"rubber","101419"},{"steel","899799"},{"chrome","C7C6B6"},
            {"yellow","E5AF54"},{"red","9E2820"},{"oak","94613E"},{"walnut","472F22"},{"pine","173332"},
            {"road","485156"},{"mud","716A5E"},{"snow","C2D6DD"},{"ivory","EBDDBF"},{"blue","295368"},
            {"brick","713731"},{"glass","213948"},{"wall","798684"},{"leather","672621"},
            {"hot","FFB459"},{"tail","FF3017"},{"ice","B7EDFF"},{"coffee","21110C"},{"poster","FFFFFF"},{"photo","FFFFFF"}
        };
        string group="site";
        public Part B(string mat,double x,double y,double z,double w,double h,double d,bool solid=false,
            double ry=0,double rz=0,double rx=0,string kind="box")
        {
            var part=new Part {paint=mat,group=group,kind=kind,x=x,y=y,z=z,w=w,h=h,d=d,solid=solid,rx=rx,ry=ry,rz=rz};
            parts.Add(part);return part;
        }
        void C(string mat,double x,double y,double z,double r,double h,double rz=0,double rx=0)
            =>B(mat,x,y,z,r*2,h,r*2,false,0,rz,rx,"round");
        void Orb(string mat,double x,double y,double z,double w,double h,double d)
            =>B(mat,x,y,z,w,h,d,false,0,0,0,"orb");
        void Table(double x,double z,double w,double d)
        {
            B("oak",x,.78,z,w,.095,d,true);
            foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
                B("walnut",x+i*(w/2-.09),.375,z+j*(d/2-.09),.09,.75,.09,true);
        }
        void Mug(double x,double z,bool left)
        {
            B("ivory",x,.838,z,.212,.02,.212,false,0,0,0,"dish");
            B("ivory",x,.904,z,.108,.13,.108,false,0,0,0,"cup");
            C("coffee",x,.953,z,.047,.003);
            double side=left?-1:1;
            for(int k=0;k<23;k++){
                double a=k*Math.PI/22;
                Orb("ivory",x+side*(.05+.037*Math.Sin(a)),.906+.034*Math.Cos(a),z,.017,.018,.016);
            }
        }
        void Paper(double x,double z,double angle)
        {
            B("ivory",x,.83,z,.21,.004,.29,false,angle);
            for(int i=0;i<7;i++)B(i==0?"red":"iron",x,.833,z+.09-i*.026,i%3==0?.08:.15,.001,.005,false,angle);
        }
        void Room(bool cafe,bool archive)
        {
            B("walnut",0,-.105,0,10,.2,10,true);
            for(int i=0;i<30;i++)B(i%4==0?"walnut":"oak",i*.33-4.78,-.004,0,.326,.008,10);
            B("wall",0,1.7,-5,10,3.4,.2,true);
            B("wall",0,1.7,5,10,3.4,.2,true);
            B("iron",0,3.45,0,10,.13,10,true);
            for(int side=-1;side<=1;side+=2){
                B("wall",side*5,1.7,0,.2,3.4,10,true);
                for(int i=-3;i<=3;i+=2){
                    B("black",side*4.88,1.93,i,.08,1.94,1.94);
                    B("glass",side*4.82,1.93,i,.05,1.8,1.8);
                    for(int j=0;j<5;j++)B(j%3==0?"hot":"ice",side*4.78,1.36+.17*((i+4)*j%7),i+.29*j-.67,.01,.06,.046);
                    B("iron",side*4.74,1.93,i,.09,1.9,.055);
                    B("steel",side*4.73,1,i,.24,.06,1.94);
                    B("walnut",i,3.27,0,.15,.23,10);
                }
                B("walnut",side*4.81,.42,0,.16,.85,10);
                B("steel",side*4.69,.85,0,.07,.035,10);
            }
            B("walnut",-3.4,1.19,4.81,1.36,2.38,.15,true);
            B("glass",-3.4,1.6,4.72,.85,.84,.04);
            C("chrome",-2.92,1.05,4.67,.04,.12,0,90);
            Table(0,2,2.4,1.06);
            C("black",0,2.88,2,.015,.91);
            C("iron",0,2.38,2,.32,.18);C("hot",0,2.28,2,.28,.025);
            if(cafe) {
                B("walnut",2.74,1.79,4.82,.93,1.325,.084);
                B("poster",2.74,1.79,4.768,.84,1.225,.026);
                // Wall clock with a stopped minute hand.
                C("black",0,2.17,4.804,.353,.103,0,90);
                C("ivory",0,2.17,4.745,.317,.018,0,90);
                for(int h=0;h<12;h++){
                    double a=h*Math.PI/6;
                    B("iron",.273*Math.Sin(a),2.17+.273*Math.Cos(a),4.729,.014,.05,.009,false,0,-30*h);
                }
                B("iron",.084,2.203,4.715,.022,.18,.013,false,0,-68.5);
                B("red",.132,2.142,4.696,.014,.27,.012,false,0,-102);
                C("chrome",0,2.17,4.68,.025,.023,0,90);
                for(int i=-1;i<2;i+=2){
                    C("steel",i*.948,.94,2.34,.066,.22);
                    C("chrome",i*.948,1.065,2.34,.067,.036);
                    for(int j=-1;j<2;j++)C("black",i*.948+j*.019,1.085,2.34,.004,.005);
                }
                for(int i=-1;i<2;i++)Mug(i*.49,1.86+(i==0?.36:0),i<0);
                Paper(.17,1.68,5);
                for(int i=-1;i<1;i++){
                    double z=2+i*3.1;
                    if(i!=0)Table(0,z,2.4,1.06);
                    for(int j=-1;j<=1;j+=2){
                        B("leather",j*1.6,.28,z,.64,.55,1.76,true);
                        B("leather",j*1.88,.81,z,.17,.72,1.76,true);
                        for(int k=-3;k<=3;k++)B("red",j*1.78,.82,z+.22*k,.018,.55,.018);
                    }
                }
                B("tail",0,2.64,4.78,6,.033,.035);
                B("steel",3.54,.52,.3,.76,1.04,6,true);
                for(int i=-1;i<=1;i++){
                    B("iron",3.52,1.42,i,.55,.76,.7);
                    C("chrome",3.19,1.35,i,.11,.26);
                    B("hot",3.23,1.66,i,.02,.064,.28);
                }
            } else {
                Paper(-.46,2,-5);Paper(.54,2,8);Mug(.89,2.21,false);
                B("black",0,.85,1.75,.11,.032,.213);
                B("ice",0,.868,1.75,.094,.007,.176);
                for(int i=0;i<4;i++){
                    double z=i*1.07-1.1;
                    B("wall",4.21,.48,z,1,.96,1.05,true);
                    B("iron",4.19,.98,z,1.09,.08,1.06);
                    for(int j=0;j<3;j++){
                        B("oak",3.68,.2+.28*j,z,.05,.255,1);
                        B("steel",3.64,.22+.28*j,z,.04,.034,.21);
                    }
                    B("walnut",4.54,2.32,z,.6,1.02,1.04);
                }
                for(int i=0;i<11;i++)B("steel",-4.35,.44,i*.11+.38,.36,.86,.083,true);
                B("iron",-4.33,1.21,1,.3,.31,.49,true);
                B("hot",-4.16,1.23,1,.02,.092,.29);
                B("leather",-1.68,.43,-2.89,3,.75,1.15,true);
                B("leather",-1.68,.95,-3.4,3,.68,.25,true);
                if(!archive){
                    B("walnut",-1.51,1.91,4.75,1.9,.15,.13);
                    for(int i=0;i<2;i++){
                        B(i==0?"blue":"yellow",-1.94+i*.72,1.38,4.648,.561,.948,.134);
                        B("steel",-1.94+i*.72,1.6,4.565,.555,.045,.014);
                        B("iron",-1.94+i*.72,1.38,4.569,.016,.919,.014);
                    }
                }
                if(archive){
                    B("walnut",.13,1.95,4.82,1.42,.997,.055);
                    B("photo",.13,1.95,4.78,1.33,.887,.04);
                    C("yellow",-.5,.87,1.77,.098,.055);C("ivory",-.5,.9,1.77,.09,.009);
                    B("iron",.34,.93,1.85,.42,.18,.36);
                    for(int j=0;j<2;j++)C("black",.24+j*.18,1.03,1.85,.075,.035);
                }
            }
        }
        void Tree(double x,double z,double h)
        {
            B("walnut",x,h*.3,z,.23,h*.6,.23);
            int variant=Math.Abs((int)z)%3;
            double rot=x*43.8;
            B("pine",x,h*.5,z,h*.53,h,h*.53,false,rot,0,0,"spruce"+variant);
            B("snow",x,h*.5,z,h*.53,h,h*.53,false,rot,0,0,"frost"+variant);
        }
        void Outside(int area)
        {
            var r=new Random(217);
            int end=area==2?530:50;
            B("snow",0,-.26,end/2-20,170,.42,end+110,true);
            for(int k=-40;k<end;k+=5){
                double x=Route.Centre(k+2.5f);
                double a=180/Math.PI*Math.Atan((Route.Centre(k+5)-Route.Centre(k))/5);
                B(Route.Ice(k)?"steel":"road",x,-.067,k+2.5,14,.13,5.39,false,a);
                B("ivory",x+3.16,.01,k+2.5,.09,.018,2.82,false,a);
                B("ivory",x-3.16,.01,k+2.5,.09,.018,2.82,false,a);
                for(int side=-1;side<=1;side+=2){
                    B("yellow",x+side*6.39,.01,k+2.5,.1,.014,5.32,false,a);
                    B("mud",x+side*5.72,.002,k+2.5,.85,.007,5.28,false,a);
                    if(area==2 && k%20==0){
                        B("iron",x+side*7.2,.47,k,.11,.94,.12);
                        B("steel",x+side*7.12,.76,k,.12,.2,4.6,false,a);
                    }
                    if(area==2 || side<0){
                        Orb("snow",x+side*8.81,.11,k,3.92,.81+r.NextDouble(),8.5);
                        Tree(x+side*(10+r.NextDouble()*7),k,5+r.NextDouble()*7);
                        Tree(x+side*(18+r.NextDouble()*9),k+3,8+r.NextDouble()*9);
                        if(k%15==0){
                            B("steel",x+side*6.8,.5,k,.11,1,.14);
                            B(side<0?"ice":"tail",x+side*6.8,.88,k,.14,.17,.17);
                        }
                    }
                }
                if(k%40==0){
                    C("iron",x-6,3.37,k,.083,6.74);
                    B("iron",x-5,6.7,k,2,.081,.1);
                    B("hot",x-4,6.64,k,.44,.096,.64);
                }
            }
            if(area==2){
                for(int j=0;j<6;j++)B("ivory",j-2.5,.013,Route.Stop,.9,.014,.32);
                B("yellow",4.32,1.4,Route.Stop,.13,2.8,.12);
                B("blue",4.32,2.44,Route.Stop,1.24,.92,.08);
                for(int j=0;j<3;j++)B("ice",4.03+.26*j,2.4,Route.Stop-.05,.11,.57,.023,false,0,-24);
                return;
            }
            if(area==6 || area==9 || area==11)Pass(area);
            else {
            Yard(area);
            B("road",16,-.076,0,18,.14,45);
            B("wall",18,3.63,3,12,7.32,36,true);
            B("snow",18,7.41,3,12.73,.31,36.65);
            for(int k=-2;k<=2;k++){
                var z=k*6;
                B("iron",11.88,2.43,z,.19,4.86,4.68);
                for(int m=0;m<16;m++)B("steel",11.76,.22+m*.29,z,.06,.038,4.55);
                B("hot",11.63,5.18,z,.27,.12,1.49);
                B("iron",11.79,6.42,z,.37,.95,4.63);
                for(int j=-2;j<=2;j++)B(j==k?"hot":"glass",11.57,6.42,z+j*.86,.09,.79,.74);
            }
            }
            if(area==11)return;
            if(area==6 || area==9){
                B("yellow",0,.61,2.13,.284,1.22,.25,true);
                B("iron",0,1.41,2.11,.54,.74,.42,true);
                B("hot",0,1.58,1.89,.39,.162,.04);
                B("black",0,1.3,1.89,.38,.254,.025);
                for(int i=0;i<6;i++)B("steel",-.115+i*.045,1.31,1.869,.021,.146,.026);
                C("red",.19,1.833,2.1,.065,.11);
                return;
            }
            Table(0,2.5,2.8,1.1);
            Paper(-.58,2.4,0);
            B("oak",.38,1.1,2.5,.93,.53,.81,true);
            B("yellow",.38,1.1,2.08,.117,.52,.036);
            B("ivory",.6,1.15,2.076,.19,.12,.017);
            for(int j=0;j<4;j++)B("walnut",-3,.44+j*.85,4,.93,.82,1.27,true);
        }
        public Layout(int area,bool small=false)
        {
            if(area==10)Cottage();
            else if(area==0 || area==4 || area==8)Room(area==4,area==8);
            else Outside(area);

        }
    }
}
