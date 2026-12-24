"""Run from project root. Validate all VFH1s, role identities and imported data."""
import json,struct,re
from pathlib import Path
import numpy as np
root=Path("Assets/Resources")
d=root/'Haul'
cast=[i.split('|') for i in (d/'roster.txt').read_text().splitlines()]
names={row[0] for row in cast}
assert len(cast)==len(names)==len({r[1] for r in cast})==21
assert {f.stem for f in d.glob('*.bytes')}==names|{'Service','VF780','Trailer'}
paints=[r['key'] for r in json.loads((d/'finishes.json').read_text())['items']]
assert len(set(paints))==len(paints)
triangles=0
for f in sorted(d.glob('*.bytes')):
    groups={};batches=set()
    with f.open('rb') as r:
        def key():
            n=r.read(1)[0];assert 0<n<128
            return r.read(n).decode('ascii')
        assert r.read(4)==b'VFH1'
        for _ in range(struct.unpack('<i',r.read(4))[0]):
            g,m=key(),key()
            assert m in paints and (g,m) not in batches,(f,g,m)
            batches.add((g,m))
            x,y,z,n,k=struct.unpack('<3fii',r.read(20))
            assert groups.setdefault(g,(x,y,z))==(x,y,z)
            assert n>0 and k>0
            vertices=np.frombuffer(r.read(32*n),'<f4').reshape(n,8)
            indices=np.frombuffer(r.read(k*12),'<u4').reshape(k,3)
            assert indices.max()<n and np.isfinite(vertices).all()
            if g.startswith('wipe'):assert np.max(abs(vertices[:,:3]))<.7
            triangles+=k
        assert not r.read(1)
    if f.stem in names:
        assert {'head','body'}<=groups.keys()
        if f.stem!='Vanessa':assert all(base+side in groups for base in ['arm','thigh','shin','boot'] for side in ['1','-1'])
    elif f.stem=='Trailer':assert {'doorL','doorR','seal'}<=groups.keys()
    else:assert {'gripL','gripR','sleeveL','sleeveR','speed','tach','steering','wipeL','wipeR'}<=groups.keys()
print('24 models, 21 distinct cast IDs,',triangles,'triangles. Indices, materials, floats, pivots and required joints checked.')
keys=set()
for line in (root/'shift.txt').read_text().splitlines():
    row=line.split('|')
    assert len(row)==3 and all(row) and row[0] not in keys,row
    keys.add(row[0])
scripts=Path('Assets/Scripts')
steps=re.search(r'enum Step\s*\{([^}]+)',(scripts/'Shift.cs').read_text()).group(1).split(',')
for k in steps:assert k.strip() in keys,k
for path in scripts.glob('*.cs'):
    for k in re.findall(r'\b(?:T|Say)\("([^"]+)"',path.read_text()):assert k in keys,k
print(len(keys),'unique TR/EN rows,',len(steps),'step labels including End')
for key in ('airbrake','boots','diesel','gale','heater','relay','tyres','wipe'):
    assert (d/(key+'.ogg')).read_bytes().startswith(b'OggS')
for key in ('road','snow','grain','mud'):
    assert (root/(key+'.jpg')).exists() and (d/(key+'Normal.png')).exists()
for path in Path('Packages').glob('*.json'):json.loads(path.read_text())
for a,b in [('Assets/Scenes/Bootstrap.unity','ProjectSettings/EditorBuildSettings.asset'),('Assets/HighwayPipeline.asset','ProjectSettings/GraphicsSettings.asset')]:
    assert re.search(r'guid: ([a-f0-9]+)',Path(a+'.meta').read_text())[1] in Path(b).read_text()
print('8 OGG headers, 4 surface pairs, package JSON, scene and pipeline references checked.')
