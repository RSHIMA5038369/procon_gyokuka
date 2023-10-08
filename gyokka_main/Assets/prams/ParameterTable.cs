using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "MyGame/Create ParameterTable", fileName = "ParameterTable")]
public class ParameterTable : ScriptableObject
{
    [SerializeField]
    public string substance = "炭酸ストロンチウム";
    public string formula = "SrCO3";
    public float OB = 0;
    public float molar_mass = 147.6f;
    public float density = 3.7f;
    public float melting_point = 1340;
    public float enthalpy = -1220.1f;
} // class ParameterTable
