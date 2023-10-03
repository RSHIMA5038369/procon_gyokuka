using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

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
    bool flag = true;
    public float elapsedTime;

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

        yield return new WaitForSeconds(1);

        for (int i = 0; i < 10; i++)
        {
            

            //Debug.Log("child name" + par1.transform.GetChild(count).transform.name);
            if(ME.totalweight!=0)
                par1.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = ((int)((ME.kayakuamount[i]/ME.totalweight)*100)).ToString();
            else
                par1.transform.GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().text = "0";
            buf[0, i] = (int)((ME.kayakuamount[i] / ME.totalweight) * 100);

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
    }

}