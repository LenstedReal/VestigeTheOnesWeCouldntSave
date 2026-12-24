"""Ronan joint transforms sampled from the same C# trajectory used by WalkCycle."""
from pathlib import Path
exec(Path(__file__).with_name('preview.py').read_text().split('for view in views:')[0])
service=False;view='Ronan'
frames=json.loads(Path(views[0]).read_text())
bpy.ops.wm.read_factory_settings(use_empty=True)
s=bpy.context.scene;s.render.engine='CYCLES';s.cycles.samples=5;s.cycles.use_denoising=False;s.cycles.max_bounces=2
s.render.resolution_x=360;s.render.resolution_y=520;s.render.resolution_percentage=100
s.world=bpy.data.worlds.new('Cold');s.world.color=(.15,.21,.28);s.view_settings.view_transform='AgX'
mats={d['key']:build(**d) for d in json.loads((root/'finishes.json').read_text())['items']}
load(view)
bones=[(obj,obj.location.copy(),obj.name.split('.')[0]) for obj in bpy.context.scene.objects]
bpy.ops.mesh.primitive_plane_add(size=100)
bpy.context.object.data.materials.append(build('slate','424951',.09,.44))
light((1.37,2.68,2.01),(0,1,0),2,185,(1,.78,.56))
light((-1.41,2.4,-1.6),(0,1,0),2,176,(.6,.73,1))
bpy.ops.object.camera_add(location=xyz(3.21,1.04,1.14));s.camera=bpy.context.object;s.camera.data.lens=54;aim(s.camera,xyz(0,.947,0))
for j,frame in enumerate(frames):
    for obj,anchor,k in bones:
        ag=frame['left' if '-' in k else 'right']
        obj.location=anchor
        if k.startswith('boot'):obj.location.z=ag['bootY'];obj.location.y=ag['bootZ']
        if k.startswith('shin'):obj.location.z=ag['kneeY'];obj.location.y=ag['kneeZ']
        for key in ('arm','thigh','shin'):
            if k.startswith(key):obj.rotation_euler.x=-math.radians(ag[key])
        obj.location.z-=ag['sink']
    s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=93;s.render.filepath=str(out/('walk'+str(j)+'.jpg'));bpy.ops.render.render(write_still=True)
