using UnityEngine;

public class Managers : MonoBehaviour
{
    private static Managers s_instance = null;
    public static Managers Instance {  get { return s_instance; } }

    // private필드로 접근 불가
    private static ResourceManager s_resourceManager = new ResourceManager();
    private static UIManager s_uiManager = new UIManager();

    // public 필드로 읽기 전용 접근만 가능하게 함.
    public static ResourceManager Resource { get { return s_resourceManager;  } }
    public static UIManager UI { get { return s_uiManager; } }

    private void Start()
    {
        Init();
    }
    private static void Init()
    {
        if(s_instance == null)
        {
            GameObject go = GameObject.Find("@Managers");
            if(go == null)
            {
                Debug.LogError("@Managers가 없습니다.");
                go = new GameObject { name = "@Managers" };
            }

            s_instance = Utils.GetOrAddComponent<Managers>(go);
            DontDestroyOnLoad(go);
        }
    }

}
