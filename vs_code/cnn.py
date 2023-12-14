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
 
 
def cnn(input_shape,kernel_size=(3,3)):
    model = Sequential()
    model.add(Conv2D(16, kernel_size=kernel_size, activation='relu',
                     input_shape=input_shape))
    model.add(Conv2D(32, kernel_size, activation='relu'))
    #model.add(MaxPooling2D(pool_size=(2, 2)))
    model.add(Conv2D(64, kernel_size,activation='relu'))
    model.add(Dropout(0.3))
    model.add(Flatten())
    model.add(Dense(500, activation='relu'))
    model.add(BatchNormalization())
    model.add(Dropout(0.3))
    model.add(Dense(10, activation='relu'))
    model.add(Dense(1, activation=custom_softsign))     # カスタム関数を使用
    model.summary()
    return model
 
# 以下3つは出力層で用いるカスタム関数
def custom_sigmoid(x):
    return K.sigmoid(x) * 100
 
def custom_softsign(x):
    return K.softsign(x) * 100
 
def custom_tanh(x):
    return K.tanh(x) * 100
 
def get_huber_loss_fn(**huber_loss_kwargs):
    def custom_huber_loss(y_true, y_pred):
        return tf.losses.huber_loss(y_true, y_pred, **huber_loss_kwargs)
        custom_huber_loss.__name__ = "custom_huber_loss"
    return custom_huber_loss
 
def acc(y_label, y_pred):
    # (ラベル - 予測)の絶対値がnを下回るときを"正解"とする
    return np.mean(np.abs(y_label - y_pred) < 1)
 
def plot_history(hist):
    print(hist.history.keys())
    epochs = hist.epoch
    # loss
    plt.figure(1)
    plt.plot(epochs, hist.history['loss'], label='training loss')
    plt.plot(epochs, hist.history['val_loss'], label='validation loss')
    plt.xlabel('epoch')
    plt.ylabel('loss')
    plt.legend()
 
    # mae
    plt.figure(2)
    plt.plot(epochs, hist.history['mean_absolute_error'], label='training mae')
    plt.plot(epochs, hist.history['val_mean_absolute_error'], label='validation mae')
    plt.xlabel('epoch')
    plt.ylabel('mean absolute error')
    plt.legend()
 
    plt.show()
 
 
if __name__ == '__main__':
    print("Num GPUs Available: ", len(tf.config.list_physical_devices('GPU')))
    INPUT_SHAPE = (1,1, 3)  # 入力サイズ
    Kernel_size=(1,1)
    model = cnn(INPUT_SHAPE,Kernel_size)
 
    datasets=Datasets()
    (train,test)=train_test_split(datasets.load_data('./data/compositions_dataset.csv'),test_size=0.2,shuffle=True)

    # x_train, x_testではcsvファイルの1列目から2列目を，y_train, y_testでは3, 4列目のデータを活用
    x_train = train.iloc[:, [0, 1]]
    y_train = train.iloc[:, [2, 3]]

    x_test = test.iloc[:, [0, 1]]
    y_test = test.iloc[:, [2, 3]]
 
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