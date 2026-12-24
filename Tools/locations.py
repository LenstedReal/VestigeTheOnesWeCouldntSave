import bpy as b,math,json,re,sys,os
from mathutils import Vector,Euler
from math import radians as R
from pathlib import Path
base=Path(__file__).resolve().parents[1]
inputs,out,*shots=sys.argv[sys.argv.index('--')+1:]
out=Path(out).resolve()
out.mkdir(parents=True,exist_ok=True)
os.chdir(inputs)
palette=dict(re.findall(r'\{"(\w+)","([A-F0-9]+)"\}',open(base/'Assets/Scripts/Layout.cs').read()))
def obj(name,data):
 o=b.data.objects.new(name,data);b.context.collection.objects.link(o);return o
def pose(o,pos,target):
 o.location=pos;o.rotation_euler=(Vector(target)-Vector(pos)).to_track_quat('-Z','Y').to_euler()
def lamp(pos,target,power,c,size):
 l=b.data.lights.new("light","AREA");l.energy=power;l.color=c;l.shape="DISK";l.size=size
 pose(obj('light',l),pos,target)
for view in shots:
 b.ops.wm.read_factory_settings(use_empty=True)
 sc=b.context.scene;sc.render.engine="CYCLES";sc.cycles.samples=8;sc.cycles.max_bounces=3;sc.cycles.use_denoising=False
 sc.render.resolution_x=1024;sc.render.resolution_y=576;sc.render.resolution_percentage=100;sc.render.image_settings.file_format='JPEG';sc.render.image_settings.quality=93
 sc.world=b.data.worlds.new("Dusk");sc.world.color=(.021,.039,.081)
 sc.view_settings.look="AgX - Medium High Contrast"
 b.ops.mesh.primitive_cube_add(size=1);cube=b.context.object
 b.ops.mesh.primitive_cylinder_add(vertices=32,radius=.5,depth=1);cyl=b.context.object
 b.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=12,radius=.5);orb=b.context.object
 b.ops.mesh.primitive_cone_add(vertices=12,radius1=.5,depth=1);cone=b.context.object
 meshes={}
 for k,o in zip(('box','round','orb','cone'),(cube,cyl,orb,cone)):
  meshes[k]=o.data;o.hide_render=True
 mats={}
 for k,v in palette.items():
  m=b.data.materials.new(k);m.use_nodes=True;mats[k]=m;t=m.node_tree;bs=t.nodes.get("Principled BSDF");i=bs.inputs
  color=[(int(v[j:j+2],16)/255)**2 for j in (0,2,4)]+[1]
  i['Base Color'].default_value=color;i["Roughness"].default_value=.28 if k in ('iron','steel','black','chrome','glass','road','coffee') else .57
  if k in ('chrome','steel','iron'):i['Metallic'].default_value=.67
  if k in ('hot','tail','ice'):i["Emission Color"].default_value=color;i["Emission Strength"].default_value=6
  if k in ('oak','walnut','snow','mud','road','poster','photo'):
   path={'poster':'Haul/coldwater.png','photo':'Haul/shiftphoto.png','oak':'grain.jpg','walnut':'grain.jpg'}.get(k,k+'.jpg')
   tex=t.nodes.new('ShaderNodeTexImage');tex.image=b.data.images.load(str(base/'Assets/Resources'/path),check_existing=True)
   tc=t.nodes.new('ShaderNodeTexCoord')
   if k in ['poster','photo']:
    split=t.nodes.new('ShaderNodeSeparateXYZ');combine=t.nodes.new('ShaderNodeCombineXYZ')
    t.links.new(tc.outputs['Generated'],split.inputs[0]);t.links.new(split.outputs[0],combine.inputs[0]);t.links.new(split.outputs[2],combine.inputs[1]);t.links.new(combine.outputs[0],tex.inputs[0])
   else:
    tex.projection='BOX';t.links.new(tc.outputs['Object'],tex.inputs[0])
   mix=t.nodes.new('ShaderNodeMixRGB');mix.blend_type='MULTIPLY';mix.inputs[0].default_value=.89;mix.inputs[1].default_value=color
   t.links.new(tex.outputs[0],mix.inputs[2]);t.links.new(mix.outputs[0],i[0])
  noise=t.nodes.new('ShaderNodeTexNoise');noise.inputs["Scale"].default_value=34;noise.inputs['Detail'].default_value=4
  bump=t.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.42;bump.inputs['Distance'].default_value=.045 if k in ('road','snow','walnut','oak','mud') else .002
  t.links.new(noise.outputs['Fac'],bump.inputs['Height']);t.links.new(bump.outputs['Normal'],i['Normal'])
 for k,form in json.load(open("forms.json")).items():
  me=b.data.meshes.new(k)
  me.from_pydata([(pt['X'],pt['Z'],pt['Y']) for pt in form['v']],[],[form['f'][i:i+3][::-1] for i in range(0,len(form['f']),3)])
  meshes[k]=me
 cache={}
 for p in json.load(open(dict(home='0',cups='4',road='2',archive='8',depot='1',diner='4',house='10',register='10',cross='5',bay='3',tunnel='6',passage='11',yard='7',radio='9')[view]+'.json')):
  x,y,z,w,h,d,rx,ry,rz=[p[k] for k in 'x y z w h d rx ry rz'.split()]
  if p['group']=='site' and z> (135 if view=='road' else 48) and d<100:continue
  if p['group']=='trailer':z-=3
  if p['group']=='wheel':x-=.61;y+=2;z+=.32
  if view=='road' and p['group']!='site':continue
  k=p['kind'];m=p['paint'];key=(k,m,w,h,d)
  if k.startswith(('spruce','frost')):key=(k,m)
  if key not in cache:
   mesh=meshes[k].copy();cache[key]=mesh;mesh.materials.append(mats[m])
   if len(key)==5:
    for v in mesh.vertices:v.co.x*=w;v.co.y*=d;v.co.z*=h
  o=obj(m,cache[key]);o.location=(x,z,y);o.rotation_euler=Euler((-R(rx),-R(rz),-R(ry)))
  if len(key)==2:o.scale=(w,d,h)
  if k=='box' and min(w,d,h)>.009 and p['group']!='site' or k=='box' and m in ('leather','oak','walnut','ivory'):
   be=o.modifiers.new('edge','BEVEL');be.width=min(.045,min(w,d,h)*.14);be.segments=3
 cam=b.data.cameras.new('camera');sc.camera=obj("camera",cam)
 a,bp,f={'house':((-2.7,-3.6,1.62),(-1,3,1.42),24),
 'register':((1.42,2,1.57),(2.95,3.85,1.21),37),
 'diner':((-2.56,-3.46,1.61),(.67,2.76,1.44),24),
 'depot':((1,-6,1.68),(11.5,1,2.55),29),
 'cross':((-2.1,-.93,1.54),(-.43,2.31,1.2),33),
 'passage':((-.8,-3,1.65),(-2.9,6,1.35),24),
 'tunnel':((2.36,-4,1.67),(-1.7,3.5,2.15),24),
 'radio':((1.6,-.38,1.71),(0,2.17,1.39),41),
 'yard':((3.57,-9,1.62),(-2.7,2,2.33),30),
 'bay':((-2.5,-3,1.65),(.12,3,1.83),28),'truck':((-4.95,7,1.22),(-.06,-1.28,1.81),32),'home':((-2.71,-2,1.65),(0.31,1.81,1.25),26),'cups':((-.86,.83,1.56),(0,2,.945),36),'jeep':((-4.2,5,1.3),(0,-.56,1.1),42),'road':((0,-6,2.4),(1,34,.35),30),'cab':((-.62,-.215,2.39),(-.23,1.54,2.18),17),'archive':((.81,1,1.53),(0,1.95,.91),32)}[view]
 pose(sc.camera,a,bp);cam.lens=f
 if view in ['home','cups','archive','diner','house','register']:
  lamp((0,2,2.26),(0,2,0),75,(1,.52,.22),.51);lamp((-4.5,1,2.12),(0,2,.8),155,(.29,.56,1),2)
  if view in ['house','register']:lamp((3,3.4,2.42),(2,4,.93),43,(1,.61,.36),.6)
  lamp((1.8,4,2.1),(0,1,1.2),95,(1,.19,.055),1)
 else:
  lamp((8,0,5),(12,4,1),940,(1,.58,.31),3)
  lamp((-4,1,6.54),(0,-2,0),1250,(1,.54,.21),2.4);lamp((5,-3,8),(0,-3,0),2100,(.43,.67,1),5)
  lamp((-4,-9,5),(0,-11,0),730,(.4,.62,1),3)
  lamp((0,1.48,1),(0,9,0),550,(1,.86,.63),1.2)
  if view=='cab':lamp((-.51,.12,2.75),(0,.63,1.9),6,(1,.43,.18),.3)
 if view in ['truck','road','jeep','cab']:
  b.ops.mesh.primitive_cube_add(size=1,location=(0,12,7))
  mist=b.context.object;mist.scale=(78,84,36)
  m=b.data.materials.new('Frozen air');m.use_nodes=True;nodes=m.node_tree.nodes
  nodes.remove(nodes.get('Principled BSDF'))
  scatter=nodes.new('ShaderNodeVolumeScatter');scatter.inputs['Density'].default_value=.013
  m.node_tree.links.new(scatter.outputs[0],nodes.get('Material Output').inputs['Volume']);mist.data.materials.append(m)
  import random
  random.seed(17)
  for j in range(1050):
   o=obj('snowfall',meshes['orb']);o.location=(random.uniform(-11,11),random.uniform(-13,6),random.uniform(0,10))
   o.scale=(.012,.012,random.uniform(.02,.063));o.rotation_euler.y=.42
 sc.render.filepath=str(out/(view+'.jpg'));b.ops.render.render(write_still=True)
