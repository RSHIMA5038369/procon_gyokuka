using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MakeHanabiColor : MonoBehaviour
{

    readonly string red = "#ff0000"; //赤
    readonly string blue = "#0000ff"; //青
    readonly string green = "#008000"; //緑
    readonly string yellow = "#ffff00"; //黄
    readonly string pink = "#ff00ff"; //ピンク
    readonly string orange = "#ffa500"; //オレンジ

    string chenge_color;

    bool color_chenge_red;
    bool color_chenge_blue;
    bool color_chenge_green;
    bool color_chenge_yellow;
    bool color_chenge_pink;
    bool color_chenge_orange;

    public static class Util {
        public static Color HexToRGB(string hex) {
            if (ColorUtility.TryParseHtmlString(hex, out Color color)) return color;
            else return Color.black;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 現在使用されているマテリアルを取得
        Material mat = this.GetComponent<Renderer>().material;
        //マテリアルの色を変更
        if (color_chenge_red==true) {
            chenge_color = red;
            mat.color = Util.HexToRGB(chenge_color);
        }
        if (color_chenge_blue == true) {
            chenge_color = blue;
            mat.color = Util.HexToRGB(chenge_color);
        }
        if (color_chenge_green == true) {
            chenge_color = green;
            mat.color = Util.HexToRGB(chenge_color);
        }
        if (color_chenge_yellow == true) {
            chenge_color = yellow;
            mat.color = Util.HexToRGB(chenge_color);
        }
        if (color_chenge_pink == true) {
            chenge_color = pink;
            mat.color = Util.HexToRGB(chenge_color);
        }
        if (color_chenge_orange == true) {
            chenge_color = orange;
            mat.color = Util.HexToRGB(chenge_color);
        }
    }

    void ButtonRedDown()
    {
        color_chenge_red = true;
    }
    void ButtonBlueDown() {
        color_chenge_blue = true;
    }
    void ButtonGreenDown() {
        color_chenge_green = true;
    }
    void ButtonYellowDown() {
        color_chenge_yellow = true;
    }
    void ButtonPinkDown() {
        color_chenge_pink = true;
    }
    void ButtonOrangeDown() {
        color_chenge_orange = true;
    }

}
