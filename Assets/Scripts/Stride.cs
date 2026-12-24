using System;

namespace Vestige
{
    // Four full intervals, with short pickup and settling steps. All lengths in metres.
    public static class Stride
    {
        public const double Interval=.45, Length=Interval*4;
        public struct Pose
        {
            public double thigh,shin,arm,kneeY,kneeZ,bootY,bootZ,sink;
            public bool planted;
        }
        public static Pose Sample(double height,double distance,int side,double leftHeight=0,double rightHeight=0)
        {
            double d=Math.Clamp(distance,0,Length);
            int k=Math.Min(4,(int)Math.Floor(d/Interval+.5));
            double a=Math.Max(0,(k-.5)*Interval),b=Math.Min(Length,(k+.5)*Interval);
            double t=(d-a)/(b-a);
            bool swing=(k%2==0)==(side<0);
            double blend=t*t*(3-2*t);
            double start=Math.Max(0,(k-1)*Interval),end=Math.Min(Length,(k+1)*Interval);
            double ankle=(swing ? start+(end-start)*blend:k*Interval)-d;
            double clearance=.078*Math.Pow(Math.Sin(Math.PI*t),2);
            double footHeight=side<0?leftHeight:rightHeight;
            double otherHeight=side<0?rightHeight:leftHeight;
            double lift=(swing ? clearance:0)+footHeight;
            double upper=.217*height,lower=.258*height-.121;
            double stance=Math.Abs(d-k*Interval);
            double total=upper+lower;
            double travelling=start+(end-start)*blend-d;
            double required=total-Math.Sqrt(total*total-travelling*travelling)-clearance;
            double sink=.006+Math.Max(required-(swing?footHeight:otherHeight),
                stance*stance/total*.55-(swing?otherHeight:footHeight));
            double down=upper+lower-sink-lift;
            double reach=Math.Sqrt(ankle*ankle+down*down);
            double aim=Math.Atan2(ankle,down);
            double flex=Math.Acos(Math.Clamp((upper*upper+reach*reach-lower*lower)/(2*upper*reach),-1,1));
            double theta=aim+flex;
            double kneeZ=upper*Math.Sin(theta),kneeY=.475*height-upper*Math.Cos(theta);
            double shin=Math.Atan2(ankle-kneeZ,kneeY-.121-lift-sink);
            return new Pose{
                thigh=-theta*180/Math.PI,shin=-shin*180/Math.PI,arm=ankle*49,
                kneeY=kneeY,kneeZ=kneeZ,bootY=.121+lift+sink,bootZ=ankle,
                sink=sink,planted=!swing
            };
        }
    }
}
