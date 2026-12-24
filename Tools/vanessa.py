"""Vanessa R. Carlyle, evening wardrobe. Units in metres, HM08 licensed CC0."""
import math
from forge import *
from grip import tube
import cast as c
from cast import oval,profile
p=c.morph({'caucasian-female-young':.92,'asian-female-young':.08,'head-diamond':.26,'nose-point-up':.21})
c.points=p
p[:,1]-=c.coords('body')[:,1].min()
p*=1.69/c.coords('body')[:,1].max()
p[:,2]-=c.centre('joint-pelvis')[2]
p[:,1]+=.045
# Pose sleeves and legs around measured joint centres. Keep a neutral weight-bearing foot.
tris=np.array(c.groups['body'])
raw=p.copy()
def ramp(a):
    t=np.clip(a,0,1);return t*t*(3-2*t)
armMask=np.abs(p[:,0])>np.maximum(.164,.17+(.0+1.30-p[:,1])*.60)
armMask&=(p[:,1]>.925)
for sign in [-1,1]:
    mask=armMask&(sign*p[:,0]>0)
    anchor=np.array([sign*.164,1.387,-.003])
    f=ramp((sign*p[mask,0]-.154)/.091)
    q=rotate(p[mask],anchor,(14 if sign<0 else 11,0,-sign*(33 if sign<0 else 30)))
    p[mask]+=f[:,None]*(q-p[mask])
    below=(p[:,0]*sign>0)&(p[:,1]<.95)&(~armMask)
    factor=ramp((.945-p[below,1])/.82)
    p[below,0]-=sign*factor*(.101 if sign>0 else .082)
    p[below,2]+=factor*(.077 if sign>0 else -.043)
# Retain only the exposed surfaces. The dress is its own continuous closed wrap.
xyz=raw[tris].mean(1)
x,y,z=xyz.T
exposed=(y>1.301)|(armMask[tris].sum(1)>=2)|((y<.762)&(y>.237))
head=y>1.505
group('body')
mesh('porcelain',p,tris[exposed&~head])
group('head',c.centre('joint-head'))
mask=(z>.047)&(y>1.515)&(abs(x)<.073)
def uv(v):
    xx=635-np.sign(v[:,0])*np.interp(abs(v[:,0]),[0,.03,.055,.079],[0,168,299,351])
    yy=np.interp(v[:,1],[1.513,1.55,1.556,1.582,1.623,1.643,1.735],[1176,988,953,817,593,480,14])
    return np.stack((xx/1254,1-yy/1254),axis=1)
UVS['vanFace']=uv
mesh('vanFace',p,tris[head&mask]);mesh('porcelain',p,tris[head&~mask])
for side in ['l','r']:
    xx,yy,zz=c.centre('helper-'+side+'-eye')
    oval('vanFace',xx,yy,zz,.0303,.0285,.0316,28)
    for k in '12':mesh('espresso',p,c.groups['helper-'+side+'-eyelashes-'+k])
    sx=1 if side=='l' else -1
    arc('chrome',sx*.079,1.571,.026,.014,.0012,0,360,18)
    if sx>0:
        rod('chrome',(.079,1.561,.026),(.079,1.523,.026),.0011)
        rod('chrome',(.072,1.538,.026),(.086,1.538,.026),.001)
# Swept hair cap with tapered flyaways, asymmetric part and long tied waves.
rng=np.random.default_rng(352)
def scalp(a,t):
    b=(1.75-.62*sin(a)-.15*cos(a*2)+.07*sin(5*a))*(1-t)+.014
    return np.array([.083*cos(a)*sin(b),1.629+.12*cos(b),.012+.11*sin(a)*sin(b)])
loft('auburn',[[scalp(a,t) for a in np.arange(48)*pi/24] for t in np.linspace(0,1,14)])
for j in range(174):
    a=rng.uniform(0,2*pi)
    strand='strand' if j%8==0 else 'auburn'
    path=[scalp(a+.09*t,t)+[0,.005*sin(3*t),.002] for t in np.linspace(rng.uniform(-.045,.026),.77,8)]
    path.extend([[.02,1.752,-.051],[.017,1.72,-.103]])
    tube(strand,path,[.001,.004,.005,.005,.006,.006,.006,.007,.007,.004],[1,0,0],.65,6)
for j in range(92):
    a=rng.uniform(0,6.28);thick=rng.uniform(.003,.012);length=rng.uniform(.28,.48)
    path=[]
    for t in np.linspace(0,1,22):
        path.append((.013+(.02+.054*t)*cos(a)+.057*t+.015*sin(16*t+a),1.72-length*t+.035*sin(2*pi*t),
                     -.106-.072*sin(pi*t*.84)+.028*sin(a)+.009*cos(23*t+a)))
    tube('strand' if j%6==0 else 'auburn',path,np.linspace(thick,.00024,len(path)),[1,0,0],.74,6)
for j in range(34):
    path=[]
    a=rng.uniform(-.012,.012)
    for t in np.linspace(0,1,19):
        path.append((-.022-.059*ramp(t*2.4)+.009*sin(11*t)+a,1.721-t*(.275+3*a),.078+.011*sin(13*t)+a))
    tube('strand' if j%5==0 else 'auburn',path,np.linspace(.004,.00022,len(path)),[1,0,0],.62,6)
group('body')
# Dress sections. Hem and top edge have separately sewn piping.
stations=np.array([[.712,.21,.132,.037],[.785,.21,.137,.03],[.86,.212,.136,-.004],[.9,.206,.137,-.005],[.98,.181,.119,.001],[1.071,.145,.094,.029],[1.125,.138,.089,.034],[1.197,.151,.098,.035],[1.245,.157,.116,.025],[1.292,.167,.136,.03],[1.335,.17,.132,.022],[1.37,.173,.109,.012]])
def cloth(t,a):
    cs=cos(a);sn=sin(a)
    h=.712+.629*t+.009*cos(a*3+1)*(1-t)**8+t**8*(.018*sin(a*2-.23)-.034*max(sn,0)**10-.019*max(-sn,0))
    w,d,z=[np.interp(h,stations[:,0],col) for col in stations.T[1:]]
    wave=.004*sin(103*h-6*cs+sn*7)*sin(23*h+cs*2)+.0018*sin(141*h+5*sn)
    r=1+wave/.14
    power=.72+.22*ramp((h-.78)/.2)
    return (w*r*math.copysign(abs(cs)**power,cs),h,z+d*r*math.copysign(abs(sn)**power,sn))
angles=np.arange(80)*pi/40
loft('velvet',[[cloth(t,a) for a in angles] for t in np.linspace(0,1,100)],False)
for t in [0,.008,.993,1]:
    path=[cloth(t,a) for a in np.append(angles,2*pi)]
    tube('trim',path,[.0021]*len(path),[0,1,0],1,6)
for s in [-1,1]:
    strap=[(s*x,y,z) for x,y,z in [(.111,1.313,.126),(.118,1.34,.113),(.121,1.38,.092),(.12,1.405,.079),(.119,1.445,.046),(.118,1.46,.004),(.116,1.457,-.042),(.117,1.429,-.078),(.119,1.37,-.098),(.117,1.3,-.086)]]
    tube('velvet',strap,[.006]*len(strap),[1,0,0],.55,10)
    # Boot lasts, tread, stitching, eyelets, crossed laces and buckle
    x=.074 if s>0 else -.093
    z=.084 if s>0 else -.036
    for m,h,w,l in [('tread',.031,.134,.303),('leather',.057,.135,.305),('rubber',.084,.13,.297)]:
        box(m,x,h,z+.064,w,.035,l,.038)
    for j in range(9):box('rubber',x,.012,z-.052+.029*j,.121,.024,.019,.006)
    profile('graphite',[(x,y,z+dz,w,d) for y,dz,w,d in [(.07,.063,.13,.297),(.107,.065,.129,.29),(.131,.064,.116,.265),(.146,.025,.111,.18),(.177,.004,.112,.135),(.196,.002,.122,.142),(.215,0,.111,.133),(.269,0,.131,.145),(.306,0,.14,.157)]])
    for j in range(8):
        y=.134+j*.021;zz=z+.078+max(0,.064-j*.018)
        for k in [-1,1]:
            face('steel',x+k*.029,y,zz,.004,.005,10)
            if j<7:rod('rubber',(x+k*.029,y,zz+.003),(x-k*.029,y+.021,z+.081+max(0,.064-(j+1)*.018)),.0027,7)
    for y in [.193,.276]:
        profile('rubber',[(x,y+q,z,.149,.163) for q in [-.012,.012]])
        box('chrome',x+s*.072,y,z,.008,.029,.034)
        box('iron',x+s*.077,y,z,.004,.02,.022)
# Silver chain
for i in range(38):
    t=i/37
    oval('chrome',.084*cos(pi*t),1.464-.041*sin(pi*t),-.006+.086*sin(pi*t),.007,.005,.006,7)
rod('chrome',(0,1.425,.08),(0,1.388,.098),.0018)
rod('chrome',(-.009,1.407,.09),(.009,1.407,.09),.0016)
# Project a small crowned raven onto the lateral upper arm, following the mesh surface.
# Projection axes are shoulder outward / height / across the arm.
D=np.array([.82,0,.5724]);A=np.array([-.5724,0,.82])
upper=p[tris[(raw[tris,0].mean(1)>.128)&(y>1.22)&(y<1.49)]]
vs=np.stack((upper@A,upper[:,:,1],upper@D),axis=-1)
a,b,d=vs.transpose(1,0,2);u=b-a;v=d-a
det=u[:,0]*v[:,1]-v[:,0]*u[:,1]
det[abs(det)<1e-10]=np.inf
def mark(X,Y):
    yy=1.366+Y*.001
    xx=-.5724*(.188-Y*.00026)+.012+X*.001
    q=xx-a[:,0];r=yy-a[:,1]
    U=(q*v[:,1]-r*v[:,0])/det;V=(r*u[:,0]-q*u[:,1])/det
    valid=(U>=0)&(V>=0)&(U+V<=1)&np.isfinite(det)
    z=(a[:,2]+U*u[:,2]+V*v[:,2])[valid].max(initial=-1)
    if z<0:return None
    return xx*A+np.array([0,yy,0])+(z+.0005)*D
def brush(knots):
    line=[];radii=[]
    for start,end in zip(knots,knots[1:]):
        for x0,y0,w in np.linspace(start,end,7,endpoint=False):
            point=mark(x0,y0)
            if point is None:return
            line.append(point);radii.append(w*.001)
    tube('ink',line,radii,D,.99,7)
brush([(-18,-37,.2),(-10,-12,6),(-6,7,9),(1,19,8),(10,20,4),(23,14,.22)])
for i in range(6):brush([(-8,3,2.6),(-3+i*2,-8,2.2),(4+i*2,-14-i*2,.22)])
for i in range(5):brush([(-7,1,2),(-16-i,-9,1.8),(-23-i*.8,-21+i*4,.2)])
for i in range(3):brush([(-5+i*6,30,.78),(-8+i*7,39,.3),(-2+i*6,30,.63)])
brush([(-7,29,.74),(12,29,.73)])
# Cuff, watch and earrings use their own finish.
for side in [-1,1]:
    for j in range(3):
        oval('pearl',side*(.079-j*.001),1.585-j*.005,.028+j*.003,.004,.004,.005,9)
    wrist=c.centre('joint-l-hand' if side>0 else 'joint-r-hand')
    elbow=c.centre('joint-l-elbow' if side>0 else 'joint-r-elbow')
    tangent=(elbow-wrist)/np.linalg.norm(elbow-wrist)
    centre=wrist+.024*tangent
    if side<0:
        tube('rubber',[centre+t*tangent for t in [-.012,.012]],[.035,.035],[1,0,0],.84,26)
        face('hardware',centre[0]-.014,centre[1],centre[2]+.027,.018,.009,24)
        face('void',centre[0]-.014,centre[1],centre[2]+.033,.015,.004,24)
    else:
        for j in range(3):tube('hardware',[centre+t*tangent for t in [j*.006,j*.006+.003]],[.035,.035],[1,0,0],.96,24)
group('pearls')
for i in range(39):
    t=i/38
    oval('pearl',.079*cos(pi*t),1.467-.026*sin(pi*t),-.009+.071*sin(pi*t),.0075,.0075,.0075,8)
bake('Vanessa')
