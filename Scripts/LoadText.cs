using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadText : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        SimulationManager manager = SimulationManager.getInstance();
        string text;

        if(manager.loadOrder[manager.sceneIndex - 1] == SimulationManager.scene.Instructions)
        {
            if(manager.trialIndex < 1)
            {
                text = "Proceeding to first set of judgments.";
            }
            else
            {
                text = "Proceeding to next portion of experiment.";
            }
        }
        else if (manager.loadOrder[manager.sceneIndex - 1] == SimulationManager.scene.Animation)
        {
            text = "Proceeding to second set of judgments.";
        }
        else
        {
            text = "Proceeding to next judgment trial.";
        }

        GetComponent<Text>().text = text;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
