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

xy = [(0.52,0.42), (0.67, 0.3), (0.22, 0.19), (0.24, 0.57)]
face = patches.Polygon( xy, facecolor="skyblue", edgecolor="black",alpha=0.5)

fig, ax = plot_chromaticity_diagram_CIE1931(bounding_box=(-0.1, 0.9, -0.1, 0.9), standalone=False)

draw_line=True
draw_face=False
plot_shape='*'
m_size=10
#sRGB領域へプロット
ax.plot(0.67, 0.3, plot_shape, markersize=m_size, label="R",color='k')
ax.plot(0.24, 0.57, '.', markersize=m_size, label="G",color='k')
ax.plot(0.22, 0.19, '^', markersize=m_size, label="B",color='k')
ax.plot(0.52, 0.42, 'v', markersize=m_size, label="Y",color='k')
if draw_face:
    ax.add_patch(face)
if draw_line:
    for i in range(len(spotx)):
        ax.plot(spotx[i],spoty[i],color='k')
plt.legend() 

plt.show()
# display(standalone=True)