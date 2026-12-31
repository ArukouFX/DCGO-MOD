import math
Y=dict(h='#9CFFF2',m='#2FE0CF',b='#062630',b2='#0B4550');O=dict(h='#FFD0F6',m='#F070DC',b='#26103A',b2='#4A2166')
svg=lambda w,h,b:f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}"><defs><filter id="g" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="7"/></filter></defs>{b}</svg>'
def hexa(f,s,w,r=84):
    p='M'+'L'.join(f'{96+r*math.cos(math.radians(60*i)):.1f} {96+r*math.sin(math.radians(60*i)):.1f}' for i in range(6))+'Z'
    return svg(192,192,f'<path d="{p}" fill="{f}" stroke="{s}" stroke-width="{w}" stroke-linejoin="round"/>')
def boton(c,on):
    d=''.join(f'<path d="M256 36V60" stroke="{c["h"]}" stroke-width="13" opacity=".8" transform="rotate({i*15} 256 256)"/>' for i in range(24)) if on else f'<circle cx="256" cy="256" r="208" fill="none" stroke="{c["h"]}" stroke-width="4" opacity=".5"/>'
    return svg(512,512,f'<g transform="translate(256 256) scale(.8) translate(-256 -256)"><circle cx="256" cy="256" r="236" fill="none" stroke="{c["m"]}" stroke-width="14" filter="url(#g)" opacity=".7"/><circle cx="256" cy="256" r="234" fill="{c["b"]}" stroke="{c["m"]}" stroke-width="10"/>{d}</g>')
def panel(c,w=984,h=196,k=48):
    return svg(w,h,f'<path d="M{k} 5H{w-5}V{h-k}L{w-k} {h-5}H5V{k}Z" fill="{c["b"]}" stroke="{c["m"]}" stroke-width="8"/><rect x="36" y="{h//2-34}" width="14" height="68" fill="{c["m"]}"/>')
def mano(c): return svg(308,244,f'<path d="M4 4H304V204L268 240H4Z" fill="{c["b"]}" stroke="{c["m"]}" stroke-width="8"/>')
anillo=svg(512,512,'<circle cx="256" cy="256" r="176" fill="none" stroke="#FFFFFF" stroke-width="10"/>')
F=dict(turno_progreso=anillo,memoria_tu=hexa(Y['b'],Y['m'],10),memoria_rival=hexa(O['b'],O['m'],10),memoria_cero=hexa('#0E2A33','#F2FFFC',12,88),turno_tu=boton(Y,1),turno_rival=boton(O,0),nombre_tu=panel(Y),nombre_rival=panel(O),mano_tu=mano(Y),mano_rival=mano(O))
for n,s in F.items(): open(f'svg/{n}.svg','w').write(s)
