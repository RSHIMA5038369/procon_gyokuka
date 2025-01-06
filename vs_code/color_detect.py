import matplotlib.pyplot as plt
import numpy as np
import tensorflow as tf
from tensorflow.keras.models import Sequential
from tensorflow.keras.layers import Conv2D, MaxPooling2D
from tensorflow.keras.layers import Flatten, Dense, Dropout, BatchNormalization
from tensorflow.keras.callbacks import TensorBoard, EarlyStopping
from tensorflow.keras import backend as K
import CreateDataset as Datasets
from sklearn.model_selection import train_test_split
from keras.models import Model
from keras.layers import Input, Dense
from keras.optimizers import Adam
import time
from tensorflow import keras
import sys
from keras.optimizers import RMSprop
import cv2
 



def predict_firework_ratio():
    image_file="botan.png"
    img = cv2.imread(image_file)
    cv2.imshow("botan",img)
    grayscale_img = cv2.imread(image_file,cv2.IMREAD_GRAYSCALE) #カラー画像を白黒画像で読み出しオブジェクトcat_grayscale_imgに代入
    ret2, img_otsu = cv2.threshold(grayscale_img, 0, 255, cv2.THRESH_OTSU)
    cv2.imshow("gray",img_otsu)

    gousei=cv2.bitwise_and(img,img,mask=img_otsu)
    cv2.imshow("gousei",gousei)
    # キーの入力を待つ
    cv2.waitKey(0)
    # ウィンドウを破壊する
    cv2.destroyAllWindows()
    # model=keras.models.load_model('./model/inverse_composition_model_cnn2.h5')
    # model2=keras.models.load_model('./model/inverse_composition_model_cnn4.h5')
    # #model.summary()
    
    # r,g,b=(int(x) for x in input('R G B:').split())
    # r/=255
    # g/=255
    # b/=255
    # rgb=np.array([[[[r,g,b]]]])
    # result=model.predict(rgb)
    


if __name__ == '__main__':
    predict_firework_ratio()
    