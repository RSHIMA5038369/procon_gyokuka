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

    //private void Start()
    //{
    //    for (int i = 0; i < cie_matching_functions.cie_datas.Length;i++)
    //    {
    //        Debug.Log("X:" + cie_matching_functions.cie_datas[i].X);
    //    }
    //}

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
        X *= k;
        
    }
    public void XYZ_To_CIERGB()
    {
        R= 2.3655f*X - 0.8971f*Y - 0.4683f*Z;
        G = -0.5151f * X + 1.4264f * Y + 0.0887f * Z;
        B = 0.0052f * X - 0.0144f * Y + 1.0089f * Z;
    }
}
