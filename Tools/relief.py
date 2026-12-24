"""Convert the authored surface luminance to tangent space fine relief."""
from PIL import Image
from pathlib import Path
import numpy as np
from scipy.ndimage import gaussian_filter
root=Path(__file__).resolve().parents[1]/'Assets/Resources'
for name,gain in [('road',3),('grain',1.8),('snow',2),('mud',3.4)]:
    field=np.asarray(Image.open(root/(name+'.jpg')).convert('L'),np.float32)/255
    field=gaussian_filter(field,.68,mode='wrap')
    x,y=[gain*(np.roll(field,1,i)-np.roll(field,-1,i)) for i in (1,0)]
    v=np.stack((x,-y,np.ones_like(x)),axis=2)
    v/=np.linalg.norm(v,axis=2)[...,None]
    Image.fromarray(np.round(127.5*(1+v)).astype('uint8')).save(root/'Haul'/(name+'Normal.png'))
