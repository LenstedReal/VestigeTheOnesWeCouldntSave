"""Winter work gloves. Swept leather shells in the local frame of the rim.
Sleeve coordinates run from cuff origin to elbow along +Z, nominal 0.38 m."""
from forge import *
def tube(m,points,widths,seed,aspect=1,n=16):
    points=np.array(points)
    def unit(v):return v/np.linalg.norm(v)
    rings=[];u=np.array(seed)
    for i,(p,w) in enumerate(zip(points,widths)):
        tangent=unit(points[min(i+1,len(points)-1)]-points[max(i-1,0)])
        u=unit(u-tangent*np.dot(tangent,u));v=np.cross(u,tangent)
        rings.append([p+w*(u*cos(a)+aspect*v*sin(a)) for a in np.arange(n)*2*pi/n])
    loft(m,rings)
def gloves(wx,wy,wz,k):
    base=np.array([wx,wy,wz])
    for s,key in [(-1,'L'),(1,'R')]:
        angle=radians(27 if s<0 else 23)
        R=np.array([s*cos(angle),sin(angle),0])
        U=np.array([-s*sin(angle),cos(angle),0])
        Z=np.array([0,0,1])
        centre=base+R*.204*k
        scale=.001*(.92 if k<1 else 1)
        def P(r,u,z):return centre+(R*r+U*u+Z*z)*scale
        def T(m,pts,ws,axis,aspect=1):tube(m,[P(*p) for p in pts],np.array(ws)*scale,axis,aspect)
        group('grip'+key,base)
        # Back of the hand tapers from wrist to knuckles; skin stays inside the winter glove.
        wrist=P(34,-37,-96)
        T('hide',[(34,-37,-107),(33,-35,-93),(30,-30,-79),(24,-17,-56),(21,-7,-39),(21,-4,-22),(23,-3,-9),(23,-3,-4)],
              [28,33,32,39,45,46,42,35],U,.526)
        T('patch',[(33,-24,-78),(34,-18,-62),(35,-11,-48),(37,-6,-31),(39,-4,-19)],
              [19,27,34,35,31],U,.25)
        for j in [-1,1]:
            T('seam',[(38,-22+j*15,-75),(40,-15+j*24,-55),(43,-10+j*28,-38),(44,-6+j*27,-22)],[.74]*4,U)
        for j in range(4):
            u=32-22*j
            h=1 if j<3 else .88
            points=[(18,u,-23),(24,u,-14),(28,u,-5),(29,u,5),(25,u,17),(15,u,25),(4,u,28),(-7,u,26),(-16,u,21),(-21,u,14),(-23,u,9)]
            T('hide',points,np.array([9,11,11.5,11.7,11,10.9,10.5,10,9.8,8.3,4])*h,U)
            T('patch',[(29,u,-19),(36,u,-12),(39,u,-3),(39,u,5),(34,u,15)],[5,8,8.8,8,5],U,.49)
            T('seam',[(28,u+8,-17),(33,u+8,-8),(35,u+8,3),(32,u+8,14),(20,u+8,23)],[.55]*5,U)
        T('hide',[(20,-31,-69),(6,-18,-57),(-9,1,-45),(-18,19,-34),(-24,41,-24),(-25,54,-15),(-25,59,-9),(-25,61,-7)],
          [21,23,20,17,14,12,9,4],R,.91)
        T('patch',[(2,-15,-74),(-9,0,-61),(-19,20,-48),(-25,36,-38),(-26,47,-32)],[6,11,12,10,6],R,.44)
        T('rib',[(34,-37,-112),(34,-37,-99),(32,-33,-88),(30,-30,-82)],[41,43,41,38],U,.8)
        T('seam',[(31,-32,-88),(31,-32,-86)],[42,42],U,.81)
        group('sleeve'+key,wrist)
        zs=[0,.009,.013,.018,.023,.028,.033,.04,.049,.054,.069,.077,.086,.093,.103,.12,.148,.16,.179,.217,.226,.264,.299,.38]
        widths=[.042,.046,.045,.046,.045,.046,.045,.046,.047,.059,.064,.057,.058,.064,.067,.061,.066,.062,.067,.069,.063,.071,.076,.079]
        for a,b,m in [(0,9,'rib'),(8,len(zs),'coat')]:
            tube(m,[wrist+Z*z for z in zs[a:b]],widths[a:b],U,.96,24)
        for z,w,l,m in [(.055,.06,.004,'seam'),(.118,.065,.009,'scarlet'),(.133,.066,.004,'seam')]:
            tube(m,[wrist+Z*z,wrist+Z*(z+l)],[w,w+.001],U,.96,24)
