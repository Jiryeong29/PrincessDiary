
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class UI_Base : MonoBehaviour
{
    // Bind된 UI 오브젝트들을 타입별로 저장해두는 캐시(Cache)용 딕셔너리
    protected Dictionary<Type, UnityEngine.Object[]> _objects = new Dictionary<Type, UnityEngine.Object[]>();

    // 초기화가 완료됐는지 확인하는 플래그(중복 실행 방지용)
    protected bool _init = false;
     
    public virtual  bool Init()
    {
        if (_init)
            return false; // 이미 초기화되었다면 실행하지 않음

        _init = true;
        return true;
    }
    private void Start()
    {
        Init();
    }
    // 제네릭 Bind 함수. enum 타입을 기반으로 자식 오브젝트에서 컴포넌트를 찾아 캐싱
    protected void Bind<T>(Type type) where T : UnityEngine.Object
    {
        string[] names = Enum.GetNames(type);

        // 해당 이름의 개수만큼 컴포넌트를 담을 배열을 준비
        UnityEngine.Object[] objects = new UnityEngine.Object[names.Length];
        // 딕셔너리에 <컴포넌트 타입, 준비된 배열> 형태로 추가
        _objects.Add(typeof(T), objects);

        // enum 멤버 이름으로 실제 게임 오브젝트를 찾습니다.
        for (int i = 0; i < names.Length; i++)
        {
            // T 타입이 GameObject면 게임 오브젝트를, 아니면 해당 컴포넌트를 찾습니다.
            if (typeof(T) == typeof(GameObject))
                objects[i] = Utils.FindChild(gameObject, names[i], true);
            else
                objects[i] = Utils.FindChild<T>(gameObject, names[i], true);

            // 못 찾았을 경우, 원인을 파악하기 쉽도록 로그를 남겨줍니다.
            if (objects[i] == null)
                Debug.Log($"Failed to bind({names[i]})");
        }
    }
    

    protected void BindObject(Type type) { Bind<GameObject>(type);  }
    protected void BindImage(Type type) { Bind<Image>(type);  }
    protected void BindText(Type type) { Bind<TextMeshProUGUI>(type);  }
    protected void BindButton(Type type) { Bind<Button>(type);  }

    protected T Get<T>(int idx) where T : UnityEngine.Object
    {
        UnityEngine.Object[] objects = null;
        if (_objects.TryGetValue(typeof(T), out objects) == false)
            return null;

        return objects[idx] as T;
    }

    protected GameObject GetObject(int idx) { return Get<GameObject>(idx); }
    protected TextMeshProUGUI GetText(int idx) { return Get<TextMeshProUGUI>(idx); }
    protected Button GetButton(int idx) { return Get<Button>(idx); }
    protected Image GetImage(int idx) { return Get<Image>(idx); }

    public static void BindEvent(GameObject go, Action action, Define.UIEvent type = Define.UIEvent.Click)
    {  
        UI_EventHandler evt = Utils.GetOrAddComponent<UI_EventHandler>(go);

        switch (type)
        {
            case Define.UIEvent.Click:
                evt.OnClickHandler -= action;
                evt.OnClickHandler += action;
                break;
            case Define.UIEvent.Pressed:
                evt.OnPressedHandler -= action;
                evt.OnPressedHandler += action;
                break;
            case Define.UIEvent.PointerDown:
                evt.OnPointerDownHandler -= action;
                evt.OnPointerDownHandler += action;
                break;
            case Define.UIEvent.PointerUp:
                evt.OnPointerUpHandler -= action;
                evt.OnPointerUpHandler += action;
                break;
        }
    }
}
