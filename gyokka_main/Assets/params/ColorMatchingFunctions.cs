using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[CreateAssetMenu(menuName = "MyGame/Create ParameterTable", fileName = "ParameterTable")]
[SerializeField]
public class CIE_DATA
{
    public int lamda;
    public float X;
    public float Y;
    public float Z;
}
public class ColorMatchingFunctions : ScriptableObject
{
    public CIE_DATA[] cie_datas;
} // class ParameterTable
