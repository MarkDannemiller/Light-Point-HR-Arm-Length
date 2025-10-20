//  Copyright (c) 2022-present amlovey
//  
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Yade.Runtime
{
    [Serializable]
    public class YadeWorkSheets : SerializableDictionary<string, YadeSheetData> { }

    /// <summary>
    /// Yade database
    /// </summary>
    [CreateAssetMenu(order = 121, menuName = "Yade Database", fileName = "YadeDB.asset")]
    [HelpURL("https://www.amlovey.com/YadeDocs/#/")]
    [Serializable]
    public class YadeDatabase : ScriptableObject
    {
        /// <summary>
        /// Sheets in this database 
        /// </summary>
        public YadeWorkSheets Sheets;

        private Dictionary<string, object> Cache = new Dictionary<string, object>();

        /// <summary>
        /// Query sheet to get a cell by alpha index
        /// </summary>
        /// <param name="sheetName">Name of sheet</param>
        /// <param name="alphaIndex">Alpha based index</param>
        /// <returns>Cell</returns>
        public Cell Query(string sheetName, string alphaIndex)
        {
            if (string.IsNullOrEmpty(sheetName) || string.IsNullOrEmpty(alphaIndex) || Sheets == null || !Sheets.ContainsKey(sheetName))
            {
                return null;
            }

            var sheet = Sheets[sheetName];
            if (!sheet)
            {
                return null;
            }

            return sheet.GetCell(alphaIndex);
        }

        /// <summary>
        /// Query sheet to get a cell by row and column index
        /// </summary>
        /// <param name="sheetName">Name of sheet</param>
        /// <param name="row">Index of row</param>
        /// <param name="column">Index of column</param>
        /// <returns>Cell</returns>
        public Cell Query(string sheetName, int row, int column)
        {
            if (string.IsNullOrEmpty(sheetName) || Sheets == null || !Sheets.ContainsKey(sheetName))
            {
                return null;
            }

            var sheet = Sheets[sheetName];
            if (!sheet)
            {
                return null;
            }

            return sheet.GetCell(row, column);
        }

        /// <summary>
        /// Query sheet to get a collection of typed data
        /// </summary>
        /// <typeparam name="T">Type class of a row</typeparam>
        public IEnumerable<T> Query<T>(string sheetName, Func<T, bool> predicate = null) where T : class
        {
            if (predicate == null)
            {
                return TryGetSheetAsList<T>(sheetName);
            }
            else
            {
                return TryGetSheetAsList<T>(sheetName).Where(predicate);
            }
        }

        /// <summary>
        /// Query sheets to get a collection of typed data
        /// </summary>
        /// <typeparam name="T">Type class of a row</typeparam>
        public IEnumerable<T> Query<T>(string[] sheetNames, Func<T, bool> predicate = null) where T : class
        {
            if (sheetNames == null)
            {
                return null;
            }

            List<T> list = new List<T>();
            HashSet<string> checkSet = new HashSet<string>();

            foreach (var name in sheetNames)
            {
                if (checkSet.Contains(name))
                {
                    continue;
                }

                checkSet.Add(name);

                IEnumerable<T> results;

                if (predicate == null)
                {
                    results = TryGetSheetAsList<T>(name);
                }
                else
                {
                    results = TryGetSheetAsList<T>(name).Where(predicate);
                }

                if (results != null)
                {
                    list.AddRange(results);
                }
            }

            return list;
        }

        /// <summary>
        /// Query sheet to get a dictionary with the first column of sheet as Keys of the dictionary. 
        /// Rows with null or empty value of first column will be ignored.
        /// </summary>
        /// <typeparam name="string">Name of sheet</typeparam>
        /// <typeparam name="T">Type class of a row</typeparam>
        public Dictionary<string, T> MapQuery<T>(string sheetName, Predicate<KeyValuePair<string, T>> predicate = null) where T : class
        {
            var dict = TryGetSheetAsDictionary<T>(sheetName);
            if (predicate == null)
            {
                return dict;
            }
            else
            {
                var finalDict = new Dictionary<string, T>();
                foreach (var kvp in dict)
                {
                    if (predicate(kvp))
                    {
                        finalDict.Add(kvp.Key, kvp.Value);
                    }
                }

                return finalDict;
            }
        }

        /// <summary>
        /// Get a typed class row of sheet by key. NOTE: The first column of a row is the key
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public T QueryByKey<T>(string sheetName, string key) where T : class
        {
            var dict = TryGetSheetAsDictionary<T>(sheetName);
            if (dict == null || !dict.ContainsKey(key))
            {
                return null;
            }

            return dict[key];
        }

        private Dictionary<string, ValueT> TryGetSheetAsDictionary<ValueT>(string sheetName) where ValueT : class
        {
            if (string.IsNullOrEmpty(sheetName))
            {
                return null;
            }

            var key = GetSheetDictKey(sheetName, typeof(ValueT));
            if (Cache.ContainsKey(key))
            {
                return Cache[key] as Dictionary<string, ValueT>;
            }
            else
            {
                var dict = AsDictionary<string, ValueT>(sheetName, s => s);
                Cache.Add(key, dict);
                return dict;
            }
        }

        private Dictionary<KeyT, ValueT> AsDictionary<KeyT, ValueT>(
            string sheetName,
            Func<string, KeyT> KeyParser
        ) where ValueT : class
        {
            if (string.IsNullOrEmpty(sheetName))
            {
                return null;
            }

            if (KeyParser == null)
            {
                throw new Exception("Key parser cannot be null");
            }

            if (!Sheets.ContainsKey(sheetName))
            {
                return null;
            }

            var list = TryGetSheetAsList<ValueT>(sheetName);

            Dictionary<KeyT, ValueT> map = new Dictionary<KeyT, ValueT>();

            for (int i = 0; i < list.Count; i++)
            {
                var cell = Sheets[sheetName].GetCell(i, 0);
                if (cell == null)
                {
                    continue;
                }

                var keyString = cell.GetValue();
                if (string.IsNullOrEmpty(keyString))
                {
                    continue;
                }

                var key = KeyParser(keyString);
                if (map.ContainsKey(key))
                {
                    throw new Exception(string.Format("Key '{0}'is alreay Exist!"));
                }
                else
                {
                    map.Add(key, list[i]);
                }
            }

            return map;
        }

        private List<T> TryGetSheetAsList<T>(string sheetName) where T : class
        {
            if (string.IsNullOrEmpty(sheetName))
            {
                return new List<T>();
            }

            var key = GetSheetListKey(sheetName, typeof(T));
            if (Cache.ContainsKey(key))
            {
                return Cache[key] as List<T>;
            }
            else
            {
                if (!Sheets.ContainsKey(sheetName) || !Sheets[sheetName])
                {
                    return new List<T>();
                }

                var list = Sheets[sheetName].AsList<T>();
                Cache.Add(key, list);
                return list;
            }
        }

        private string GetSheetDictKey(string sheetName, Type t)
        {
            return string.Format("$D_{0}_{1}_D$", sheetName, t);
        }

        private string GetSheetListKey(string sheetName, Type t)
        {
            return string.Format("$L_{0}_{1}_L$", sheetName, t);
        }

        internal void RemoveFromCache(string sheetName, Type t)
        {
            if (string.IsNullOrEmpty(sheetName))
            {
                return;
            }

            var listKey = GetSheetListKey(sheetName, t);
            if (Cache.ContainsKey(listKey))
            {
                Cache.Remove(listKey);
            }

            var dictKey = GetSheetDictKey(sheetName, t);
            if (Cache.ContainsKey(dictKey))
            {
                Cache.Remove(dictKey);
            }
        }

        internal void ClearCache()
        {
            if (Cache != null)
            {
                Cache.Clear();
            }
        }
    }
}