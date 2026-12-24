using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Vestige.Editor
{
    public sealed class BuildGuard : IPreprocessBuildWithReport
    {
        public int callbackOrder=>-200;
        [InitializeOnLoadMethod]
        static void QueueSetup() => EditorApplication.delayCall+=EnsureSurface;
        static void EnsureSurface()
        {
            foreach(string key in new[]{"HighwayLit","Windscreen","Instrument","Reflector","Relief"}){
                var path="Assets/Resources/"+key+".mat";
                var shader=Shader.Find(key=="Reflector"?"HDRP/Unlit":"HDRP/Lit");
                if(!shader || AssetDatabase.LoadAssetAtPath<Material>(path))continue;
                var m=new Material(shader);
                if(key=="Windscreen")HDMaterial.SetSurfaceType(m,true);
                if(key=="Instrument")m.SetTexture("_EmissiveColorMap",Resources.Load<Texture2D>("Haul/printDash"));
                if(key=="Relief")m.SetTexture("_NormalMap",Resources.Load<Texture2D>("Haul/roadNormal"));
                HDMaterial.ValidateMaterial(m);
                AssetDatabase.CreateAsset(m,path);
            }
            AssetDatabase.SaveAssets();
        }
        public void OnPreprocessBuild(BuildReport report)
        {
            EnsureSurface();
            if(!(GraphicsSettings.defaultRenderPipeline is HDRenderPipelineAsset))
                throw new BuildFailedException("Check HDRP 17 pipeline import.");
            foreach(string key in new[]{"HighwayLit","Windscreen","Instrument","Reflector","Relief"})
                if(!Resources.Load<Material>(key))throw new BuildFailedException("Missing material "+key);
            if(EditorBuildSettings.scenes.Length==0 || !EditorBuildSettings.scenes[0].enabled ||
                EditorBuildSettings.scenes[0].path!="Assets/Scenes/Bootstrap.unity")
                throw new BuildFailedException("Bootstrap must be the first enabled scene.");
            foreach(string name in new[]{"Haul/faces","Haul/evening","road","grain","mud","snow","Haul/shiftphoto","Haul/coldwater","Haul/printDash","Haul/printPlate","Haul/printName","Haul/printSpeed","Haul/printTach"})
                if(!Resources.Load<Texture2D>(name))throw new BuildFailedException("Missing material map "+name);
            foreach(string name in new[]{"shift","Haul/Daniel","Haul/Ronan","Haul/Maeve","Haul/Laura","Haul/Mason","Haul/Vanessa","Haul/VF780","Haul/Service","Haul/Trailer","Haul/finishes"})
                if(!Resources.Load<TextAsset>(name))throw new BuildFailedException("Missing game data "+name);
            var roster=Resources.Load<TextAsset>("Haul/roster");
            if(!roster)throw new BuildFailedException("Cast table missing");
            foreach(var line in roster.text.Trim().Split('\n')){
                var entry=line.Trim().Split('|');
                if(entry.Length!=3 || !Resources.Load<TextAsset>("Haul/"+entry[0]))throw new BuildFailedException("Bad cast row "+line);
            }
            foreach(string name in new[]{"diesel","gale","heater","tyres","airbrake","boots","wipe","relay"})
                if(!Resources.Load<AudioClip>("Haul/"+name))throw new BuildFailedException("Missing sound "+name);
        }
    }
}
