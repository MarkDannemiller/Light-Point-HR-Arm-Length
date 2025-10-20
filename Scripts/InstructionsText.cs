using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InstructionsText : MonoBehaviour
{
    // Start is called before the first frame update
    void Start ()
    {
        if(SimulationManager.getInstance().trialIndex > 0)
        {
            GetComponent<Text>().text = "You have completed this portion of the experiment.\n \nPlease listen to the experimenter for further instructions.";
        }
        else
        {
            GetComponent<Text>().text = "Please listen to the experimenter for further instructions.";

        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
