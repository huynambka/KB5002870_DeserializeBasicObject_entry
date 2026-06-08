using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class RestHelper
{
	internal static bool? GetQueryBoolPropertyValue(QueryProperties properties, string propertyName)
	{
		if (properties.ContainsKey(propertyName))
		{
			object obj = properties[propertyName];
			if (obj is bool)
			{
				return (bool)obj;
			}
			if (obj is string)
			{
				bool.TryParse((string)obj, out var result);
				return result;
			}
			return false;
		}
		return null;
	}

	internal static void CopyToPropertyBag(IPropertyCollection propertyBag, IEnumerable<KeyValue> entries)
	{
		if (entries == null)
		{
			return;
		}
		foreach (KeyValue entry in entries)
		{
			if (!KillSwitchControl.SubstrateSearchPropertyMapperErrorHandling && entry.Value == null)
			{
				ULS.SendTraceTag(35190177u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "RestHelper : PropertyBag Contains Unexpected Data. Entry : {0},  Type : {1}", entry.Key, entry.ValueType);
			}
			else
			{
				propertyBag[entry.Key] = GetValue(entry.Value, entry.ValueType);
			}
		}
	}

	internal static DataColumn[] GetDataTableColumns(SimpleDataTable table)
	{
		Dictionary<string, DataColumn> dictionary = new Dictionary<string, DataColumn>();
		if (table.Rows != null)
		{
			foreach (SimpleDataRow row in table.Rows)
			{
				foreach (KeyValue cell in row.Cells)
				{
					if (!dictionary.ContainsKey(cell.Key))
					{
						dictionary[cell.Key] = new DataColumn(cell.Key, GetType(cell.ValueType));
					}
				}
			}
		}
		return dictionary.Values.ToArray();
	}

	internal static object GetValue(string value, string valueType)
	{
		if (valueType.Equals("Null", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		if (valueType.Equals("Edm.Byte", StringComparison.OrdinalIgnoreCase))
		{
			return byte.Parse(value, CultureInfo.InvariantCulture);
		}
		if (valueType.Equals("Edm.Int16", StringComparison.OrdinalIgnoreCase))
		{
			return short.Parse(value, CultureInfo.InvariantCulture);
		}
		if (valueType.Equals("Edm.Int32", StringComparison.OrdinalIgnoreCase))
		{
			return int.Parse(value, CultureInfo.InvariantCulture);
		}
		if (valueType.Equals("Edm.Int64", StringComparison.OrdinalIgnoreCase))
		{
			return long.Parse(value, CultureInfo.InvariantCulture);
		}
		if (valueType.Equals("Edm.Double", StringComparison.OrdinalIgnoreCase))
		{
			return double.Parse(value, CultureInfo.InvariantCulture);
		}
		if (valueType.Equals("Edm.Float", StringComparison.OrdinalIgnoreCase))
		{
			return float.Parse(value, CultureInfo.InvariantCulture);
		}
		if (valueType.Equals("Edm.Boolean", StringComparison.OrdinalIgnoreCase))
		{
			return bool.Parse(value);
		}
		if (valueType.Equals("Edm.String", StringComparison.OrdinalIgnoreCase))
		{
			return value;
		}
		if (valueType.Equals("Edm.Guid", StringComparison.OrdinalIgnoreCase))
		{
			return Guid.Parse(value);
		}
		if (valueType.Equals("Edm.DateTime", StringComparison.OrdinalIgnoreCase))
		{
			return DateTime.Parse(value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("valueType", $"Unknown value type {valueType}");
	}

	private static Type GetType(string valueType)
	{
		if (valueType.Equals("Null", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(object);
		}
		if (valueType.Equals("Edm.Byte", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(byte);
		}
		if (valueType.Equals("Edm.Int16", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(short);
		}
		if (valueType.Equals("Edm.Int32", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(int);
		}
		if (valueType.Equals("Edm.Int64", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(long);
		}
		if (valueType.Equals("Edm.Double", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(double);
		}
		if (valueType.Equals("Edm.Float", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(float);
		}
		if (valueType.Equals("Edm.Boolean", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(bool);
		}
		if (valueType.Equals("Edm.String", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(string);
		}
		if (valueType.Equals("Edm.Guid", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(Guid);
		}
		if (valueType.Equals("Edm.DateTime", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(DateTime);
		}
		throw new ArgumentException("valueType", $"Unknown value type {valueType}");
	}
}
