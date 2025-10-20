using System.Collections;
using System.Collections.Generic;
using System.Drawing.Printing;
using UnityEngine;

public class Trial
{
    //Change these paths if default file system architecture ever changes
    string motionPresentPath = "MP\\";
    string motionAbsentPath = "MA\\";

    string shortActorPath = "Short\\";
    string tallActorPath = "Tall\\";

    /*string fullBodyPath = "1. Full Body\\";
    string upperBodyPath = "2. Upper Body\\";
    string lowerBodyPath = "3. Lower Body\\";
    string anklesPath = "4. Ankles\\";*/

    //Keys for the conditions to get the csv
    string motionPresentKey = "MP";
    string motionAbsentKey = "MA";
    string shortActorKey = "ShortActor";
    string tallActorKey = "TallActor";
    string fullBodyKey = "FullBody";
    string upperBodyKey = "UpperBody";
    string lowerBodyKey = "LowerBody";
    string anklesKey = "Ankles";
    public enum Condition { FullBody, UpperBody, LowerBody, Ankles };

    public bool motion; //present/absent
    public bool actor; //tall/short
    public Condition condition;

    public RangeValue start; //far/close
    public Range range; //farther/closer

    #region ObjectValues
    public float startingDist;
    public float upperLimit;
    public float lowerLimit;
    public float objY;
    public float objX;
    private float answer;

    //IN THE 2D ARRAYS BELOW, THESE ENUM VALUES SHOULD CORRESPOND TO HOW THE DATA IS ENTERED
    //1ST DIMENSION
    public enum Range { Close, Far }; //Close should be first array, Far should be second array
    //2ND DIMENSION
    public enum RangeValue { LIMIT_LOW, LIMIT_HIGH, CLOSE_START, FAR_START, OBJ_Y, OBJ_X }; //elements in arrays should follow this order below:

    //                                                   //  LIMIT LOW      LIMIT HIGH    CLOSE START   FAR START     OBJ Y     OBJ Z
    //private static readonly float[,] shortActorVals = { { -655.1987991f,  1783.201201f, 106.8012009f, 1021.201201f, 1396.14f, 281.047f }, //CLOSE RANGE: limit low, limit high, close start, far start, obj Y, obj Z
    //                                                    { -456.1395517f,  1982.260448f, 305.8604483f, 1220.260448f, 1396.14f, 281.047f } }; //FAR RANGE
    //private static readonly float[,] tallActorVals = { {  -609.175067f,   1829.224933f, 152.824933f,  1067.224933f, 1554.92f, 264.19f }, 
    //                                                   {  -393.8721494f,  2044.527851f, 368.1278506f, 1282.527851f, 1554.92f, 264.19f } }; //obj y and z should be same for ranges

    //24-0403 LIMITS ARE NO LONGER EXTENDED FROM FAR AND CLOSE START POSITIONS
                                                       //  LIMIT LOW     LIMIT HIGH    CLOSE START   FAR START     OBJ Y     OBJ Z
    private static readonly float[,] shortActorVals = { { 106.8012009f,  1021.201201f, 106.8012009f, 1021.201201f, 1396.14f, 281.047f }, //CLOSE RANGE: limit low, limit high, close start, far start, obj Y, obj Z
                                                        { 305.8604483f,  1220.260448f, 305.8604483f, 1220.260448f, 1396.14f, 281.047f } }; //FAR RANGE
    private static readonly float[,] tallActorVals = { {  152.824933f,   1067.224933f, 152.824933f,  1067.224933f, 1554.92f, 264.19f },
                                                       {  368.1278506f,  1282.527851f, 368.1278506f, 1282.527851f, 1554.92f, 264.19f } }; //obj y and z should be same for ranges


    private static float actualReachDistanceSA = 663.53f;
    private static float actualReachDistanceTA = 717.6763918f;

    #endregion

    public Trial(bool _motion, bool _actor, Condition _condition, RangeValue _start, Range _range)
    {
        motion = _motion;
        actor = _actor;
        start = _start;
        range = _range;
        condition = _condition;
        answer = 0;

        //remove below code if extreme limits of range values are acceptable starting locations
        if (start != RangeValue.CLOSE_START && start != RangeValue.FAR_START) {
            throw new System.Exception("Start value is not a valid RangeValue for starting distance!");
        }

        //collect object values for this trial based on lists above
        startingDist = actor ? tallActorVals[((int)range), (int)start] : shortActorVals[((int)range), (int)start];
        lowerLimit = actor ? tallActorVals[(int)range, (int)RangeValue.LIMIT_LOW] : shortActorVals[(int)range, (int)RangeValue.LIMIT_LOW];
        upperLimit = actor ? tallActorVals[(int)range, (int)RangeValue.LIMIT_HIGH] : shortActorVals[(int)range, (int)RangeValue.LIMIT_HIGH];

        objY = actor ? tallActorVals[(int)range, (int)RangeValue.OBJ_Y] : shortActorVals[(int)range, (int)RangeValue.OBJ_Y];
        objX = actor ? tallActorVals[(int)range, (int)RangeValue.OBJ_X] : shortActorVals[(int)range, (int)RangeValue.OBJ_X];
    }

    public string getFilePath()
    {
        //construct the file path based on architecture provided by Researchers
        string path = "PL Display Files\\PL Horizontal Reach Actor Files\\Final Files\\";
        path += actor ? tallActorPath : shortActorPath;
        path += motion ? motionPresentPath : motionAbsentPath;
        /*path += condition == Condition.FullBody ? fullBodyPath :
                condition == Condition.UpperBody ? upperBodyPath :
                condition == Condition.LowerBody ? lowerBodyPath :
                condition == Condition.Ankles ? anklesPath : fullBodyPath; //default*/

        //construct the csv based on architecture provided by Researchers
        string csv_file = (motion ? motionPresentKey : motionAbsentKey) + "_";
        csv_file += condition == Condition.FullBody ? fullBodyKey :
                condition == Condition.UpperBody ? upperBodyKey :
                condition == Condition.LowerBody ? lowerBodyKey :
                condition == Condition.Ankles ? anklesKey : fullBodyKey; //default
        csv_file += "_" + (actor ? tallActorKey : shortActorKey) + ".csv";

        //throw new System.Exception("Unimplemented 'getFilePath()'");
        return path + csv_file;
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
        return actor ? actualReachDistanceTA : actualReachDistanceSA; //actor==true means tall actor
    }
}
