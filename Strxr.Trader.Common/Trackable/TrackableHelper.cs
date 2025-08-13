using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Trackable
{
    public sealed class TrackableHelper<T>
    {
        private readonly T _target;
        private readonly Dictionary<string, object?> _originalValues = [];
        private MethodInfo? _getPropertiesMethodInfo;
        private MethodInfo? _getJsonPropertiesMethodInfo;

        public TrackableHelper(T target)
        {
            _target = target;
        }


        public void TrackChanges()
        {
            if (_getPropertiesMethodInfo == null)
            {
                _getPropertiesMethodInfo = typeof(Helpers.AttributesHelper).GetMethod("GetPropertyInfosWithAttribute")
                    ?.MakeGenericMethod(typeof(TrackAttribute), _target.GetType());
            }

            if (_getPropertiesMethodInfo?.Invoke(null, null) is not List<PropertyInfo> properties) return;

            foreach (var property in properties)
            {
                _originalValues[property.Name] = property.GetValue(_target);
            }
        }

        public bool HasChanges()
        {
            if (_getPropertiesMethodInfo == null)
            {
                _getPropertiesMethodInfo = typeof(Helpers.AttributesHelper).GetMethod("GetPropertyInfosWithAttribute")
                    ?.MakeGenericMethod(typeof(TrackAttribute), _target.GetType());
            }

            if (_getPropertiesMethodInfo?.Invoke(null, null) is not List<PropertyInfo> properties) return false;

            foreach (var property in properties)
            {
                var originalValue = _originalValues[property.Name];
                var currentValue = property.GetValue(_target);

                if (!Equals(originalValue, currentValue))
                {
                    return true;
                }
            }

            return false;
        }

        public bool CopyFromInstance<TInstance>(TInstance instance)
        {
            if (_getJsonPropertiesMethodInfo == null)
            {
                _getJsonPropertiesMethodInfo = typeof(Helpers.AttributesHelper).GetMethod("GetPropertyInfosWithAttribute")
                    ?.MakeGenericMethod(typeof(JsonPropertyNameAttribute), _target.GetType());
            }

            var getPropInfoForInstanceMethodInfo = typeof(Helpers.AttributesHelper).GetMethod("GetPropertyInfosWithAttribute")
                ?.MakeGenericMethod(typeof(JsonPropertyNameAttribute), typeof(TInstance));

            if (_getJsonPropertiesMethodInfo?.Invoke(null, null) is not Dictionary<string, PropertyInfo> properties)
            {
                CommonStaticHelper.GlobalLogger.LogError($"Cannot get properties for target type {_target.GetType()}");
                throw new InvalidOperationException($"Cannot get properties for target type {_target.GetType()}");
            }

            if (getPropInfoForInstanceMethodInfo?.Invoke(null, null) is not Dictionary<string, PropertyInfo>
                instanceProperties)
            {
                CommonStaticHelper.GlobalLogger.LogError($"Cannot get properties for instance type {typeof(TInstance)}");
                throw new InvalidOperationException($"Cannot get properties for instance type {typeof(TInstance)}");
            }

            //Perform Copy
            foreach (var instanceProp in instanceProperties.Values)
            {
                var instanceValue = instanceProp.GetValue(instance);
                if (properties.ContainsKey(instanceProp.Name))
                {
                    if (instanceProp.PropertyType == properties[instanceProp.Name].PropertyType)
                    {
                        properties[instanceProp.Name].SetValue(_target, instanceValue);
                    }
                    else
                    {
                        CommonStaticHelper.GlobalLogger.LogError(
                            $"Property type for property {instanceProp.Name} on type {_target.GetType()} does not match with property on type {typeof(TInstance)}");
                        throw new InvalidOperationException(
                            $"Property type for property {instanceProp.Name} on type {_target.GetType()} does not match with property on type {typeof(TInstance)}");
                    }
                }
            }
            return true;
        }

    }
}
