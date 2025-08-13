using System.Reflection;

namespace Strxr.Trader.Common.Helpers
{
    public static class AttributesHelper
    {
        private static readonly object SyncLock = new();
        private static readonly Dictionary<Type, Dictionary<Type, Dictionary<string, PropertyInfo>>> TypeToPropInfoMapForAttributes = [];

        public static void PopulatePropInfoMapForAttributes<TAttribute, TData>() where TAttribute : Attribute
        {
            lock (SyncLock)
            {
                var assembly = typeof(TData).Assembly;
                foreach (var type in assembly.ExportedTypes)
                {
                    var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                        .Where(p => p.GetCustomAttribute<TAttribute>() != null).ToList();
                    if (props.Count <= 0) continue;
                    //build property name to info map
                    Dictionary<string, PropertyInfo> propNameToInfoMap = [];
                    foreach (var prop in props)
                    {
                        propNameToInfoMap.Add(prop.Name, prop);
                    }
                    //Check if data type was processed
                    if (!TypeToPropInfoMapForAttributes.ContainsKey(type))
                    {
                        TypeToPropInfoMapForAttributes.Add(type, new Dictionary<Type, Dictionary<string, PropertyInfo>>());
                        TypeToPropInfoMapForAttributes[type].Add(typeof(TAttribute), propNameToInfoMap);
                    }
                    else
                    {
                        //Check if attribute type was processed
                        if (!TypeToPropInfoMapForAttributes[type].ContainsKey(typeof(TAttribute)))
                        {
                            TypeToPropInfoMapForAttributes[type].Add(typeof(TAttribute), propNameToInfoMap);
                        }
                    }
                }
            }
        }

        public static Dictionary<string, PropertyInfo> GetPropertyInfosWithAttribute<TAttribute, TData>() where TAttribute : Attribute
        {
            lock (SyncLock)
            {
                if (TypeToPropInfoMapForAttributes.ContainsKey(typeof(TData)) &&
                    TypeToPropInfoMapForAttributes[typeof(TData)].ContainsKey(typeof(TAttribute)))
                {
                    return TypeToPropInfoMapForAttributes[typeof(TData)][typeof(TAttribute)];
                }
                else
                {
                    return [];
                }
            }
        }

    }
}
