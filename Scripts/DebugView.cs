using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DebugView : MonoBehaviour
{
    private Agent agent;
    public DistGuess dist_guess;
    public Canvas debug_canvas;

    public TMP_Text light_point_data;
    public TMP_Text exp_type;
    public TMP_Text exp_index;
    public TMP_Text exp_range;
    public TMP_Text exp_start_dist;
    public TMP_Text exp_reach_answer;
    public TMP_Text reach_calculation;
    public TMP_Text height_guess_data;

    // Start is called before the first frame update
    void Start()
    {
        agent = gameObject.GetComponent<Agent>();
    }

    // Update is called once per frame
    void Update()
    {
        debug_canvas.gameObject.SetActive(SimulationManager.getInstance().debug_mode);
        if (SimulationManager.getInstance().debug_mode)
        {
            string point_data = "<mspace=0.6em>";
            int len;
            foreach (LightPoint p in agent.points)
            {
                point_data += "Name: " + p.name;
                len = p.name.Length;
                for (int i = 0; i < 15 - len; i++)
                    point_data += " ";

                point_data += "X: " + p.transform.position.x;
                len = p.transform.position.x.ToString().Length;
                for (int i = 0; i < 15 - len; i++)
                    point_data += " ";

                point_data += "Y: " + p.transform.position.y;
                len = p.transform.position.y.ToString().Length;
                for (int i = 0; i < 15 - len; i++)
                    point_data += " ";

                point_data += "Z: " + p.transform.position.z + "\n";
            }
            light_point_data.text = point_data;

            exp_type.text = (SimulationManager.getInstance().CurrentTrial().motion ? "Motion Present, " : "Motion Absent, ") +
                            (SimulationManager.getInstance().CurrentTrial().actor ? "Tall Actor, " : "Short Actor, ") +
                            (SimulationManager.getInstance().CurrentTrial().condition.ToString()); //23-0629 MODIFIED FROM DISSERTATION SOFTWARE
            exp_index.text = "<b>Exp Index:</b> " + SimulationManager.getInstance().trialIndex.ToString();

            string range_data = "<b>Range: </b>";
            range_data += SimulationManager.getInstance().CurrentTrial().range.ToString() + " Range ";
            range_data += SimulationManager.getInstance().CurrentTrial().start.ToString();
            exp_range.text = range_data;

            exp_start_dist.text = "<b>Starting Distance:</b> " + SimulationManager.getInstance().CurrentTrial().startingDist.ToString();

            //DistGuess sceneHeight = FindObjectOfType<DistGuess>();
            reach_calculation.text = "<b>Reach Calculation:</b>" + dist_guess.transform.position.z + " - " + Agent.rightShoudler.transform.position.z + " = " + dist_guess.getGuess();

            exp_reach_answer.text = "<b>Horizontal Reach Actual:</b>" + SimulationManager.getInstance().CurrentTrial().getReachDistance().ToString();

            string height_data = "";
            height_data += "<b>X (Depth) : </b> " + dist_guess.transform.position.x + "\n";
            height_data += "<b>Y (Vertical) : </b> " + dist_guess.transform.position.y + "\n";
            height_data += "<b>Z (Horizontal) : </b> " + dist_guess.transform.position.z + "\n";
            height_data += "<b>Velocity (mm/s) : </b>" + DistGuess.objectVelocity;

            height_guess_data.text = height_data;
        }
    }
}
