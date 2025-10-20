using System.Collections.Generic;
using System;
using System.Reflection;
using UnityEngine;

namespace Yade.Runtime
{
    /// <summary>
    /// Cell Parser interface
    /// </summary>
    public interface ICellParser
    {
        void ParseFrom(string s);
    }

    /// <summary>
    /// Data filed definition attribute
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
    public class DataFieldAttribute : Attribute
    {
        public int Index { get; private set; }

        public DataFieldAttribute(string alphaBasedIndex)
        {
            this.Index = IndexHelper.AlphaToIntIndex(alphaBasedIndex);
        }

        public DataFieldAttribute(int index)
        {
            this.Index = index;
        }
    }

    internal abstract class ParseMethodWrapper
    {
        public object Output { get; protected set; }
        public abstract void Execute(string s);
    }

    internal class ParseMethodGeneric<T> : ParseMethodWrapper
    {
        private Func<string, T> parse;

        public ParseMethodGeneric(Func<string, T> parse)
        {
            this.parse = parse;
        }

        public override void Execute(string s)
        {
            Output = this.parse(s);
        }
    }

    public static class SheetDataExtensions
    {
        private static readonly Dictionary<Type, ParseMethodWrapper> PARSER_MAP = new Dictionary<Type, ParseMethodWrapper>();

        static SheetDataExtensions()
        {
            RegisterParser<int>(int.Parse);
            RegisterParser<uint>(uint.Parse);
            RegisterParser<long>(long.Parse);
            RegisterParser<ulong>(ulong.Parse);
            RegisterParser<float>(float.Parse);
            RegisterParser<double>(double.Parse);
            RegisterParser<bool>(bool.Parse);
            RegisterParser<Int64>(Int64.Parse);
            RegisterParser<Int16>(Int16.Parse);
            RegisterParser<byte>(byte.Parse);
            RegisterParser<Vector2>(Vector2Parse);
            RegisterParser<Vector3>(Vector3Parse);
            RegisterParser<Vector4>(Vector4Parse);
        }

        internal static void RegisterParser<T>(Func<string, T> Parse)
        {
            var t = typeof(T);
            if (!PARSER_MAP.ContainsKey(t))
            {
                PARSER_MAP.Add(typeof(T), new ParseMethodGeneric<T>(Parse));
            }
        }

        /// <summary>
        /// Convert yade data sheet to list of objects.
        /// </summary>
        public static List<T> AsList<T>(this YadeSheetData sheetData) where T : class
        {
            // Get set properties and fileds value action map
            //
            var flags = BindingFlags.Public | BindingFlags.Instance;
            Dictionary<int, Action<T, int>> SetPropertyActions = new Dictionary<int, Action<T, int>>();

            var type = typeof(T);

            // Process properties
            GetAndUpdateSetValueActions(
                SetPropertyActions,
                type.GetProperties(flags),
                sheetData,
                (member) => member.PropertyType,
                (member, instance, value) =>
                {
                    if (member == null || instance == null)
                    {
                        return;
                    }

                    member.SetValue(instance, value);
                }
            );

            // Process fields
            GetAndUpdateSetValueActions(
                SetPropertyActions,
                type.GetFields(flags),
                sheetData,
                (member) => member.FieldType,
                (member, instance, value) =>
                {
                    if (member == null || instance == null)
                    {
                        return;
                    }

                    member.SetValue(instance, value);
                }
            );

            // Set values
            var rowCount = sheetData.GetRowCount();
            List<T> list = new List<T>();
            for (int i = 0; i < rowCount; i++)
            {
                T instance = Activator.CreateInstance<T>();

                foreach (KeyValuePair<int, Action<T, int>> kvp in SetPropertyActions)
                {
                    kvp.Value(instance, i);
                }

                list.Add(instance);
            }

            return list;
        }

        private static void GetAndUpdateSetValueActions<T, MT>(
            Dictionary<int, Action<T, int>> actions,
            MT[] members,
            YadeSheetData sheetData,
            Func<MT, Type> memberTypeGetter,
            Action<MT, object, object> Setter) where MT : MemberInfo
        {
            foreach (var member in members)
            {
                var dataFieldIndex = member.GetCustomAttribute(typeof(DataFieldAttribute));
                if (dataFieldIndex == null)
                {
                    continue;
                }

                var index = (dataFieldIndex as DataFieldAttribute).Index;

                if (actions.ContainsKey(index))
                {
                    throw new Exception(string.Format("Key '{0}' is alreay exists", index));
                }

                Action<T, int> action;
                Type dataType = memberTypeGetter(member);

                // Process custom type
                if (typeof(ICellParser).IsAssignableFrom(dataType))
                {
                    action = (T instance, int row) =>
                    {
                        var cell = sheetData.GetCell(row, index);
                        string value = string.Empty;
                        if (cell != null)
                        {
                            value = cell.GetValue();
                        }

                        if (!string.IsNullOrEmpty(value))
                        {
                            ICellParser valueObject;
                            if (dataType.IsSubclassOf(typeof(UnityEngine.ScriptableObject)))
                            {
                                valueObject = UnityEngine.ScriptableObject.CreateInstance(dataType) as ICellParser;
                            }
                            else
                            {
                               valueObject = Activator.CreateInstance(dataType) as ICellParser;
                            }

                            valueObject.ParseFrom(value);
                            Setter(member, instance, valueObject);
                        }
                    };
                }

                // Process Unity Object
                else if (dataType.IsSubclassOf(typeof(UnityEngine.Object)))
                {
                    action = (T instance, int row) =>
                    {
                        var cell = sheetData.GetCell(row, index);
                        object value = null;
                        if (cell != null)
                        {
                            value = cell.GetUnityObject();
                        }
                        Setter(member, instance, value);
                    };
                }

                // Proces other types including enum
                else
                {
                    action = (T instance, int row) =>
                    {
                        var cell = sheetData.GetCell(row, index);
                        object value = GetCellValue(dataType, cell);
                        Setter(member, instance, value);
                    };
                }

                actions.Add(index, action);
            }
        }

        private static object GetCellValue(Type dataType, Cell cell)
        {
            if (dataType == typeof(string))
            {
                var value = cell == null ? string.Empty : cell.GetValue();
                return value;
            }
            else if (typeof(System.Enum).IsAssignableFrom(dataType))
            {
                if (cell == null)
                {
                    return Activator.CreateInstance(dataType);
                }

                return EnumParse(dataType, cell.GetValue());
            }
            else
            {
                if (PARSER_MAP.ContainsKey(dataType))
                {
                    var parser = PARSER_MAP[dataType];
                    if (cell != null)
                    {
                        parser.Execute(cell.GetValue());
                        return parser.Output;
                    }
                }
            }

            return null;
        }

        private static object EnumParse(Type t, string s)
        {
            return Enum.Parse(t, s);
        }

        private static Vector4 Vector4Parse(string s)
        {
            var temp = s.Split(new char[] { '(', ')', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (temp.Length < 4)
            {
                return default(Vector4);
            }

            Vector4 vec;
            float.TryParse(temp[0].Trim(), out vec.x);
            float.TryParse(temp[1].Trim(), out vec.y);
            float.TryParse(temp[2].Trim(), out vec.z);
            float.TryParse(temp[3].Trim(), out vec.w);

            return vec;
        }

        private static Vector3 Vector3Parse(string s)
        {
            var temp = s.Split(new char[] { '(', ')', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (temp.Length < 3)
            {
                return default(Vector3);
            }

            Vector3 vec;
            float.TryParse(temp[0].Trim(), out vec.x);
            float.TryParse(temp[1].Trim(), out vec.y);
            float.TryParse(temp[2].Trim(), out vec.z);

            return vec;
        }

        private static Vector2 Vector2Parse(string s)
        {
            var temp = s.Split(new char[] { '(', ')', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (temp.Length < 2)
            {
                return default(Vector2); 
            }

            Vector2 vec;
            float.TryParse(temp[0].Trim(), out vec.x);
            float.TryParse(temp[1].Trim(), out vec.y);

            return vec;
        }

        /// <summary>
        /// Convert yade sheet data to a dictionary
        /// </summary>
        /// <param name="sheetData">Yade data sheet</param>
        /// <param name="keySelector">Key Selector</param>
        /// <param name="throwIfKeyConflict">Whether throw exeption if there are key conflict</param>
        /// <returns></returns>
        public static Dictionary<KeyT, ValueT> AsDictionary<KeyT, ValueT>(
            this YadeSheetData sheetData,
            Func<ValueT, KeyT> keySelector,
            bool throwIfKeyConflict = true
        ) where ValueT : class
        {
            var list = sheetData.AsList<ValueT>();
            Dictionary<KeyT, ValueT> map = new Dictionary<KeyT, ValueT>();

            list.ForEach(item =>
            {
                KeyT key = keySelector(item);

                if (key == null)
                {
                    return;
                }

                if (throwIfKeyConflict)
                {
                    map.Add(key, item);
                }
                else
                {
                    if (!map.ContainsKey(key))
                    {
                        map.Add(key, item);
                    }
                }
            });

            return map;
        }
    }
}
