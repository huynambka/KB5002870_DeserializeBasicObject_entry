using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.Query;

public sealed class ListToDictionaryConverter : JsonConverter
{
	public override bool CanRead => true;

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		throw new NotImplementedException();
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<KeyValueProperty> list = serializer.Deserialize<List<KeyValueProperty>>(reader);
		if (list != null)
		{
			foreach (KeyValueProperty item in list)
			{
				dictionary[item.Key] = Convert(item.Value, item.ValueType);
			}
		}
		return dictionary;
	}

	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(Dictionary<string, object>);
	}

	private object Convert(string value, string valueType)
	{
		try
		{
			switch (valueType)
			{
			case "Edm.Int32":
				return int.Parse(value, CultureInfo.InvariantCulture);
			case "Edm.Int64":
				return long.Parse(value, CultureInfo.InvariantCulture);
			case "Edm.Double":
				return double.Parse(value, CultureInfo.InvariantCulture);
			case "Edm.Boolean":
				return bool.Parse(value);
			case "Edm.String":
				return value;
			case "Edm.Guid":
				return new Guid(value);
			case "Edm.Byte":
				return int.Parse(value, CultureInfo.InvariantCulture);
			case "Null":
				return null;
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(35235395u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Uncaught exception while converting property: {0}", Logs.ExceptionInfo(ex3));
		}
		return null;
	}
}
