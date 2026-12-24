"""blender -b -t 3 -P Tools/portraits.py -- /tmp/views Daniel Ronan Maeve Laura Mason"""
from pathlib import Path
exec(Path(__file__).with_name('preview.py').read_text().split('for view in views:')[0])
service=False
for view in views:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s=bpy.context.scene;s.render.engine='CYCLES';s.cycles.samples=9;s.cycles.use_denoising=False;s.cycles.max_bounces=3
    s.render.resolution_x=600;s.render.resolution_y=660;s.render.resolution_percentage=100
    s.world=bpy.data.worlds.new('Cold');s.world.color=(.072,.107,.151);s.view_settings.view_transform='AgX'
    mats={d['key']:build(**d) for d in json.loads((root/'finishes.json').read_text())['items']}
    load(view)
    h={row.split('|')[0]:float(row.split('|')[2]) for row in (root/'roster.txt').read_text().splitlines()}[view]
    target=(0,h-.151,.05)
    light((.59,h+.38,.66),target,.65,13,(1,.76,.56))
    light((-.59,h+.1,-.24),target,.5,14,(.64,.82,1))
    light((-.36,h,.88),target,.49,3,(.66,.83,1))
    bpy.ops.object.camera_add(location=xyz(.278,h-.096,.97));s.camera=bpy.context.object;s.camera.data.lens=68;aim(s.camera,xyz(*target))
    s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=94;s.render.filepath=str(out/(view+'.jpg'));bpy.ops.render.render(write_still=True)
