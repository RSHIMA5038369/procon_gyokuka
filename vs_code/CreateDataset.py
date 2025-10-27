import numpy as np
import csv
import random
import itertools
import os
import pickle
import pandas as pd
import io
import tensorflow as tf
from sklearn.model_selection import train_test_split
import numpy as np
import matplotlib.pyplot as plt
import colour 
from colour.plotting import *
from colour.models import RGB_COLOURSPACE_sRGB
import datetime

# with open('data/ColorMatchingFunctions.csv') as f:
#             reader=csv.reader(f)
#             cmf=[row for row in reader]
#             cmf=np.array(cmf).T

class Composition_Data:
    """
    データセットを作成する
    """
    c_spectrums={
    "Na":690,
    }
    X,Y,Z=0,0,0
    R,G,B=0,0,0
    Spectrum=[]
    k=600
    cXY=[
        [0.68,0.3],#R_0
        [0.53,0.42],#Y_1
        [0.23,0.58],#G_2
        [0.22,0.2]#B_3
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

    csv_list=[
        ["R","G","B","KClO4","Mg","PVC","CR","FR","SrCO3","(COONa)2","Ba(NO3)2","CuCl","mPowder"],
        [255,0,0,54,15,6,0,8,12,0,0,0,5],
        [255,138,0,50,15,0,0,15,0,15,0,0,5],
        [0,231,94,20,16,0,16,6,0,0,37,0,5],
        [100,114,203,63,0,12,0,8,0,0,0,12,5]
    ]

    def __init__(self):
        pass

    #
    def load_data(self, save_file, normalize=False):

        # save_fileがなければデータセットを作成, あればデータを読み込む
        if not os.path.exists(save_file):
            self.create_dataset2(save_file, data)
        else:
            print('*** The file exists. ***')
            with open(save_file,'rb') as f:
                return pd.read_csv(f)
            # with open(save_file, 'rb') as f:
            #     self.dataset = pickle.load(f)
 
        if normalize:
            # float32に変換して0~1の間になるよう正規化
            self.dataset['img'] = self.dataset['img'].astype(np.float32) / 255
 
        # if not flatten:
        #     h = w = int(np.sqrt(self.dataset['img'].shape[1]))
        #     self.dataset['img'] = self.dataset['img'].reshape(-1, 1, h, w)
 
        return self.dataset['img'], self.dataset['label']

    def calc_spectrum(self,Spectrum):
        global k
        for i in range(390):
            X += Spectrum[i] * self.cmf[1][i+1]
            Y += Spectrum[i] * self.cmf[2][i+1]
            Z += Spectrum[i] * self.cmf[3][i+1]
        X*=k
        Y*=k
        Z*=k


    def XYZ_To_CIERGB(self,X,Y,Z):
        R= 2.3655*X - 0.8971*Y - 0.4683*Z
        G = -0.5151 * X + 1.4264 * Y + 0.0887 * Z
        B = 0.0052 * X - 0.0144 * Y + 1.0089 * Z

    def XYZ_To_sRGB(self,X,Y,Z):
        self.R= 3.241*X - 1.5374*Y - 0.4986*Z
        self.G = -0.9692 * X +1.876 * Y + 0.0416 * Z
        self.B = 0.0556 * X - 0.204 * Y + 1.0507 * Z
        if self.R<=0.0031308:
            self.R*=12.92
        else:
            self.R=1.055*pow(self.R,1/2.4)-0.055
        if self.G<=0.0031308:
            self.G*=12.92
        else:
            self.G=1.055*pow(self.G,1/2.4)-0.055
        if self.B<=0.0031308:
            self.B*=12.92
        else:
            self.B=1.055*pow(self.B,1/2.4)-0.055
        self.R=max(0,self.R)
        self.R=min(1,self.R)
        self.G=max(0,self.G)
        self.G=min(1,self.G)
        self.B=max(0,self.B)
        self.B=min(1,self.B)
        self.R*=255
        self.G*=255
        self.B*=255

    def create_dataset2(self,savefile,data,data_num=10000):
        plot_shape='*'
        m_size=10
        plot_chromaticity_diagram_CIE1931(bounding_box=(-0.1, 0.9, -0.1, 0.9), standalone=False)
        plt.plot(0.67, 0.3, plot_shape, markersize=m_size, label="R",color='k')
        plt.plot(0.24, 0.57, '.', markersize=m_size, label="G",color='k')
        plt.plot(0.22, 0.19, '^', markersize=m_size, label="B",color='k')
        plt.plot(0.52, 0.42, 'v', markersize=m_size, label="Y",color='k')
        illuminant = np.array([0.34570, 0.35850])
        while len(self.csv_list)<=data_num:
            c_num=random.randint(0,len(self.c_list)-1)
            m=random.random()
            n=1-m
            x=m*self.cXY[self.c_list[c_num][1]][0]+n*self.cXY[self.c_list[c_num][0]][0]
            y=m*self.cXY[self.c_list[c_num][1]][1]+n*self.cXY[self.c_list[c_num][0]][1]
            comp=m*np.array(self.compositions[self.c_list[c_num][0]])+n*np.array(self.compositions[self.c_list[c_num][1]])
            
            XYZ=colour.xy_to_XYZ([x,y])
            self.XYZ_To_sRGB(XYZ[0],XYZ[1],XYZ[2])
            #RGB=colour.XYZ_to_RGB(XYZ, RGB_COLOURSPACE_sRGB, illuminant, "Bradford")
            #print(R,G,B)
            if 0<=self.R<=255 and 0<=self.G<=255 and 0<=self.B<=255:
                for i in range(len(comp)):
                    comp[i]=round(comp[i],4)
                self.R=round(self.R,4)
                self.G=round(self.G,4)
                self.B=round(self.B,4)
                plt.plot(x, y, plot_shape, markersize=m_size, label="R",color=(self.R/255,self.G/255,self.B/255))
                #print(self.R)
                tmp_list=[self.R,self.G,self.B]
                tmp_list.extend(comp)
                self.csv_list.append(tmp_list)
        plt.show()
        #print(self.csv_list[0:10][0])
        f = open(savefile, 'w', newline='')
        w = csv.writer(f)
        w.writerows(self.csv_list)
        # self.dataset={"R":np.array(csv_list[]),"G","B","KClO4","Mg","PVC","CR","FR","SrCO3","(COONa)2","Ba(NO3)2","CuCl","mPowder"}
        # with open(savefile, 'wb') as f:
        #     pickle.dump(self.dataset, f)
        print("success")

    def create_dataset4(self,savefile,data,data_num=10000):
        plot_shape='*'
        m_size=1
        plot_chromaticity_diagram_CIE1931(bounding_box=(-0.1, 0.9, -0.1, 0.9), standalone=False)
        plt.plot(0.67, 0.3, plot_shape, markersize=m_size, label="R",color='k')
        plt.plot(0.24, 0.57, '.', markersize=m_size, label="G",color='k')
        plt.plot(0.22, 0.19, '^', markersize=m_size, label="B",color='k')
        plt.plot(0.52, 0.42, 'v', markersize=m_size, label="Y",color='k')
        illuminant = np.array([0.34570, 0.35850])
        while len(self.csv_list)<=data_num:
            c_num1=random.randint(0,len(self.c_list)-1)
            c_num2=random.randint(0,len(self.c_list)-1)
            m1=random.random()
            n1=1-m1
            x1=m1*self.cXY[self.c_list[c_num1][1]][0]+n1*self.cXY[self.c_list[c_num1][0]][0]
            y1=m1*self.cXY[self.c_list[c_num1][1]][1]+n1*self.cXY[self.c_list[c_num1][0]][1]
            comp1=m1*np.array(self.compositions[self.c_list[c_num1][0]])+n1*np.array(self.compositions[self.c_list[c_num1][1]])
            m2=random.random()
            n2=1-m2
            x2=m2*self.cXY[self.c_list[c_num2][1]][0]+n2*self.cXY[self.c_list[c_num2][0]][0]
            y2=m2*self.cXY[self.c_list[c_num2][1]][1]+n2*self.cXY[self.c_list[c_num2][0]][1]
            comp2=m2*np.array(self.compositions[self.c_list[c_num2][0]])+n2*np.array(self.compositions[self.c_list[c_num2][1]])
            m=random.random()
            n=1-m
            x=m*x1+n*x2
            y=m*y1+n*y2
            comp=m*comp1+n*comp2
            
            XYZ=colour.xy_to_XYZ(np.array([x,y]))
            
            # a=[1,1,1]
            # b=colour.sRGB_to_XYZ(a)
            # c=colour.XYZ_to_xy(b)
            # print(c)
            #RGB=colour.XYZ_to_RGB(XYZ, RGB_COLOURSPACE_sRGB, illuminant, "Bradford")
            # RGB=colour.XYZ_to_sRGB(XYZ)
            
            # self.R=RGB[0]*100
            # self.G=RGB[1]*100
            # self.B=RGB[2]*100
            #Z=1-X-Y
            self.XYZ_To_sRGB(XYZ[0],XYZ[1],XYZ[2])
            # print("[x,y]:"+str([x,y]))
            # print("[X,Y,Z]"+str(XYZ))
            # print("[R,G,B]:"+str([self.R,self.G,self.B]))
            
            #print(R,G,B)
            if 0<=self.R<=255 and 0<=self.G<=255 and 0<=self.B<=255:
                for i in range(len(comp)):
                    comp[i]=round(comp[i],4)
                
                #sRGB領域へプロット
                
                
                self.R=round(self.R,4)
                self.G=round(self.G,4)
                self.B=round(self.B,4)
                plt.plot(x, y, plot_shape, markersize=m_size, label="R",color=(self.R/255,self.G/255,self.B/255))
                #print(self.R)
                tmp_list=[self.R,self.G,self.B]
                tmp_list.extend(comp)
                self.csv_list.append(tmp_list)
        plt.show()
        #print(self.csv_list[0:10][0])
        f = open(savefile, 'w', newline='')
        w = csv.writer(f)
        w.writerows(self.csv_list)
        # self.dataset={"R":np.array(csv_list[]),"G","B","KClO4","Mg","PVC","CR","FR","SrCO3","(COONa)2","Ba(NO3)2","CuCl","mPowder"}
        # with open(savefile, 'wb') as f:
        #     pickle.dump(self.dataset, f)
        print("success")
        
    def create_dataset4_diagonal(self,savefile,data,data_num=10000):#RとYで対角線を作ってから
        ###色度図作成###
        plot_shape='*'
        m_size=5
        plot_chromaticity_diagram_CIE1931(bounding_box=(-0.1, 0.9, -0.1, 0.9), show=False)
        plt.plot(0.67, 0.3, plot_shape, markersize=m_size, label="R",color='k')
        plt.plot(0.24, 0.57, '.', markersize=m_size, label="G",color='k')
        plt.plot(0.22, 0.19, '^', markersize=m_size, label="B",color='k')
        plt.plot(0.52, 0.42, 'v', markersize=m_size, label="Y",color='k')
        illuminant = np.array([0.34570, 0.35850])
        ###データセットの作成###
        while len(self.csv_list)<=data_num:
            c_num=random.randint(0,len(self.c_list)-1)
            m=random.random()
            n=1-m
            mat1=1
            mat2=3
            ###Y_1とB_3で混合
            x=m*self.cXY[mat1][0]+n*self.cXY[mat2][0]
            y=m*self.cXY[mat1][1]+n*self.cXY[mat2][1]
            comp=m*np.array(self.compositions[mat1])+n*np.array(self.compositions[mat2])

            comp_mat=2*random.randint(0,1)
            m2=random.random()
            n2=1-m2
            x2=m2*x+n2*self.cXY[comp_mat][0]
            y2=m2*y+n2*self.cXY[comp_mat][1]
            comp2=m2*comp+n2*np.array(self.compositions[comp_mat])
            x=x2
            y=y2
            comp=comp2
            XYZ=colour.xy_to_XYZ([x,y])
            self.XYZ_To_sRGB(XYZ[0],XYZ[1],XYZ[2])
            
            if 0<=self.R<=255 and 0<=self.G<=255 and 0<=self.B<=255:
                for i in range(len(comp)):
                    comp[i]=round(comp[i],4)
                
                #sRGB領域へプロット
                self.R=round(self.R,4)
                self.G=round(self.G,4)
                self.B=round(self.B,4)
                plt.plot(x, y, plot_shape, markersize=m_size, label="R",color=(self.R/255,self.G/255,self.B/255))
                #print(self.R)
                tmp_list=[self.R,self.G,self.B]
                tmp_list.extend(comp)
                self.csv_list.append(tmp_list)
        plt.show()
        f = open(savefile, 'w', newline='')
        w = csv.writer(f)
        w.writerows(self.csv_list)
        print("success")

if __name__=='__main__':
    dt_now = datetime.datetime.now()
    number=1
    data_num=10000
    C_D=Composition_Data()
    data=[]
    if number==0:
        C_D.create_dataset2('data/compositions_dataset2_'+str(data_num)+'_'+dt_now.strftime('%Y%m%d')+'.csv',data,data_num)
    elif number==1:
        C_D.create_dataset4('data/compositions_dataset4_'+str(data_num)+'_'+dt_now.strftime('%Y%m%d')+'.csv',data,data_num)
    elif number==2:
        C_D.create_dataset4_diagonal('data/compositions_dataset4_diagonal_'+str(data_num)+'_'+dt_now.strftime('%Y%m%d')+'.csv',data,data_num)
    
