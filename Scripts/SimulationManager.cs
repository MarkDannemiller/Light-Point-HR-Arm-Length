using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Camera = UnityEngine.Camera;
//using SimpleFileBrowser;

public class SimulationManager : MonoBehaviour
{
    public string partID; //participant id as defined by experimenter
    public string savePath; //save path to store .csv file set by experimenter
    public static string resourcePath; //path leading to the resources
    public static string workbookPath = "Resources\\PL HR Arm Length Program Output.xlsx"; //resource path with workbook extention
    //public static string workbookPath = "PL Test Results.xlsx"; //resource path with workbook extention
    public static TextAsset pathStoreFile; //text asset to store save path between sessions
    public static TextAsset savedSettings; //23-1226 ADDED TO SAVE CAM DIST AND POINT SIZE (WILL BE EXPANDED FOR FUTURE SAVED SETTINGS)

    public WorkingPath pathSelector;

    //enum for all scene types this program will utilize
    public enum scene { Start, Instructions, LoadScreen, Animation, Trial, End } //Animation not used for this version of the app

    public scene currentScene; //current working scene
    public List<scene> loadOrder; //order of loading for entire experiment.  To be set in start menu
    public int sceneIndex; //index of current scene in our load order

    //enum for all types of trial "set" types
    //NOTE: to add a new set type, also update the dropdown in the "Start" scene and the setMovingSetByDropDown() method
    //public enum TrialType { Standing, SquattingDemo, FlutterDemo, TwistingDemo }
    //all file paths for each set type.  NOTE: update this when adding a new set and update getPathOfMoving() method
    //public string[] filepaths = { "PL Program Files/Just Standing Actor.csv", "PL Program Files/Squatting Demo.csv", "PL Program Files/Flutter Demo.csv", "PL Program Files/Twisting Demo.csv" };

    //define actor parameter for trial as common names
    const bool TALL_ACTOR = true;
    const bool SHORT_ACTOR = false;

    public Trial.Condition selected_condition;
    public bool selected_motion; //motion present or absent

    public List<Trial> trialOrder;
    public int trialIndex;

    public static SimulationManager instance; //only initialize one of this class throughout whole program
    public bool debug_mode;

    public float timer;
    public float sceneWait;

    //times in seconds for program to wait until allowing input from user
    static float loadWait = 3;
    static float animWait = 20;
    //float instructionWait = 30;
    static float instructionWait = 5;
    //static float trialWait = 10;
    static float trialWait = 3;
    static float endWait = 2; //time before program can be closed

    private static float cameraSize = 8500;
    public static float pointSize = 30;

    public XLWorkbook Workbook;
    public IXLWorksheet MasterWorksheet;
    int NumberOfLastRowMaster;
    int NumberOfLastRowSeparated;

    int MP_COL = 1;
    int MA_COL = 77;
    int FULL_BODY_COL = 1;
    int UPPER_BODY_COL = 20;
    int LOWER_BODY_COL = 39;
    int ANKLES_COL = 40;

    private bool instruction_text_second_phase = false; //23-1213 ADDED SO THAT DURING INSTRUCTION SCREEN THE FIRST CTRL+ENTER WILL MAKE TEXT APPEAR
    private GameObject instruction_text_low;
    private static GameObject trial_continue;
    private static float march_time = 11; //24-0201 AMOUNT OF TIME DURING HORIZONTAL REACH FOR MOVING TRIAL TO COMPLETE MARCH
    public static void setWorkingPath(string path)
    {
        resourcePath = path;
        pathStoreFile = new TextAsset(resourcePath + "SavePath.txt");
        importSettings(); //grab settings from Settings text file

        try
        {
            File.WriteAllText(Application.persistentDataPath + "workingPath.txt", path);
            try
            {
                print(resourcePath + workbookPath);
                getInstance().Workbook = new XLWorkbook(resourcePath + workbookPath);
                getInstance().MasterWorksheet = getInstance().Workbook.Worksheet("Master Sheet"); //23-0630 MODIFIED TO MULTIPLE SHEETSs
                getInstance().NumberOfLastRowMaster = getInstance().MasterWorksheet.LastRowUsed().RowNumber();
            }
            catch
            {
                print("ERROR: Cannot open excel file");
            }
            UnityEngine.UI.Text text = GameObject.Find("CurrentPathText").GetComponent<UnityEngine.UI.Text>();
            text.text = "Current Path:\n" + resourcePath;
        }
        catch
        {
            print("ERROR, could not write to persistent data path!");
        }
    }

    private void Awake()
    {
        debug_mode = false;

        //resourcePath = Application.streamingAssetsPath + "\\Resources";
        //print(resourcePath);
        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        if(currentScene == scene.Start)
        {
            try
            {
                resourcePath = File.ReadAllText(Application.persistentDataPath + "workingPath.txt");
                //data = new TextAsset(resourcePath + "Data.txt");
                pathStoreFile = new TextAsset(resourcePath + "SavePath.txt");
                importSettings(); //grab settings from Settings text file
            }
            catch
            {
                print("ERROR! NO WORKING PATH SET");
                pathSelector.SelectFile(); //23-1226 ADDED TO AUTO PROMPT USER TO SELECT PATH UPON STARTUP
            }


            //print("starting menu");
            sceneIndex = 0;
            trialIndex = -1;

            savePath = pathStoreFile.text; //set save path to the stored path (so that path is remembered)

            UnityEngine.UI.Text text = GameObject.Find("CurrentPathText").GetComponent<UnityEngine.UI.Text>();
            text.text = "Current Path:\n" + resourcePath;

            loadOrder = new List<scene>() { 
                scene.Start,
                scene.Instructions,
                scene.LoadScreen,
                scene.Trial,
                scene.LoadScreen,
                scene.Trial,
                scene.LoadScreen,
                scene.Trial,
                scene.LoadScreen,
                scene.Trial,
                scene.LoadScreen,
                scene.Trial,
                scene.LoadScreen,
                scene.Trial,
                scene.LoadScreen,
                scene.Trial,
                scene.LoadScreen,
                scene.Trial,
                scene.End };
        }
        else if(currentScene == scene.Trial)
        {
            print("find text here");
            trial_continue = GameObject.Find("ContinuePrompt");
            if(getInstance().CurrentTrial().motion)
            {
                trial_continue.SetActive(false);
            }
        }

        Camera proctor_cam = GameObject.Find("Proctor Camera").GetComponent<Camera>();
        proctor_cam.orthographicSize = cameraSize;

        //Camera participant_cam = GameObject.Find("Participant Camera").GetComponent<Camera>();
        //participant_cam.orthographicSize = cameraSize;
        //print("Changed size to" + cameraSize);
    }

    void Start()
    {
        /*if (Display.displays.Length > 1)
        {
            Camera proctor_cam = GameObject.Find("Proctor Camera").GetComponent<Camera>();
            proctor_cam.targetDisplay = 0;
            Display.displays[0].Activate();

            Camera participant_cam = GameObject.Find("Participant Camera").GetComponent<Camera>();
            participant_cam.targetDisplay = 1;
            Display.displays[1].Activate();
        }*/
    }

    public static SimulationManager getInstance()
    {
        return instance;
    }

    //For Data view scene
    public static void viewData() { SceneManager.LoadScene("DataView"); }
    public static void loadMenu() { SceneManager.LoadScene("Start"); }

    #region Settings
    private static void importSettings()
    {
        //grab settings from Settings text file
        try
        {
            savedSettings = new TextAsset(File.ReadAllText(resourcePath + "\\Resources\\Settings.txt")) { name = "Settings" };
            var settingsData = savedSettings.text.Split(',');
            cameraSize = float.Parse(settingsData[0]);
            pointSize = float.Parse(settingsData[1]);
            DistGuess.setConstants(float.Parse(settingsData[2]), float.Parse(settingsData[3])); //Arrow key move dist, object velocity
            //add additional settings here

            UnityEngine.UI.InputField camField = GameObject.Find("CameraSizeInput").GetComponent<UnityEngine.UI.InputField>();
            UnityEngine.UI.InputField pointField = GameObject.Find("PointSizeInput").GetComponent<UnityEngine.UI.InputField>();
            UnityEngine.UI.InputField arrowDistField = GameObject.Find("ArrowMoveInput").GetComponent<UnityEngine.UI.InputField>();
            UnityEngine.UI.InputField objVelField = GameObject.Find("ObjectVelocityInput").GetComponent<UnityEngine.UI.InputField>();

            ((UnityEngine.UI.Text) camField.placeholder).text = "Camera Dist: " + cameraSize.ToString(); //set placeholder text
            ((UnityEngine.UI.Text) pointField.placeholder).text = "Point Size: " + pointSize.ToString(); //set placeholder text
            ((UnityEngine.UI.Text)arrowDistField.placeholder).text = "Arrow Dist: " + DistGuess.arrowMoveDist; //set placeholder text
            ((UnityEngine.UI.Text)objVelField.placeholder).text = "Obj Velocity: " + DistGuess.objectVelocity; //set placeholder text

        }
        catch
        {
            print("Settings file not found!  Exporting settings...");
            exportSettings();
        }
    }

    private static void exportSettings()
    {
        UnityEngine.UI.InputField camField = GameObject.Find("CameraSizeInput").GetComponent<UnityEngine.UI.InputField>();
        UnityEngine.UI.InputField pointField = GameObject.Find("PointSizeInput").GetComponent<UnityEngine.UI.InputField>();
        UnityEngine.UI.InputField arrowDistField = GameObject.Find("ArrowMoveInput").GetComponent<UnityEngine.UI.InputField>();
        UnityEngine.UI.InputField objVelField = GameObject.Find("ObjectVelocityInput").GetComponent<UnityEngine.UI.InputField>();

        ((UnityEngine.UI.Text)camField.placeholder).text = "Camera Dist: " + cameraSize.ToString(); //set placeholder text
        ((UnityEngine.UI.Text)pointField.placeholder).text = "Point Size: " + pointSize.ToString(); //set placeholder text
        ((UnityEngine.UI.Text)arrowDistField.placeholder).text = "Arrow Dist: " + DistGuess.arrowMoveDist; //set placeholder text
        ((UnityEngine.UI.Text)objVelField.placeholder).text = "Obj Velocity: " + DistGuess.objectVelocity; //set placeholder text

        camField.text = "";
        pointField.text = "";
        arrowDistField.text = "";
        objVelField.text = "";

        string dataToSave = cameraSize.ToString() + "," + pointSize.ToString() + "," + DistGuess.arrowMoveDist.ToString() + "," + DistGuess.objectVelocity.ToString();
        print("Exporting settings: " + dataToSave);
        File.WriteAllText(resourcePath + "\\Resources\\Settings.txt", dataToSave);
    }

    public void setCameraSize()
    {
        UnityEngine.UI.InputField camField = GameObject.Find("CameraSizeInput").GetComponent<UnityEngine.UI.InputField>();
        print("changed camera size to " + camField.text + " from " + cameraSize);
        cameraSize = float.Parse(camField.text, System.Globalization.NumberStyles.Number); //convert text to float using standard number styles
        exportSettings();
    }

    public void setPointSize()
    {
        UnityEngine.UI.InputField pointField = GameObject.Find("PointSizeInput").GetComponent<UnityEngine.UI.InputField>();
        print("changed point size to " + pointField.text + " from " + pointSize);
        pointSize = float.Parse(pointField.text, System.Globalization.NumberStyles.Number); //convert text to float using standard number styles
        exportSettings();
    }

    public void setArrowDist()
    {
        UnityEngine.UI.InputField arrowDistField = GameObject.Find("ArrowMoveInput").GetComponent<UnityEngine.UI.InputField>();
        print("changed arrow key move distance to " + arrowDistField.text + " from " + DistGuess.arrowMoveDist);
        DistGuess.setConstants(float.Parse(arrowDistField.text, System.Globalization.NumberStyles.Number), DistGuess.objectVelocity); //convert text to float using standard number styles
        exportSettings();
    }

    public void setObjVelocity()
    {
        UnityEngine.UI.InputField objVelField = GameObject.Find("ObjectVelocityInput").GetComponent<UnityEngine.UI.InputField>();
        print("changed object velocity to " + objVelField.text + " from " + DistGuess.objectVelocity);
        DistGuess.setConstants(DistGuess.arrowMoveDist, float.Parse(objVelField.text, System.Globalization.NumberStyles.Number)); //convert text to float using standard number styles
        exportSettings();
    }

    #endregion

    // Update is called once per frame
    void Update()
    {

        //manage debug mode which enables extra data display during experiments // ADDED ON 23-0629 TO IMPLEMENT DEBUG MODE
        if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && (Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.LeftAlt)) && Input.GetKeyDown(KeyCode.D))
        {
            toggleDebug();
        }

        timer += Time.deltaTime;
        if(Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
        {
            if(Input.GetKeyDown(KeyCode.Return) && (timer >= sceneWait || Input.GetKey(KeyCode.T))) //added test skip button code on 6/29/2023
            {
                //CATCH THE CASE WHERE PROGRAM IS IN INSTRUCTION VIEW AND THE BOTTOM TEXT NEEDS TO BE DISPLAYED FIRST
                if (currentScene == scene.Instructions && !instruction_text_second_phase)
                {
                    instruction_text_low.SetActive(true);
                    instruction_text_second_phase = true;
                    return;
                }
                loadScene(true);
                return;
            }
            else if(Input.GetKeyDown(KeyCode.Period))
            {
                print("loading backwards");
                loadScene(false);
                return;
            }
            else if(Input.GetKeyDown(KeyCode.S))
            {
                saveDataToCSV(); //23-0213 ADD CTRL+S SAVE FUNCTIONALITY
            }
        }

        //if scene is trial, update guess in the current set with the height of the guess object in the current scene
        if(currentScene == scene.Trial)
        {
            DistGuess sceneHeight = FindObjectOfType<DistGuess>();
            trialOrder[trialIndex].setAnswer(sceneHeight.getGuess());
            //print(sceneHeight.getGuess()); //print for DEBUG
            //24-0201 Turn text on after march time completes
            if(timer > march_time)
                trial_continue.SetActive(true);
        }
        if(currentScene == scene.LoadScreen && timer >= loadWait)
            loadScene(true);
        else if (currentScene == scene.Animation && timer >= animWait)
            loadScene(true);
    }

    //Deprecated in favor of RandomizeList()
    /*public List<Set> ShuffleList(List<Set> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Set temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
        return list;
    }*/

    //Called to initialize trials based on condition and set number of last row
    void setUpTrials()
    {
        print("Setting up trials...");
        trialOrder = new List<Trial>();

        setConditionByDropdown(); //set initial value of our working set from the dropdown

        Trial farthestFarStartTallTrial = new Trial(selected_motion, TALL_ACTOR, selected_condition, Trial.RangeValue.FAR_START, Trial.Range.Far);
        Trial nearestFarStartTallTrial = new Trial(selected_motion, TALL_ACTOR, selected_condition, Trial.RangeValue.FAR_START, Trial.Range.Close);
        Trial farthestNearStartTallTrial = new Trial(selected_motion, TALL_ACTOR, selected_condition, Trial.RangeValue.CLOSE_START, Trial.Range.Far);
        Trial nearestNearStartTallTrial = new Trial(selected_motion, TALL_ACTOR, selected_condition, Trial.RangeValue.CLOSE_START, Trial.Range.Close);

        Trial farthestFarStartShortTrial = new Trial(selected_motion, SHORT_ACTOR, selected_condition, Trial.RangeValue.FAR_START, Trial.Range.Far);
        Trial nearestFarStartShortTrial = new Trial(selected_motion, SHORT_ACTOR, selected_condition, Trial.RangeValue.FAR_START, Trial.Range.Close);
        Trial farthestNearStartShortTrial = new Trial(selected_motion, SHORT_ACTOR, selected_condition, Trial.RangeValue.CLOSE_START, Trial.Range.Far);
        Trial nearestNearStartShortTrial = new Trial(selected_motion, SHORT_ACTOR, selected_condition, Trial.RangeValue.CLOSE_START, Trial.Range.Close);

        trialOrder = new List<Trial> { farthestFarStartTallTrial, nearestFarStartTallTrial, farthestNearStartTallTrial, nearestNearStartTallTrial,
                                       farthestFarStartShortTrial, nearestFarStartShortTrial, farthestNearStartShortTrial, nearestNearStartShortTrial };
        trialOrder = RandomizeList(trialOrder);

        try
        {
            //initialize edit of excel workbook
            print(resourcePath + workbookPath);
            Workbook = new XLWorkbook(resourcePath + workbookPath);
            MasterWorksheet = Workbook.Worksheet("Master Sheet"); //23-0630 MODIFIED TO MULTIPLE SHEETS
            NumberOfLastRowMaster = MasterWorksheet.LastRowUsed().RowNumber(); //23-0630 MODIFIED TO MULTIPLE SHEETS

            //23-0630 MODIFIED TO MULTIPLE SHEETS
            //23-1210 Changed to just 1 Number of Last Rows
            NumberOfLastRowSeparated = getSeparatedWorkbook().LastRowUsed().RowNumber();
        }
        catch
        {
            print("ERROR: Cannot open excel file");
        }
    }

    //RANDOMIZATION SWITCHED TO BETTER VERSION FROM PSYCHOLOGY DISSERTATION EXP 1 & 2. SWITCHED ON 6/29/2023 SEE PYTHON IMPLEMENTATION FOR BENEFITS OF THIS ALG
    //Randomizes a list similar to drawing an item out of a hat. loop through drawing random trial out of hat and adding to order
    public List<Trial> RandomizeList(List<Trial> list)
    {
        List<Trial> random_list = new List<Trial>();    //random list to return later
        int loopCount = list.Count;

        for (int i = 0; i < loopCount; i++)
        {
            int randomIndex = Random.Range(0, list.Count);  //random index between 0 and the trials that are left
            random_list.Add(list[randomIndex]);             //add the random item to our random list
            list.Remove(list[randomIndex]);                 //remove the random trial from available trials
        }

        return random_list;
    }

    //return current working set
    public Trial CurrentTrial()
    {
        return trialOrder[trialIndex];
    }

    public void loadScene(bool direction)
    {
        if (currentScene == scene.Start)
            setUpTrials();

        if(currentScene == scene.End)
            saveDataToCSV(); //run a save before going to start menu


        timer = 0;
        //24-0213 REMOVE SAVE DURING PROGRAM DUE TO TAKING TOO LONG
        //saveDataToCSV(); //run a save before loading next scene
        //saveRawData(); //maybe include this if method is refined to not append every time

        if (direction)
        {

            sceneIndex++;
            if (sceneIndex >= loadOrder.Count)
            {
                instance = null;
                Cursor.visible = true; //23-0629 FROM DISSERTATION SOFTWARE
                SceneManager.LoadScene("Start");
                Destroy(this);
                return;
            }

            //if next scene is a trial, move set index by one
            if (loadOrder[sceneIndex] == scene.Trial)
                trialIndex++;
        }
        else
        {
             sceneIndex--;

            //to ensure the begininning holds these values true
            if (sceneIndex <= 0)
            {
                sceneIndex = 0;
                trialIndex = -1;
                //return;
            }

            //when loading forward, set increases by one after trial, so when reversing to a trial, we need to decrease by 1
            if (loadOrder[sceneIndex] == scene.LoadScreen)
                sceneIndex--;

            //when loading forward, set increases by one after trial, so when reversing to a trial, we need to decrease by 1
            if (loadOrder[sceneIndex] == scene.Trial && trialIndex != 0)
                trialIndex--;
        }

        scene nextScene = loadOrder[sceneIndex];
        currentScene = nextScene;
        switch (nextScene)
        {
            case scene.Start:
                sceneWait = 0;
                Cursor.visible = true; //23-0629 ADDED FROM DISSERTATION TO FIX CURSOR VISIBILITY ISSUES
                SceneManager.LoadScene("Start");
                break;
            case scene.Trial:
                sceneWait = trialWait;
                Cursor.visible = false; //23-0629 ADDED FROM DISSERTATION TO FIX CURSOR VISIBILITY ISSUES
                SceneManager.LoadScene("Trial");
                break;
            case scene.Animation:
                sceneWait = trialWait;
                Cursor.visible = false; //23-0629 ADDED FROM DISSERTATION TO FIX CURSOR VISIBILITY ISSUES
                SceneManager.LoadScene("Animation");
                break;
            case scene.Instructions:
                //23-0827 FIXED SECOND HALF OF DATA NOT SAVING
                trialIndex = sceneIndex < 5 ? -1 : trialIndex; //23-0629 ADDED FROM DISSERTATION SOFTWARE TO FIX MOVING BACKWARDS
                sceneWait = instructionWait;
                instruction_text_second_phase = false;
                Cursor.visible = false; //23-0629 ADDED FROM DISSERTATION TO FIX CURSOR VISIBILITY ISSUES
                SceneManager.LoadScene("Instructions");
                break;
            case scene.LoadScreen:
                sceneWait = loadWait;
                Cursor.visible = false; //23-0629 ADDED FROM DISSERTATION TO FIX CURSOR VISIBILITY ISSUES
                SceneManager.LoadScene("LoadScreen");
                break;
            case scene.End:
                //saveRawData(); //save raw data at end of program
                sceneWait = endWait;
                Cursor.visible = false; //23-0629 ADDED FROM DISSERTATION TO FIX CURSOR VISIBILITY ISSUES
                SceneManager.LoadScene("End");
                break;
            default:
                print("Error! Scene unrecognized");
                break;
        }
    }

    //NOT RELEVANT FOR THIS EXPERIMENT
    /*public string getFilePathOfMoving()
    {
        if (movingType == TrialType.Standing)
            return filepaths[0];
        else if (movingType == TrialType.SquattingDemo)
            return filepaths[1];
        else if (movingType == TrialType.FlutterDemo)
            return filepaths[2];
        else if (movingType == TrialType.TwistingDemo)
            return filepaths[3];
        else
            return filepaths[0]; //else return standing
    }*/

    public void setPartIDByText()
    {
        UnityEngine.UI.InputField field = GameObject.Find("ParticipantIDField").GetComponent<UnityEngine.UI.InputField>();
        partID = field.text;
    }

    public void setConditionByDropdown()
    {
        UnityEngine.UI.Dropdown drop = FindObjectOfType<UnityEngine.UI.Dropdown>(); //should only be ONE DROPDOWN object
        switch(drop.value)
        {
            case 0:
                selected_condition = Trial.Condition.FullBody;
                selected_motion = true;
                break;
            case 1:
                selected_condition = Trial.Condition.UpperBody;
                selected_motion = true;
                break;
            case 2:
                selected_condition = Trial.Condition.LowerBody;
                selected_motion = true;
                break;
            case 3:
                selected_condition = Trial.Condition.Ankles;
                selected_motion = true;
                break;
            case 4:
                selected_condition = Trial.Condition.FullBody;
                selected_motion = false;
                break;
            case 5:
                selected_condition = Trial.Condition.UpperBody;
                selected_motion = false;
                break;
            case 6:
                selected_condition = Trial.Condition.LowerBody;
                selected_motion = false;
                break;
            case 7:
                selected_condition = Trial.Condition.Ankles;
                selected_motion = false;
                break;
            default:
                print("Condition Dropdown unrecognized!");
                selected_condition = Trial.Condition.FullBody;
                break;
        }
    }

    //23-0629 ADDED FROM DISSERTATION PROJECT TO IMPLEMENT DEBUG MODE
    void toggleDebug()
    {
        debug_mode = !debug_mode;
    }

    public void setParticipantID(string id)
    {
        partID = id;
    }

    /// <summary>
    /// sets the save folder both during this instance of the program and for all instances of the program
    /// Also exports the file (duplicates excel stored in game files to specified path)
    /// </summary>
    public void setSavePathAndExport(string _path)
    {
        //savePath = EditorUtility.OpenFolderPanel("Select Save Folder", "", "");
        savePath = _path;
        
        //UnityEngine.UI.Text text = GameObject.Find("CurrentPathText").GetComponent<UnityEngine.UI.Text>();
        //text.text = "Current Path:\n" + savePath;

        //File.WriteAllText(AssetDatabase.GetAssetPath(pathStoreFile), savePath);
        File.WriteAllText(resourcePath + "\\Resources\\" + pathStoreFile.name + ".txt", savePath);

        //EditorUtility.SetDirty(pathStoreFile);

        try
        {
            //File.Copy(System.IO.Directory.GetCurrentDirectory() + workbookPath, savePath + "\\PL Test Results.xlsx");
            File.Copy(resourcePath + workbookPath, savePath + "\\PL Test Results.xlsx");

            print("successful export");
        }
        catch
        {
            try
            {
                File.Delete(savePath + "\\PL Test Results.xlsx");
                File.Copy(resourcePath + workbookPath, savePath + "\\PL Test Results.xlsx");
                print("successful export");
            }
            catch
            {
                print("Could not export Spreadsheet!!!");
            }
        }
        //Deprecated because this method now just exports the excel sheet.  The working path is set for the program.
        /*//initialize edit of excel workbook
        Workbook = new XLWorkbook(savePath + "/PL Test Results.xlsx");
        //Workbook = new XLWorkbook(savePath + "/output.xlsx");
        Worksheet = Workbook.Worksheet("Master Sheet");
        NumberOfLastRow = Worksheet.LastRowUsed().RowNumber();*/
    }

    /// <summary>
    /// Sets the formula for a specific cell to the AVERAGE of a list of cell names (A1, B7, DD6, etc)
    /// </summary>
    /// <param name="CellForNewData"></param>
    /// <param name="cells"></param>
    void SetAverageFormula(IXLCell CellForNewData, List<string> cells)
    {
        string FORMULA = "=AVERAGE("; //beginning of average string
        int index = 0;
        foreach (string cellName in cells)
        {
            index++;
            if (index != cells.Count)
                FORMULA = FORMULA + cellName + ",";
            else
                FORMULA = FORMULA + cellName;
        }
        //FORMULA.Remove(FORMULA.Length-1); //remove end comma
        FORMULA = FORMULA + ")";
        CellForNewData.FormulaA1 = FORMULA;
    }

    public IXLWorksheet getSeparatedWorkbook()
    {
        //construct current workbook name based on condition
        string workbook = selected_motion ? "MP_" : "MA_";
        workbook += selected_condition == Trial.Condition.FullBody ? "FullBody" :
                    selected_condition == Trial.Condition.UpperBody ? "UpperBody" :
                    selected_condition == Trial.Condition.LowerBody ? "LowerBody" :
                    selected_condition == Trial.Condition.Ankles ? "AnklesOnly" : "FullBody"; //default
        workbook += "_Data_Separated";

        print("Workbook Chosen: " + workbook);
        return Workbook.Worksheet(workbook);
    }

    public GameObject save_canvas;

    //save all participant answers to a csv
    public void saveDataToCSV()
    {
        save_canvas.SetActive(true);
        print("Starting workbook save...");
        //StartCoroutine("saveCoroutine");

        try
        {
            //print(setOrder.Count);

            int cNum;


            IXLWorksheet SeparatedWorksheet = getSeparatedWorkbook();

            cNum = 1; //23-0630 MODIFIED TO MULTIPLE SHEETS
            int c = cNum;
            IXLCell CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
            CellForNewData.SetValue(partID);
            //print(CellForNewData.GetValue<string>());

            //DATA IN SEPARATED SPREADSHEET IS SPLIT BETWEEN SMALL AND TALL ACTORS
            List<Trial> SATrialOrder = new List<Trial>();
            List<Trial> TATrialOrder = new List<Trial>();
            List<int> SAIndeces = new List<int>();
            List<int> TAIndeces = new List<int>();

            //THUS, WE NEED TO SPLIT THE DATA INTO THE TWO GROUPS AND KEEP TRACK OF THE INDECES THAT EACH TRIAL WAS FOUND AT
            for (int i = 0; i < trialOrder.Count; i++)
            {
                Trial trial = trialOrder[i];
                //actor==true means Tall Actor
                if (trial.actor)
                {
                    TATrialOrder.Add(trial);
                    TAIndeces.Add(i);
                }
                else
                {
                    SATrialOrder.Add(trial);
                    SAIndeces.Add(i);
                }
            }


            int trialOrderNum = 0;

            for (int i = 0; i < trialOrder.Count; i++)
            {
                Trial t = trialOrder[i];

                if (i < SATrialOrder.Count)
                {
                    trialOrderNum = SAIndeces[i]; //collect index of this trial in the Short Actor group
                }
                else
                {
                    //SHOULD THROW ERROR IF SOMEHOW THERE ARE TOO MANY TRIALS IN TRIAL ORDER
                    if (i - SATrialOrder.Count >= TAIndeces.Count)
                    {
                        print("Trials in the Trial Order exceeded allotted amount of indeces in Tall Actor Group, " + (i - SATrialOrder.Count) + ">" + (TAIndeces.Count - 1));
                        break;
                        //throw new System.IndexOutOfRangeException("Trials in the Trial Order exceeded allotted amount of indeces in Tall Actor Group");
                    }

                    trialOrderNum = TAIndeces[i - SATrialOrder.Count]; //collect index of this trial in the Tall Actor group (shift by short actor count)
                }

                //When passing over from SA to TA, c needs to increment to pass over gap in spreadsheet
                if (i == SATrialOrder.Count)
                    c += 3;

                //NAME
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Trial_Type = "";
                Trial_Type += t.range == Trial.Range.Far ? "farther range " : "closer range ";
                Trial_Type += t.start == Trial.RangeValue.FAR_START ? "far start" : "close start";
                CellForNewData.SetValue(Trial_Type);

                //TRIAL ORDER NUMBER
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                CellForNewData.SetValue(trialOrderNum + 1);

                //DISTANCE
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                float Object_Distance = t.getAnswer();
                CellForNewData.SetValue(Object_Distance);
                //gets the cell name of the height cell and adds it to the list for calculating average
                string distCellName = CellForNewData.Address.ToString();

                //DIFFERENCE SCORE
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Difference_Score = "=" + distCellName + "-" + t.getReachDistance().ToString();
                CellForNewData.FormulaA1 = (Difference_Score);
                //gets the cell name of the difference score cell and adds it to the list for calculating average
                string diffScoreCell = CellForNewData.Address.ToString();

                //DIFFERENCE RATIO
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Difference_Ratio = "=" + distCellName + "/" + t.getReachDistance().ToString();
                CellForNewData.FormulaA1 = (Difference_Ratio);
                //gets the cell name of the difference ratio cell and adds it to the list for calculating average
                string diffRatioCell = CellForNewData.Address.ToString();

                //ABSOLUTE DIFFERENCE SCORE
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Absolute_Difference_Score = "=ABS(" + distCellName + "-" + t.getReachDistance().ToString() + ")";
                CellForNewData.FormulaA1 = (Absolute_Difference_Score);
                //gets the cell name of the absolute difference score cell and adds it to the list for calculating average
                string absDiffScoreCell = CellForNewData.Address.ToString();

                //ABSOLUTE DIFFERENCE RATIO
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Absolute_Difference_Ratio = "=ABS((" + diffRatioCell + ")- 1)";
                CellForNewData.FormulaA1 = (Absolute_Difference_Ratio);
                //gets the cell name of the absolute difference ratio cell and adds it to the list for calculating average
                string absDiffRatioCell = CellForNewData.Address.ToString();

            }

            //WRITE TO MASTER SHEET
            cNum = selected_motion ? MP_COL : MA_COL; //IMPLEMENT FUNCTION TO MOVE CNUM BASED ON SEGMENTS OF MASTER SHEET
            cNum += selected_condition == Trial.Condition.FullBody ? FULL_BODY_COL :
                    selected_condition == Trial.Condition.UpperBody ? UPPER_BODY_COL :
                    selected_condition == Trial.Condition.LowerBody ? LOWER_BODY_COL :
                    selected_condition == Trial.Condition.Ankles ? ANKLES_COL : FULL_BODY_COL;
            cNum--; //decrement once as result will be one over
            c = cNum;
            CellForNewData = MasterWorksheet.Cell(NumberOfLastRowMaster + 1, c);
            CellForNewData.SetValue(partID);

            //SAVE TO MASTER SHEET
            foreach (Trial t in trialOrder)
            {
                //NAME
                c++;
                CellForNewData = MasterWorksheet.Cell(NumberOfLastRowMaster + 1, c);
                string Trial_Type = "";
                //Trial_Type += t.condition.ToString();
                Trial_Type += t.actor ? " Tall Actor " : " Short Actor ";
                Trial_Type += t.range == Trial.Range.Far ? "farther range " : "closer range ";
                Trial_Type += t.start == Trial.RangeValue.FAR_START ? "far start" : "close start";
                CellForNewData.SetValue(Trial_Type);

                //DISTANCE
                c++;
                CellForNewData = MasterWorksheet.Cell(NumberOfLastRowMaster + 1, c);
                float Object_Distance = t.getAnswer();
                CellForNewData.SetValue(Object_Distance);
                //gets the cell name of the height cell and adds it to the list for calculating average
                string distCellName = CellForNewData.Address.ToString();
            }

            Workbook.Save();
            print("Workbook save complete!");
            save_canvas.SetActive(false);
        }
        catch
        {
            print("Error: Save Failed!");
            save_canvas.SetActive(false);
        }
    }

    /*
    IEnumerator saveCoroutine()
    {
        yield return new WaitForFixedUpdate();
        try
        {
            //print(setOrder.Count);

            int cNum;


            IXLWorksheet SeparatedWorksheet = getSeparatedWorkbook();

            cNum = 1; //23-0630 MODIFIED TO MULTIPLE SHEETS
            int c = cNum;
            IXLCell CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
            CellForNewData.SetValue(partID);
            //print(CellForNewData.GetValue<string>());

            //DATA IN SEPARATED SPREADSHEET IS SPLIT BETWEEN SMALL AND TALL ACTORS
            List<Trial> SATrialOrder = new List<Trial>();
            List<Trial> TATrialOrder = new List<Trial>();
            List<int> SAIndeces = new List<int>();
            List<int> TAIndeces = new List<int>();

            //THUS, WE NEED TO SPLIT THE DATA INTO THE TWO GROUPS AND KEEP TRACK OF THE INDECES THAT EACH TRIAL WAS FOUND AT
            for (int i = 0; i < trialOrder.Count; i++)
            {
                Trial trial = trialOrder[i];
                //actor==true means Tall Actor
                if (trial.actor)
                {
                    TATrialOrder.Add(trial);
                    TAIndeces.Add(i);
                }
                else
                {
                    SATrialOrder.Add(trial);
                    SAIndeces.Add(i);
                }
            }


            int trialOrderNum = 0;

            for (int i = 0; i < trialOrder.Count; i++)
            {
                Trial t = trialOrder[i];

                if (i < SATrialOrder.Count)
                {
                    trialOrderNum = SAIndeces[i]; //collect index of this trial in the Short Actor group
                }
                else
                {
                    //SHOULD THROW ERROR IF SOMEHOW THERE ARE TOO MANY TRIALS IN TRIAL ORDER
                    if (i - SATrialOrder.Count >= TAIndeces.Count)
                    {
                        print("Trials in the Trial Order exceeded allotted amount of indeces in Tall Actor Group, " + (i - SATrialOrder.Count) + ">" + (TAIndeces.Count - 1));
                        break;
                        //throw new System.IndexOutOfRangeException("Trials in the Trial Order exceeded allotted amount of indeces in Tall Actor Group");
                    }

                    trialOrderNum = TAIndeces[i - SATrialOrder.Count]; //collect index of this trial in the Tall Actor group (shift by short actor count)
                }

                //When passing over from SA to TA, c needs to increment to pass over gap in spreadsheet
                if (i == SATrialOrder.Count)
                    c += 3;

                //NAME
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Trial_Type = "";
                Trial_Type += t.range == Trial.Range.Far ? "farther range " : "closer range ";
                Trial_Type += t.start == Trial.RangeValue.FAR_START ? "far start" : "close start";
                CellForNewData.SetValue(Trial_Type);

                //TRIAL ORDER NUMBER
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                CellForNewData.SetValue(trialOrderNum + 1);

                //DISTANCE
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                float Object_Distance = t.getAnswer();
                CellForNewData.SetValue(Object_Distance);
                //gets the cell name of the height cell and adds it to the list for calculating average
                string distCellName = CellForNewData.Address.ToString();

                //DIFFERENCE SCORE
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Difference_Score = "=" + distCellName + "-" + t.getReachDistance().ToString();
                CellForNewData.FormulaA1 = (Difference_Score);
                //gets the cell name of the difference score cell and adds it to the list for calculating average
                string diffScoreCell = CellForNewData.Address.ToString();

                //DIFFERENCE RATIO
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Difference_Ratio = "=" + distCellName + "/" + t.getReachDistance().ToString();
                CellForNewData.FormulaA1 = (Difference_Ratio);
                //gets the cell name of the difference ratio cell and adds it to the list for calculating average
                string diffRatioCell = CellForNewData.Address.ToString();

                //ABSOLUTE DIFFERENCE SCORE
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Absolute_Difference_Score = "=ABS(" + distCellName + "-" + t.getReachDistance().ToString() + ")";
                CellForNewData.FormulaA1 = (Absolute_Difference_Score);
                //gets the cell name of the absolute difference score cell and adds it to the list for calculating average
                string absDiffScoreCell = CellForNewData.Address.ToString();

                //ABSOLUTE DIFFERENCE RATIO
                c++;
                CellForNewData = SeparatedWorksheet.Cell(NumberOfLastRowSeparated + 1, c);
                string Absolute_Difference_Ratio = "=ABS((" + diffRatioCell + ")- 1)";
                CellForNewData.FormulaA1 = (Absolute_Difference_Ratio);
                //gets the cell name of the absolute difference ratio cell and adds it to the list for calculating average
                string absDiffRatioCell = CellForNewData.Address.ToString();

            }

            //WRITE TO MASTER SHEET
            cNum = selected_motion ? MP_COL : MA_COL; //IMPLEMENT FUNCTION TO MOVE CNUM BASED ON SEGMENTS OF MASTER SHEET
            cNum += selected_condition == Trial.Condition.FullBody ? FULL_BODY_COL :
                    selected_condition == Trial.Condition.UpperBody ? UPPER_BODY_COL :
                    selected_condition == Trial.Condition.LowerBody ? LOWER_BODY_COL :
                    selected_condition == Trial.Condition.Ankles ? ANKLES_COL : FULL_BODY_COL;
            cNum--; //decrement once as result will be one over
            c = cNum;
            CellForNewData = MasterWorksheet.Cell(NumberOfLastRowMaster + 1, c);
            CellForNewData.SetValue(partID);

            //SAVE TO MASTER SHEET
            foreach (Trial t in trialOrder)
            {
                //NAME
                c++;
                CellForNewData = MasterWorksheet.Cell(NumberOfLastRowMaster + 1, c);
                string Trial_Type = "";
                //Trial_Type += t.condition.ToString();
                Trial_Type += t.actor ? " Tall Actor " : " Short Actor ";
                Trial_Type += t.range == Trial.Range.Far ? "farther range " : "closer range ";
                Trial_Type += t.start == Trial.RangeValue.FAR_START ? "far start" : "close start";
                CellForNewData.SetValue(Trial_Type);

                //DISTANCE
                c++;
                CellForNewData = MasterWorksheet.Cell(NumberOfLastRowMaster + 1, c);
                float Object_Distance = t.getAnswer();
                CellForNewData.SetValue(Object_Distance);
                //gets the cell name of the height cell and adds it to the list for calculating average
                string distCellName = CellForNewData.Address.ToString();
            }

            Workbook.Save();
            print("Workbook save complete!");
            save_canvas.SetActive(false);
        }
        catch
        {
            print("Error: Save Failed!");
            save_canvas.SetActive(false);
        }

        yield return null;
    }
    */

    //24-0213 finally removed the saveRawData()

    public void setInstructionLow(GameObject g)
    {
        instruction_text_low = g;
    }

    public static void Quit()
    {
        print("quitting");
        Application.Quit();
    }
}
