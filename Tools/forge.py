"""Veylor factory. Metres, driver on left, +Z ahead, Y up. Python 3 + NumPy.
Static submeshes batch by finish. Each animated assembly keeps its own local origin.
Binary format VFH1, little-endian: group/material, pivot, vertex/triangle counts,
then interleaved position-normal-uv floats and uint32 triangle indices."""
from pathlib import Path
from math import pi,sin,cos,radians,sqrt
import json,struct,collections
import numpy as np
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Assets/Resources/Haul'
OUT.mkdir(exist_ok=True,parents=True)
PARTS=collections.defaultdict(list)
PIVOTS={}
def group(name,p=(0,0,0)):
    global G
    G=name
    assert G not in PIVOTS or PIVOTS[G]==p
    PIVOTS[G]=p
def mesh(m,v,t):
    PARTS[G,m].append((np.asarray(v,float),np.asarray(t,int)))
def disk(x,y,z,r,n=32):
    return [(x+r*cos(i*2*pi/n),y,z+r*sin(i*2*pi/n)) for i in range(n)]
def ring(x,y,z,w,d,r,n=5):
    r=min(r,.499*w,.499*d)
    return [(x+sx*(w/2-r)+r*cos((q+i/n)*pi/2),y,z+sz*(d/2-r)+r*sin((q+i/n)*pi/2))
       for q,(sx,sz) in enumerate([(1,1),(-1,1),(-1,-1),(1,-1)]) for i in range(n+1)]
def loft(m,rings,caps=True):
    n=len(rings[0]);v=np.array(rings).reshape(-1,3);t=[]
    for k in range(0,len(v)-n,n):
        for i in range(n):
            a=k+i;b=k+(i+1)%n
            t.extend([(a,a+n,b),(b,a+n,b+n)])
    if caps:
        for i in range(1,n-1):
            t.extend([(0,i,i+1),(len(v)-n,len(v)-n+i+1,len(v)-n+i)])
    mesh(m,v,t)
def rotate(v,origin,rot):
    if rot==(0,0,0):return v
    a,b,c=map(radians,rot)
    R=np.array([[cos(b),0,sin(b)],[0,1,0],[-sin(b),0,cos(b)]])@np.array([[1,0,0],[0,cos(a),-sin(a)],[0,sin(a),cos(a)]])@np.array([[cos(c),-sin(c),0],[sin(c),cos(c),0],[0,0,1]])
    return (np.asarray(v)-origin)@R.T+origin
def box(m,x,y,z,w,h,d,r=.006,rot=(0,0,0)):
    b=min(w,h,d)*.28 if r else 0
    b=min(b,r)
    if b<.001:
        rings=[[(x+i*w/2,y+j*h/2,z+k*d/2) for i,k in [(1,1),(-1,1),(-1,-1),(1,-1)]] for j in [-1,1]]
    else:
        rings=[ring(x,y+dy,z,w-2*dr,d-2*dr,max(.001,r-dr),3) for dy,dr in [(-h/2,b*.76),(-h/2+b,0),(h/2-b,0),(h/2,b*.76)]]
    loft(m,[rotate(a,(x,y,z),rot) for a in rings])
def rod(m,a,b,r,n=12,r2=None):
    a,b=np.array(a),np.array(b);l=b-a;l=l/np.linalg.norm(l)
    u=np.cross(l,[1,0,0] if abs(l[0])<.8 else [0,0,1]);u/=np.linalg.norm(u)
    v=np.cross(u,l)
    loft(m,[[p+rad*(cos(i*2*pi/n)*u+sin(i*2*pi/n)*v) for i in range(n)] for p,rad in [(a,r),(b,r if r2 is None else r2)]])
def pipe(m,pts,r,n=8):
    for a,b in zip(pts,pts[1:]):rod(m,a,b,r,n)
def face(m,x,y,z,r,d=.014,n=32):rod(m,(x,y,z-d/2),(x,y,z+d/2),r,n)
def arc(m,x,y,z,r,t,start=0,end=360,n=40):
    pipe(m,[(x+r*sin(radians(a)),y+r*cos(radians(a)),z) for a in np.linspace(start,end,n+1)],t)
def badge(x,y,z,k,side=1):
    for j in [-1,1]:
        rod('alloy',(x,y-.052*k,z),(x+j*.112*k,y+.048*k,z),k*.015,6)
        rod('scarlet',(x,y+.006*k,z),(x+j*.041*k,y+.048*k,z),k*.012,6)
UVS={}
def bake(file):
    stats={}
    with (OUT/(file+'.bytes')).open('wb') as f:
        f.write(b'VFH1'+struct.pack('<i',len(PARTS)))
        for (g,m),pieces in PARTS.items():
            offsets=np.cumsum([0]+[len(v) for v,t in pieces[:-1]])
            vs=np.concatenate([v for v,t in pieces])-PIVOTS[g]
            ts=np.concatenate([t+ofs for (v,t),ofs in zip(pieces,offsets)])
            def norm(a):return a/np.maximum(1e-12,np.linalg.norm(a,axis=-1,keepdims=True))
            corners=vs[ts]
            normal=np.cross(corners[:,1]-corners[:,0],corners[:,2]-corners[:,0])
            ok=np.linalg.norm(normal,axis=1)>1e-10
            ts=ts[ok];normal=norm(normal[ok])
            # Split hard edges, average the bevels. UVs in metres, dominant projection.
            p=vs[ts.flatten()]
            n=np.repeat(normal,3,axis=0);avg=np.zeros_like(vs)
            np.add.at(avg,ts.flatten(),n)
            smooth=norm(avg[ts.flatten()])
            axis=np.argmax(abs(n),axis=1)
            n=np.where((np.sum(smooth*n,axis=1)>.76)[:,None],smooth,n)
            uv=np.stack([np.where(axis==0,p[:,2],p[:,0]),np.where(axis==1,p[:,2],p[:,1])],axis=1)
            if m in UVS:uv=UVS[m](p+PIVOTS[g])
            if m.startswith('print'):
                uv[:,0]=p[:,0] if m in ('printDash','printSpeed','printTach') else -p[:,0]
                uv[:,1]=p[:,1]
                uv=(uv-uv.min(0))/np.maximum(1e-8,np.ptp(uv,axis=0))
            a=np.column_stack([p,n,uv]).astype('<f4')
            assert np.isfinite(a).all() and len(ts)>0
            a,ids=np.unique(a,axis=0,return_inverse=True)
            for key in (g,m):f.write(bytes([len(key)])+key.encode())
            f.write(struct.pack('<3fii',*PIVOTS[g],len(a),len(ts)))
            f.write(a.tobytes());f.write(ids.astype('<u4').tobytes())
            stats[g]=stats.get(g,0)+len(ts)
    print(file,sum(stats.values()),'triangles',len(PARTS),'submeshes',stats)
    PARTS.clear();PIVOTS.clear()
