import numpy as np
import csv

with open('data/ColorMatchingFunctions.csv') as f:
    reader=csv.reader(f)
    cmf=[row for row in reader]
    cmf=np.array(cmf).T
    print(cmf[1][1:])

c_spectrums={
    "Na",690, #素材のスペクトラム
}
X,Y,Z=0,0,0
R,G,B=0,0,0
Spectrum=[]
k=600
cXY=[
    [0.68,0.3],#R
    [0.53,0.42],#Y
    [0.23,0.58],#G
    [0.22,0.2]#B
]
compositions=[
    [54,15,6,0,8,12,0,0,0,5],#R
    [50,15,0,0,15,0,15,0,0,5],#Y
    [20,16,0,16,6,0,0,37,0,5],#G
    [63,0,12,0,8,0,0,0,12,5]#B
]
def calc_spectrum():
    for i in range(390):
        X += Spectrum[i] * cmf[1][i+1]
        Y += Spectrum[i] * cmf[2][i+1]
        Z += Spectrum[i] * cmf[3][i+1]
    X*=k
    Y*=k
    Z*=k

def create_dataset():
    pass

def XYZ_To_CIERGB():
    R= 2.3655*X - 0.8971*Y - 0.4683*Z
    G = -0.5151 * X + 1.4264 * Y + 0.0887 * Z
    B = 0.0052 * X - 0.0144 * Y + 1.0089 * Z

if __name__=='main':
    pass