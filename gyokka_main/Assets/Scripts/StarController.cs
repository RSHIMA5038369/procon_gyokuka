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
    public int selectindex=1000;
    public GameObject star;
    public List<GameObject> stars_gb = new List<GameObject>();

    [System.Serializable]
    public class StarInfo
    {
        public int star_num;
        List<Dictionary<string, float>> composition=new List<Dictionary<string, float>>();
        public float radious;
        List<Color> color=new List<Color>();
        List<float> smoke=new List<float>();
        List<float> burnout_time = new List<float>();
        List<Color> smoke_color = new List<Color>();

        public StarInfo()
        {

        }
        public StarInfo(List<Dictionary<string, float>> comp,float r,List<Color> col,List<float> s)
        {
            composition = comp;
            radious = r;
            color = col;
            smoke = s;
        }

        public void SetComposition(string name,float gram)
        {
            Dictionary<string, float> comp = new Dictionary<string, float>();
            comp.Add(name, gram);
            composition.Add(comp);
        }
        public void SetRadious(float r)
        {
            radious = r;
        }
        public void SetColor(Color col)
        {
            color.Add(col);
        }
        public void SetSmoke(float s)
        {
            smoke.Add(s);
        }

    }
    FileInfo[] info;
    List<StarInfo> starinfo = new List<StarInfo>();
    // Start is called before the first frame update
    void Start()
    {
        //StarInfo s = new StarInfo();
        //s.SetRadious(0.5f);
        //s.SetComposition("K",0.5f);
        //s.SetComposition("Li",0.3f);
        //s.SetColor(Color.blue);
        //s.SetColor(Color.red);
        //s.SetSmoke(0.5f);
        //s.SetSmoke(0.1f);
        //SaveStarData(s, "practice3");
        DirectoryInfo dir = new DirectoryInfo(Application.dataPath + starfilePath);//ファイル参照
        info = dir.GetFiles("*.json");
        foreach (FileInfo f in info)
        {
            Debug.Log(f.Name);
            starinfo.Add(LoadStarData(f.Name));

        }
        for (int i = 0; i < starPos.Length; i++)
        {
            stars_gb.Add(Instantiate(star, starPos[i].position, Quaternion.identity));
        }
        DisplayStars();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void SelectStars()
    {
        //選ぶ画面星を置いている後ろ？
        //選ぶ
        //RemoveRoomStars();  //部屋にある玉に入れていない星をなくす
        //生成
    }

    private void DisplayStars()
    {
        int tmpindex = index;
        for(int i=0;i<starPos.Length;i++)
        {
            stars_gb[i].GetComponent<MeshRenderer>().enabled = false;
        }
        for(int i=0;i<starPos.Length;i++)
        {
            if (i == selectindex)   //SELECT中にする
            {

            }
            if (tmpindex >= starinfo.Count)
                tmpindex = 0;

            stars_gb[i].GetComponent<MeshRenderer>().enabled = true;
            stars_gb[i].name = ""+tmpindex;
            stars_gb[i].transform.localScale = starinfo[tmpindex].radious * new Vector3(1,1,1);//表示処理
            //パラメータ表示

            if (tmpindex + 1%starinfo.Count == index)
                break;
            tmpindex++;
        }
    }

    private void RemoveRoomStars()
    {
        int count = 0;
        List<GameObject> stars = new List<GameObject>();
        foreach(var gb in GameObject.FindGameObjectsWithTag("grabbable"))//部屋にある親がない星の数をカウント
        {
            if (gb.transform.parent == null)
            {
                stars.Add(gb);
                count++;
            }
        }
        starinfo[selectindex].star_num = count;//ファイルに反映させる
        SaveStarData(starinfo[selectindex], info[selectindex].Name);
        foreach(var star in stars)//星を消す
        {
            Destroy(star);
        }
        
    }
    public void BeTouched()
    {
        for(int i=0;i<starinfo[selectindex].star_num;i++)
        {
            Instantiate(star, SelectStar.position, Quaternion.identity);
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
