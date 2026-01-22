using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*转为UTF-8*/
public class Shooter : MonoBehaviour
{
    public SkinnedMeshRenderer wire;

    float cur_BlendValue = 0;


    //射箭函数，在0.5秒内，通过SetBlendShapeWeight函数将wire的第一个字段从0渐变成100，然后再花费0.5秒将第一个字段渐变为0
    public void Shoot() 
    {
        //
        //var tween=tween
        //var value = wire.SetBlendShapeWeight(0,);

    }
}
