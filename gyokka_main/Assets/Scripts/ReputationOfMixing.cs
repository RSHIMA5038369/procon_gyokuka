using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ReputationOfMixing : MonoBehaviour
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
	private TextMeshProUGUI create_star_txt;
	[SerializeField]
	private TextMeshProUGUI point_txt;
	[SerializeField]
	private GameObject pre_repu;
	[SerializeField]
	private GameObject reputation_obj;
	private int objection_size=10;
	public GameObject kilnp;

	////　タイマー表示用テキスト
	//private Text timerText;

	void Start()
	{
		minute = 0;
		seconds = 0f;
		oldSeconds = 0f;
		ME = GameObject.FindWithTag("bouru")?.GetComponent<Measurements>();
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
	public void Reputation()
	{
		reputation_obj.SetActive(true);
		pre_repu.SetActive(false);
		var star = kilnp.GetComponentsInChildren<Transform>();
		float max_size = 0;
		foreach(var s in star)
        {
			if (s.transform == kilnp.transform)
				continue;
            if (max_size < s.gameObject.transform.lossyScale.x)
            {
				max_size = s.gameObject.transform.lossyScale.x;

			}
        }
		minutes_txt.text = minute.ToString("00");
		seconds_txt.text = ((int)seconds).ToString("00");
		create_star_txt.text = ((int)(max_size * 100)).ToString("00")+"mm";
		point_txt.text = (100-Mathf.Abs((objection_size - (int)(max_size * 100))*10)).ToString() + "点";
	}
}
