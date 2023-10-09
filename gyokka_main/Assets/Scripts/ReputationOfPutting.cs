using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ReputationOfPutting : MonoBehaviour
{
	[SerializeField]
	private int minute;
	[SerializeField]
	private float seconds;
	//　前のUpdateの時の秒数
	private float oldSeconds;
	private Measurements ME;
	[SerializeField]
	private TextMeshProUGUI minutes_txt;
	[SerializeField]
	private TextMeshProUGUI seconds_txt;
	[SerializeField]
	private TextMeshProUGUI put_txt;
	[SerializeField]
	private TextMeshProUGUI total_txt;
	[SerializeField]
	private TextMeshProUGUI point_txt;
	[SerializeField]
	private GameObject pre_repu;
	[SerializeField]
	private GameObject reputation_obj;
	[SerializeField]
	private Joint_Fire_Sphere JFS;
	////　タイマー表示用テキスト
	//private Text timerText;

	void Start()
	{
		minute = 0;
		seconds = 0f;
		oldSeconds = 0f;
		ME = GameObject.FindWithTag("bouru").GetComponent<Measurements>();
		reputation_obj = this.transform.Find("reputation").gameObject;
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
  //  private void OnEnable()
  //  {
		//Reputation();
  //  }

    public void Reputation()
	{
		reputation_obj.SetActive(true);
		pre_repu.SetActive(false);
		//var star = GameObject.FindGameObjectsWithTag("gun_powder");
		//float max_size = 0;
		//foreach (var s in star)
		//{
		//	if (max_size < s.gameObject.transform.lossyScale.x)
		//	{
		//		max_size = s.gameObject.transform.lossyScale.x;

		//	}
		//}
		minutes_txt.text = minute.ToString("00");
		seconds_txt.text = ((int)seconds).ToString("00");
		int total = 0;
		int auto_total = 0;
		foreach(var f in JFS.fire_spheres)//autoputtingをのぞく
        {
			var SG = f.GetComponent<SphereGuide>();
			if (!SG.auto_putting)
				total += SG.total_star_num;
			else
				auto_total += SG.total_star_num;
        }
		total_txt.text = total.ToString();
		int putting = 0;
		foreach(var s in GameObject.FindGameObjectsWithTag("gun_powder"))
        {
            if (s.transform.root.tag=="fire_sphere")
            {
				putting++;
            }
        }
		total += auto_total;
		//putting -= auto_total;
		put_txt.text = putting.ToString();
		int percent = (int)((float)putting / total * 100);
		if (percent < 0 || percent > 100)
			percent = 100;
		point_txt.text = percent.ToString()+"点";
	}
}
