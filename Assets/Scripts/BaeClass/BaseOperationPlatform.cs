using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

    /*转为UTF-8*/
    public class BaseOperationPlatform : MonoBehaviour
    {
        public static BaseOperationPlatform Instance;

        private void Awake()
        {
            if (Instance == null)
            {
                DontDestroyOnLoad(this.gameObject);
                Instance = this;
            }
            else
            {
                Destroy(this.gameObject);
            }
        }


        /// <summary>
        /// 执行回调函数
        /// </summary>
        /// <param name="enumerator"></param>
        /// <param name="callback"></param>
        public void DoIenurator(IEnumerator enumerator, Action callback = null) 
        {
            StartCoroutine(IDoIenurator(enumerator, callback));
        }
        private IEnumerator IDoIenurator(IEnumerator enumerator,Action action=null) 
        {
            yield return enumerator;
            action?.Invoke();   
        } 

    }
