using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartScreen : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Quit()
    {
        SimulationManager.Quit();
    }

    public void setPartIDByText()
    {
        SimulationManager.getInstance().setPartIDByText();
    }

    public void setMovingSetByDropdown()
    {
        SimulationManager.getInstance().setConditionByDropdown();
    }

    public void viewData()
    {
        SimulationManager.viewData();
    }

    public void setCameraSize()
    {
        SimulationManager.getInstance().setCameraSize();
    }

    public void setPointSize()
    {
        SimulationManager.getInstance().setPointSize();
    }

    public void setArrowDist() 
    {
        SimulationManager.getInstance().setArrowDist();
    }

    public void setObjVelocity()
    {
        SimulationManager.getInstance().setObjVelocity();
    }
}
