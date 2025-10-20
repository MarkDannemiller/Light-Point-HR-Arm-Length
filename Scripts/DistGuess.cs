using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class handles all functionality of the Height/Distance Guess Object.  It will position itself based on the condition values for the current trial.
/// </summary>
public class DistGuess : MonoBehaviour
{
    public static float objectVelocity = 250 * 0.8128f;
    public static float arrowMoveDist = 10 * 0.8128f;
    public float velocity;
    public const float slowTime = 0.0f; //24-0319 ADD AUTOMATICALLY MOVING OBJECT WITH SLOWDOWN ACCELERATION
    public static float deccel = 0; //-maxVelocity / slowTime;

    /// <summary>
    /// Constants are passed from SimulationManager from the savedSettings TextAsset object
    /// </summary>
    public static void setConstants(float objDist, float vel)
    {
        arrowMoveDist = objDist;
        objectVelocity = vel;
    }

    float marchTimer;
    const float marchTime = 11.0f;

    bool userInputted = false; //24-0319 SWITCH TO AUTOMATICALLY MOVING OBJECT
    bool forward;

    private void Awake()
    {
        transform.localScale = new Vector3(SimulationManager.pointSize, SimulationManager.pointSize, SimulationManager.pointSize);
    }

    // Start is called before the first frame update
    void Start()
    {
        velocity = 0;
        transform.SetPositionAndRotation(new Vector3(SimulationManager.getInstance().CurrentTrial().objX,
                                                     SimulationManager.getInstance().CurrentTrial().objY,
                                                     SimulationManager.getInstance().CurrentTrial().startingDist), transform.rotation);
        marchTimer = 0f;
        forward = SimulationManager.getInstance().CurrentTrial().start == Trial.RangeValue.CLOSE_START; // If starting close, object automatically starts moving forward.  If starting far, then opposite
    }

    private void Update()
    {
        if(marchTimer < marchTime)
        {
            marchTimer += Time.deltaTime;
        }


        if (marchTimer < marchTime) //make invisible with no motion until marching ends
        {
            GetComponent<MeshRenderer>().enabled = false;
        }
        else
        {

            //23-1211 TRIALS NOW STORE THEIR LIMITS
            float max = SimulationManager.getInstance().CurrentTrial().upperLimit;
            float min = SimulationManager.getInstance().CurrentTrial().lowerLimit;
            GetComponent<MeshRenderer>().enabled = true;

            //24-0319 SWITCH TO AUTOMATICALLY MOVING OBJECT AND ALLOW USER MOVMENT UPON KEY PRESS
            //if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.Return) ||
            //    Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.LeftArrow))
            if (Input.GetKey(KeyCode.Space))
                userInputted = true;

            if (userInputted)
            {

                ////Velocity will increase/decrease to a maximum speed to achieve an accelerated, smoother movement
                /*if (Input.GetKey(KeyCode.RightArrow))
                {
                    if (velocity < maxVelocity)
                        velocity += 5 * Time.fixedDeltaTime; //NOTE: FIXEDDELTATIME DIFFERENT FROM OTHER PROGRAMS
                    else
                        velocity = maxVelocity;
                }
                else if (Input.GetKey(KeyCode.LeftArrow))
                {
                    if (velocity > -maxVelocity)
                        velocity -= 5 * Time.fixedDeltaTime;
                    else
                        velocity = -maxVelocity;
                }
                else
                {
                    velocity = 0;
                }*/

                // 24-0403 REPLACED HOLD-DOWN FEATURE WITH STATIC MOVEMENTS
                if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    velocity = arrowMoveDist;
                }
                else if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    velocity = -arrowMoveDist;
                }
                else
                    velocity = 0;
            }
            // 24-0319 SWITCH TO AUTOMATICALLY MOVING OBJECT AND ALLOW USER MOVEMENT UPON KEY PRESS
            else
            {
                if (forward)
                {
                    // Equation is derrived from kinematics eq: (x - x0) = 1/2 (v-v0)t
                    if (transform.position.z >= (max - 0.5 * objectVelocity * slowTime))
                        velocity += deccel * Time.deltaTime;
                    else
                        velocity = objectVelocity * Time.deltaTime;
                }
                else
                {
                    // We want to start slowing down at a point where the decceleration will slow velocity to 0 over time until the end point
                    if (transform.position.z <= (min + 0.5 * objectVelocity * slowTime))
                        velocity -= deccel * Time.deltaTime;
                    else
                        velocity = -objectVelocity * Time.deltaTime;
                }
            }
            //add velocity to the z position of the object (previous experiments this was added to y position)
            transform.SetPositionAndRotation(transform.position + (Vector3.forward * velocity), transform.rotation);

            //if below the min dist, do not go any further
            if (transform.position.z <= min)
            {
                transform.SetPositionAndRotation(new Vector3(transform.position.x, transform.position.y, min), transform.rotation);
                forward = true;
            }
            //if above the max dist, do not go any further
            else if (transform.position.z >= max)
            {
                transform.SetPositionAndRotation(new Vector3(transform.position.x, transform.position.y, max), transform.rotation);
                forward = false;
            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {

    }

    /// <summary>
    /// For this experiment, getGuess() returns the difference between the HeightGuess Point's x position and the Agent's Right Shoulder x position
    /// </summary>
    /// <returns></returns>
    public float getGuess()
    {
        //print("Agent Right Shoulder: " + Agent.rightShoudler.transform.position.z);
        //print("HeightGuess Position: " + transform.position.z);
        return transform.position.z - Agent.rightShoudler.transform.position.z;
    }
}
