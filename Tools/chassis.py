from forge import *
from grip import gloves
def wheel(name,x,z,r=.52,w=.335):
    s=1 if x>0 else -1
    group(name,(x,r,z))
    def hub(m,a,b,R,n=36):
        rod(m,(x+s*a,r,z),(x+s*b,r,z),R,n)
    # revolved sidewall with bead, shoulder, rain channels and tread
    profile=[(-.50,.58),(-.52,.77),(-.46,.95),(-.37,.988)]
    for q in [-.24,0,.24]:profile.extend([(q-.021,.995),(q-.015,.966),(q+.015,.966),(q+.021,.995)])
    profile.extend([(.37,.988),(.46,.95),(.52,.77),(.50,.58),(-.50,.58)])
    # Cross section through the axle, increasing X, local radial direction Z.
    loft('tyre',[[(x+dx*w,r+R*r*sin(a),z+R*r*cos(a)) for a in np.arange(48)*pi/24] for dx,R in profile],False)
    for i in range(40):
        a=2*pi*i/40
        for j in [-1,1]:
            box('tread',x+j*w*.327,r+r*.989*cos(a),z+r*.989*sin(a),w*.185,r*.019,r*.103,0,(i*9,0,0))
    hub('graphite',-w*.48,w*.43,r*.595)
    hub('alloy',w*.425,w*.47,r*.573)
    hub('steel',w*.465,w*.482,r*.527)
    hub('graphite',w*.48,w*.51,r*.266)
    hub('alloy',w*.51,w*.535,r*.206)
    for i in range(10):
        a=2*pi*i/10
        for R,dep,size,metal in [(.415,.487,.069,'void'),(.275,.517,.032,'chrome')]:
            Y=r+r*R*cos(a);Z=z+r*R*sin(a)
            rod(metal,(x+s*w*.476,Y,Z),(x+s*w*dep,Y,Z),r*size,12 if R>.3 else 6)
    group('shell')
def arch(x,z,r):
    for i in range(22):
        a=i*pi/22;b=(i+1)*pi/22
        rod('graphite',(x,r+r*1.15*sin(a),z+r*1.15*cos(a)),(x,r+r*1.15*sin(b),z+r*1.15*cos(b)),.047,8)
def tractor():
    group('shell')
    for s in [-1,1]:
        box('steel',s*.47,.73,-1.98,.16,.32,6.1,.018)
        box('tyre',s*.47,.81,-2,.17,.08,5.96)
        box('alloy',s*.955,.725,-1.99,.51,.59,1.33,.12)
        for k in [-2.36,-1.68]:
            box('graphite',s*.955,.725,k,.526,.615,.064,.05)
        for k,z in enumerate((0,-3.05,-4.31)):
            wheel('axle%d%s'%(k,'L' if s<0 else 'R'),s*1.066,z)
            arch(s*1.218,z,.52)
        for j in range(3):
            box('steel',s*1.102,.36+j*.18,-.909,.31,.058,.485)
            for i in range(8):
                box('tyre',s*1.26,.37+j*.18,-1.105+i*.054,.006,.022,.026,0)
        for k in range(4):box('steel',s*.57,1.037,-1.47-k*.15,.95,.031,.135,.01)
    for z in (0,-3.05,-4.31):
        rod('iron',(-1.04,.52,z),(1.04,.52,z),.108)
    rod('graphite',(0,.94,-3),(0,1.109,-3),.555,40)
    for j in range(3):
        pts=[(-.34+.28*j+.063*cos(a),1.53+.19*j+.065*sin(a),-1.26-a*.012) for a in np.linspace(0,pi*18,116)]
        pipe(['scarlet','amber','tyre'][j],pts,.015,6)
    # Rounded sleeper, front cowl, defined waist and crown.
    def shell(m,seq):
        loft(m,[ring(0,y,(front+rear)/2,w,front-rear,R,7) for y,w,front,rear,R in seq])
    shell('paint',[(1.007,2.37,1.22,-1.23,.137),(1.102,2.483,1.304,-1.245,.16),(1.44,2.50,1.33,-1.245,.176),(1.70,2.46,1.249,-1.245,.16),(1.79,2.4,1.18,-1.22,.16)])
    shell('paint',[(2.905,2.4,.961,-1.23,.16),(3.008,2.47,1.024,-1.25,.18),(3.36,2.46,.873,-1.25,.19),(3.64,2.426,.659,-1.25,.23),(3.85,2.38,.29,-1.24,.29),(3.947,2.3,-.21,-1.23,.28),(3.97,2.2,-.48,-1.21,.24)])
    shell('paint',[(.34,2.34,1.335,.63,.124),(.45,2.52,1.395,.66,.116),(.96,2.5,1.334,.64,.123),(1.04,2.46,1.27,.64,.11)])
    shell('scarlet',[(1.54,2.505,1.337,-1.239,.16),(1.623,2.49,1.314,-1.24,.16)])
    box('paint',0,2.334,-1.131,2.42,1.45,.219,.105)
    box('graphite',0,1.053,1.334,1.785,1.016,.14,.048)
    for j in range(10):
        y=.62+.093*j
        box('void',0,y,1.413,1.68,.071,.015,0)
        box('steel',0,y+.032,1.43,1.64,.013,.051,.005,(-12,0,0))
        for k in range(28):box('iron',-.79+k*.058,y,1.427,.009,.059,.022,0)
    box('paint',0,1.206,1.454,.525,.227,.043,.021)
    badge(0,1.214,1.49,1.28)
    for y in (.565,1.54):box('alloy',0,y,1.432,1.76,.025,.062)
    box('graphite',0,.401,1.393,1.699,.275,.142,.045)
    box('printPlate',0,.45,1.469,.51,.126,.006,0)
    box('graphite',0,2.989,1.063,2.49,.165,.226,.071,(-11,0,0))
    box('printName',0,3.212,.968,1.33,.205,.018,0,(-23,0,0))
    for j in range(-3,4):
        box('amber',j*.274,3.486,.821,.105,.032,.045,.014)
    for s in [-1,1]:
        box('paint',s*1.125,2.36,-.747,.218,1.4,.898,.084)
        box('graphite',s*1.161,2.37,.989,.118,1.345,.185,.05,(-10,0,0))
        box('paint',s*1.194,2.366,1.02,.084,1.326,.135,.04,(-10,0,0))
        box('graphite',s*1.212,2.352,-.274,.067,1.328,.083,.012)
        for j in range(3):
            box('graphite',s*1.243,2.977+j*.079,-.71,.035,.056,.686,.012)
        box('graphite',s*1.235,2.35,-.399,.016,1.13,.017,0)
        box('graphite',s*1.241,1.38,-.336,.031,.12,.315,.015)
        box('alloy',s*1.265,1.403,-.333,.032,.036,.234)
        box('amber',s*1.252,1.199,.676,.02,.066,.201)
        # Three-stage optic with return strip and recessed projector.
        box('void',s*1.049,.792,1.325,.374,.458,.121,.053)
        for j in range(3):
            box('led',s*(1.07-.012*j),.954-.052*j,1.394,.284-.027*j,.025,.034,.009,(0,0,s*6))
        face('chrome',s*1.028,.718,1.405,.083,.036)
        face('glass',s*1.028,.718,1.43,.07,.023)
        face('led',s*1.028,.718,1.447,.047,.012)
        box('amber',s*1.18,.744,1.396,.024,.138,.026)
        box('graphite',s*1.097,.451,1.388,.27,.114,.063,.021)
        box('led',s*1.097,.462,1.423,.187,.018,.009,0)
        for dy in [0,.08,.16,.24]:box('graphite',s*1.04,1.159+dy,1.325,.231,.041,.052,.01)
        # Mirror carriers
        pipe('iron',[(s*1.17,2.8,.84),(s*1.525,2.773,.82),(s*1.547,2.105,.8),(s*1.208,2.043,.782)],.034)
        box('paint',s*1.523,2.441,.835,.331,.726,.172,.061)
        box('glass',s*1.523,2.535,.736,.282,.457,.032,.012)
        box('glass',s*1.523,2.194,.736,.282,.17,.032,.012)
        box('scarlet',s*1.523,2.24,.924,.268,.026,.014)
    box('pane',0,2.35,1.044,2.3,1.165,.01,0,(-10,0,0))
    for s in [-1,1]:
        box('pane',1.166*s,2.35,.35,.01,1.123,1.23,0)
        box('rubber',s*1.153,1.802,.358,.057,.042,1.33)
        box('iron',s*1.232,1.348,-.16,.064,.069,.2)
    cockpit(False)
    bake('VF780')
def cockpit(small):
    group('cabin')
    X,Y,Z=(-.42,1.392,.298) if small else (-.61,2.11,.596)
    k=.68 if small else 1
    def b(m,x,y,z,w,h,d,r=.006,rot=(0,0,0)):
        box(m,X+x*k,Y+y*k,Z+z*k,w*k,h*k,d*k,r*k,rot)
    b('leather',.59,-.206,.262,2.31,.436,.573,.086)
    b('graphite',.56,-.07,.007,2.27,.123,.122,.027)
    b('scarlet',.56,-.063,-.058,2.24,.007,.008,0)
    b('leather',0,.004,.062,.79,.287,.222,.064)
    b('void',0,.119,-.04,.69,.035,.176,.015)
    for j in [-1,1]:
        x=X+j*.146*k
        face('alloy',x,Y,Z-.053*k,.113*k,.012*k,56)
        face('printSpeed' if j<0 else 'printTach',x,Y,Z-.061*k,.106*k,.008*k,56)
        for i in range(41):
            angle=-130+i*6.5
            b('redled' if i>=35 and j==1 else 'linen',j*.146+.094*sin(radians(angle)),.094*cos(radians(angle)),-.066,.002,.013 if i%5==0 else .006,.002,0,(0,0,-angle))
        name='speed' if j<0 else 'tach'
        group(name,(x,Y,Z-.073*k))
        b('redled',j*.146,.032,-.073,.004,.105,.004,0)
        face('steel',x,Y,Z-.076*k,.014*k,.009,20)
        group('cabin')
    b('glass',0,.002,-.066,.062,.107,.005)
    for j in range(5):b('amber' if j<2 else 'steel',0,.035-j*.016,-.07,.039,.004,.002,0)
    # recessed central radio and route screen
    b('graphite',.657,.007,.017,.516,.317,.12,.029)
    b('printDash',.657,.019,-.046,.46,.226,.008,0)
    b('rubber',.66,-.247,-.039,.495,.169,.085,.015)
    for j in range(8):
        b('graphite',.46+j*.055,-.214,-.094,.046,.06,.043,.005)
        b('redled' if j==3 else 'linen',.46+j*.055,-.194,-.117,.015,.003,.004,0)
    for j in range(3):
        face('alloy',X+(.51+.141*j)*k,Y-.294*k,Z-.096*k,.033*k,.04,24)
        face('rubber',X+(.51+.141*j)*k,Y-.294*k,Z-.12*k,.03*k,.022,24)
    for off in [-.46,1.202,1.46]:
        b('void',off,.012,-.06,.142,.098,.021)
        for j in range(6):b('iron',off,-.027+.015*j,-.074,.138,.005,.015,0)
    for i in range(42):b('thread',.92+i*.018,-.034,-.061,.01,.002,.003,0)
    # lower dashboard steering column and switchgear
    wx,wy,wz=X,Y-.137*k,Z-.279*k
    rod('graphite',(X,Y-.21*k,Z+.02*k),(wx,wy,wz),.063*k,24)
    for i in [-1,1]:
        rod('iron',(wx,wy,wz+.074*k),(wx+i*.21*k,wy+.02*k,wz+.063*k),.011*k)
        b('rubber',i*.235,-.117,-.21,.082,.033,.031)
    group('steering',(wx,wy,wz))
    arc('leather',wx,wy,wz,.204*k,.017*k,0,360,64)
    arc('thread',wx,wy,wz-.01*k,.193*k,.0014*k,0,360,48)
    b('scarlet',0,.067,-.279,.018,.035,.034)
    b('rubber',0,-.14,-.277,.345,.038,.046,.014)
    b('rubber',0,-.221,-.278,.058,.195,.043,.018)
    b('graphite',0,-.144,-.297,.166,.121,.052,.025)
    for i in [-1,1]:
        for j in range(3):b('steel',i*.121,-.124-.014*j,-.305,.034,.009,.005,0)
    badge(wx,wy,wz-.05*k,.39*k)
    gloves(wx,wy,wz,k)
    group('cabin')
    for i in [-1,1]:
        group("cabin")
        xx=i*(.42 if small else .61)
        h=1.68 if small else 2.42
        z=-.35 if small else -.17
        box('leather',xx,h-.59,z-.08,.55,.153,.548,.066)
        box('leather',xx,h-.282,z-.386,.546,.694,.164,.079,(-9,0,0))
        box('leather',xx,h+.108,z-.449,.313,.205,.149,.062)
        for j in [-1,1]:
            box('scarlet',xx+j*.203,h-.311,z-.291,.008,.552,.009,.002,(-9,0,0))
        box('rubber',xx,h-.89,z-.098,.427,.502,.43,.041)
        yy,zz=(1.338,.763) if small else (1.833,1.213)
        group('wipeL' if i<0 else 'wipeR',(i*.47,yy,zz))
        rod('iron',(i*.47,yy,zz),(i*.47+.21,yy+.035,zz-.006),.011)
        box('rubber',i*.47+.239,yy+.056,zz-.005,.678 if small else .79,.022,.023,.006,(0,0,5))
    group('shell')
def trailer():
    group('trailer')
    for s in [-1,1]:box('canvas',s*1.223,2.56,-5.72,.058,2.803,12.80,.021)
    box('canvas',0,3.939,-5.72,2.504,.042,12.80)
    box('canvas',0,2.56,.644,2.504,2.803,.061)
    box('graphite',0,1.192,-5.72,2.504,.069,12.80)
    box('graphite',0,1.067,-5.72,2.504,.197,12.82,.026)
    for s in [-1,1]:
        for y in (1.155,3.941):box('alloy',s*1.257,y,-5.72,.035,.06,12.8)
        box('scarlet',s*1.258,1.33,-5.72,.015,.082,12.77)
        for j in range(28):
            z=.607-j*.47
            box('iron',s*1.266,2.565,z,.018,2.712,.014,0)
            box('alloy',s*1.277,1.232,z,.029,.115,.052,0)
            if j%3==0:box('amber',s*1.277,1.025,z,.039,.055,.154)
        for z in [-10.51,-9.39,-8.27]:
            wheel('rear%d%s'%(round(-z*10),'L' if s<0 else 'R'),s*1.034,z,.483)
            group('trailer')
            box('rubber',s*1.04,.78,z-.535,.419,.529,.042)
        for y in [.45,.69]:box('alloy',s*1.09,y,-5.56,.095,.106,3.99,.023)
        for z in [-3.8,-7.24]:box('iron',s*1.04,.692,z,.082,.64,.066)
        box('steel',s*.858,.711,-2.709,.16,.62,.155)
        box('steel',s*.858,.367,-2.709,.24,.098,.22)
        group('doorL' if s<0 else 'doorR',(s*1.24,1.23,-12.153))
        box('paint',s*.628,2.55,-12.153,1.21,2.7,.071,.029)
        for q in (.16,.96):
            rod('alloy',(s*q,1.24,-12.23),(s*q,3.86,-12.23),.024)
            box('chrome',s*(q+.095),1.79,-12.275,.256,.054,.048)
        group('trailer')
        box('redled',s*1.12,3.871,-12.208,.19,.056,.046)
        for j in range(3):box('redled',s*(.781+j*.139),.902,-12.197,.105,.089,.035)
    box('alloy',0,.597,-12.128,2.43,.137,.121)
    group('seal')
    box('amber',.222,1.68,-12.315,.057,.221,.038)
    bake('Trailer')
def rover():
    group('shell')
    loft('utility',[ring(0,y,z,w,d,r) for y,z,w,d,r in [(.47,-.33,1.69,4.36,.16),(.596,-.33,1.978,4.59,.193),(1.034,-.35,1.99,4.66,.156),(1.261,-.366,1.906,4.481,.135),(1.316,-.385,1.832,4.3,.102)]])
    loft('utility',[ring(0,y,z,w,d,r) for y,z,w,d,r in [(1.9,-.965,1.735,2.891,.155),(2.014,-.98,1.753,2.835,.167),(2.078,-1,1.549,2.695,.188)]])
    box('glass',0,1.591,-2.398,1.773,.766,.056,.018,(6,0,0))
    box('graphite',0,.627,1.991,2.016,.273,.284,.054)
    box('iron',0,.543,2.142,1.089,.215,.119,.019)
    box('void',0,1.025,1.984,1.28,.369,.054,.017)
    for i in range(-11,12):box('steel',i*.052,1.023,2.019,.017,.313,.023,0)
    box('utility',0,1.015,2.039,.295,.168,.041,.02)
    badge(0,1.014,2.068,1)
    box('printPlate',0,.572,2.209,.504,.126,.01,0)
    for s in [-1,1]:
        for j,z in enumerate([1.128,-1.818]):
            wheel('axle%d%s'%(j,'L' if s<0 else 'R'),s*.936,z,.43,.24)
            arch(s*1.03,z,.43)
        for y,z,rx in [(1.57,.595,-25),(1.57,-.624,0),(1.57,-1.561,0),(1.57,-2.32,6)]:
            box('utility',s*.862,y,z,.104,.831,.13,.014,(rx,0,0))
        box('glass',s*.877,1.58,-1.453,.032,.659,1.596)
        box('utility',s*.901,1.6,-1.464,.09,.767,.089)
        box('utility',s*.944,1.478,.3,.36,.049,.059)
        box('graphite',s*1.11,1.546,.303,.227,.153,.148,.035)
        box('glass',s*1.11,1.55,.22,.192,.117,.017)
        box('amber',s*.939,1.082,1.857,.038,.06,.099)
        face('graphite',s*.755,1.008,1.956,.156,.115)
        face('chrome',s*.755,1.008,2.019,.135,.024)
        face('led',s*.755,1.008,2.04,.099,.025)
        box('led',s*.756,1.184,2.003,.319,.022,.041)
        box('iron',s*.996,.432,-.317,.202,.064,1.868)
        for z in [-1.17,-.204]:
            box('graphite',s*.993,.894,z-.343,.018,.651,.018,0)
            box('graphite',s*.993,1.137,z-.169,.046,.048,.185)
        box('scarlet',s*.991,1.073,-.32,.021,.031,2.036)
        box('redled',s*.883,.989,-2.65,.086,.258,.021)
        box('iron',s*.703,2.121,-1,.057,.075,2.579)
    for i in range(6):box('iron',0,2.171,-2.134+i*.44,1.513,.031,.054,.009)
    for i in range(6):box('led',-.445+i*.178,2.205,.106,.154,.066,.117,.015)
    box('pane',0,1.603,.585,1.725,.736,.01,0,(-25,0,0))
    box('graphite',0,1.324,.738,1.758,.037,.049)
    for s in [-1,1]:
        box('pane',s*.867,1.6,-.086,.013,.595,1.013,0)
        box('iron',s*.89,1.311,-.212,.044,.032,1.921)
        for z in [1.128,-1.818]:
            for i in range(16):
                a=i*pi/16;b=(i+1)*pi/16
                rod('rubber',(s*1.011,.43+.508*sin(a),z+.508*cos(a)),(s*1.011,.43+.508*sin(b),z+.508*cos(b)),.063,12)
        box('graphite',s*.741,.689,2.133,.39,.132,.074,.026)
        for j in range(5):box('linen',s*(.64+j*.047),.69,2.174,.035,.064,.016)
        box('iron',s*.496,1.311,1.199,.063,.04,.651)
        for j in range(8):box('void',s*.698,1.281,.888+j*.037,.199,.04,.018)
    box('graphite',0,.407,2.04,1.72,.154,.14,.032)
    for i in range(-5,6):box('steel',i*.095,.414,2.114,.024,.119,.016)
    cockpit(True)
    bake('Service')
if __name__=='__main__':
    tractor();trailer();rover()
