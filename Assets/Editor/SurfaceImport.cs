using UnityEditor;
namespace Vestige.Editor
{
    class SurfaceImport : AssetPostprocessor
    {
        void OnPreprocessTexture(){
            if(!assetPath.StartsWith("Assets/Resources/Haul/"))return;
            var t=(TextureImporter)assetImporter;
            if(assetPath.EndsWith("Normal.png")){
                t.textureType=TextureImporterType.NormalMap;
                t.sRGBTexture=false;
            }else{
                t.npotScale=TextureImporterNPOTScale.None;
                t.wrapMode=UnityEngine.TextureWrapMode.Clamp;
            }
        }
    }
}
