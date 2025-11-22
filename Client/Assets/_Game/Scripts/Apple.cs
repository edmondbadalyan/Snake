using Colyseus.Schema;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Apple : MonoBehaviour
{
    private Vector2Float _apple; 
    public void Init(Vector2Float apple)
    {
        _apple = apple;
        _apple.OnChange += Onchange;
    }

    private void Onchange(List<DataChange> changes)
    {
        Vector3 position = transform.position;

        foreach (DataChange change in changes) {

            switch (change.Field)
            {
                case "x":
                    position.x = (float)change.Value;
                    break;
                case "z": 
                    position.z = (float)change.Value;
                    break;
                    default:
                    Debug.LogWarning("Apple not react on field" + change.Field);
                    break;
            }
        }

        
        transform.position = position;
        gameObject.SetActive(true);
    }

    public void Destroy()
    {
        if (_apple != null) _apple.OnChange -= Onchange;

        Destroy(gameObject);
    }

    public void Collect()
    {
        Dictionary <string,object> data = new Dictionary<string, object>() {

            {"id",_apple.id }
        
        
        
        };

        MultiPlayerManager.Instance.SendMessageToColyseys("collect",data);

        gameObject.SetActive(false);
    }
}
