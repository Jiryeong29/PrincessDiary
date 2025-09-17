using UnityEngine;

public class BaseScene : MonoBehaviour
{

    public Define.Scene SceneType = Define.Scene.Unknown;

    protected bool _init = false;

    private void Start()
    {
        Init();
    }

    protected virtual bool Init()
    {
        // 이미 한 번 실행했을 경우
        if (_init)
            return false;

        _init = true;
        GameObject go = GameObject.Find("EventSystem");
        // 게임오브젝트가 없으면
        if(go == null)
        {
            Debug.Log("eventsystem 없음");    
            Managers.Resource.Instantiate("UI/EventSystem").name = "@EventSystem";
        }

        return _init;
    }
    public virtual void Clear() { }
}
