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
    l=len(y_pred)
    sd=tf.math.squared_difference(y_pred,y_true)
    loss_row = tf.math.reduce_sum(sd, axis=1)
    loss = tf.math.reduce_sum(loss_row, axis=0)

    return loss

def custom_accuracy(y_true,y_pred):
    count=0
    l=len(y_pred)
    sd=tf.math.squared_difference(y_pred,y_true)
    rs = tf.math.reduce_sum(sd, axis=1)
    for i in range(l):
        if rs[i]<=0.005:
            count+=1
    acc=count/l
    return acc
 

if __name__ == '__main__':
    predict=False
    if predict:
        model=keras.models.load_model('./model/inverse_composition_model_cnn.h5')
        model.summary()
        
        r,g,b=(int(x) for x in input('R G B:').split())
        r/=255
        g/=255
        b/=255
        rgb=np.array([[[[r,g,b]]]])
        result=model.predict(rgb)
        display_result(result)
        sys.exit()
    SEED=1
    datasets=Datasets.Composition_Data()
    (train,test)=train_test_split(datasets.load_data('./data/compositions_dataset.csv'),test_size=0.2,random_state=SEED)
    train.fillna(0)
    test.fillna(0)
    x_train = train.iloc[:, [0,1,2]]
    y_train = train.iloc[:, [3,4,5,6,7,8,9,10,11,12]]

    x_test = train.iloc[:, [0,1,2]]
    y_test = train.iloc[:, [3,4,5,6,7,8,9,10,11,12]]
 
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
    optimizer = Adam(lr=0.001, beta_1=0.9, beta_2=0.999)
    model.compile(loss="mean_squared_error", optimizer=optimizer,metrics=[custom_loss,custom_accuracy],)

    batch_size = 64
    epochs = 100 # 学習回数

    history = model.fit(x_train, y_train,
                                    batch_size=batch_size, # バッチサイズ
                                    epochs=epochs,     # エポック数
                                    verbose=1#, # 学習過程を表示する1, しない0
                                    )
    #model.save('./model/inverse_composition_model_cnn.h5')
    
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
        loss1 = history.history[metric]
        #val_loss1 = history.history[vaccuracy]
        epochs1 = len(loss1)

        # グラフ設定
        loss_graph1.plot(range(epochs), loss1, marker='.', label=metric)
        #loss_graph1.plot(range(epochs), val_loss1, marker='.', label=vaccuracy)
        loss_graph1.set_title(title, size = 24)
        loss_graph1.legend(loc='best')
        loss_graph1.grid()
        loss_graph1.set_xlabel("epochs", size = 12, color = "r")
        loss_graph1.set_ylabel("loss", size = 12, color = "r")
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
        loss_graph1 = fig.add_subplot(1, 1, i)

        # x,yに要素追加
        loss1 = history.history[accuracy]
        #val_loss1 = history.history[vaccuracy]
        epochs1 = len(loss1)

        # グラフ設定
        loss_graph1.plot(range(epochs), loss1, marker='.', label=accuracy)
        #loss_graph1.plot(range(epochs), val_loss1, marker='.', label=vaccuracy)
        loss_graph1.set_title(title, size = 10)
        loss_graph1.legend(loc='best')
        loss_graph1.grid()
        loss_graph1.set_xlabel("epochs", size = 8, color = "r")
        loss_graph1.set_ylabel("accuracy", size = 8, color = "r")
    fig.show()
    plt.waitforbuttonpress()
    exit()
    # モデルの構築
    # inputの数:R,G,B
    inputs = Input(shape=(3,))

    # 学習回数
    epochs = 100
    batch_size = 64

    # ノード数
    node = 128

    x1 = Dense(node, activation='relu')(inputs)
    x2 = Dense(node, activation='relu')(x1)
    x3 = Dense(node, activation='relu')(x2)


    x4 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output1 = Dense(1, name='output1')(x4)

    x5 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output2 = Dense(1, name='output2')(x5)

    x6 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output3 = Dense(1, name='output3')(x6)

    x7 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output4 = Dense(1, name='output4')(x7)

    x8 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output5 = Dense(1, name='output5')(x8)

    x9 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output6 = Dense(1, name='output6')(x9)

    x10 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output7 = Dense(1, name='output7')(x10)

    x11 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output8 = Dense(1, name='output8')(x11)

    x12 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output9 = Dense(1, name='output9')(x12)

    x13 = Dense(node, activation='relu')(x3) # アウトプット直前の層
    output10 = Dense(1, name='output10')(x13)

    model = Model(inputs=inputs, outputs=[output1, output2,output3,output4,output5,output6,output7,output8,output9,output10])

    
    #optimizer=tf.keras.optimizers.RMSprop()
    model.compile(
        optimizer=optimizer,
        loss=['mse', 'mse','mse', 'mse','mse', 'mse','mse', 'mse','mse', 'mse']
    )

    # 学習オプション
    history = model.fit(x_train, 
                        {"output1":y_train.iloc[:, [0]], "output2":y_train.iloc[:, [1]],"output3":y_train.iloc[:, [2]],"output4":y_train.iloc[:, [3]],"output5":y_train.iloc[:, [4]],"output6":y_train.iloc[:, [5]], "output7":y_train.iloc[:, [6]],"output8":y_train.iloc[:, [7]],"output9":y_train.iloc[:, [8]],"output10":y_train.iloc[:, [9]]}, 
                        epochs=epochs, 
                        batch_size=batch_size, 
                        validation_data=(x_test, {"output1":y_test.iloc[:, [0]], "output2":y_test.iloc[:, [1]],"output3":y_test.iloc[:, [2]],"output4":y_test.iloc[:, [3]],"output5":y_test.iloc[:, [4]],"output6":y_test.iloc[:, [5]], "output7":y_test.iloc[:, [6]],"output8":y_test.iloc[:, [7]],"output9":y_test.iloc[:, [8]],"output10":y_test.iloc[:, [9]]})
    )

    # 構築したモデルで予測
    pred1, pred2 ,pred3,pred4, pred5 ,pred6,pred7, pred8 ,pred9,pred10 = model.predict(x_test)

    preds=[pred1, pred2 ,pred3,pred4, pred5 ,pred6,pred7, pred8 ,pred9,pred10]
    # Figureを追加
    fig = plt.figure(figsize = (15, 10))

    for i in range(1):
        i=i+1
        n=str(i)
        # n = input('Enter display output_num : ')
        # if n=='p':
        #     break

        o_loss='output'+n+'_loss'
        vo_loss='val_'+o_loss
        title='Loss_Output'+n
        # Output1 ====================================================================
        # 1×2 の1枚目に描画する(2,5,i)
        loss_graph1 = fig.add_subplot(1, 1, i)

        # x,yに要素追加
        loss1 = history.history[o_loss]
        val_loss1 = history.history[vo_loss]
        epochs1 = len(loss1)

        # グラフ設定
        loss_graph1.plot(range(epochs), loss1, marker='.', label='loss')
        loss_graph1.plot(range(epochs), val_loss1, marker='.', label='val_loss')
        loss_graph1.set_title(title, size = 10)
        loss_graph1.legend(loc='best')
        loss_graph1.grid()
        loss_graph1.set_xlabel("epochs", size = 8, color = "r")
        loss_graph1.set_ylabel("loss", size = 8, color = "r")
    fig.show()
    plt.waitforbuttonpress()
    #model.save('./model/inverse_composition_model.h5')
    for i in range(10):
        n=str(i+1)
        yy1 = fig.add_subplot(2, 5, (i+1))

        yy1.scatter(y_test.iloc[:, i], preds[i], c='blue', alpha=0.8)
        # グラフ設定
        yy1.set_title("observed_predicted"+n, size = 10)
        yy1.grid()
        yy1.set_xlabel("observed_data", size = 8, color = "r")
        yy1.set_ylabel("predicted_data", size = 8, color = "r")
    fig.show()
    plt.waitforbuttonpress()
    
    # 事前にRotationImage()でデータセットを作成していれば, 実際にx_train, x_testは渡す必要はない
    
    # x_train, y_train = datasets.load_data('./data/compositions_dataset.csv',
    #                                             #x_train,    # pklファイルがあれば[],としても可
    #                                             normalize=True)
 
    # x_test, y_test = datasets.load_data('./data/test_dataset.csv',
    #                                           #x_test,    # pklファイルがあれば[],としても可
    #                                           normalize=True)
 
    # x_train, x_test = x_train.reshape((len(x_train), 28, 28, 1)), x_test.reshape((len(x_test), 28, 28, 1)) #need
 
    # # モデルのコンパイルと学習
    # # tensorflow2.xではloss=tf.keras.losses.Huber(delta=3.0)が使用できる
    # model.compile(optimizer='Adam',
    #               loss=get_huber_loss_fn(delta=3.0),
    #               metrics=['mean_absolute_error'])
 
    # result = model.fit(x_train, y_train, batch_size=1024, epochs=100,
    #                    validation_split=0.2,
    #                    callbacks=[EarlyStopping(monitor='val_loss', patience=5)],
    #                    verbose=1)
 
    # model.save('./model/inverse_composition_model.h5')
 
    # score = model.evaluate(x_test, y_test, verbose=0)
    # print("Test loss: ", score[0])
    # print("Test mae: ", score[1])
 
    # y_pred_train = np.ravel(model.predict(x_train))
    # y_pred_test = np.ravel(model.predict(x_test))
    # print('accuracy(less than ±5 degrees)')
    # print(acc(y_train, y_pred_train))
    # print(acc(y_test, y_pred_test))
    # # lossとMAEの推移をプロット
    # plot_history(result)