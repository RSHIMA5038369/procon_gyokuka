using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalcSpectrum : MonoBehaviour
{
    float X, Y, Z;
    float R, G, B;
    float[] Spectrum;
    float k;
    float[] color_matching_function_x;
    float[] color_matching_function_y;
    float[] color_matching_function_z;

    public void calc_spectrum()
    {
        for(int i = 380; i <= 780; i++)
        {
            X += Spectrum[i] * color_matching_function_x[i];
            Y += Spectrum[i] * color_matching_function_y[i];
            Z += Spectrum[i] * color_matching_function_z[i];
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
