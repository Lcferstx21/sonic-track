using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowOnOff : MonoBehaviour
{
    public GameObject target;
    public void SwichShowOnOff()
    {
        if (target.activeSelf)
        {
            target.SetActive(false);
        }
        else
        {
            target.SetActive(true);
        }
    }

}
