using System.Collections;
using UnityEngine;
// 프로젝트 전반에서 사용되는 유용한 기능들을 모아놓은 유틸리티 클래스
// 모든 함수가 static으로 선언되어 있어, 객체 생성 없이 Utils.함수이름() 형태로 바로 사용할 수 있다.

public class Utils 
{
    public static T GetOrAddComponent<T>(GameObject go) where T : UnityEngine.Component
    {
        T componnet = go.GetComponent<T>();
        if (componnet == null)
        {
            componnet = go.AddComponent<T>();
        }
        return componnet;
    }


    public static T FindChild<T>(GameObject go, string name = null, bool recursive = false) where T : UnityEngine.Object
    {
        if (go == null)
            return null;

        if (recursive == false)
        {
            Transform transform = go.transform.Find(name);
            if (transform != null)
                return transform.GetComponent<T>();
        }
        else
        {
            foreach (T component in go.GetComponentsInChildren<T>())
            {
                if (string.IsNullOrEmpty(name) || component.name == name)
                    return component;
            }
        }

        return null;
    }

    public static GameObject FindChild(GameObject go, string name = null, bool recursive = false)
    {
        Transform transform = FindChild<Transform>(go, name, recursive);
        if (transform != null)
            return transform.gameObject;
        return null;
    }

}
