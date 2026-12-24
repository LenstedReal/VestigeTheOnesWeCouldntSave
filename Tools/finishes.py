"""VF-780 shared paint specifications and instrument print masters."""
from PIL import Image,ImageFont,ImageDraw
from pathlib import Path
import json,random,math
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Haul'
rows="""paint 202932 .68 .22
atlas0 ffffff 0 .56
atlas1 ffffff 0 .55
atlas2 ffffff 0 .55
atlas3 ffffff 0 .55
fair c78d71 0 .51
warm c98266 0 .55
umber 8a5036 0 .51
sand d69b80 0 .5
tan b77857 0 .52
lipfair 974f4a 0 .43
lipwarm 9f5345 0 .45
lipumber 62322f 0 .44
lipsand a75754 0 .44
liptan 824532 0 .52
sclera ded2c3 0 .34
hazel 583719 0 .21
iris 2e443d 0 .23
espresso 2f211c 0 .55
copper 64311d 0 .6
curl 231a17 0 .56
chestnut 4e271b 0 .57
ochre 99572c 0 .55
spruce 29483e 0 .63
lime c8cc57 0 .53
wine 552132 0 .58
bluecoat 263e54 0 .67
denim 282f36 0 .68
night 171c2c 0 .49
pearl e6dcc8 .21 .29
hardware c59451 .84 .26
platinum e2d4bf 0 .64
ash a89174 0 .68
flax c09460 0 .61
fog 66767b .05 .59
olive 49513d 0 .65
bordeaux 702536 0 .52
cerulean 215465 0 .58
plum 47314d 0 .52
velvet 590e22 0 .48
trim 711629 0 .39
vanFace ffffff 0 .61
porcelain b67d63 0 .61
auburn 611f15 0 .57
strand 8c3924 0 .56
ink 282127 0 .7
hide 543d2c 0 .46
patch 342c27 0 .53
seam b59364 0 .52
rib 282523 0 .7
coat 272f37 0 .66
graphite 373a3b .28 .35
void 0c1014 0 .64
iron 43494a .64 .42
steel 93999d .8 .32
chrome d6dddb .94 .16
alloy a1a59c .76 .27
tyre 212020 0 .59
tread 292827 0 .52
rubber 201f20 0 .51
scarlet b92b21 .36 .28
amber ff9537 0 .18 3
redled ff3020 0 .25 2
led ffead0 0 .16 6
glass 3b5866 .65 .1
linen dcdacf 0 .5 .45
leather 302d2c 0 .47
thread b39d82 0 .55
canvas 4c5658 .07 .55
utility a55727 .5 .26
pane 263944 .44 .105
printSpeed ffffff 0 .45 .65
printTach ffffff 0 .45 .65
printPlate ffffff 0 .3
printDash ffffff 0 .28 1
printName ffffff 0 .4"""
data=[]
for line in rows.splitlines():
    key,color,m,r,*emit=line.split()
    data.append(dict(key=key,color=color,metal=float(m),rough=float(r),emit=float(emit[0]) if emit else 0))
(out/'finishes.json').write_text(json.dumps(dict(items=data),indent=2))
def start(w,h,bg):
    global im,d
    im=Image.new('RGB',(w,h),bg);d=ImageDraw.Draw(im)
def label(x,y,s,size,ink,weight='Sans-Bold',a='mm'):
    font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVu'+weight+'.ttf',size)
    d.text((x,y),s,font=font,anchor=a,fill=ink)
def save(name):im.save(out/(name+'.png'))
start(1024,250,'#e4e2d2')
d.rectangle((0,0,107,249),'#113379')
for i in range(12):
    t=i*math.pi/6;x=53+34*math.cos(t);y=66+34*math.sin(t);d.ellipse((x-4,y-4,x+4,y+4),'gold')
label(52,178,'IRL',44,'white');label(565,35,'BAILE ÁTHA CLIATH',33,'#111518')
label(564,141,'26-D-017',166,'#111518')
save('printPlate')
start(1300,200,'#192027');label(650,97,'V E Y L O R    /    F R E I G H T',71,'#ccd0cc')
save('printName')
start(1000,490,'#102028')
random.seed(17)
for i in range(53):
    x,y=random.randrange(500,1070),random.randrange(-50,520)
    d.line([(x,y),(x+70,y-22),(x+33,y-112),(x-38,y-91),(x,y)],'#2a3940',4)
d.line([(671,490),(711,335),(633,181),(754,112),(810,-25)],'#efa64f',16)
d.polygon([(702,293),(659,395),(703,374),(744,395)],'white')
label(195,82,'ROUTE  17',49,'#ffb24e')
label(191,217,'↑',139,'white');label(191,338,'NORTH',33,'white')
d.rectangle((0,415,999,490),'#07151b')
label(197,453,'VF    /    DISPATCH',28,'#82bcb7');label(870,453,'− 4 °C',31,'white')
save('printDash')
start(720,1050,'#11272e')
for j in range(190):
    y=445+j*3
    for i in range(8):
        x=random.randrange(720)
        d.line((x,y,x+random.randrange(24,171),y-3),random.choice(['#1a3d41','#446364','#224747']),2)
d.polygon([(134,480),(588,437),(522,513),(231,523)],'#090e13')
for x,h in [(226,302),(333,229),(478,252)]:
    d.line((x,479,x,h),'#0c1619',6);d.polygon([(x-6,h),(x-6,427),(x-77,423)],'#819391')
label(360,104,'UNDERTOW',82,'#e6dbc0','Serif');label(360,186,'E C H O E S   O F   E L I S',30,'#e6dbc0')
label(360,931,'C O L D W A T E R    •    1 7',29,'#e6dbc0')
save('coldwater')
for key,unit,step in [('printSpeed','km/h',15),('printTach','x100',5)]:
    start(512,512,'#0b1116')
    for i in range(9):
        a=math.radians(-130+32.5*i)
        label(256+165*math.sin(a),256-165*math.cos(a),str(i*step),32,'#dee3d9' if i<7 else '#fa774b')
    label(256,368,unit,27,'#91b2b7')
    save(key)
