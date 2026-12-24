"""Download CC0 mesh data only. No executable code from external sources."""
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
import subprocess,sys
url='https://raw.githubusercontent.com/makehumancommunity/makehuman/a8bc2d54ff0ac92e78ff71431b1023eda42bf482/'
files=['3dobjs/base.obj','eyes/low-poly/low-poly.obj','eyes/low-poly/low-poly.mhclo']
for key in ['caucasian-male-young','caucasian-male-old','african-female-young','caucasian-female-young','asian-female-young','asian-male-young','african-male-young']:
    files.append('targets/macrodetails/'+key+'.target')
for key in ['head-square','head-fat-incr','head-rectangular','head-oval','head-diamond','nose-curve-convex','nose-point-up','nose-hump-incr']:
    files.append('targets/'+key.split('-')[0]+'/'+key+'.target')
def fetch(f):
    dest=Path(sys.argv[1])/Path(f).name
    if not dest.exists():
        data=subprocess.check_output(['curl','-fsSL','--retry','2',url+('' if f.startswith('LICENSE') else 'makehuman/data/')+f])
        dest.write_bytes(data)
if __name__=='__main__':
    Path(sys.argv[1]).mkdir(parents=True,exist_ok=True)
    with ThreadPoolExecutor(5) as pool:list(pool.map(fetch,['LICENSE.ASSETS.md','LICENSE.md']+files))
