import random,math
YOU=dict(hi='#8CFFF0',mid='#2FE0CF',dk='#0B5F66',bg1='#0C3A44',bg2='#061C27')
OPP=dict(hi='#FFC4F4',mid='#F070DC',dk='#7A2A80',bg1='#3A1A4C',bg2='#180B2A')
def circuit(seed,w,h,n,col,op):
    r=random.Random(seed);o=''
    for _ in range(n):
        x,y=r.randrange(0,w,16),r.randrange(0,h,16);p=f'M{x} {y}'
        for _ in range(3):
            l=r.choice([32,48,64]);d=r.choice([(1,0),(0,1),(1,1),(-1,1),(1,-1)])
            x+=d[0]*l;y+=d[1]*l;p+=f'L{x} {y}'
        o+=f'<path d="{p}" fill="none" stroke="{col}" stroke-width="2" opacity="{op}"/><circle cx="{x}" cy="{y}" r="4" fill="none" stroke="{col}" stroke-width="2" opacity="{op}"/>'
    return o
def stream(w,h,col):
    r=random.Random(4);o=''
    for i in range(-2,40):
        for k in range(5):
            t=i/36;x=t*w*1.1-20;y=h*.80-h*.62*t+math.sin(t*5)*26+(k-2)*15
            if r.random()<.2: continue
            o+=f'<rect x="{x:.0f}" y="{y:.0f}" width="{r.choice([7,9,9,14])}" height="10" fill="{col}" opacity="{r.uniform(.25,.75)*(1-abs(k-2)*.22):.2f}" transform="skewY(0)"/>'
    return o
def svg(w,h,b): return f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">{b}</svg>'
def sec(c,seed):
    sh='M256 62 C312 98 368 108 420 108 V244 C420 350 350 420 256 462 C162 420 92 350 92 244 V108 C144 108 200 98 256 62Z'
    pl='M70 8H442L504 70V442L442 504H70L8 442V70Z'
    ticks=''.join(f'<rect x="{x}" y="{y}" width="26" height="7" fill="{c["hi"]}"/>' for x,y in[(243,22),(243,483)])
    return svg(512,512,f'''<defs><linearGradient id="b" x2="0" y2="1"><stop stop-color="{c['bg1']}"/><stop offset="1" stop-color="{c['bg2']}"/></linearGradient>
<linearGradient id="s" x2="0" y2="1"><stop stop-color="{c['hi']}"/><stop offset=".55" stop-color="{c['mid']}"/><stop offset="1" stop-color="{c['dk']}"/></linearGradient>
<radialGradient id="r"><stop stop-color="{c['bg2']}"/><stop offset=".7" stop-color="{c['bg2']}" stop-opacity=".85"/><stop offset="1" stop-color="{c['bg1']}"/></radialGradient>
<filter id="g" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="11"/></filter><clipPath id="c"><path d="{pl}"/></clipPath></defs>
<path d="{pl}" fill="url(#b)"/><g clip-path="url(#c)">{circuit(seed,512,512,16,c['mid'],.28)}</g>
<path d="{pl}" fill="none" stroke="{c['mid']}" stroke-width="10"/><path d="M76 24H436L488 76V436L436 488H76L24 436V76Z" fill="none" stroke="{c['hi']}" stroke-width="2" opacity=".5"/>{ticks}
<path d="{sh}" fill="none" stroke="{c['mid']}" stroke-width="22" filter="url(#g)" opacity=".7"/>
<path d="{sh}" fill="url(#r)" stroke="url(#s)" stroke-width="17" stroke-linejoin="round"/>
<path d="M256 100 C306 130 350 140 388 142 V242 C388 330 330 388 256 424 C182 388 124 330 124 242 V142 C162 140 206 130 256 100Z" fill="none" stroke="{c['mid']}" stroke-width="3" opacity=".55"/>''')
def bar(c):
    p='M62 4H658C692 4 716 36 716 73S692 142 658 142H62C28 142 4 110 4 73S28 4 62 4Z'
    seg=''.join(f'<rect x="{x}" y="58" width="9" height="30" fill="{c["hi"]}" opacity="{o}"/>' for x,o in[(36,.9),(675,.9)])
    return svg(720,146,f'''<defs><linearGradient id="b" x2="0" y2="1"><stop stop-color="{c['dk']}"/><stop offset="1" stop-color="{c['bg2']}"/></linearGradient><clipPath id="c"><path d="{p}"/></clipPath></defs>
<path d="{p}" fill="url(#b)"/><g clip-path="url(#c)"><rect width="720" height="20" fill="{c['hi']}" opacity=".18"/></g><path d="{p}" fill="none" stroke="{c['mid']}" stroke-width="8"/>{seg}''')
def back(main):
    W,H=504,708
    if main: a,b,l,h='#0E4652','#051620','#2FE0CF','#9CFFF2'
    else: a,b,l,h='#D9F7F1','#8CCFCB','#138A8C','#FFFFFF'
    ln='#2FE0CF' if main else '#0F7276'
    hexa=lambda R:'M'+'L'.join(f'{252+R*math.sin(math.radians(60*i)):.1f} {262-R*math.cos(math.radians(60*i)):.1f}' for i in range(6))+'Z'
    if main:
        em=f'<path d="{hexa(122)}" fill="#04131C" stroke="{l}" stroke-width="10"/><path d="{hexa(98)}" fill="none" stroke="{h}" stroke-width="2" opacity=".6"/><path d="{hexa(58)}" fill="none" stroke="#F070DC" stroke-width="8"/><path d="{hexa(30)}" fill="{h}"/>'+''.join(f'<path d="M252 196V170" stroke="{l}" stroke-width="8" transform="rotate({60*i} 252 262)"/>' for i in range(6))
    else:
        egg='M252 196C322 196 362 296 362 362C362 424 312 462 252 462S142 424 142 362C142 296 182 196 252 196Z'
        em=f'<g transform="translate(25 -28) scale(.9)"><path d="{egg}" fill="#F6FFFD" stroke="{l}" stroke-width="10"/><path d="M150 330L186 306L219 340L252 306L285 340L318 306L354 330" fill="none" stroke="#D95CC6" stroke-width="13" stroke-linejoin="round"/><path d="M146 384L186 360L219 394L252 360L285 394L318 360L358 384" fill="none" stroke="{l}" stroke-width="9" stroke-linejoin="round"/></g>'
    return svg(W,H,f'''<defs><radialGradient id="b" cy=".46" r=".75"><stop stop-color="{a}"/><stop offset="1" stop-color="{b}"/></radialGradient><clipPath id="c"><rect x="10" y="10" width="484" height="688" rx="20"/></clipPath></defs>
<rect width="{W}" height="{H}" rx="28" fill="{'#02090E' if main else '#F4FFFD'}"/><g clip-path="url(#c)"><rect width="{W}" height="{H}" fill="url(#b)"/>{circuit(7,W,H,22,ln,.3)}{stream(W,H,ln)}</g>
<rect x="20" y="20" width="464" height="668" rx="14" fill="none" stroke="{ln}" stroke-width="5"/>
<path d="M20 90V34Q20 20 34 20H90M414 20H470Q484 20 484 34V90M484 618V674Q484 688 470 688H414M90 688H34Q20 688 20 674V618" fill="none" stroke="{h if main else '#0B5F66'}" stroke-width="11"/><g transform="translate(252 354) scale({.68 if main else .62}) translate(-252 {-262 if main else -308})">{em}</g>''')
F={'SecurityIcon_You':(sec(YOU,3),512,512),'SecurityIcon_Opponent':(sec(OPP,8),512,512),'CurrentPhaseBar_You':(bar(YOU),720,146),'CurrentPhaseBar_Opponent':(bar(OPP),720,146),'card_back_main':(back(1),504,708),'card_back_sub':(back(0),504,708)}
import os
os.makedirs('svg',exist_ok=True)
for n,(s,w,h) in F.items(): open(f'svg/{n}.svg','w').write(s)
