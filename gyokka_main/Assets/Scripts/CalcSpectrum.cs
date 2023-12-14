using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalcSpectrum : MonoBehaviour
{
    float X, Y, Z;
    float R, G, B;
    float[] Spectrum;
    float k;
    public ColorMatchingFunctions cie_matching_functions;
    float[,] cXYZ =new float[4,2]
    {
        {0.68f,0.3f},//R
        {0.53f,0.42f},//Y
        {0.23f,0.58f},//G
        {0.22f,0.2f},//B
    };
    float[,] compositions = new float[4, 10]
    {
        {54,15,6,0,8,12,0,0,0,5},//R
        {50,15,0,0,15,0,15,0,0,5},//Y
        {20,16,0,16,6,0,0,37,0,5},//G
        {63,0,12,0,8,0,0,0,12,5},//B
    };

    //private void Start()
    //{
    //    for (int i = 0; i < cie_matching_functions.cie_datas.Length;i++)
    //    {
    //        Debug.Log("X:" + cie_matching_functions.cie_datas[i].X);
    //    }
    //}
    public void set_spectrum(float[] s)
    {
        Spectrum = s;
    }

    public void calc_spectrum()
    {
        for(int i = 0; i <= 390; i++)
        {
            X += Spectrum[i] * cie_matching_functions.cie_datas[i].X;
            Y += Spectrum[i] * cie_matching_functions.cie_datas[i].Y;
            Z += Spectrum[i] * cie_matching_functions.cie_datas[i].Z;
        }
        X *= k;
        Y *= k;
        Z *= k;
        
    }
    public void calc_XYZ_from_XYZ()
    {
        float[] colors=new float[4];
        float[] coordinate = new float[3]; //z‚¢‚ç‚È‚¢
        float[] compositions = new float[10];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Random.Range(0, 1.0f);
        }

        for(int i = 0; i < colors.Length-1; i++)
        {
            for(int j = 0; j < coordinate.Length; j++)
            {
                float tmp = coordinate[j];
                if (tmp == 0)
                {
                    //tmp=
                }
                coordinate[j] = colors[i+1]*coordinate[j]+colors[i]*coordinate[j]/colors[i] + colors[i + 1];
            }
        }

    }
    public void XYZ_To_CIERGB()
    {
        R= 2.3655f*X - 0.8971f*Y - 0.4683f*Z;
        G = -0.5151f * X + 1.4264f * Y + 0.0887f * Z;
        B = 0.0052f * X - 0.0144f * Y + 1.0089f * Z;
    }
    public void calc_XYZ()
    {
        float[] s=new float[390];
        set_spectrum(s);
        calc_spectrum();
        XYZ_To_CIERGB();


    }
}
