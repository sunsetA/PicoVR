using BNG;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*转为UTF-8*/

namespace ZhengNianMX
{
    [RequireComponent(typeof(PointerEvents))]
    public class BaseInteractableItem : MonoBehaviour
    {
        private PointerEvents pointerEvents;
        protected PointerEvents PointerEvents
        {
            get
            {
                if (pointerEvents == null)
                {
                    pointerEvents = this.GetComponent<PointerEvents>();
                }
                return pointerEvents;
            }
            set
            {
                pointerEvents = value;
            }
        }

        public void AddClickEvent(Action callback) 
        {
            if (PointerEvents == null) return;
            PointerEvents.OnPointerClickEvent.AddListener((data) => { callback?.Invoke(); });
        }

        public void RemoveClickEvent() 
        {
            if (PointerEvents == null) return;
            PointerEvents.OnPointerClickEvent.RemoveAllListeners();
        }


    }
}

