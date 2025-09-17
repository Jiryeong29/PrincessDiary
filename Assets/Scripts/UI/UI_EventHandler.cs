using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
/*================================================================================
 * UI_EventHandler.cs
 * -------------------------------------------------------------------------------
 * UI 요소의 다양한 포인터 이벤트를 외부에서 쉽게 등록하고 관리합니다.
 *
 * - OnClick: 클릭 시 호출
 * - OnPressed: 누르는 동안 계속 호출
 * - OnPointerDown: 처음 눌렀을 때 호출
 * - OnPointerUp: 뗄 때 호출
 ================================================================================*/

public class UI_EventHandler : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{

    #region Public Actions
    // ================== 외부 등록 이벤트 ==================
    public Action OnClickHandler = null;       // 클릭 이벤트 (Down -> Up)
    public Action OnPressedHandler = null;     // 누르고 있는 동안 매 프레임 호출
    public Action OnPointerDownHandler = null; // 처음 누르는 순간 호출
    public Action OnPointerUpHandler = null;   // 손을 떼는 순간 호출
    #endregion

    // ================== 내부 변수 ==================
    private bool _pressed = false; // 포인터를 누르고 있는지 확인


    private void Update()
    {
        if (_pressed)
            OnPressedHandler?.Invoke();
    }

    // 포인터가 클릭되었을 때 EventSystem이 호출
    public void OnPointerClick(PointerEventData eventData)
    {
        // 등록된 OnClickHandler가 있다면 안전하게 호출
        OnClickHandler?.Invoke();
    }

    // 포인터가 눌렸을 때 EventSystem이 호출
    public void OnPointerDown(PointerEventData eventData)
    {

        _pressed = true;
        // 등록된 OnPointerDownHandler가 있다면 안전하게 호출
        OnPointerDownHandler?.Invoke();

    }

    // 포인터에서 손을 뗄 때 EventSystem이 호출
    public void OnPointerUp(PointerEventData eventData)
    {

        _pressed = false;
        // 등록된 OnPointerUpHandler가 있다면 안전하게 호출
        OnPointerUpHandler?.Invoke();
    }
}
