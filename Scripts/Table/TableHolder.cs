using ClosedXML.Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class was used in the earliest version of these experiments to display the data within the program itself.  Now, the data
/// needs to be exported to excel before it can be viewed.
/// </summary>
[Obsolete("No longer displaying data within program", true)]
public class TableHolder : MonoBehaviour
{

    //public WorkingTable table;

    public List<TableEntry> entryList;
    TableEntry[] entries;

    public XLWorkbook Workbook;
    public IXLWorksheet Worksheet;

    void SetUpTable()
    {
        Workbook = SimulationManager.getInstance().Workbook;
        Worksheet = SimulationManager.getInstance().MasterWorksheet;

        entries = new TableEntry[Worksheet.LastRowUsed().RowNumber()];
        print("rows used by worksheet: " + Worksheet.LastRowUsed().RowNumber());

        for (int i = 1; i < entries.Length + 1; i++)
        {
            int c = 1;
            TableEntry e = new TableEntry();
            e.SQ_Part_Num1 = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T1_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T1_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T1_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            //e.SQ_S1T1_Difference_Score = Worksheet.Cell(i, c).GetValue<string>();
            e.SQ_S1T1_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T1_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T1_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T2_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T2_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T2_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T2_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T2_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T2_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T3_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T3_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T3_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T3_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T3_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T3_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T4_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T4_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T4_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T4_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T4_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1T4_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1_Average_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1_Average_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1_Average_Absolute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1_Average_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c += 2;
            //skip column
            e.SQ_Part_Num2 = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T1_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T1_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T1_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T1_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T1_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T1_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T2_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T2_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T2_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T2_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T2_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T2_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T3_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T3_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T3_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T3_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T3_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T3_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T4_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T4_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T4_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T4_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T4_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2T4_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2_Average_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2_Average_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2_Average_Absolute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S2_Average_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.SQ_S1S2_Difference_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c += 2;
            //skip column
            e.TW_Part_Num1 = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T1_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T1_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T1_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T1_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T1_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T1_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T2_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T2_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T2_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T2_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T2_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T2_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T3_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T3_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T3_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T3_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T3_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T3_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T4_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T4_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T4_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T4_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T4_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1T4_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1_Average_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1_Average_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1_Average_Absolute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1_Average_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c += 2;
            //skip column
            e.TW_Part_Num2 = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T1_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T1_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T1_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T1_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T1_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T1_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T2_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T2_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T2_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T2_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T2_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T2_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T3_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T3_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T3_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T3_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T3_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T3_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T4_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T4_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T4_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T4_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T4_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2T4_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2_Average_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2_Average_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2_Average_Absolute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S2_Average_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.TW_S1S2_Difference_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c += 2;
            //skip column
            e.FK_Part_Num1 = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T1_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T1_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T1_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T1_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T1_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T1_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T2_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T2_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T2_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T2_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T2_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T2_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T3_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T3_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T3_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T3_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T3_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T3_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T4_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T4_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T4_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T4_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T4_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1T4_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1_Average_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1_Average_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1_Average_Absolute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1_Average_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c += 2;
            //skip column
            e.FK_Part_Num2 = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T1_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T1_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T1_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T1_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T1_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T1_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T2_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T2_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T2_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T2_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T2_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T2_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T3_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T3_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T3_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T3_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T3_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T3_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T4_Trial_Type = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T4_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T4_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T4_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T4_Absoltute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2T4_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2_Average_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2_Average_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2_Average_Absolute_Difference_Score = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S2_Average_Absolute_Difference_Ratio = Worksheet.Cell(i, c).Value.ToString(); c++;
            e.FK_S1S2_Difference_Average_Object_Height = Worksheet.Cell(i, c).Value.ToString();
            //skip column

            //print("initializing row " + i + "...");
            entries[i-1] = e;
        }
        entryList = new List<TableEntry>(entries);
    }

   /*string GetCellContents(IXLCell cell)
    {
        if(cell.Value.to)
    }*/

    void Start()
    {
        SetUpTable();
    }
}
