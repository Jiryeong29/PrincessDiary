using System.Collections.Generic;
using UnityEngine;

using UObject = UnityEngine.Object;
/// <summary>
/// @Todo : 
/// 
/// </summary>
public class ResourceManager
{
    public T Load<T>(string path) where T : UObject
    {
        return Resources.Load<T>(path);
    }

    public GameObject Instantiate(string path, Transform parent = null)
    {
        GameObject prefab = Load<GameObject>($"Prefabs/{path}");
        if (prefab == null)
        {
            Debug.Log($"Failed to load prefab : {path}");
            return null;
        }
        return Instantiate(prefab, parent);
    }

    public GameObject Instantiate(GameObject prefab, Transform parent = null)
    {
        GameObject go = UObject.Instantiate(prefab, parent);
        go.name = prefab.name;
        return go;
    }

    public void Destroy(GameObject go)
    {
        if (go == null)
            return;

        UObject.Destroy(go);
    }
}
