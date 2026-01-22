using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
/*转为UTF-8*/
public class BaseSceneManager : MonoBehaviour
{
    public static BaseSceneManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    public void OnLoadScene(string str,UnityEvent callback=null)
    {

        StartCoroutine(LoadSceneAsync(str,callback));
    }

    private System.Collections.IEnumerator LoadSceneAsync(string sceneName, UnityEvent callback = null)
    {
        // 异步加载场景
        AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);

        // 阻止场景加载完成后自动激活
        load.allowSceneActivation = false;

        while (load.progress < 0.9f)
        {
            // 更新进度条的值
            //if (progressSlider != null)
            //{
            //    progressSlider.value = load.progress;
            //}
            //// 更新进度文本
            //loadProcessText.text = Mathf.FloorToInt(load.progress * 100) + "%";
            Debug.Log("had load :" + Mathf.FloorToInt(load.progress * 100) + "%");

            // 等待下一帧
            yield return new WaitForEndOfFrame();
        }

        // 当加载进度达到 0.9 后，将进度条设为 100%
        //if (progressSlider != null)
        //{
        //    progressSlider.value = 1f;
        //}
        //if (loadProcessText != null)
        //{
        //    loadProcessText.text = "100%";
        //}

        // 允许场景激活
        load.allowSceneActivation = true;

        // 等待场景加载完成
        while (!load.isDone)
        {
            yield return null;

        }
        callback?.Invoke();
    }
}
