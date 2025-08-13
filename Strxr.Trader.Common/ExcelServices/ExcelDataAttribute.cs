using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.ExcelServices
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ExcelDataAttribute : Attribute
    {
        private static readonly Dictionary<Type, Dictionary<string, PropertyInfo>> typeToExcelPropertiesMap = new();
        private static object syncLock = new();
        public string HeaderCaption { get; }
        public ExcelDataAttribute(string headerCaption) 
        { 
            HeaderCaption = headerCaption;
        }

        public static void PopulateExcelAttributesForType(Type type)
        {
            lock (syncLock)
            {
                if (!typeToExcelPropertiesMap.ContainsKey(type))
                {
                    typeToExcelPropertiesMap.Add(type, new());
                    //need to update map
                    var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    foreach (PropertyInfo prop in properties)
                    {
                        var attribute = prop.GetCustomAttribute<ExcelDataAttribute>();
                        if (attribute != null)
                        {
                            typeToExcelPropertiesMap[type].Add(attribute.HeaderCaption, prop);
                        }
                    }
                }
            }
        }

        public static List<string> GetColumnHeadersFromType(Type type)
        {
            lock (syncLock)
            {
                if (!typeToExcelPropertiesMap.ContainsKey(type))
                {
                    PopulateExcelAttributesForType(type);
                }
                return typeToExcelPropertiesMap[type].Keys.Count > 0 ? typeToExcelPropertiesMap[type].Keys.ToList() : (List<string>)([]);
            }
        }

        public static PropertyInfo? GetColumnInfoFromType(Type type, string headerCaption) 
        {
            lock (syncLock)
            {
                if (!typeToExcelPropertiesMap.ContainsKey(type))
                {
                    PopulateExcelAttributesForType(type);
                }
                return typeToExcelPropertiesMap[type].TryGetValue(headerCaption, out PropertyInfo? value) ? value : null;
            }
        }

        public static Dictionary<string, PropertyInfo> GetHeaderToPropertyMapForType(Type type) 
        {
            lock (syncLock)
            {
                if (!typeToExcelPropertiesMap.ContainsKey(type))
                {
                    PopulateExcelAttributesForType(type);
                }
                return typeToExcelPropertiesMap[type];
            }
        }
    }
}
