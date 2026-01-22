using BNG;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ZhengNianMX 
{
    /*转为UTF-8*/
    public class BaseHandDataInput : MonoBehaviour
    {
        private InputBridge playerController;

        public Transform FlyMachine;

        public List<GameObject> particles;

        public float TestRotatexData = 1;

        public float moveSpeed = 10;

        public event Action OnFlyMachineMove;

        public bool isMove = false;
        private void Awake()
        {
            if (playerController == null)
            {
                playerController = InputBridge.Instance;
            }
        }

        private void Update()
        {
            UpdatePlaneData();
        }

        public void SetMove() 
        {
            isMove = true;
        }
        private void UpdatePlaneData() 
        {
            if (!isMove)
            {
                return;
            }
            Vector3 targetPos = FlyMachine.position - 10f * FlyMachine.forward;
            FlyMachine.transform.position = Vector3.Lerp(FlyMachine.transform.position, targetPos, Time.deltaTime * moveSpeed);
            OnFlyMachineMove?.Invoke();
            if (playerController == null) return;
            if (playerController.RightThumbstickAxis != Vector2.zero)
            {
                // 处理右摇杆输入
                Vector2 rightThumbstick = playerController.RightThumbstickAxis;
                //根据x轴来控制飞机的转向
                FlyMachine.Rotate(Vector3.up, rightThumbstick.x * 10f * Time.deltaTime, Space.World);
                moveSpeed+= rightThumbstick.y*Time.deltaTime;
                moveSpeed = Mathf.Clamp(moveSpeed,1,5);
            }


        }

    }

}
