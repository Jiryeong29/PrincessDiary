using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class test : MonoBehaviour
{

    public Dictionary<string, int> dictionary = new Dictionary<string, int> { { "UI/UI",3 },{ "UI/Manager",2},{ "UI/Prefabs", 3 }};

    private void Start()
    {
        string input = "UI/Prefabs";
        if(dictionary.TryGetValue(input, out int value))
        {
            Debug.Log($"값이 있습니다. 값은 : {value}");
        }
    }
    private void Update()
    {
        
    }
}
