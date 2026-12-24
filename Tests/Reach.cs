using System;
using System.Linq;
using System.Collections.Generic;
using Vestige;
static class Reach
{
    // Conservative horizontal flood with line-of-sight sampling against oriented boxes.
    // Excludes dynamic objects, tests the static Layout plus parked vehicle silhouettes.
    static bool Contains(Part part,double x,double y,double z,double pad){
        if(y>part.y+part.h/2+pad || y<part.y-part.h/2-pad)return false;
        x-=part.x; z-=part.z;
        double a=part.ry*Math.PI/180, c=Math.Cos(a),s=Math.Sin(a);
        return Math.Abs(c*x-s*z)<part.w/2+pad && Math.Abs(s*x+c*z)<part.d/2+pad;
    }
    public static void Test(){
        int total=0;
        foreach(Step step in Enum.GetValues(typeof(Step))){
            var state=new Shift{step=step};
            if(state.IsRoad || step==Step.End)continue;
            var scene=new Layout(state.Zone);
            foreach(var p in scene.parts)
                if(!Layout.Palette.ContainsKey(p.paint)||p.w<=0||p.h<=0||p.d<=0)throw new Exception("Part "+p.paint);
            if(state.Zone==1){
                scene.B("iron",-4.75,1.85,1.12,2.48,3.7,2.74,true);
                scene.B("iron",-4.75,.63,-2,2.47,1.26,3.95,true);
                scene.B("iron",-4.75,2,-7.72,2.54,3.94,12.8,true);
            }
            if(state.Zone==7)scene.B("iron",-4.75,1,.9,2.08,2,4.62,true);
            var walls=scene.parts.Where(p=>p.solid && p.y+p.h/2>.18 && p.y-p.h/2<1.8).ToArray();
            var goal=Spot.For(step);
            var seen=new HashSet<(int,int)>();
            var q=new Queue<(int,int)>();q.Enqueue((0,0));
            bool found=false;
            while(q.Count!=0){
                var (ix,iz)=q.Dequeue();
                if(Math.Abs(ix)>43||iz>46||iz< -85||!seen.Add((ix,iz)))continue;
                double x=ix*.2,z=iz*.2;
                if(walls.Any(p=>Contains(p,x,Math.Clamp(.9,p.y-p.h/2,p.y+p.h/2),z,.295)))continue;
                double dx=goal.x-x,dy=goal.y-1.66,dz=goal.z-z;
                double d=Math.Sqrt(dx*dx+dy*dy+dz*dz);
                if(d<2.65 && d>.35 && Math.Abs(dy)/d<.95 && (step!=Step.Runout || x< -4.94 && z>5.15 && z<8.94)){
                    bool blocked=false;
                    for(double l=0;l<d-.05;l+=.025)
                        if(walls.Any(p=>Contains(p,x+dx*l/d,1.66+dy*l/d,z+dz*l/d,0))){blocked=true;break;}
                    if(!blocked){found=true;break;}
                }
                q.Enqueue((ix-1,iz));q.Enqueue((ix+1,iz));q.Enqueue((ix,iz-1));q.Enqueue((ix,iz+1));
            }
            if(!found)throw new Exception("No path to "+step);
            total++;
        }
        Console.WriteLine($"{total} walking objectives reached in static approximations");
    }
}
