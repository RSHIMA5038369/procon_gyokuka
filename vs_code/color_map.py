import itertools
import numpy as np
import matplotlib.pyplot as plt
import matplotlib.patches as patches
import colour 
from colour.plotting import *

# #RGBを0.0~0.1の間隔で分割し、組み合わせを列挙
# line = np.linspace(0.0, 1.0, 15, endpoint=True)
# rgb = np.array(list(itertools.product(line,line,line)), dtype=np.float16)

# #sRGBからXYZへ変換
# XYZ = colour.sRGB_to_XYZ(rgb)

# #XYZからxyへ変換
# xy = colour.XYZ_to_xy(XYZ)
spotx=[[0.52,0.67],[0.67,0.22],[0.22,0.24],[0.24,0.52],[0.24,0.67],[0.22,0.52]]
spoty=[[0.42,0.3],[0.3,0.19],[0.19,0.57],[0.57,0.42],[0.57,0.3],[0.19,0.42]]#最後二つは対角線

face_xy1 = [(0.52,0.42), (0.67, 0.3), (0.22, 0.19), (0.24, 0.57)]#Y,R,B,G
face_xy2 = [(0.52,0.42), (0.67, 0.3), (0.22, 0.19), (0.24, 0.57)]#Y,R,B,G
xy_dict={'R':(0.67, 0.3),'Y':(0.52,0.42),'G':(0.24, 0.57),'B':(0.22, 0.19)}
sRGB_xy=[(0.64,0.33),(0.3,0.6),(0.15,0.06)]
sRGB_x=[]
sRGB_y=[]
for i in range(len(sRGB_xy)+1):
    sRGB_x.append(sRGB_xy[i%len(sRGB_xy)][0])
    sRGB_y.append(sRGB_xy[i%len(sRGB_xy)][1])
marker_dic = {
    #".":"point marker",
    #",":"pixel marker",
    "o":"circle marker",
    #"v":"triangle_down marker",
    #"^":"triangle_up marker",
    "<":"triangle_left marker",
    ">":"triangle_right marker",
    "1":"tri_down marker",
    "2":"tri_up marker",
    "3":"tri_left marker",
    "4":"tri_right marker",
    "s":"square marker",
    "p":"pentagon marker",
    #"*":"star marker",
    "h":"hexagon1 marker",
    "H":"hexagon2 marker",
    "+":"plus marker",
    "x":"x marker",
    "D":"diamond marker",
    "d":"thin_diamond marker",
    "|":"vline marker",
    "_":"hline marker"
    }
markers=[]
mark_num=0
for m in marker_dic.keys():
    markers.append(m)
print(markers)


def XYZ2sRGB(X,Y,Z):
    R= 3.241*X - 1.5374*Y - 0.4986*Z
    G = -0.9692 * X +1.876 * Y + 0.0416 * Z
    B = 0.0556 * X - 0.204 * Y + 1.0507 * Z
    if R<=0.0031308:
        R*=12.92
    else:
        R=1.055*pow(R,1/2.4)-0.055
    if G<=0.0031308:
        G*=12.92
    else:
        G=1.055*pow(G,1/2.4)-0.055
    if B<=0.0031308:
        B*=12.92
    else:
        B=1.055*pow(B,1/2.4)-0.055
    R=max(0,R)
    R=min(1,R)
    G=max(0,G)
    G=min(1,G)
    B=max(0,B)
    B=min(1,B)
    R*=255
    G*=255
    B*=255
    return (R,G,B)

def calc_xy2RGB(x,y):
    XYZ=colour.xy_to_XYZ([x,y])
    RGB=XYZ2sRGB(XYZ[0],XYZ[1],XYZ[2])
    return RGB
    

if __name__=='__main__':
    fig, ax = plot_chromaticity_diagram_CIE1931(bounding_box=(-0.1, 0.9, -0.1, 0.9), standalone=False)

    draw_line=False
    draw_face=False
    draw_point=True
    draw_center_point=True
    draw_sRGB=False
    plot_shape='*'
    m_size=10
    #sRGB領域へプロット
    if draw_point:
        ax.plot(0.67, 0.3, plot_shape, markersize=m_size, label="R",color='k')
        ax.plot(0.24, 0.57, '.', markersize=m_size, label="G",color='k')
        ax.plot(0.22, 0.19, '^', markersize=m_size, label="B",color='k')
        ax.plot(0.52, 0.42, 'v', markersize=m_size, label="Y",color='k')
    if draw_center_point:
        ax.plot((xy_dict['R'][0]+xy_dict['Y'][0])/2, (xy_dict['R'][1]+xy_dict['Y'][1])/2, markers[mark_num], markersize=m_size, label="R:Y",color='k')
        mark_num+=1
        ax.plot((xy_dict['R'][0]+xy_dict['B'][0])/2, (xy_dict['R'][1]+xy_dict['B'][1])/2, markers[mark_num], markersize=m_size, label="R:B",color='k')
        mark_num+=1
        ax.plot((xy_dict['G'][0]+xy_dict['Y'][0])/2, (xy_dict['G'][1]+xy_dict['Y'][1])/2, markers[mark_num], markersize=m_size, label="G:Y",color='k')
        mark_num+=1
        ax.plot((xy_dict['G'][0]+xy_dict['B'][0])/2, (xy_dict['G'][1]+xy_dict['B'][1])/2, markers[mark_num], markersize=m_size, label="G:B",color='k')
        mark_num+=1
        ax.plot(0.38,0.49, markers[mark_num], markersize=m_size, label="RGB(173,196,70)",color='k')
        mark_num+=1
    if draw_sRGB:
        ax.plot(0.64,0.33, markers[mark_num], markersize=m_size, label="sR",color='k')
        mark_num+=1
        ax.plot(0.3,0.6, markers[mark_num], markersize=m_size, label="sG",color='k')
        mark_num+=1
        ax.plot(0.15,0.06, markers[mark_num], markersize=m_size, label="sB",color='k')
    mark_num=0
    if draw_face:
        face = patches.Polygon( face_xy1, facecolor="skyblue", edgecolor="black",alpha=0.5)
        ax.add_patch(face)
        face = patches.Polygon( face_xy2, facecolor="skyblue", edgecolor="black",alpha=0.5)
        ax.add_patch(face)
    if draw_line:
        for i in range(len(spotx)):
            ax.plot(spotx[i],spoty[i],color='k')
    if draw_sRGB:
        ax.plot(sRGB_x,sRGB_y,color='k')

    RGB=calc_xy2RGB(0.67,0.3)
    print(RGB)
    RGB=calc_xy2RGB((xy_dict['R'][0]+xy_dict['Y'][0])/2, (xy_dict['R'][1]+xy_dict['Y'][1])/2)
    print(RGB)
    RGB=calc_xy2RGB((xy_dict['G'][0]+xy_dict['Y'][0])/2, (xy_dict['G'][1]+xy_dict['Y'][1])/2)
    print(RGB)
    RGB=calc_xy2RGB((xy_dict['R'][0]+xy_dict['B'][0])/2, (xy_dict['R'][1]+xy_dict['B'][1])/2)
    print(RGB)
    RGB=calc_xy2RGB((xy_dict['G'][0]+xy_dict['B'][0])/2, (xy_dict['G'][1]+xy_dict['B'][1])/2)
    print(RGB)
    
    plt.legend() 
    plt.show()
    # display(standalone=True)

