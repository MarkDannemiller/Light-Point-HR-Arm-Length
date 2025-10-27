using System.Collections;
using System.Collections.Generic;
using System.Drawing.Printing;
using UnityEngine;

public class Trial
{
    // Condition Setup
    public enum ActorHeight { Short, Tall };
    public enum ArmLength { Short, Long };
    //IN THE 2D ARRAYS BELOW, THESE ENUM VALUES SHOULD CORRESPOND TO HOW THE DATA IS ENTERED
    public enum Range { Close, Far }; //Close should be first array, Far should be second array
    public enum RangeValue { LIMIT_LOW, LIMIT_HIGH, CLOSE_START, FAR_START, OBJ_Y, OBJ_X }; //elements in arrays should follow this order below:

    // Location of Ranges and Values in Space:
    // Low Range: { (Limit Low)   (Close Start)  (Far Start)  (Limit High) }    High Range: { (Limit Low)  (Close Start)  (Far Start)  (Limit High) }
    // 24-0403 LIMITS ARE NO LONGER EXTENDED FROM FAR AND CLOSE START POSITIONS
                                                               //  8 ft                        3 ft
                                                               //  LIMIT LOW     LIMIT HIGH    CLOSE START  FAR START     OBJ Y       OBJ Z
    private static readonly float[,] shortActorShortArmsVals = { { -689.4205f,   1748.9795f,   72.5795f,    986.9795f,    1396.14f,   281.047f },   // Range.Close
                                                                 { -502.4395f,   1935.9605f,   259.5605f,   1173.9605f,   1396.14f,   281.047f } }; // Range.Far
    private static readonly float[,] tallActorShortArmsVals =  { { -647.5325f,   1790.8675f,   114.4675f,   1028.8675f,   1554.92f,   264.19f  },   // Range.Close
                                                                 { -445.7675f,   1992.6325f,   316.2325f,   1230.6325f,   1554.92f,   264.19f  } }; // Range.Far
    private static readonly float[,] shortActorLongArmsVals =  { { -614.9605f,   1823.4395f,   147.0395f,   1061.4395f,   1396.14f,   281.047f },   // Range.Close
                                                                 { -401.6995f,   2036.7005f,   360.3005f,   1274.7005f,   1396.14f,   281.047f } }; // Range.Far
    private static readonly float[,] tallActorLongArmsVals =   { { -573.0725f,   1865.3275f,   188.9275f,   1103.3275f,   1554.92f,   264.19f  },   // Range.Close
                                                                 { -345.0275f,   2093.3725f,   416.9725f,   1331.3725f,   1554.92f,   264.19f  } }; // Range.Far

    // Actual reach distances for error calculations
    private static float actualReachDistanceShortActorShortArms = 623.27f;
    private static float actualReachDistanceTallActorShortArms =  672.55f;
    private static float actualReachDistanceShortActorLongArms =  710.87f;
    private static float actualReachDistanceTallActorLongArms =   760.15f;


    //=========================================================================
    // Trial Parameters
    public ActorHeight actorHeight;
    public ArmLength armLength;
    public RangeValue start; // far start / close start
    public Range range;      // far range / close range

    // Object Values
    public float startingDist;
    public float upperLimit;
    public float lowerLimit;
    public float closeStart;
    public float farStart;
    public float objY;
    public float objX;
    private float answer;
    //=========================================================================

    public Trial(ActorHeight _height, ArmLength _armLength, RangeValue _start, Range _range)
    {
        actorHeight = _height;
        armLength = _armLength;
        start = _start;
        range = _range;
        answer = 0;  // Don't care

        //remove below code if extreme limits of range values are acceptable starting locations
        if (start != RangeValue.CLOSE_START && start != RangeValue.FAR_START) {
            throw new System.Exception("Start value is not a valid RangeValue for starting distance!");
        }

        float[,] arr; // Array of values for the current trial

        // Select the appropriate array based on actor height and arm length
        if (armLength == ArmLength.Short) {
            arr = actorHeight == ActorHeight.Short ? shortActorShortArmsVals : tallActorShortArmsVals;
        } else {
            arr = actorHeight == ActorHeight.Short ? shortActorLongArmsVals : tallActorLongArmsVals;
        }

        //collect object values for this trial based on lists above
        startingDist = arr[(int)range, (int)start];
        lowerLimit =   arr[(int)range, (int)RangeValue.LIMIT_LOW];
        upperLimit =   arr[(int)range, (int)RangeValue.LIMIT_HIGH];
        closeStart =   arr[(int)range, (int)RangeValue.CLOSE_START];
        farStart =     arr[(int)range, (int)RangeValue.FAR_START];

        objY = arr[(int)range, (int)RangeValue.OBJ_Y];
        objX = arr[(int)range, (int)RangeValue.OBJ_X];
    }

    public string getFilePath()
    {
        // Construct the file path based on path and file name architecture provided by Researchers
        string path = "PL Display Files\\actor_files\\";

        string actor_str = actorHeight == ActorHeight.Short ? "ShortActor":
                           actorHeight == ActorHeight.Tall  ? "TallActor" : "Invalid";
        string arm_str =   armLength   == ArmLength.Long    ? "LongArms"  :
                           armLength   == ArmLength.Short   ? "ShortArms" : "Invalid";
        path += "New_MA_Fullbody_" + actor_str + '_' + arm_str + "_25-0910.csv";
        return path;
    }

    public void setAnswer(float a)
    {
        answer = a;
    }

    public float getAnswer()
    {
        return answer;
    }

    public float getReachDistance()
    {
        if (armLength == ArmLength.Short) {
            return actorHeight == ActorHeight.Short ? actualReachDistanceShortActorShortArms : actualReachDistanceTallActorShortArms;
        } else {
            return actorHeight == ActorHeight.Short ? actualReachDistanceShortActorLongArms : actualReachDistanceTallActorLongArms;
        }
    }
}
