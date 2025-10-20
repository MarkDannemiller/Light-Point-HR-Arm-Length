//  Copyright (c) 2020-present amlovey
//  
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using ExcelDataReader;
using UnityEditor;
using UnityEngine;
using Yade.Runtime;
using Yade.Runtime.Formula;

namespace Yade.Editor
{
    public abstract class Exporter
    {
        /// <summary>
        /// Process export logic
        /// </summary>
        /// <param name="state">State of sheet</param>
        /// <returns>Whether refresh ui or not</returns>
        public abstract bool Execute(AppState state);

        /// <summary>
        /// Get the name of importer
        /// </summary>
        /// <returns>Name of importer</returns>
        public abstract string GetMenuName();
    }

    public abstract class Importer
    {
        /// <summary>
        /// Process export logic
        /// </summary>
        /// <param name="state">State of sheet</param>
        /// <returns>Whether refresh ui or not</returns>
        public abstract bool Execute(AppState state);

        /// <summary>
        /// Get the name of exporter
        /// </summary>
        /// <returns>Name of exporter</returns>
        public abstract string GetMenuName();
    }

    public class ExcelImporter : Importer
    {
        public override bool Execute(AppState state)
        {
            var filePath = EditorUtility.OpenFilePanelWithFilters("Open Excel File", Application.dataPath, new string[] { "Excel Files", "xls,xlsx" });
            if (string.IsNullOrEmpty(filePath))
            {
                return false;
            }

            var config = new ExcelReaderConfiguration()
            {
                FallbackEncoding = Encoding.GetEncoding(1252)
            };

            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream, config))
                {
                    var result = reader.AsDataSet();
                    var tableCount = result.Tables.Count;

                    if (tableCount > 1)
                    {
                        List<string> options = new List<string>();
                        for (int i = 0; i < tableCount; i++)
                        {
                            options.Add(result.Tables[i].TableName);
                        }

                        state.BindingSheet.ShowSelectionDialog(
                            "Select Sheet to import",
                            options,
                            (idx) =>
                            {
                                if (idx == -1)
                                {
                                    return;
                                }

                                ImportTable(result.Tables[idx], state);
                                state.BindingSheet.UpdateUIBaseOnState();
                            }
                        );
                    }
                    else if (tableCount == 1)
                    {
                        ImportTable(result.Tables[0], state);
                    }
                }
            }

            return true;
        }

        private void ImportTable(DataTable table, AppState state)
        {
            var rowCount = table.Rows.Count;
            var columnCount = table.Columns.Count;
            state.ClearData();
            if (state.rowCount < rowCount)
            {
                state.rowCount = rowCount;
            }

            if (state.columnCount < columnCount)
            {
                state.columnCount = columnCount;
            }

            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    var valule = table.Rows[i].ItemArray[j];
                    if (valule != null)
                    {
                        state.SetCellRawValue(i, j, valule.ToString());
                    }
                }
            }
        }

        public override string GetMenuName()
        {
            return "Import From Excel";
        }
    }

    public class CSVImporter : Importer
    {
        public override bool Execute(AppState state)
        {
            var filePath = EditorUtility.OpenFilePanel("Open CSV File", Application.dataPath, "csv");
            if (string.IsNullOrEmpty(filePath))
            {
                return false;
            }

            var config = new ExcelReaderConfiguration()
            {
                FallbackEncoding = Encoding.GetEncoding(1252),
                AutodetectSeparators = new char[] { ',', ';', '#', '\t', '|' }
            };

            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateCsvReader(stream, config))
                {
                    var result = reader.AsDataSet();
                    var table = result.Tables[0];
                    var rowCount = table.Rows.Count;
                    var columnCount = table.Columns.Count;
                    state.ClearData();
                    if (state.rowCount < rowCount)
                    {
                        state.rowCount = rowCount;
                    }

                    if (state.columnCount < columnCount)
                    {
                        state.columnCount = columnCount;
                    }

                    for (int i = 0; i < rowCount; i++)
                    {
                        for (int j = 0; j < columnCount; j++)
                        {
                            var valule = table.Rows[i].ItemArray[j];
                            if (valule != null)
                            {
                                state.SetCellRawValue(i, j, valule.ToString());
                            }
                        }
                    }
                }
            }

            return true;
        }

        public override string GetMenuName()
        {
            return "Import From CSV";
        }
    }

    public class CSVExporter : CSVRawExporter
    {
        public override bool Execute(AppState state)
        {
            var filePath = EditorUtility.SaveFilePanel("Export To CSV File", Application.dataPath, state.data.name, "csv");
            if (string.IsNullOrEmpty(filePath))
            {
                return false;
            }

            var rowsCount = state.data.GetRowCount();
            var columnsCount = state.data.GetColumnCount();

            if (rowsCount <= 0 || columnsCount <= 0)
            {
                return false;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < rowsCount; i++)
            {
                var row = state.data.data.GetRow(i);
                if (row == null)
                {
                    sb.AppendLine(new string(',', columnsCount - 1));
                }
                else
                {
                    List<string> columns = new List<string>();
                    for (int j = 0; j < columnsCount; j++)
                    {
                        var cell = row.GetCell(j);
                        if (cell == null)
                        {
                            columns.Add(string.Empty);
                        }
                        else
                        {
                            columns.Add(GetCellValue(cell));
                        }
                    }

                    sb.AppendLine(string.Join(",", columns));
                }
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

            return false;
        }

        protected override string GetCellValue(Cell cell)
        {
            return cell.HasUnityObject() ? string.Empty : Escape(cell.GetValue());
        }

        public override string GetMenuName()
        {
            return "Export Value To CSV";
        }
    }

    public class CSVRawExporter : Exporter
    {
        public override bool Execute(AppState state)
        {
            var filePath = EditorUtility.SaveFilePanel("Export To CSV File", Application.dataPath, state.data.name, "csv");

            if (string.IsNullOrEmpty(filePath))
            {
                return false;
            }

            var rowsCount = state.data.GetRowCount();
            var columnsCount = state.data.GetColumnCount();

            if (rowsCount <= 0 || columnsCount <= 0)
            {
                return false;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < rowsCount; i++)
            {
                var row = state.data.data.GetRow(i);
                if (row == null)
                {
                    sb.AppendLine(new string(',', columnsCount - 1));
                }
                else
                {
                    List<string> columns = new List<string>();
                    for (int j = 0; j < columnsCount; j++)
                    {
                        var cell = row.GetCell(j);
                        if (cell == null)
                        {
                            columns.Add(string.Empty);
                        }
                        else
                        {
                            columns.Add(GetCellValue(cell));
                        }
                    }
                    sb.AppendLine(string.Join(",", columns));
                }
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

            return false;
        }

        protected virtual string GetCellValue(Cell cell)
        {
            return Escape(cell.GetRawValue());
        }

        protected string Escape(string s)
        {
            bool mustQuoted = (s.Contains(",") || s.Contains("\"") || s.Contains("\r") || s.Contains("\n"));
            if (mustQuoted)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("\"");
                foreach (char nextChar in s)
                {
                    sb.Append(nextChar);
                    if (nextChar == '"')
                    {
                        sb.Append("\"");
                    }
                }
                sb.Append("\"");
                return sb.ToString();
            }

            return s;
        }

        public override string GetMenuName()
        {
            return "Export Raw To CSV";
        }
    }

    public class Asset : FormulaFunction
    {
        public override object Evalute()
        {
            if (this.Parameters == null || this.Parameters.Count == 0)
            {
                return null;
            }
            var assetPath = this.Parameters[0].ToString();
            object asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
            return asset;
        }

        public override string GetName()
        {
            return "ASSET";
        }
    }

    public class Enum : FormulaFunction
    {
        public override object Evalute()
        {
            if (this.Parameters == null || this.Parameters.Count < 2)
            {
                return null;
            }

            var typeString = this.Parameters[0].ToString();
            var value = this.Parameters[1].ToString();

            try
            {
                bool found = YadeGlobal.IsEnumExists(typeString);
                return found ? value : string.Empty;
            }
            catch
            {
                return null;
            }
        }

        public override string GetName()
        {
            return "ENUM";
        }
    }
}