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
import os
from keras.optimizers import RMSprop
import datetime
tf.get_logger().setLevel('ERROR')


#datasetnames=['./data/compositions_dataset.csv']
datasetnames=['./data/compositions_dataset2_1000.csv','./data/compositions_dataset2_10000.csv','./data/compositions_dataset4_1000.csv','./data/compositions_dataset4_10000.csv','./data/compositions_dataset4_diagonal_1000.csv','./data/compositions_dataset4_diagonal_10000.csv']#datasets
titlenames=['./data/compositions_dataset2_1000.csv','./data/compositions_dataset2_10000.csv','./data/compositions_dataset4_1000.csv','./data/compositions_dataset4_10000.csv','./data/compositions_dataset4_diagonal_1000.csv','./data/compositions_dataset4_diagonal_10000.csv']#datasets
#labels=['fundation']#labels
labels=['method1_800','method1_8000','method2_800','method2_8000','method3_800','method3_8000']#labels
predict=True
model_save=False
batch_size = 32
epochs = 1000 # 学習回数
composition_name=['過塩素酸カリウム','マグナリウム粉末','ポリ塩化ビニル','塩化ゴム','フェノールレジン','炭酸ストロンチウム','シュウ酸ナトリウム','硝酸バリウム','酸化銅','みじん粉']
file_date='_20251027'

def display_result(result):
    # print(result)
    # print(result.shape)
    for i in range(len(composition_name)):
        print(composition_name[i]+' :   '+'{:.3g}'.format(round(result[0][i]*100,3))+'%')
    # result=[[42.63,15.33,3.99,5.35,7.33,7.98,0,12.37,0,5]]
    # for i in range(len(composition_name)):
    #     print(composition_name[i]+' :   '+'{:.3g}'.format(round(result[0][i],3))+'%')



def cnn(input_shape,kernel_size=(1,1)):
    model = Sequential()
    model.add(Conv2D(16, kernel_size=kernel_size, activation='softmax', #16,32,64,500
                     input_shape=input_shape))
    model.add(Conv2D(32, kernel_size, activation='softmax'))
    model.add(MaxPooling2D(pool_size=(1, 1)))
    model.add(Conv2D(64, kernel_size,activation='softmax'))
    model.add(Dropout(0.3))
    model.add(Flatten())
    model.add(Dense(500, activation='softmax'))
    model.add(BatchNormalization())
    model.add(Dropout(0.3))
    model.add(Dense(10, activation='softmax'))
    #model.add(Dense(1, activation=custom_softsign))     # カスタム関数を使用
    model.summary()
    return model 

def custom_loss(y_true,y_pred):
    # バッチサイズ
    l = tf.cast(tf.shape(y_pred)[0], tf.float32)
    feature_dim = tf.cast(tf.shape(y_pred)[1], tf.float32)
    # 二乗誤差
    sd = tf.math.squared_difference(y_pred, y_true)
    # サンプルごとの平均誤差
    loss_row = tf.reduce_sum(sd, axis=1) / feature_dim
    # バッチ平均
    loss = tf.reduce_sum(loss_row) / l
    return loss
    # l=y_pred.shape[0]
    # try:
    #     l=tf.cast(l, dtype=tf.float32)
    # except:
    #     l=1
    # sd=tf.math.squared_difference(y_pred,y_true)#それぞれの火薬の2乗差
    # loss_row = tf.math.reduce_sum(sd, axis=1)/10#差の平均
    # loss = tf.math.reduce_sum(loss_row, axis=0)#他の比較結果と結合

    # loss=loss/l#平均
    # return loss

def custom_accuracy(y_true,y_pred):
    # tf.print("y_true:", y_true[0])
    # tf.print("y_pred:", y_pred[0])
    # バッチサイズ
    l = tf.cast(tf.shape(y_pred)[0], tf.float32)
    #tf.print("l:", l)
    # 誤差
    sd = tf.math.squared_difference(y_pred, y_true)
    #tf.print("sd:", sd[0])
    sr = tf.sqrt(sd)
    #tf.print("sr:", tf.shape(sr))
    # 特徴量ごとの平均誤差
    rs = tf.reduce_mean(sr, axis=1)
    #tf.print("rs:", tf.shape(rs))
    # 閾値判定
    condition_met = tf.cast(rs <= 0.03, tf.float32)
    #tf.print("condition_met:", condition_met)
    # accuracy
    acc = tf.reduce_sum(condition_met) / l
    #tf.print("acc:", acc)
    return acc
    # count=0
    # l=y_pred.shape[0]
    # l=tf.cast(tf.shape(y_pred)[0], tf.float32)
    # sd=tf.math.squared_difference(y_pred,y_true)#それぞれの火薬の2乗差
    # sr=tf.math.sqrt(sd)#割合
    # rs = tf.math.reduce_mean(sr, axis=1)#average
    # condition_met = tf.cast(rs <= 0.03, tf.float32)#基準より下回っている数を数える
    # count = tf.reduce_sum(condition_met)#割合計算
    # acc=count/l #割合計算
    # return acc


def cnn_learn(): #学習本体
    dt_now = datetime.datetime.now()
    print(dt_now)
    fig_l = plt.figure(figsize = (15, 10))  #loss用グラフ
    fig_a = plt.figure(figsize = (15, 10))  #accuracy用グラフ
    fig_loss = fig_l.add_subplot(1, 1, 1)
    fig_acc=fig_a.add_subplot(1,1,1)
    for i in range(0,len(datasetnames)): #複数のデータセットで学習
        
        datasetname=datasetnames[i]
        title, ext = os.path.splitext(os.path.basename(datasetname))
        savename='./model/'+title+'_'+dt_now.strftime('%Y%m%d')+'.h5'
        datasetname='./data/'+title+file_date+'.csv'
        print(savename)
        print(datasetname)
        SEED=1
        datasets=Datasets.Composition_Data()
        (train,test)=train_test_split(datasets.load_data(datasetname),test_size=0.2,random_state=SEED)
        train.fillna(0)
        test.fillna(0)
        #RGBと火薬調合率を分ける
        x_train = train.iloc[:, [0,1,2]]
        y_train = train.iloc[:, [3,4,5,6,7,8,9,10,11,12]]
        #print(y_train)
        x_test = test.iloc[:, [0,1,2]]
        y_test = test.iloc[:, [3,4,5,6,7,8,9,10,11,12]]
    
        #0-1に正規化
        x_train=x_train/255
        y_train=y_train/100

        x_test=x_test/255
        y_test=y_test/100

        x_train=x_train.to_numpy()
        y_train=y_train.to_numpy()
        x_train=x_train[:,np.newaxis,np.newaxis,:]

        x_test=x_test.to_numpy()
        y_test=y_test.to_numpy()
        x_test=x_test[:,np.newaxis,np.newaxis,:]
        print(x_test.shape)
        print(y_test.shape)
        INPUT_SHAPE = (1,1,3)  # 入力サイズ
        Kernel_size=(1,1)
        model = cnn(INPUT_SHAPE,Kernel_size)
        optimizer = Adam(learning_rate=0.001, beta_1=0.9, beta_2=0.999,epsilon=1e-07)
        #optimizer=keras.optimizers.SGD(learning_rate=0.01, momentum=0.0, decay=0.0, nesterov=False)
        #model.compile(loss="mean_squared_error", optimizer=optimizer,metrics=[custom_loss,custom_accuracy])#
        model.compile(loss="mean_absolute_error", optimizer=optimizer,metrics=[custom_loss,custom_accuracy])#
        #model.compile(loss='mean_squared_error',optimizer='rmsprop',metrics=[custom_loss,custom_accuracy])
        

        history = model.fit(x_train, y_train,
                                        batch_size=batch_size, # バッチサイズ
                                        epochs=epochs,     # エポック数
                                        verbose=1,#, # 学習過程を表示する1, しない0
                                        validation_data=(x_test,y_test)
                                        )
        
        # predict_classes = model.predict_classes(x_train, batch_size=32)
        # true_classes = np.argmax(y_train,1)
        # print(predict_classes)
        # print(true_classes)
        if model_save==True:
            model.save(savename)
            #predict_ratio(r=255,g=0,b=0)
        
        #results=model.score(x_test,y_test)
        results=model.evaluate(x_test,y_test)
        print('結果：',results)
        metric='custom_loss'
        v_metric='val_'+metric
        title='Loss_Output'
        #display_result(model.predict([[[[0,1,165/255]]]]))
        # Output1 ====================================================================
        # 1×2 の1枚目に描画する(2,5,i)

        # x,yに要素追加
        loss = history.history[metric]
        #val_loss1 = history.history[vaccuracy]

        # グラフ設定
        fig_loss.plot(range(epochs), loss, marker='.', label=labels[i])
        #loss_graph1.plot(range(epochs), val_loss1, marker='.', label=vaccuracy)
        #loss_graph1.set_title(title, size = 36)
        fig_loss.legend(loc='best',fontsize=28)
        fig_loss.grid()
        fig_loss.set_xlabel("epochs", size = 28)
        fig_loss.set_ylabel("loss", size = 28)
        fig_loss.tick_params(labelsize=20)
        #loss_graph1.plot(range(epochs), val_loss1, marker='.', label=vaccuracy)
        accuracy='custom_accuracy'
        vaccuracy='val_'+accuracy
        title='accuracy'

        # x,yに要素追加
        acc = history.history[accuracy]
        #val_loss1 = history.history[vaccuracy]

        # グラフ設定
        fig_acc.plot(range(epochs), acc, marker='.', label=labels[i])
        fig_acc.legend(loc='best',fontsize=28)
        fig_acc.grid()
        fig_acc.set_xlabel("epochs", size = 28)
        fig_acc.set_ylabel("accuracy", size = 28)
        fig_acc.tick_params(labelsize=20)
    fig_l.show()
    fig_a.show()
    plt.waitforbuttonpress()

    

def predict_ratio(r=-1,g=-1,b=-1):
    if r==g and g==b and b==-1:
        r,g,b=(float(x) for x in input('R G B:').split())
    #model.summary()
    r/=255
    g/=255
    b/=255
    rgb=np.array([[[[r,g,b]]]])
    for i in range(0,len(titlenames)):
        datasetname=titlenames[i]
        title, ext = os.path.splitext(os.path.basename(datasetname))
        loadname='./model/'+title+file_date+'.h5'
        print(loadname)
        model=keras.models.load_model(loadname, custom_objects={'custom_loss':custom_loss,'custom_accuracy':custom_accuracy})
        
        result=model.predict(rgb)
        display_result(result)
    
    
    


if __name__ == '__main__':
    if predict:
        predict_ratio()
    else:
        cnn_learn()