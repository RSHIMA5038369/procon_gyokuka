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
 

composition_name=['過塩素酸カリウム','マグナリウム粉末','ポリ塩化ビニル','塩化ゴム','フェノールレジン','炭酸ストロンチウム','シュウ酸ナトリウム','硝酸バリウム','酸化銅','みじん粉']

def display_result(result):
    # print(result)
    # print(result.shape)
    for i in range(len(composition_name)):
        print(composition_name[i]+' :   '+'{:.3g}'.format(round(result[0][i]*100,3))+'%')
    result=[[42.63,15.33,3.99,5.35,7.33,7.98,0,12.37,0,5]]
    for i in range(len(composition_name)):
        print(composition_name[i]+' :   '+'{:.3g}'.format(round(result[0][i],3))+'%')



def cnn(input_shape,kernel_size=(1,1)):
    model = Sequential()
    model.add(Conv2D(16, kernel_size=kernel_size, activation='relu',
                     input_shape=input_shape))
    model.add(Conv2D(32, kernel_size, activation='relu'))
    model.add(MaxPooling2D(pool_size=(1, 1)))
    model.add(Conv2D(64, kernel_size,activation='relu'))
    model.add(Dropout(0.3))
    model.add(Flatten())
    model.add(Dense(500, activation='relu'))
    model.add(BatchNormalization())
    model.add(Dropout(0.3))
    model.add(Dense(10, activation='softmax'))
    #model.add(Dense(1, activation=custom_softsign))     # カスタム関数を使用
    model.summary()
    return model 

def custom_loss(y_true,y_pred):
    l=y_pred.shape[0]
    # assert False,''+str(y_pred.data())
    l=tf.cast(l, dtype=tf.float32)
    sd=tf.math.squared_difference(y_pred,y_true)#それぞれの火薬の2乗差
    loss_row = tf.math.reduce_sum(sd, axis=1)/10#差の平均
    loss = tf.math.reduce_sum(loss_row, axis=0)#他の比較結果と結合
    loss=loss/l#平均
    return loss

def custom_accuracy(y_true,y_pred):
    count=0
    l=y_pred.shape[0]
    sd=tf.math.squared_difference(y_pred,y_true)#それぞれの火薬の2乗差
    sr=tf.math.sqrt(sd)#割合
    rs = tf.math.reduce_sum(sr, axis=1)/10#heikinn
    #assert False,''+str(rs.shape)
    # for i in range(l):
    #     if rs[i]<=1:
    #         count+=1
    condition_met = tf.cast(rs <= 0.03, tf.float32)#基準より下回っている数を数える
    count = tf.reduce_sum(condition_met)#割合計算
    acc=count/l #割合計算
    return acc
 
def cnn_learn():
    datasetname='./data/compositions_dataset2_10000.csv'
    SEED=1
    datasets=Datasets.Composition_Data()
    (train,test)=train_test_split(datasets.load_data(datasetname),test_size=0.2,random_state=SEED)
    train.fillna(0)
    test.fillna(0)
    #RGBと火薬調合率を分ける
    x_train = train.iloc[:, [0,1,2]]
    y_train = train.iloc[:, [3,4,5,6,7,8,9,10,11,12]]

    x_test = train.iloc[:, [0,1,2]]
    y_test = train.iloc[:, [3,4,5,6,7,8,9,10,11,12]]
 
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

    INPUT_SHAPE = (1,1, 3)  # 入力サイズ
    Kernel_size=(1,1)
    model = cnn(INPUT_SHAPE,Kernel_size)
    optimizer = Adam(learning_rate=0.001, beta_1=0.9, beta_2=0.999)
    model.compile(loss="mean_squared_error", optimizer=optimizer,metrics=[custom_loss,custom_accuracy])

    batch_size = 64
    epochs = 100 # 学習回数

    history_2 = model.fit(x_train, y_train,
                                    batch_size=batch_size, # バッチサイズ
                                    epochs=epochs,     # エポック数
                                    verbose=1,#, # 学習過程を表示する1, しない0
                                    #validation_data=(x_test,y_test)
                                    )
    #model.save('./model/inverse_composition_model_cnn4.h5')
    
    #results=model.score(x_test,y_test)
    results=model.evaluate(x_test,y_test)
    print('結果：',results)

    

    datasetname='./data/compositions_dataset4_10000.csv'
    SEED=1
    datasets=Datasets.Composition_Data()
    (train,test)=train_test_split(datasets.load_data(datasetname),test_size=0.2,random_state=SEED)
    train.fillna(0)
    test.fillna(0)
    #RGBと火薬調合率を分ける
    x_train = train.iloc[:, [0,1,2]]
    y_train = train.iloc[:, [3,4,5,6,7,8,9,10,11,12]]

    x_test = train.iloc[:, [0,1,2]]
    y_test = train.iloc[:, [3,4,5,6,7,8,9,10,11,12]]
 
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

    INPUT_SHAPE = (1,1, 3)  # 入力サイズ
    Kernel_size=(1,1)
    model = cnn(INPUT_SHAPE,Kernel_size)
    optimizer = Adam(learning_rate=0.001, beta_1=0.9, beta_2=0.999)
    model.compile(loss="mean_squared_error", optimizer=optimizer,metrics=[custom_loss,custom_accuracy])

    batch_size = 64
    epochs = 100 # 学習回数

    history_4 = model.fit(x_train, y_train,
                                    batch_size=batch_size, # バッチサイズ
                                    epochs=epochs,     # エポック数
                                    verbose=1,#, # 学習過程を表示する1, しない0
                                    #validation_data=(x_test,y_test)
                                    )
    #model.save('./model/inverse_composition_model_cnn4.h5')
    
    #results=model.score(x_test,y_test)
    results=model.evaluate(x_test,y_test)
    print('結果：',results)

    fig = plt.figure(figsize = (15, 10))
    for i in range(1):
        i=i+1
        n=str(i)
        # n = input('Enter display output_num : ')
        # if n=='p':
        #     break

        metric='custom_loss'
        v_metric='val_'+metric
        title='Loss_Output'
        # Output1 ====================================================================
        # 1×2 の1枚目に描画する(2,5,i)
        loss_graph1 = fig.add_subplot(1, 1, i)

        # x,yに要素追加
        loss1 = history_2.history[metric]
        #val_loss1 = history.history[vaccuracy]
        epochs1 = len(loss1)

        # グラフ設定
        loss_graph1.plot(range(epochs), loss1, marker='.', label='loss_method1')
        #loss_graph1.plot(range(epochs), val_loss1, marker='.', label=vaccuracy)
        loss_graph1.set_title(title, size = 36)
        loss_graph1.legend(loc='best',fontsize=18)
        loss_graph1.grid()
        loss_graph1.set_xlabel("epochs", size = 24, color = "r")
        loss_graph1.set_ylabel("loss", size = 24, color = "r")
        loss_graph1.tick_params(labelsize=15)
        #plt.ylim(0.0,0.01)
        i=i+1
        n=str(i)
        # n = input('Enter display output_num : ')
        # if n=='p':
        #     break

        metric='custom_loss'
        v_metric='val_'+metric
        title='Loss_Output'
        # Output1 ====================================================================
        # 1×2 の1枚目に描画する(2,5,i)
        #loss_graph1 = fig.add_subplot(1, 1, i)

        # x,yに要素追加
        loss1 = history_4.history[metric]
        #val_loss1 = history.history[vaccuracy]
        epochs1 = len(loss1)

        # グラフ設定
        loss_graph1.plot(range(epochs), loss1, marker='.', label='loss_method2')
        #loss_graph1.plot(range(epochs), val_loss1, marker='.', label=vaccuracy)
        loss_graph1.legend(loc='best',fontsize=18)
        loss_graph1.grid()
        loss_graph1.set_xlabel("epochs", size = 24, color = "r")
        loss_graph1.set_ylabel("loss", size = 24, color = "r")
        loss_graph1.tick_params(labelsize=15)
        #plt.ylim(0.0,0.01)
    fig.show()
    plt.waitforbuttonpress()


    fig = plt.figure(figsize = (15, 10))
    for i in range(1):
        i=i+1
        n=str(i)
        # n = input('Enter display output_num : ')
        # if n=='p':
        #     break

        accuracy='custom_accuracy'
        vaccuracy='val_'+accuracy
        title='accuracy'
        # Output1 ====================================================================
        # 1×2 の1枚目に描画する(2,5,i)
        acc_graph = fig.add_subplot(1, 1, i)

        # x,yに要素追加
        loss1 = history_2.history[accuracy]
        #val_loss1 = history.history[vaccuracy]
        epochs1 = len(loss1)

        # グラフ設定
        acc_graph.plot(range(epochs), loss1, marker='.', label='accuracy_method1')
        #acc_graph.plot(range(epochs), val_loss1, marker='.', label=vaccuracy)
        acc_graph.set_title(title, size = 36)
        acc_graph.legend(loc='best',fontsize=18)
        acc_graph.grid()
        acc_graph.set_xlabel("epochs", size = 24, color = "r")
        acc_graph.set_ylabel("accuracy", size = 24, color = "r")
        acc_graph.tick_params(labelsize=15)
        #plt.ylim(0.05,1.0)
        i=i+1
        n=str(i)

        accuracy='custom_accuracy'
        vaccuracy='val_'+accuracy
        title='accuracy'
        # Output1 ====================================================================
        # 1×2 の1枚目に描画する(2,5,i)
        #acc_graph = fig.add_subplot(1, 1, i)

        # x,yに要素追加
        loss1 = history_4.history[accuracy]
        #val_loss1 = history.history[vaccuracy]
        epochs1 = len(loss1)

        # グラフ設定
        acc_graph.plot(range(epochs), loss1, marker='.', label='accuracy_method2')
        #acc_graph.plot(range(epochs), val_loss1, marker='.', label=vaccuracy)
        acc_graph.legend(loc='best',fontsize=18)
        acc_graph.grid()
        acc_graph.set_xlabel("epochs", size = 24, color = "r")
        acc_graph.set_ylabel("accuracy", size = 24, color = "r")
        acc_graph.tick_params(labelsize=15)
        #plt.ylim(0.05,1.0)
    fig.show()
    plt.waitforbuttonpress()

def predict_ratio():
    model=keras.models.load_model('./model/inverse_composition_model_cnn2.h5')
    model2=keras.models.load_model('./model/inverse_composition_model_cnn4.h5')
    #model.summary()
    
    r,g,b=(int(x) for x in input('R G B:').split())
    r/=255
    g/=255
    b/=255
    rgb=np.array([[[[r,g,b]]]])
    result=model.predict(rgb)
    result2=model2.predict(rgb)
    display_result(result)
    display_result(result2)


if __name__ == '__main__':
    predict=False
    if predict:
        predict_ratio()
    else:
        cnn_learn()
    