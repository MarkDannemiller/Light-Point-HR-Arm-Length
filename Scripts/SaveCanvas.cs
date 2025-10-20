using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveCanvas : MonoBehaviour
{
    // Start is called before the first frame update
    private void Awake()
    {
        SimulationManager.getInstance().save_canvas = gameObject;
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
