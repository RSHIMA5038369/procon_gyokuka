import itertools
import numpy as np
import matplotlib.pyplot as plt
import colour 
from colour.plotting import *

# #RGBを0.0~0.1の間隔で分割し、組み合わせを列挙
# line = np.linspace(0.0, 1.0, 15, endpoint=True)
# rgb = np.array(list(itertools.product(line,line,line)), dtype=np.float16)

# #sRGBからXYZへ変換
# XYZ = colour.sRGB_to_XYZ(rgb)

# #XYZからxyへ変換
# xy = colour.XYZ_to_xy(XYZ)

plot_chromaticity_diagram_CIE1931(bounding_box=(-0.1, 0.9, -0.1, 0.9), standalone=False)

plot_shape='*'
m_size=10
#sRGB領域へプロット
plt.plot(0.67, 0.3, plot_shape, markersize=m_size, label="R")
plt.plot(0.24, 0.57, plot_shape, markersize=m_size, label="G")
plt.plot(0.22, 0.19, plot_shape, markersize=m_size, label="B")
plt.plot(0.52, 0.42, plot_shape, markersize=m_size, label="Y")
plt.legend() 

plt.show()
# display(standalone=True)