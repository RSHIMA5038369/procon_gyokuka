using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeCount : MonoBehaviour
{
	public int minute;
	public float seconds;
	//　前のUpdateの時の秒数
	private float oldSeconds;
	private Measurements ME;
	// Start is called before the first frame update
	void Start()
    {
        
    }

    // Update is called once per frame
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
}
