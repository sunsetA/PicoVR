using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ZhengNianMX 
{
    /*转为UTF-8*/
    public class ClientTips : MonoBehaviour
    {
        public static ClientTips instance;

        public Text m_tipInfo;

        public Button m_ConfirmBtn;

        private CanvasGroup m_Canvasgroup;

        public Transform BG;

        public Action m_OnclickCallback;

        public List<AudioClip> clips;
        private AudioSource audioSource;
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            m_Canvasgroup = GetComponent<CanvasGroup>();
            m_tipInfo = BG.GetComponentInChildren<Text>();

            m_ConfirmBtn.onClick.AddListener(HideTips);
            audioSource = this.GetComponent<AudioSource>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                if (m_ConfirmBtn==null)
                {
                    m_ConfirmBtn = BG.GetComponentInChildren<Button>();
                }
                m_ConfirmBtn.onClick?.Invoke(); // Simulate button click to hide tips when Escape is pressed
            }
        }

        public void ShowTip(string message)
        {
            Debug.Log("Client Tip: " + message);
            // Here you can implement the logic to display the tip in the UI.
            m_tipInfo.text = message;
            m_Canvasgroup.alpha = 1f; // Show the tip
            m_Canvasgroup.interactable = true; // Enable interaction
            m_Canvasgroup.blocksRaycasts = true; // Allow raycasts to interact with the UI

        }

        public void ShowTip(string message,Action clickCallback=null)
        {
            ShowTip(message);
            if (clickCallback!=null)
            {
                m_OnclickCallback += clickCallback;
            }

        }

        public void PlaySucceedClip() 
        {
            audioSource.Stop();
            audioSource.clip= clips[0];
            audioSource.Play();
        }
        public void PlayFailClip()
        {
            audioSource.Stop();
            audioSource.clip = clips[1];
            audioSource.Play();
        }

        //public void ShowTip(string message,float duration, Action clickCallback = null)
        //{
        //    ShowTip(message);
        //    if (clickCallback != null)
        //    {
        //        m_OnclickCallback += clickCallback;
        //    }

        //}

        private void HideTips() 
        {
            m_Canvasgroup.alpha = 0f; // Show the tip
            m_Canvasgroup.interactable = false;
            m_Canvasgroup.blocksRaycasts = false; // Allow raycasts to interact with the UI
            m_OnclickCallback?.Invoke();
            m_OnclickCallback = null; // Clear the callback to prevent memory leaks

        }
    }

}
