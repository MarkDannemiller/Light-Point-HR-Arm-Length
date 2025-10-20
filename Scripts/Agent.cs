using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class Agent : MonoBehaviour
{

    public List<LightPoint> points;
    public float time = 0;
    public string csvFile;

    public GameObject lightPointObj;
    public static GameObject rightShoudler { get; private set; }

    private int rows; //should be number in excel file - 2

    public float pointSize;
    public Material pointMat;

    private void Awake()
    {
        print("AGENT set point size to " + SimulationManager.pointSize);
        pointSize = SimulationManager.pointSize; //set size to size specified from main menu
        rightShoudler = null;
    }

    // Start is called before the first frame update
    void Start()
    {
        csvFile = SimulationManager.resourcePath + "Resources\\" + SimulationManager.getInstance().CurrentTrial().getFilePath();
        print("Acquired CSV File: " + csvFile);
        points = PointsFromCsv(csvFile); //get points from csv file and store in list of points
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        //For this experiment, we do not want time to go to 0
        /*if (rowIndexFromTime(time) > rows)
            time = 0;*/
        int frame = rowIndexFromTime(time);
        //print(frame);
        foreach(LightPoint lp in points)
        {
            lp.setPositionFromFrame(frame);
        }
    }


    private List<LightPoint> PointsFromCsv(string filename)
    {
        StreamReader reader = new StreamReader(filename);
        string datastring = reader.ReadLine(); //pass first line as it will not be needed
        if (datastring == null)
            return null; //return if nothing is parsed

        string[] pointNameRow = datastring.Split(',');
        List<LightPoint> returnPoints = new List<LightPoint>(); //create blank list for returned points

        //iterate from column 1 (c=0 is time column) and get all names of every point (count by 3 to get to a new X_Point_Name)
        for (int i = 1; i < pointNameRow.Length; i+=3)
        {
            string p = pointNameRow[i];
            p = p.Remove(0,2); //remove the 'X_' part of the name

            //create new gameobject, set parent to this object, and add lightpoint component to list
            GameObject newObj = Instantiate(lightPointObj);
            newObj.GetComponent<LightPoint>().SetValues(p, new List<Vector3>(), pointSize, pointMat);
            newObj.transform.parent = transform;//set parent to transform of this agent object
            //print("adding " + p);
            returnPoints.Add(newObj.GetComponent<LightPoint>()); //add new point to the list with name

            //set "Right Shoulder" if found in file
            if (p == "Right_Sho")
            {
                print("Right shoulder found at index: " + i);
                rightShoudler = newObj;

                //get rid of shoulder object if performing a lower body condition
                if(SimulationManager.getInstance().CurrentTrial().condition != Trial.Condition.UpperBody ||
                   SimulationManager.getInstance().CurrentTrial().condition != Trial.Condition.FullBody)
                rightShoudler.SetActive(false);
            }
        }


        int rnum = 0; //for keeping track of row number

        bool endOfFile = false;
        while(!endOfFile)
        {
            rnum++; //start at 1
            datastring = reader.ReadLine();
            if(datastring == null)
            {
                endOfFile = true;
                break;
            }

            string[] values = datastring.Split(',');
            for (int i = 1; i + 2 < values.Length; i += 3)
            {
                try
                {
                //print(values[i]);
                    float x = float.Parse(values[i]);
                    float y = float.Parse(values[i + 2]);
                    float z = float.Parse(values[i + 1]);
                    Vector3 newval = new Vector3(x, y, z);
                    returnPoints[(i - 1)/3].addFrame(newval); //add this point to the point list it belongs to (index of points start 1 before this due to time column)
                }
                catch
                {
                    print("CRITICAL ERROR! FIELD IN FILE AT INDEX (" + rnum + ',' + i + ") CANNOT BE CONVERTED TO TYPE FLOAT");
                    return returnPoints;
                }
            }
        }
        rows = rnum-2;
        return returnPoints;
    }

    /// <summary>
    /// this method returns the row index based on a time.  In our .csv files, the first column denotes time and the rest denote the position of the objects for every 0.01 of a second.
    /// Thus, second 0.00 would correspond to the second row of our time column (first is the title "Time").  The index then would be "0", as that represents the FIRST entry of our arrays and lists
    /// </summary>
    /// <param name="t"></param>
    private int rowIndexFromTime(float t)
    {
        int row = Mathf.FloorToInt(t * 100);
        return row;
    }
}
