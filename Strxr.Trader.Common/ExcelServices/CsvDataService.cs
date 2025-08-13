using CsvHelper;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Strxr.Trader.Common.Helpers;
using Strxr.Trader.Common.Utils;

namespace Strxr.Trader.Common.ExcelServices
{
    public class CsvDataService(IApplicationState appState, IServicesHelper serviceHelper)
    {
        private readonly IApplicationState _appState = appState;
        private readonly IServicesHelper _serviceHelper = serviceHelper;

        private readonly FactoryHelper _factoryHelper =
            serviceHelper.ServiceProvider.GetRequiredService<FactoryHelper>();

        private readonly ILogger<CsvDataService> _logger =
            serviceHelper.LoggerFactory.CreateLogger<CsvDataService>();

        public List<T>? ImportFromCsv<T>(string filePath) 
        {
            List<T>? orders = [];
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                {
                    //Get header to property map for type
                    var headerToPropInfoMap = ExcelDataAttribute.GetHeaderToPropertyMapForType(typeof(T));

                    var records = csv.GetRecords<dynamic>().ToList();
                    foreach (var rec in records)
                    {
                        var data = _factoryHelper.CreateInstance<T>();
                        foreach (var kvp in headerToPropInfoMap)
                        {
                            object? valueFromCsv = ExpandoHelper.GetPropertyValue(rec, kvp.Key);
                            
                            kvp.Value.SetValue(data, AppUtils.ConvertToType(valueFromCsv.ToString(), kvp.Value.PropertyType));
                        }
                        orders.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to import data from file {filePath}", ex);
                orders = null;
            }

            return orders;
        }

        public bool ExportToCsv<T>(string filePath, IList<T> datas)
        {
            bool isNewFile = !File.Exists(filePath);
            try
            {
                //Get existing headers
                var headers = !isNewFile ? GetHeadersFromFile(filePath): [];
                //Get header to property map for type
                var headerToPropInfoMap = ExcelDataAttribute.GetHeaderToPropertyMapForType(typeof(T));
                //Merge Headers
                foreach (var kvp in headerToPropInfoMap)
                {
                    if (!headers.Contains(kvp.Key))
                    {
                        headers.Add(kvp.Key);
                    }
                }

                var records = new List<dynamic>();
                foreach (var data in datas)
                {
                    dynamic record = new ExpandoObject();
                    if (!isNewFile)
                    {
                        //Assign empty values for all headers
                        //We need to retain headers
                        foreach (var header in headers)
                        {
                            ExpandoHelper.SetProperty(record, header, string.Empty);
                        }
                    }

                    foreach (var kvp in headerToPropInfoMap)
                    {
                        ExpandoHelper.SetProperty(record, kvp.Key, kvp.Value.GetValue(data) == null ? "" : kvp.Value.GetValue(data).ToString());
                    }

                    records.Add(record);
                }

                using var writer = new StreamWriter(filePath);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                {
                    csv.WriteRecords(records);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to export data to file {filePath}", ex);
            }
            return false;
        }

        private List<string> GetHeadersFromFile(string filePath)
        {
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                {
                    var records = csv.GetRecords<dynamic>().ToList();
                    if (records is { Count: > 0 })
                    {
                        var rec = records.FirstOrDefault();
                        return ExpandoHelper.GetProperties(rec);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get headers from file {filePath}", ex);
            }
            return [];
        }
    }
}