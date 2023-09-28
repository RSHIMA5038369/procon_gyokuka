using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReputationOfTyougou : MonoBehaviour
{
	[SerializeField]
	private int minute;
	[SerializeField]
	private float seconds;
	//　前のUpdateの時の秒数
	private float oldSeconds;
	private Measurements ME;
	[SerializeField]
	private Text[] repu_txt;
	////　タイマー表示用テキスト
	//private Text timerText;

	void Start()
	{
		minute = 0;
		seconds = 0f;
		oldSeconds = 0f;
		ME = GameObject.FindWithTag("bouru").GetComponent<Measurements>();
	}

	void FixedUpdate()
	{
		seconds += Time.deltaTime;
		if (seconds >= 60f)
		{
			minute++;
			seconds = seconds - 60;
		}
		////　値が変わった時だけテキストUIを更新
		//if ((int)seconds != (int)oldSeconds)
		//{
		//	timerText.text = minute.ToString("00") + ":" + ((int)seconds).ToString("00");
		//}
		oldSeconds = seconds;
	}
	void Reputation()
    {
		var total = ME.totalweight;
		float[] kayaku_percent = new float[ME.kayakuamount.Length];
		for(int i=0;i<ME.kayakuamount.Length;i++)
        {
			kayaku_percent[i] = ME.kayakuamount[i]/total*100;
        }
    }
}
