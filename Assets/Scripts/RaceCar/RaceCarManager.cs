using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*转为UTF-8*/
public class RaceCarManager : MonoBehaviour
{
    public VehicleController m_car;

    public BaseTrigger EndPoint;

    public List<GameObject> particles;
    private void Awake()
    {
        EndPoint._OnTriggerEnter.AddListener(ShowEnd);
    }

    private void ShowEnd() 
    {
        //播放彩带
        foreach (var item in particles)
        {
            item.gameObject.SetActive(true);
        }
        //播放视频

        //车辆速度变为0
        m_car.SetCarSpeed();

    }
}
