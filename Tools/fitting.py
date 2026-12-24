"""Full figure preview of the in-game mesh. Renderer lights are studio-only."""
from pathlib import Path
exec(Path(__file__).with_name('preview.py').read_text().split('for view in views:')[0])
service=False;view="Vanessa"
bpy.ops.wm.read_factory_settings(use_empty=True)
s=bpy.context.scene;s.render.engine='CYCLES';s.cycles.samples=17;s.cycles.use_denoising=False;s.cycles.max_bounces=3
s.render.resolution_x=560;s.render.resolution_y=900;s.render.resolution_percentage=100
s.world=bpy.data.worlds.new('Cold');s.world.color=(.11,.148,.18);s.view_settings.view_transform='AgX'
mats={d['key']:build(**d) for d in json.loads((root/'finishes.json').read_text())['items']}
load('Vanessa')
bpy.ops.mesh.primitive_plane_add(size=100)
bpy.context.object.data.materials.append(build('slate','424951',.09,.44))
light((1.43,2.62,1.49),(0,1.24,0),1.64,92,(1,.8,.64))
light((-1,1.65,-.98),(0,1.12,0),1.39,118,(.63,.77,1))
light((-.97,1.23,1.61),(0,.94,0),1.71,32,(1,.83,.74))
light((.48,2.62,-1.12),(0,1.36,0),1.41,82,(1,.65,.41))
bpy.ops.object.camera_add();s.camera=bpy.context.object;s.camera.data.lens=64
for shot in views:
    a=math.radians(dict(front=0,angle=41,side=90,back=167,night=-26,face=12)[shot])
    for obj in bpy.context.scene.objects:
        if obj.type=='MESH' and obj.data.materials and obj.data.materials[0].name in ('velvet','night'):
            obj.data.materials[0]=mats['night' if shot=='night' else 'velvet']
        if obj.name.startswith('pearls'):obj.hide_render=shot!='night'
    s.camera.location=xyz(3.55*math.sin(a),1.05,3.55*math.cos(a));aim(s.camera,xyz(0,.88,0))
    if shot=='face':
        s.camera.location=xyz(.15,1.632,.76);aim(s.camera,xyz(0,1.59,.03))
    s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=96;s.render.filepath=str(out/('Vanessa-'+shot+'.jpg'));bpy.ops.render.render(write_still=True)
