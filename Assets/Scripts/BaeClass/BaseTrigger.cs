using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
/*转为UTF-8*/
public class BaseTrigger : MonoBehaviour
{
    public bool InvokeEventOnce = true;

    public UnityEvent _OnTriggerEnter;

    private int _CalculateTimes = 0;
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            _CalculateTimes++;
            _OnTriggerEnter?.Invoke();
            if (InvokeEventOnce)
            {
                _OnTriggerEnter = null;
            }
        }
    }
}
