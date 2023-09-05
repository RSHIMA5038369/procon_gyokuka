using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class StarController : MonoBehaviour
{
    string starfilePath = "/Stars";
    public Transform[] starPos;
    public Transform SelectStar;
    public GameObject SelectStar_gb;
    public int index = 0;
    public int selectindex=-1;
    public GameObject star;
    public List<GameObject> stars_gb = new List<GameObject>();
    public string savename= "practice2.json";

    [System.Serializable]
    public class StarInfo
    {
        public int star_num;
        public string[] composition_name;
        public float[] composition;
        public float radious;
        public Color[] color;
        public float[] smoke;
        public float[] burnout_time;
        public Color[] smoke_color;
        public StarInfo()
        {

        }
    }
    FileInfo[] info;
    List<StarInfo> starinfo = new List<StarInfo>();
    public StarInfo s_i = new StarInfo();
    // Start is called before the first frame update
    void Start()
    {

        
        DirectoryInfo dir = new DirectoryInfo(Application.dataPath + starfilePath);//ファイル参照
        info = dir.GetFiles("*.json");
        foreach (FileInfo f in info)
        {
            Debug.Log(f.Name);
            starinfo.Add(LoadStarData(f.Name));

        }
        for (int i = 0; i < starPos.Length; i++)    //ファイル数に変える
        {
            var obj = Instantiate(star, starPos[i].position, Quaternion.identity);
            stars_gb.Add(obj);
            obj.GetComponent<SpawnController>().spawnstar = i;
            //obj.transform.SetParent(this.gameObject.transform);
        }
        //DisplayStars();
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKey(KeyCode.Space))
        //    SaveStarData(s_i, savename);
    }
    public void SelectStars(int s_index)
    {
        if(selectindex>=0)
        {
            RemoveRoomStars();
        }
        selectindex = s_index;

        StartCoroutine("GenerateStars");
        //選ぶ画面星を置いている後ろ？
        //選ぶ
        //RemoveRoomStars();  //部屋にある玉に入れていない星をなくす
        //生成
    }

    IEnumerator GenerateStars()
    {
        int f_index = selectindex;
        for (int i = 0; i < starinfo[selectindex].star_num; i++)
        {
            if (f_index != selectindex)
                break;
            var obj=Instantiate(SelectStar_gb, SelectStar.position, Quaternion.identity);
            obj.name = ""+selectindex;
            obj.transform.localScale = starinfo[selectindex].radious * new Vector3(1, 1, 1);
            yield return new WaitForSeconds(0.5f);
        }
        
    }

    public void DisplayStars()
    {
        index =(index+starPos.Length)% starPos.Length;
        int tmpindex = index;
        //for(int i=0;i<starPos.Length;i++)
        //{
        //    stars_gb[i].GetComponent<MeshRenderer>().enabled = false;
        //}
        for(int i=0;i<starPos.Length;i++)
        {
            if (i == selectindex)   //SELECT中にする
            {
                
            }
            if (tmpindex >= starinfo.Count)
                tmpindex = 0;
            //大きさ変更
            stars_gb[i].GetComponent<MeshRenderer>().enabled = true;
            stars_gb[i].name = ""+tmpindex;
            stars_gb[i].transform.localScale = starinfo[tmpindex].radious * new Vector3(1,1,1);
            //パラメータ表示





            if (tmpindex + 1%starinfo.Count == index)
                break;
            tmpindex++;
        }
    }

    private void RemoveRoomStars()  //温床
    {
        Dictionary<int, int> star_dic = new Dictionary<int, int>();
        List<GameObject> stars = new List<GameObject>();
        foreach(var gb in GameObject.FindGameObjectsWithTag("grabbable"))//部屋にある親がない星の数をカウント
        {
            if (gb.transform.root.tag == "fire_sphere")
            {
                int name_num;
                if(int.TryParse(gb.name,out name_num))
                {
                    stars.Add(gb);
                    if (star_dic.ContainsKey(name_num))
                        star_dic[int.Parse(gb.name)]++;
                    else
                        star_dic.Add(name_num, 1);
                }
                
            }
            if (int.TryParse(gb.name,out int result)&&gb.transform.parent==null)
            {
                stars.Add(gb);
            }
        }
        foreach (var dic in star_dic)
        {
            if(dic.Key==selectindex)
                starinfo[dic.Key].star_num -= dic.Value;//ファイルに反映させる
            else
                starinfo[dic.Key].star_num += dic.Value;
            SaveStarData(starinfo[dic.Key], info[dic.Key].Name);
        }
        
        foreach(var star in stars)//星を消す
        {
            Destroy(star);
        }
        
    }


    public void SaveStarData(StarInfo starinfo, string name)    //セーブ
    {
        StreamWriter writer;

        string jsonstr = JsonUtility.ToJson(starinfo);

        writer = new StreamWriter(Application.dataPath + starfilePath +"/"+ name, false);
        writer.Write(jsonstr);
        writer.Flush();
        writer.Close();
        Debug.Log("Saved");
    }

    public StarInfo LoadStarData(string name)   //ロード
    {
        string datastr = "";
        StreamReader reader;
        reader = new StreamReader(Application.dataPath + starfilePath +"/"+ name);
        datastr = reader.ReadToEnd();
        reader.Close();
        Debug.Log("Loaded");
        return JsonUtility.FromJson<StarInfo>(datastr);
    }
}
