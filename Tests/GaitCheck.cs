using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Vestige;
public static class GaitCheck {
    public static void Run(string output=null){
        double drift=0,linkError=0,penetration=0;
        int count=0;
        foreach(string row in File.ReadLines("Assets/Resources/Haul/roster.txt")){
            if(row.StartsWith("Vanessa|"))continue;
            var h=double.Parse(row.Split('|')[2],System.Globalization.CultureInfo.InvariantCulture);
            foreach(int sign in new[]{-1,1}){
                double? planted=null;
                for(int i=0;i<=1800;i++){
                    double d=i*.001;
                    var p=Stride.Sample(h,d,sign);
                    var ext=Math.Sqrt(Math.Pow(p.kneeY-p.bootY,2)+Math.Pow(p.kneeZ-p.bootZ,2));
                    linkError=Math.Max(linkError,Math.Abs(ext-(h*.258-.121)));
                    penetration=Math.Max(penetration,.121+p.sink-p.bootY);
                    if(p.planted){
                        if(planted.HasValue)drift=Math.Max(drift,Math.Abs(d+p.bootZ-planted.Value));
                        planted=d+p.bootZ;
                    } else planted=null;
                    count++;
                }
            }
        }
        if(!(drift<1e-6 && penetration<1e-6 && linkError<1e-6))throw new Exception($"Gait {drift} {penetration} {linkError}");
        Console.WriteLine($"{count} level-ground samples. Max stance drift {drift:G3} m, sole penetration {penetration:G3} m, length error {linkError:G3} m");
        int uneven=0;
        foreach(double h in new[]{1.655,1.889,1.929})
        foreach(int sign in new[]{-1,1})
        foreach(double delta in new[]{-.08,.04,.12})
        for(int i=0;i<=180;i++){
            var pose=Stride.Sample(h,i*.01,sign,delta,0);
            double dy=pose.bootY-.121-pose.sink-(sign<0?delta:0);
            double link=Math.Sqrt(Math.Pow(pose.kneeY-pose.bootY,2)+Math.Pow(pose.kneeZ-pose.bootZ,2));
            if(!(dy>=-1e-7 && (!pose.planted || Math.Abs(dy)<1e-6) && Math.Abs(link-(h*.258-.121))<1e-6))
                throw new Exception("Height compensation");
            uneven++;
        }
        Console.WriteLine($"{uneven} synthetic split-height samples passed");
        if(output==null)return;
        var frames=new List<object>();
        foreach(var d in new[]{.0,.225,.45,.675,.90,1.125,1.35,1.575,1.8})
            frames.Add(new {d,left=Stride.Sample(1.889,d,-1),right=Stride.Sample(1.889,d,1)});
        File.WriteAllText(Path.Combine(output,"walk.json"),JsonSerializer.Serialize(frames,new JsonSerializerOptions{IncludeFields=true}));
    }
}
