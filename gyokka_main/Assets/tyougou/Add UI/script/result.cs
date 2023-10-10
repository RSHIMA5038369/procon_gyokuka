using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using XCharts.Runtime;
using System.IO;
using System;

public class result : MonoBehaviour
{
    Measurements ME;
    public GameObject par1, par2, gosa;
    public GameObject point;
    int i = 0;
    int count = 0;
    int subtract = 0;
    float[,] buf = new float[3, 10];
    public string cflag = "";
    int[] red = new int[10] { 54, 15, 6, 0, 8, 12, 0, 0, 0, 5 };
    int[] yellow = new int[10] { 50, 15, 0, 0, 15, 0, 15, 0, 0, 5 };
    int[] blue = new int[10] { 63, 0, 12, 0, 8, 0, 0, 0, 12, 5 };
    int[] green = new int[10] { 20, 16, 0, 16, 6, 0, 0, 37, 0, 5 };
    int[] order = new int[10] { 3, 1, 1, 1, 1, 2, 2, 3, 3, 4 };
    string[] substance_name = new string[10] { "過塩素酸カリウム", "マグナリウム", "ポリ塩化ビニル", "塩化ゴム", "フェノールレジン", "炭酸ストロンチウム", "シュウ酸ナトリウム", "硝酸バリウム", "酸化銅", "みじん粉" };
    bool flag = true;
    public float elapsedTime;
    public GameObject radarchart;
    private static DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0);
    public TimeCount TC;

    [SerializeField]
    public class Composition
    {
        public string[] names;
        public int[] ratio_powders;
    }

    // Start is called before the first frame update
    void OnEnable()
    {
        ME = GameObject.FindWithTag("bouru").GetComponent<Measurements>();
        foreach (int kayaku in ME.kayakuamount)
            Debug.Log("kayaku" + kayaku);


        StartCoroutine(DelayCoroutine());


    }

    // Update is called once per frame
    void Update()
    {

    }

    int countpoint(float checkpoint)
    {
        if (checkpoint > 10)
            return 100;
        else
            return (int)checkpoint * 10;
    }

    private IEnumerator DelayCoroutine()
    {
        var total_time = TC.minute * 60 + TC.seconds;
        yield return new WaitForSeconds(1);

        for (int i = 0; i < 10; i++)
        {
            int par1_num = 0;

            Debug.Log("kayaku_num:" + ME.kayakuamount[i]);
            if (ME.totalweight != 0)
            {
                par1.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = ((int)((ME.kayakuamount[i] / ME.totalweight) * 100)).ToString();
                par1_num = ((int)((ME.kayakuamount[i] / ME.totalweight) * 100));
            }
            else
                par1.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = "0";
            buf[0, i] = par1_num;

            switch (cflag)
            {
                case "red":
                    par2.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = red[i].ToString();
                    buf[1, i] = red[i];
                    break;
                case "yellow":
                    par2.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = yellow[i].ToString();
                    buf[1, i] = yellow[i];
                    break;
                case "blue":
                    par2.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = blue[i].ToString();
                    buf[1, i] = blue[i];
                    break;
                case "green":
                    par2.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = green[i].ToString();
                    buf[1, i] = green[i];
                    break;
            }

            buf[2, i] = (buf[1, i] - buf[0, i]);
            gosa.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = buf[2, i].ToString();
            //if(buf[2,i]>0)
            yield return new WaitForSeconds(0.8f);
            //    gosa.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = $"<color=#0xFF0000FF>{buf[2, i].ToString()}</color>";
            //else if(buf[2,i]>0)
            //    gosa.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = $"<color=#0x0000FFFF>{buf[2, i].ToString()}</color>";

            if (buf[1, i] != 0)
            {
                subtract += countpoint(Mathf.Abs(buf[2, i]));
                count++;
            }


        }

        yield return new WaitForSeconds(1);
        for (int j = 1; j <= (100 - subtract / count); j++)
        {
            yield return new WaitForSeconds(0.1f);
            point.gameObject.GetComponent<TextMeshProUGUI>().text = j.ToString();
            j++;
        }
        int dif_count = 0;
        for(int i = 1; i < ME.kayaku_order.Count; i++)
        {
            var dif = ME.kayaku_order[i] - ME.kayaku_order[i - 1];
            if (dif < 0)
            {
                dif_count++;
            }
        }


        var RC = radarchart.GetComponent<RadarChart>();
        SerieData data = new SerieData();
        RC.series[0].data[0].data[0] = (100 - subtract / count);
        RC.series[0].data[0].data[1] = 100-total_time/180;//time
        RC.series[0].data[0].data[2] = 100-dif_count*10;//順番
        radarchart.SetActive(true);
        SaveCompositionFunction();
        Debug.Log(":" + RC.series[0].data[0].GetData(0));
    }

    private void SaveCompositionFunction()
    {
        int[] num_powders = new int[10];
        for(int i=0;i< num_powders.Length; i++)
        {
            num_powders[i] = (int)buf[0, i];
        }
        Composition comp = new Composition();
        comp.names = substance_name;
        comp.ratio_powders = num_powders;
        SaveCompositionData(comp, GetUnixTime(DateTime.Now).ToString());

    }

    

    // DateTimeからUnixTimeへ変換
    public static long GetUnixTime(DateTime dateTime)
    {
        return (long)(dateTime - UnixEpoch).TotalSeconds;
    }

    public void SaveCompositionData(Composition co, string name)
    {
        StreamWriter writer;

        string jsonstr = JsonUtility.ToJson(co);

        writer = new StreamWriter(Application.dataPath + "/Compositions/" + name + ".json", false);
        writer.Write(jsonstr);
        writer.Flush();
        writer.Close();
        Debug.Log("Saved");
    }

    public Composition LoadCompositionData(string name)
    {
        string datastr = "";
        StreamReader reader;
        reader = new StreamReader(Application.dataPath + "/Compositions/" + name + ".json");
        datastr = reader.ReadToEnd();
        reader.Close();
        Debug.Log("Loaded");
        return JsonUtility.FromJson<Composition>(datastr);
    }
}