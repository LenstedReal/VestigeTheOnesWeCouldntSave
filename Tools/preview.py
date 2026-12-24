"""blender -b -t 3 -P Tools/preview.py -- /tmp/photos truck cab service rear"""
import bpy,sys,json,struct,math
import numpy as np
from pathlib import Path
from mathutils import Vector,Matrix
out,*views=sys.argv[sys.argv.index('--')+1:]
out=Path(out);out.mkdir(exist_ok=True,parents=True)
root=Path(__file__).resolve().parents[1]/'Assets/Resources/Haul'
def xyz(x,y,z):return Vector((x,z,y))
def aim(o,target):o.rotation_euler=(target-o.location).to_track_quat('-Z','Y').to_euler()
def light(pos,target,size,power,tint):
    bpy.ops.object.light_add(type='AREA',location=xyz(*pos))
    o=bpy.context.object;o.data.energy=power;o.data.color=tint;o.data.shape='RECTANGLE';o.data.size=size;o.data.size_y=size*.47;aim(o,xyz(*target))
def build(key,color,metal,rough,emit=0):
    m=bpy.data.materials.new(key);m.use_nodes=True
    t=m.node_tree;p=t.nodes.get('Principled BSDF')
    col=[(v/255)**2.2 for v in bytes.fromhex(color)]+[1]
    p.inputs['Base Color'].default_value=col
    p.inputs['Metallic'].default_value=metal
    p.inputs['Roughness'].default_value=rough
    if key=='vanFace':
        node=t.nodes.new('ShaderNodeTexImage');node.image=bpy.data.images.load(str(root/'evening.png'),check_existing=True)
        t.links.new(node.outputs[0],p.inputs[0])
    if key=='velvet':
        p.inputs['Sheen Weight'].default_value=.32
        p.inputs['Sheen Tint'].default_value=(.3,.04,.065,1)
    if key.startswith('atlas'):
        node=t.nodes.new('ShaderNodeTexImage');node.image=bpy.data.images.load(str(root/'faces.png'),check_existing=True)
        t.links.new(node.outputs[0],p.inputs[0])
        p.inputs['Subsurface Weight'].default_value=.065
        p.inputs['Subsurface Scale'].default_value=.006
    if key=='pane':
        p.inputs['Alpha'].default_value=.27
        p.inputs['Coat Weight'].default_value=1
        p.inputs['Coat Roughness'].default_value=.084
    if key.startswith('print'):
        node=t.nodes.new('ShaderNodeTexImage');node.image=bpy.data.images.load(str(root/(key+'.png')))
        t.links.new(node.outputs[0],p.inputs[0])
    if emit:
        p.inputs['Emission Color'].default_value=col
        if key.startswith('print'):t.links.new(node.outputs[0],p.inputs['Emission Color'])
        p.inputs['Emission Strength'].default_value=emit
    if key in ['ground','hide','patch','coat','rib','leather','paint','utility','canvas','tread','tyre']:
        coord=t.nodes.new('ShaderNodeTexCoord')
        n=t.nodes.new('ShaderNodeTexNoise');n.inputs['Scale'].default_value={'ground':13,'paint':185,'utility':175}.get(key,320);n.inputs['Detail'].default_value=5
        t.links.new(coord.outputs['Object'],n.inputs[0])
        b=t.nodes.new('ShaderNodeBump');b.inputs['Strength'].default_value=.42;b.inputs['Distance'].default_value=.014 if key=='ground' else .0001 if key in ['paint','utility'] else .0009
        t.links.new(n.outputs[0],b.inputs['Height']);t.links.new(b.outputs[0],p.inputs['Normal'])
    return m
def load(name):
    with (root/(name+'.bytes')).open('rb') as f:
        def string():return f.read(f.read(1)[0]).decode()
        assert f.read(4)==b'VFH1'
        for i in range(struct.unpack('<i',f.read(4))[0]):
            g,m=string(),string()
            x,y,z,n,k=struct.unpack('<3fii',f.read(20))
            v=np.frombuffer(f.read(32*n),'<f4').reshape(-1,8)
            tri=np.frombuffer(f.read(12*k),'<u4').reshape(-1,3)[:,::-1]
            assert tri.max()<n and np.isfinite(v).all()
            if g.startswith(('sleeve','grip')) and view not in ['cab','dash','turn','left','hands','driver']:continue
            me=bpy.data.meshes.new(g);me.from_pydata(v[:,[0,2,1]].tolist(),[],tri.tolist())
            me.polygons.foreach_set('use_smooth',np.ones(k,dtype=bool))
            me.normals_split_custom_set_from_vertices(v[:,[3,5,4]].tolist())
            me.uv_layers.new().data.foreach_set('uv',v[tri.flatten(),6:].flatten())
            o=bpy.data.objects.new(g,me);bpy.context.collection.objects.link(o);o.location=xyz(x,y,z-(3 if name=='Trailer' else 0))
            me.materials.append(mats[m])
            wheel=xyz(-.42,1.392-.137*.68,.298-.279*.68) if service else xyz(-.61,1.973,.317)
            angle=math.radians({'turn':-48,'left':48}.get(view,0))
            if g.startswith(('steering','grip')):o.rotation_euler.y=-angle
            if g.startswith('sleeve'):
                o.location=wheel+Matrix.Rotation(-angle,3,'Y')@(o.location-wheel)
                elbow=xyz(wheel.x+(.29 if g.endswith('R') else -.29),wheel.z-.19,wheel.y-.48)
                delta=elbow-o.location;o.rotation_euler=delta.to_track_quat('Y','Z').to_euler()
                o.scale.y=delta.length/.38
            if g in ['speed','tach']:o.rotation_euler.y=math.radians(-45 if g=='speed' else -85)
        assert not f.read()
for view in views:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s=bpy.context.scene;s.render.engine='CYCLES';s.cycles.samples=10;s.cycles.use_denoising=False;s.cycles.max_bounces=4;s.cycles.sample_clamp_indirect=2
    s.render.resolution_x=1200;s.render.resolution_y=720;s.render.resolution_percentage=100
    s.world=bpy.data.worlds.new('Cold');s.world.color=(.14,.21,.31)
    s.view_settings.view_transform='AgX';s.view_settings.look='AgX - Medium High Contrast'
    mats={d['key']:build(**d) for d in json.loads((root/'finishes.json').read_text())['items']}
    service=view in ['service','dash']
    load('Service' if service else 'VF780')
    if not service:load('Trailer')
    bpy.ops.mesh.primitive_plane_add(size=500,location=(0,0,-.002))
    bpy.context.object.data.materials.append(build('ground','41474a',.07,.25))
    pos,target,lens={
        'truck':((-5.3,1.44,6.9),(0,1.87,-1.55),36),
        'turn':((-.61,2.42,-.17),(-.55,1.98,.53),20),
        'left':((-.61,2.42,-.17),(-.55,1.98,.53),20),
        'hands':((-.61,2.42,-.17),(-.55,1.98,.53),20),
        'cab':((-.61,2.42,-.17),(-.37,2.07,1.1),17),
        'service':((-4,1.26,5.98),(0,1,-.12),42),
        'dash':((-.42,1.68,-.35),(-.23,1.34,.66),17),
        'rear':((6.5,1.59,-23),(0,2,-11.6),39),
        'side':((-22,3.4,-1),(0,1.83,-6.7),41)}[view]
    bpy.ops.object.camera_add(location=xyz(*pos));s.camera=bpy.context.object;s.camera.data.lens=lens;s.camera.data.clip_start=.018;aim(s.camera,xyz(*target))
    light((-5,6,4),(0,1,0),6,1300,(.68,.83,1))
    light((4,4,2),(0,2,0),4,890,(1,.78,.57))
    light((-3,6,-10),(0,1,-6),9,1900,(.57,.72,1))
    light((3,7,-16),(0,2,-13),5,1500,(1,.65,.39))
    if view in ['cab','dash','turn','left','hands']:
        y=1.7 if service else 2.45
        light((-.68,y+.1,-.16),(-.5,y-.4,.35),.41,3,(.81,.87,1))
        light((.58,y+.09,-.25),(-.45,y-.25,.53),.33,5,(1,.69,.43))
    s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=95;s.render.filepath=str(out/(view+'.jpg'))
    bpy.ops.render.render(write_still=True)
