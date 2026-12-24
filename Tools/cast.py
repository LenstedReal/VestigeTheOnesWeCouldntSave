"""Tailor the CC0 HM08 topology to Route 17 characters, cropped at collar."""
from forge import *
from grip import tube
import sys
src=Path(sys.argv[1])
raw=[];groups=collections.defaultdict(list)
for line in (src/'base.obj').read_text().splitlines():
    if line.startswith('v '):raw.append(list(map(float,line.split()[1:])))
    if line.startswith('g '):g=line.split()[1]
    if line.startswith('f '):
        ids=[int(i.split('/')[0])-1 for i in line.split()[1:]]
        for i in range(2,len(ids)):groups[g].append((ids[0],ids[i-1],ids[i]))
def morph(keys):
    p=np.array(raw)
    for key,weight in keys.items():
        d=np.loadtxt(src/(key+'.target'))
        p[d[:,0].astype(int)]+=d[:,1:]*weight
    return p*.1
def coords(g):
    return points[np.unique(groups[g])]
def centre(g):
    return coords(g).mean(0)
def oval(m,x,y,z,w,h,d,n=16):
    loft(m,[[(x+.5*w*cos(a)*cos(t),y+.5*h*sin(a),z+.5*d*cos(a)*sin(t)) for t in np.arange(n)*2*pi/n] for a in np.linspace(-1.567,1.567,9)])
def profile(m,rows):
    loft(m,[[(x+.5*w*cos(t),y,z+.5*d*sin(t)) for t in np.arange(28)*2*pi/28] for x,y,z,w,d in rows])
def head(H,kind,skin,hair,keys):
    global points
    points=morph(keys)
    points[:,1]+=H-coords('body')[:,1].max()
    points[:,2]+=.047-centre('joint-head')[2]
    eye=centre('joint-l-eye');jaw=centre('joint-jaw')
    group('head',(0,H-.198,.032))
    tris=np.array(groups['body'])
    tris=tris[points[tris,1].min(1)>H-.276]
    c=points[tris].mean(1)
    lip=(abs(c[:,0])<.024)&(abs(c[:,1]-jaw[1]-.026)<.008)&(c[:,2]>jaw[2]+.002)
    keep=(abs(c[:,0])<.086) | (c[:,1]>jaw[1]+.018)
    if kind<4:
        cx,ey,delta,my,chin=[(338,272,81,459,579),(942,258,83,430,571),(334,909,90,1097,1227),(953,902,91,1100,1215)][kind]
        px,py,pz=centre("helper-l-eye")
        def mapping(q):
            dx=q[:,0]
            xx=cx-delta*np.sign(dx)*np.interp(abs(dx),[0,px,.059,.089],[0,1,1.89,2.29])
            yy=np.interp(q[:,1],[jaw[1]-.024,jaw[1]+.025,py-.042,py,H],[chin,my,(my+ey)*.5,ey,ey-261])
            return np.stack((xx/1254,1-yy/1254),axis=1)
        name='atlas'+str(kind)
        UVS[name]=mapping
        side=(c[:,2]>.054)&(c[:,1]>jaw[1]-.023)
        mesh(name,points,tris[side&keep]);mesh(skin,points,tris[~side&keep])
    else:
        mesh(skin,points,tris[~lip&keep]);mesh('lip'+skin,points,tris[lip&keep])
    # Front intersection of the actual morphed mesh for fitting hair and glasses.
    a,b,d=points[tris].transpose(1,0,2)
    u=b-a;v=d-a
    det=u[:,0]*v[:,1]-v[:,0]*u[:,1]
    det[abs(det)<1e-11]=np.inf
    def front(x,y,a=a,u=u,v=v,det=det):
        q=x-a[:,0];r=y-a[:,1]
        U=(q*v[:,1]-r*v[:,0])/det;V=(r*u[:,0]-q*u[:,1])/det
        ok=(U>=0)&(V>=0)&(U+V<=1)&np.isfinite(det)
        return (a[:,2]+U*u[:,2]+V*v[:,2])[ok].max(initial=.06)
    for side in ['l','r']:
        s=1 if side=='l' else -1
        x,y,z=centre('helper-'+side+'-eye')
        oval('sclera',x,y,z,.0301,.0291,.0318,28)
        face('iris' if kind%2==0 else 'hazel',x,y-.0006,z+.0151,.0063,.00134,32)
        face('void',x,y-.0006,z+.01588,.0032,.0007,22)
        oval('linen',x-.0018,y+.0012,z+.0164,.0013,.0013,.0005,8)
        for k in '12':
            mesh(hair,points,groups['helper-'+side+'-eyelashes-'+k])
        brow=[]
        for t in np.linspace(0,1,11):
            xx=x+s*(t*.044-.015)
            yy=y+.013+.006*sin(pi*t*.95)+(.002 if (kind in [2,3] or kind>=10) else 0)
            brow.append((xx,yy,front(xx,yy)+.00035))
        if kind>=4:tube(hair,brow,np.linspace(.00345,.00064,11),[0,1,0],.41,8)
        if kind in (3,9):
            arc('iron',x,y,z+.029,.023,.0016,0,360,30)
            rod('iron',(x+s*.023,y,z+.029),(s*.079,y-.005,.058),.0013)
            rod('iron',(x-s*.023,y+.003,z+.029),(0,y+.004,z+.03),.0014)
    rng=np.random.default_rng(172+kind)
    # The hairline follows each cranium. Cap is closed at the crown.
    cap=[]
    for t in np.linspace(0,1,12):
        row=[]
        for a in np.arange(44)*pi/22:
            low=1.68-.72*sin(a)-.15*cos(3*a)
            angle=low*(1-t)+.01
            row.append((.088*cos(a)*sin(angle),H-.108+.12*cos(angle),.045+.112*sin(a)*sin(angle)))
        cap.append(row)
    if kind!=6:loft(hair,cap)
    if kind==1:
        profile('rib',[(0,H+y,.04,w,d) for y,w,d in [(-.078,.185,.241),(-.027,.198,.249),(.024,.156,.18),(.042,.08,.104),(.05,.021,.037)]])
        profile('coat',[(0,H+y,.04,.204,.253) for y in [-.082,-.043]])
        for a in np.arange(64)*pi/32:rod('rib',(.102*cos(a),H-.081,.04+.127*sin(a)),(.102*cos(a),H-.044,.04+.127*sin(a)),.0016,6)
        return
    if kind>=4:
        if kind in (6,7,8,9):
            if kind in (8,9):
                width=.047 if kind==8 else .014
                for x0 in np.linspace(-width,width,28):
                    yy=jaw[1]+.012+abs(x0)*.33
                    z=front(x0,yy)
                    tube(hair,[(x0,yy,z),(x0,yy-.019,z+.006),(x0*.83,yy-.047,z-.003)],[.006,.006,.0014],[1,0,0],1,6)
            if kind!=9:
                for xx in np.linspace(-.026,.026,20):
                    yy=jaw[1]+.037-.006*abs(xx)/.026
                    oval(hair,xx,yy,front(xx,yy)+.002,.008,.012 if kind==6 else .006,.008,7)
        if kind==6:return
        if kind==8:oval(hair,0,H-.031,-.058,.103,.115,.115)
        for j in range(54):
            a=rng.uniform(-.4,3.55)
            x=.073*cos(a);z=.047+.088*sin(a)
            tube(hair,[(x,H-.071,z),(x,H-.026,z-.009),(x*.63,H+.008,z-.031),(x*.16+.016,H+.014,.017),(x*.42,H-.019,-.037)], [.002,.009,.012,.01,.003],[1,0,0],.74,7)
        length={4:.295,10:.443,11:.39,12:.348,13:.23,14:.332,15:.195,16:.194,17:.42,18:.31}.get(kind,0)
        if length:
            for j in range(54):
                a=rng.uniform(-3.42,.242);s=1 if cos(a)>0 else -1
                if kind==15 and s>0:continue
                pts=[]
                for t in np.linspace(0,1,12):
                    wave=.013 if kind in (12,14,11) else .004
                    x=(.067+.025*sin(t*3)+.04*t)*cos(a)+wave*sin(20*t+a*3)
                    z=.053+.1*sin(a)+t*(.08 if abs(cos(a))>.82 else -.12)
                    pts.append((x,H-.049-t*(length-.047+(.0 if kind==16 else .022*cos(a*9))),z))
                tube('platinum' if kind==17 and j%7==0 else hair,pts,np.linspace(.012,.004,len(pts)),[1,0,0],.86,7)
        if kind==16:
            for xx in np.linspace(-.062,.057,28):
                tube(hair,[(xx-.019,H-.035,.12),(xx,H-.062,.144),(xx+.012,H-.1+.019*xx/.06,.148)],[.006,.006,.001],[1,0,0],.69,6)
        if kind in (5,15,18):
            for k in range(5):
                a=k*pi*.4;oval('hardware',.017*cos(a),H-.231+.017*sin(a),.1,.004,.006,.004,6)
        return
    elif kind==2:
        for i in range(270):
            a=rng.uniform(0,2*pi);b=rng.uniform(.18,1.84-.81*sin(a))
            x=.095*cos(a)*sin(b);y=H-.11+.12*cos(b);z=.046+.119*sin(a)*sin(b)
            r=rng.uniform(.006,.014)
            a=rng.uniform(0,6)
            path=[(x+r*cos(t+a),y+r*sin(t+a)-t*.003,z+r*sin(.72*t)) for t in np.linspace(0,10,14)]
            tube(hair,path,np.linspace(.005,.0015,len(path)),[0,0,1],.95,5)
        oval(hair,0,H-.013,-.061,.152,.146,.141)
    else:
        if kind==3:oval(hair,0,H-.097,-.078,.126,.154,.106)
        for i in range(218):
            x=rng.uniform(-.074,.074)
            high=H-.006-.043*(x/.078)**2+rng.uniform(-.012,.011)
            fall=rng.uniform(.03,.047)+.035*abs(x/.078)**3
            path=[(x,high-fall,.114),(x-.006,high-.018,.119),(x-.013,high+.004,.106),(x-.014,high+.016,.078),(x,high+.018,.026),(x+.006,high-.011,-.028),(x,high-.047,-.045)]
            tube(hair,path,[.0006,.003,.004,.005,.005,.004,.001],[1,0,0],.68,6)
        for j in [-1,1]:
            for i in range(38):
                z=rng.uniform(.028,.122);x=rng.uniform(.065,.082)*j
                tube(hair,[(x*.8,H-.042,z),(x,H-.068,z-.011),(x*1.05,H-.089,z-.02),(x,H-rng.uniform(.1,.135),z-.029)],[.003,.006,.005,.0004],[0,0,1],.65,6)
def clothes(H,w,cloth,stripe,kind):
    group('body')
    f=H/1.8
    # Hip, waist, chest, raglan shoulder and storm collar.
    profile(cloth,[(0,H+y*f,0,w*a,b) for y,a,b in [(-.984,.88,.322),(-.952,.915,.33),(-.934,.89,.319),(-.879,.921,.341),(-.764,.773 if (kind in [2,3] or kind>=10) else .863,.303),(-.666,.808 if (kind in [2,3] or kind>=10) else .888,.312),(-.545,.978,.36 if (kind in [2,3] or kind>=10) else .336),(-.435,1,.331),(-.36,.944,.299),(-.318,.8,.24),(-.282,.56,.237)]])
    profile('rib',[(0,H+y,.027,a,b) for y,a,b in [(-.334,.301,.285),(-.293,.256,.272),(-.267,.264,.243),(-.246,.211,.216)]])
    for j in range(3):oval('rib',0,H-.286+j*.012,.051,.249-j*.01,.046,.203)
    for s in [-1,1]:
        leg=[(s*x,H*y,z,a,b) for x,y,z,a,b in [(.139,.051,-.026,.143,.143),(.138,.095,-.025,.156,.169),(.137,.105,-.023,.141,.144),(.13,.13,-.022,.161,.16),(.125,.22,0,.169,.18),(.12,.258,.014,.15,.162),(.115,.278,.019,.166,.189),(.108,.329,.009,.183,.2),(.094,.423,0,.211,.243),(.09,.50,0,.214,.243)]]
        group('thigh'+str(s),(s*.09,H*.475,0))
        profile('denim',leg[5:])
        group('shin'+str(s),(s*.12,H*.258,.014))
        profile('denim',leg[:7])
        group('boot'+str(s),(s*.14,.121,0))
        for y,h,d,m in [(.027,.054,.323,'tread'),(.077,.094,.309,'rubber'),(.144,.145,.187,'leather')]:
            box(m,s*.14,y,.038 if y<.14 else -.019,.153,h,d,.036)
        for i in range(4):box('thread',s*.14,.126+i*.011,.1-.015*i,.103,.006,.01,.002)
        group('arm'+str(s),(s*w*.44,H-.38*f,0))
        arm=[(s*(w*.44+x),H-y*f,z,a,b) for x,y,z,a,b in [(.066,.926,.112,.121,.109),(.063,.89,.1,.125,.131),(.059,.88,.095,.142,.143),(.06,.836,.072,.158,.164),(.061,.807,.065,.144,.15),(.056,.776,.041,.16,.168),(.06,.713,.013,.159,.178),(.058,.68,.002,.175,.177),(.052,.659,-.005,.157,.162),(.046,.576,-.006,.181,.178),(.03,.455,-.006,.181,.194),(.012,.388,0,.169,.191),(-.017,.338,0,.131,.164),(-.05,.323,0,.068,.099)]]
        profile(cloth,arm)
        profile(stripe,[(x,y,z,a+.004,b+.004) for x,y,z,a,b in arm[4:6]])
        x,y,z,*_=arm[0]
        oval('rubber',x,y-.055,z+.013,.089,.164,.096)
        oval('leather',x-s*.026,y-.038,z+.052,.045,.085,.047)
        group('body')
        box(cloth,s*.113,H-.729*f,.139,.134,.153,.036,.014)
        box('rib',s*.113,H-.661*f,.159,.136,.031,.012,.006)
        face('steel',s*.113,H-.662*f,.168,.006,.006)
        pipe(stripe,[(s*.008,H-.502*f,.169),(s*.12,H-.50*f,.154),(s*.196,H-.486*f,.109)],.012)
    pipe('iron',[(0,H-y*f,z) for y,z in [(.307,.133),(.418,.169),(.552,.172),(.739,.16),(.886,.175),(.963,.169)]],.006)
    box('alloy',0,H-.39*f,.168,.017,.052,.012)
    if kind==1:box('thread',0,H-.401*f,.176,.022,.027,.004)
    if kind in [2,3,4,7,9,12,13,16,18]:box('linen',-.108,H-.457*f,.16,.084,.039,.007)
actors=[
('Daniel',1.851,.465,'coat','scarlet','fair','espresso',{'caucasian-male-young':1,'head-rectangular':.42,'nose-curve-convex':.4}),
('Ronan',1.889,.536,'ochre','thread','warm','copper',{'caucasian-male-young':.68,'caucasian-male-old':.32,'head-square':.65,'head-fat-incr':.47,'nose-hump-incr':.43}),
('Maeve',1.69,.421,'spruce','lime','umber','curl',{'african-female-young':.84,'caucasian-female-young':.16,'head-oval':.24,'nose-point-up':.2}),
('Laura',1.758,.432,'wine','thread','sand','curl',{'caucasian-female-young':.54,'asian-female-young':.46,'head-diamond':.48}),
('Mason',1.817,.506,'bluecoat','lime','tan','espresso',{'asian-male-young':.58,'caucasian-male-young':.42,'head-square':.36})]
# Name, shoulder width, jacket, trim, skin, hair, face target, strength, secondary blend.
additional=[
('Alex',.451,'cerulean','linen','sand','platinum','head-diamond',.55,.13),
('Owen',.557,'olive','amber','warm','copper','head-fat-incr',.74,.09),
('Luca',.462,'graphite','hardware','tan','espresso','head-rectangular',.65,.16),
('Karl',.525,'bluecoat','steel','fair','flax','head-square',.55,.08),
('Emil',.416,'fog','ink','sand','chestnut','head-oval',.77,.31),
('Valeria',.427,'bordeaux','hardware','tan','curl','head-square',.26,.15),
('Elara',.45,'olive','lime','warm','flax','head-rectangular',.38,.39),
('Isabella',.425,'plum','thread','tan','espresso','head-fat-incr',.45,.24),
('Nadya',.41,'cerulean','linen','sand','chestnut','head-diamond',.59,.17),
('Sofia',.441,'fog','scarlet','warm','flax','head-oval',.57,.31),
('Defne',.422,'scarlet','linen','sand','copper','head-rectangular',.37,.24),
('Lara',.404,'bluecoat','steel','fair','curl','head-oval',.41,.38),
('Selene',.456,'ochre','graphite','tan','espresso','head-square',.56,.29),
('Nadia',.433,'plum','steel','fair','ash','head-diamond',.71,.09),
('Aurora',.447,'graphite','linen','umber','platinum','head-rectangular',.68,.69)]
heights={r.split('|')[0]:float(r.split('|')[2]) for r in (OUT/'roster.txt').read_text().splitlines()}
for i,(name,w,cloth,stripe,skin,hair,form,strength,blend) in enumerate(additional):
    sex='male' if i<5 else 'female'
    other='african' if i in (2,6,7,9,12,14) else 'asian'
    keys={'caucasian-'+sex+'-young':1-blend,other+'-'+sex+'-young':blend,form:strength,
          'nose-point-up' if i%2 else 'nose-curve-convex':.11+.07*(i%6)}
    actors.append((name,heights[name],w,cloth,stripe,skin,hair,keys))
if __name__=="__main__":
    for i,(name,H,w,cloth,stripe,skin,hair,keys) in enumerate(actors):
        if len(sys.argv)>2 and name not in sys.argv[2:]:continue
        head(H,i,skin,hair,keys);clothes(H,w,cloth,stripe,i);bake(name)
