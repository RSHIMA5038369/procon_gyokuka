import numpy as np
import csv
import random
import itertools

with open('data/ColorMatchingFunctions.csv') as f:
    reader=csv.reader(f)
    cmf=[row for row in reader]
    cmf=np.array(cmf).T
    #print(cmf[1][1:])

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
comb=[
    0,1,2,3
]
c_list=list(itertools.combinations(comb,2))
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
    c_num=random.randint(0,len(c_list)-1)
    m=random.random()
    n=1-m
    X=m*cXY[c_list[c_num][1]][0]+n*cXY[c_list[c_num][0]][0]
    Y=m*cXY[c_list[c_num][1]][1]+n*cXY[c_list[c_num][0]][1]
    comp=m*np.array(compositions[c_list[c_num][0]])+n*np.array(compositions[c_list[c_num][1]])
    Z=1-X-Y
    #print(X,Y)
    print(comp)
    XYZ_To_sRGB(X,Y,Z)

def XYZ_To_CIERGB(X,Y,Z):
    R= 2.3655*X - 0.8971*Y - 0.4683*Z
    G = -0.5151 * X + 1.4264 * Y + 0.0887 * Z
    B = 0.0052 * X - 0.0144 * Y + 1.0089 * Z
    print(X,Y)
    print(R*255,G*255,B*255)

def XYZ_To_sRGB(X,Y,Z):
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

    print(X,Y)
    print(R*255,G*255,B*255)


create_dataset()
if __name__=='main':
    
    print(c_list)
    pass#create_dataset()
