using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GM : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnButtionClick(GameObject buttonObject)
    {
        Debug.Log(buttonObject.name + " clicked.");
    }
}
