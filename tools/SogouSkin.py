"""Build the four Windows Sogou Pinyin layouts. Input art is exported by the pet renderer."""
from configparser import ConfigParser
from io import BytesIO
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED, ZipInfo
from math import cos, sin, pi
import os
import re
import sys
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageOps

ROOT = Path(__file__).resolve().parents[1]
ART = ROOT / 'obj'
FONTS = Path(os.environ['WINDIR']) / 'Fonts'
SCALE = 4
RED, WINE, INK, GOLD = '#AA3844', '#722738', '#46202C', '#E9AC66'
PAPER = '#FFF8EA'
SIZES = {'h1': (238, 108), 'v1': (238, 163), 'h2': (238, 108), 'v2': (238, 144), 'py': (102, 46)}
# Horizontal and vertical slices always exclude the figure, which is fixed to the lower right.
FIXED = {'h1': (50, 136, 1, 105), 'h2': (50, 136, 1, 105),
         'v1': (50, 136, 34, 110), 'v2': (50, 136, 28, 110), 'py': (39, 30, 20, 21)}


def fnt(size, bold=False):
    font = FONTS / ('msyhbd.ttc' if bold else 'msyh.ttc')
    return ImageFont.truetype(str(font), round(size * SCALE))


def points(values):
    return tuple(round(v*SCALE) for v in values)


class Art:
    def __init__(self, w, h, bg=None):
        self.im = Image.new('RGBA', points((w, h)), bg)
        self.pen = ImageDraw.Draw(self.im)

    def box(self, x1, y1, x2, y2, r, fill, stroke=None, width=1):
        self.pen.rounded_rectangle(points((x1,y1,x2,y2)), r*SCALE, fill, stroke, round(width*SCALE))

    def line(self, coords, fill, width=1):
        self.pen.line(points(coords), fill, max(1,round(width*SCALE)), joint='curve')

    def poly(self, coords, fill, stroke=None, width=1):
        self.pen.polygon(points(coords), fill)
        if stroke:
            self.line(coords+coords[:2], stroke, width)

    def dot(self, x, y, radius, fill, stroke=None, width=1):
        self.pen.ellipse(points((x-radius,y-radius,x+radius,y+radius)), fill, stroke, round(width*SCALE))

    def star(self, x, y, r, color=GOLD, edge=None):
        a = []
        for i in range(8):
            length = r*(.30 if i%2 else 1)
            a.extend([x+cos(i*pi/4)*length*.8, y+sin(i*pi/4)*length])
        self.poly(a, color, edge, .65)

    def label(self, x, y, msg, size, color=INK, bold=False, anchor='lm'):
        self.pen.text(points((x,y)), msg, color, fnt(size,bold), anchor=anchor)

    def done(self):
        return self.im.resize(tuple(i//SCALE for i in self.im.size), Image.Resampling.LANCZOS)


def sword(a, x, y):
    # The miniature silver claymore is also the skin's status-bar emblem.
    a.dot(x,y,12, WINE, INK, .9)
    a.dot(x,y,10.6,'#8E3243','#FFD48F',.9)
    for dx,dy in ((-6,4),(5,-5),(-5,-7)):
        a.star(x+dx,y+dy,1.7,'#FADD99')
    a.line([x,y-12,x,y-4], INK, 4.2)
    a.line([x,y-12,x,y-4], '#E9AC66', 2)
    a.dot(x,y-12,2.3, '#FFF2BB', INK, .8)
    a.poly([x-2.7,y-3,x+2.7,y-3,x+2.5,y+8,x,y+13,x-2.5,y+8], '#FFF6CD', INK, .95)
    a.poly([x,y-2,x+1.9,y-2,x+1.8,y+8,x,y+11], '#BEB2A3')
    a.poly([x-7,y-5,x-5,y-2.5,x,y-5,x+5,y-2.5,x+7,y-5,x+6,y,x,y-2,x-6,y],
           '#FFCD83', INK, .9)
    a.dot(x,y-3,2.3, '#FCAB62', INK, .8)
    a.dot(x,y-3,1.35, '#BA2944')
    a.dot(x-.35,y-3.7,.53,'#FFFDDC')


def load_hero(stem):
    src = ART / (stem+'.png')
    pic = Image.open(src).convert('RGBA')
    pic = pic.crop(pic.getchannel('A').getbbox())
    return ImageOps.contain(pic, points((84,98)), Image.Resampling.LANCZOS)


def panel(kind):
    w,h = SIZES[kind]
    a = Art(w,h)
    compact, vertical = kind == 'py', kind.startswith('v')
    top = 2 if compact else 4 if vertical else 17 if kind == 'h1' else 26
    bottom = h-(4 if compact else 10 if vertical else 15 if kind=='h1' else 24)
    mid = (top+bottom)/2
    right = w-2 if compact else w-23
    # Nest a warm parchment field in an enamel rim with a fine glint inside.
    a.box(2,top+2,right,bottom+2,12,'#491F31')
    a.box(2,top,right,bottom,12,'#913546',INK,1.2)
    a.box(4,top+2,right-2,bottom-2,10,'#FFC480','#FFE4A0',.75)
    a.box(5.3,top+3.3,right-3.3,bottom-3.3,9,PAPER,'#AF5449',.8)
    a.line([17,top+5,right-13,top+5], '#FFFCF5',1)
    a.line([16,bottom-5,right-13,bottom-5], '#F3DAC0',1)
    a.line([17,top+1,34,top+1], '#EF9C73', .85)
    sy = top+18 if vertical else mid
    sword(a,20,sy)
    if compact:
        a.star(w-16,mid,5, '#F7BC65','#C47849')
        a.star(w-23,mid-6,2, '#A93A42')
        return a
    if vertical:
        a.line([20,sy+15,20,bottom-19], '#E4B78C',.7)
        a.star(20,bottom-17,4, GOLD, '#B46A4D')
        a.star(20,bottom-29,2.7, '#EDBC84')
        a.star(w-61,top+19,5,GOLD,'#CF8A54')
        a.line([w-73,top+19,w-83,top+19], '#E4B78C',.8)
        a.line([w-49,top+19,w-39,top+19], '#E4B78C',.8)
    else:
        for off in (-1,1):
            a.star(20,sy+off*(16 if kind=='h2' else 23),2.2,GOLD)
    if kind == 'h1':
        a.line([39,55,w-99,55], '#DBB48B',.85)
        a.star(38,55,2.9,'#BB6D54')
        a.star(w-98,55,2.9,'#BB6D54')
    # The spell circle sits behind Chen. All foreground text is supplied by the IME.
    cx,cy = w-51,h-54
    a.dot(cx,cy,43.5,'#FDD8A2','#8B3D44',1)
    a.dot(cx,cy,42,'#8F3848','#FFF0B4',1.15)
    a.dot(cx,cy,38,'#FBDBAD','#F6B25A',.85)
    a.dot(cx,cy,35,'#FBE6BF','#D88B61',.85)
    for n in range(16):
        angle = (n+.5)*pi/8
        x,y = cx+40*cos(angle),cy+40*sin(angle)
        a.star(x,y,3.9 if n%2 else 2,'#FFF1B4')
    for dx,dy,r in [(7,-28,5),(11,-36,2.3),(96,-16,4.9),(89,-42,2.8),(7,15,2.3),(88,31,4)]:
        a.star(w-dx,cy+dy,r,'#FFDB83','#AD5E48')
    a.pen.ellipse(points((cx-21,h-11,cx+21,h-4)), '#BB7756')
    hero = load_hero('wink' if kind in ('v1','h2') else 'figure')
    alpha = hero.getchannel('A').filter(ImageFilter.MaxFilter(9))
    outline = Image.new('RGBA',hero.size,'#FFF2D2')
    outline.putalpha(alpha)
    pos = (cx*SCALE-hero.width//2, (h-5)*SCALE-hero.height)
    assert pos[0]>=SCALE*(w-99) and pos[1]>=SCALE*(h-FIXED[kind][3])
    a.im.alpha_composite(outline,pos)
    a.im.alpha_composite(hero,pos)
    return a


def arrow(left, enabled):
    a = Art(14,16)
    coords = [9,4,5,8,9,12] if left else [5,4,9,8,5,12]
    a.line(coords,WINE if enabled else '#C4A693',2)
    return a


def status_icons():
    out = {}
    bar = Art(112,32)
    bar.box(1,1,111,31,10,PAPER,WINE,1.5)
    bar.box(3,3,109,29,8,None,GOLD,.85)
    out['bar'] = bar
    logo = Art(28,30)
    sword(logo,14,15)
    out['logo'] = logo
    for name,txt in [('cn','中'), ('en','英'), ('a','A'), ('cnp','。，'), ('enp','.,')]:
        a = Art(22,22)
        a.label(11,9,txt,11 if name=='cnp' else 14,WINE,True,'mm')
        out[name]=a
    menu = Art(22,22)
    for y in [6,11,16]:
        menu.line([4,y,18,y],WINE,1.8)
    out['menu'] = menu
    return out


def skin_ini(version):
    # Sogou 16.10 uses COLORREF order, UTF-16LE with BOM, and the spelling "marge".
    def bgr(hex_color):
        return '0x'+bytes.fromhex(hex_color[1:])[::-1].hex()
    out = ['[General]', 'skin_name=谶 · 剑灵', 'skin_version=0.9', 'skin_author=ChenPet',
           'skin_time=2026.12.25', 'skin_info=星际猎手 · 谶   ' + version, '',
           '[Display]', 'font_size=17', 'font_ch=微软雅黑', 'font_en=Arial',
           'pinyin_color='+bgr(WINE), 'zhongwen_first_color='+bgr(RED),
           'zhongwen_color='+bgr(INK), 'comphint_color='+bgr(RED), 'ninehint_color='+bgr(WINE),
           'use_gdip=1', 'aero=0', 'glow=0', 'LargeFontSupport=1']

    def tile(kind, prefix=''):
        l,r,t,b = FIXED[kind]
        assert l+r < SIZES[kind][0] and t+b < SIZES[kind][1]
        out.extend([prefix+'pic='+kind+'.png',prefix+f'layout_horizontal=0,{l},{r}',
                    prefix+f'layout_vertical=0,{t},{b}'])

    for kind in ['h1','v1','h2','v2']:
        out.extend(['', '[Scheme_'+kind.upper()+']'])
        if kind.endswith('1'):
            tile(kind)
            out.extend(['pinyin_marge=29,5,39,136','zhongwen_marge=9,31,39,136'] if kind=='h1'
                       else ['pinyin_marge=13,4,39,136','zhongwen_marge=5,18,39,136'])
            prefix=''
        else:
            tile('py','pinyin_')
            out.append('pinyin_marge=14,15,38,29')
            tile(kind,'zhongwen_')
            out.append('zhongwen_marge='+('45,46,39,136' if kind=='h2' else '16,18,39,136'))
            prefix='cand_'
        for direction, offset in [('up',118),('down',104)]:
            key = prefix+'page'+direction
            out.extend([key+'_display=1',key+f'_align=0,0,0,{offset},0,0,0,0,6,0',
                        key+f'={direction}.png,{direction}_off.png',
                        key+f'_hover={direction}.png,{direction}_off.png',
                        key+f'_down={direction}.png,{direction}_off.png'])
    out.extend(['','[StatusBar]', 'pic=bar.png', 'cn_en_display=1','cn_en_pos=32,5',
                'cn_en=cn.png,en.png,a.png','biaodian_display=1','biaodian_pos=57,5',
                'biaodian=cnp.png,enp.png','menu_display=1','menu_pos=82,5','menu=menu.png',
                'logo_display=1','logo_pos=3,1','logo=logo.png',''])
    return '\r\n'.join(out)


def build(version):
    assets = {kind:panel(kind) for kind in SIZES}
    assets.update(status_icons())
    for left,name in [(True,'up'),(False,'down')]:
        for active in [True,False]:
            assets[name+('' if active else '_off')] = arrow(left,active)
    ini = skin_ini(version)
    sections = ConfigParser()
    sections.read_string(ini)
    expected = {'General', 'Display', 'Scheme_H1', 'Scheme_V1', 'Scheme_H2', 'Scheme_V2', 'StatusBar'}
    if set(sections.sections()) != expected:
        raise ValueError('Missing or unexpected skin.ini sections')
    files = {'skin.ini': b'\xff\xfe'+ini.encode('utf-16-le')}
    for key,canvas in assets.items():
        buf = BytesIO()
        canvas.done().save(buf,format='PNG',optimize=True)
        files[key+'.png'] = buf.getvalue()
    refs = set(re.findall(r'[a-z0-9_]+\.png', ini))
    if refs != set(files) - {'skin.ini'}:
        raise ValueError('Missing or unused skin artwork')
    path = ROOT / 'dist' / f'ChenPet-{version}.ssf'
    with ZipFile(path,'w') as archive:
        for name,data in files.items():
            archive.writestr(ZipInfo(name, (2026,12,25,0,0,0)),data,compress_type=ZIP_DEFLATED)
    with ZipFile(path) as archive:
        for name, data in files.items():
            if archive.read(name) != data:
                raise ValueError(f'Skin verification failed for {name}')
    print('Checked',path,len(files),'files, four candidate layouts')


if __name__=='__main__':
    build(sys.argv[1])
