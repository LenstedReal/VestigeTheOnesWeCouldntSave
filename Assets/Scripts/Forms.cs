using System;
using System.Collections.Generic;
using V=System.Numerics.Vector3;
namespace Vestige
{
    // Generated once per profile, shared by all instances.
    public sealed class Form
    {
        public List<V> v=new List<V>();
        public List<int> f=new List<int>();
        void Tri(V a,V b,V c)
        {
            int n=v.Count;v.Add(a);v.Add(b);v.Add(c);
            f.Add(n);f.Add(n+1);f.Add(n+2);
        }
        void Quad(V a,V b,V c,V d){Tri(a,b,c);Tri(c,d,a);}
        static V Rad(double a) => new V((float)Math.Cos(a),0,(float)Math.Sin(a));
        public static Form Spruce(int seed,bool snow)
        {
            var tree=new Form();var r=new Random(seed);
            for(int tier=0;tier<19;tier++){
                float t=tier/19f;
                for(int k=0;k<9;k++){
                    double a=k*6.283185/9+tier*2.4+r.NextDouble()*.32;
                    V dir=Rad(a),right=Rad(a+1.570796);
                    float w=(float)(.41+r.NextDouble()*.19)*(1-t);
                    V start=new V(0,-.345f+t*.84f,0);
                    int count=5+(int)(r.NextDouble()*3);
                    for(int j=0;j<count;j++){
                        float q=j/(float)count;
                        V off=dir*(q*w)+V.UnitY*((q*q*.1f-q*.135f)*(1-t));
                        float side=(float)(r.NextDouble()*.085+.045)*(.99f-q*.71f)*(1-t);
                        float spread=(float)(.1+r.NextDouble()*.18)*w;
                        bool patch=r.NextDouble()>.22;
                        if(snow && !patch)continue;
                        V p=start+off;
                        if(snow){p+=V.UnitY*.006f;side*=.79f;spread*=.88f;}
                        V tip=p+dir*(spread*1.52f)+V.UnitY*(.045f*spread);
                        V ridge=p+dir*(spread*.73f)+V.UnitY*(side*.37f);
                        V l=p+right*side+dir*spread-V.UnitY*(side*.28f);
                        V b=p-right*side+dir*spread-V.UnitY*(side*.44f);
                        tree.Quad(p,l,tip,ridge);tree.Quad(p,ridge,tip,b);
                        if(!snow)tree.Quad(p,b,tip,l);
                    }
                }
            }
            return tree;
        }
        // Lathed, closed profiles in local coordinates. First point is the bottom axis.
        static Form Turn(params float[] profile)
        {
            var m=new Form();
            for(int j=0;j<48;j++){
                V a=Rad(j*Math.PI/24),b=Rad((j+1)*Math.PI/24);
                V P(V r,int i)=>r*profile[i]+V.UnitY*profile[i+1];
                for(int i=0;i+3<profile.Length;i+=2)
                    m.Quad(P(a,i),P(a,i+2),P(b,i+2),P(b,i));
            }
            return m;
        }
        public static Dictionary<string,Form> Make()
        {
            var forms=new Dictionary<string,Form>();
            forms["cup"]=Turn(0,-.5f,.29f,-.5f,.39f,-.46f,.45f,-.31f,.48f,.31f,.5f,.48f,.482f,.5f,.446f,.49f,.43f,.29f,.39f,-.31f,0,-.36f);
            forms["dish"]=Turn(0,-.5f,.26f,-.5f,.42f,-.14f,.5f,.37f,.493f,.49f,.37f,.09f,.24f,-.03f,0,-.03f);
            forms["tyre"]=Turn(.295f,-.47f,.403f,-.51f,.466f,-.45f,.5f,-.34f,.5f,.34f,.466f,.45f,.403f,.51f,.295f,.47f,.295f,-.47f);
            for(int i=0;i<3;i++){
                forms["spruce"+i]=Spruce(178+i,false);
                forms["frost"+i]=Spruce(178+i,true);
            }
            return forms;
        }
    }
}
