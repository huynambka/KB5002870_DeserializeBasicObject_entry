using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.Json;

internal static class JsonWriterExtensions
{
	internal static void WriteJsonObjectValue(this IJsonWriter jsonWriter, IDictionary<string, object> jsonObjectValue, Action<IJsonWriter> injectPropertyAction)
	{
		jsonWriter.StartObjectScope();
		injectPropertyAction?.Invoke(jsonWriter);
		foreach (KeyValuePair<string, object> item in jsonObjectValue)
		{
			jsonWriter.WriteName(item.Key);
			jsonWriter.WriteJsonValue(item.Value);
		}
		jsonWriter.EndObjectScope();
	}

	internal static void WritePrimitiveValue(this IJsonWriter jsonWriter, object value)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		if (value is bool)
		{
			jsonWriter.WriteValue((bool)value);
			return;
		}
		if (value is byte)
		{
			jsonWriter.WriteValue((byte)value);
			return;
		}
		if (value is decimal)
		{
			jsonWriter.WriteValue((decimal)value);
			return;
		}
		if (value is double)
		{
			jsonWriter.WriteValue((double)value);
			return;
		}
		if (value is short)
		{
			jsonWriter.WriteValue((short)value);
			return;
		}
		if (value is int)
		{
			jsonWriter.WriteValue((int)value);
			return;
		}
		if (value is long)
		{
			jsonWriter.WriteValue((long)value);
			return;
		}
		if (value is sbyte)
		{
			jsonWriter.WriteValue((sbyte)value);
			return;
		}
		if (value is float)
		{
			jsonWriter.WriteValue((float)value);
			return;
		}
		if (value is string value2)
		{
			jsonWriter.WriteValue(value2);
			return;
		}
		if (value is byte[] value3)
		{
			jsonWriter.WriteValue(value3);
			return;
		}
		if (value is DateTimeOffset)
		{
			jsonWriter.WriteValue((DateTimeOffset)value);
			return;
		}
		if (value is Guid)
		{
			jsonWriter.WriteValue((Guid)value);
			return;
		}
		if (value is TimeSpan)
		{
			jsonWriter.WriteValue((TimeSpan)value);
			return;
		}
		if (value is Date)
		{
			jsonWriter.WriteValue((Date)value);
			return;
		}
		if (value is TimeOfDay)
		{
			jsonWriter.WriteValue((TimeOfDay)value);
			return;
		}
		throw new ODataException(Strings.ODataJsonWriter_UnsupportedValueType(value.GetType().FullName));
	}

	private static void WriteJsonArrayValue(this IJsonWriter jsonWriter, IEnumerable arrayValue)
	{
		jsonWriter.StartArrayScope();
		foreach (object item in arrayValue)
		{
			jsonWriter.WriteJsonValue(item);
		}
		jsonWriter.EndArrayScope();
	}

	private static void WriteJsonValue(this IJsonWriter jsonWriter, object propertyValue)
	{
		if (propertyValue == null)
		{
			jsonWriter.WriteValue((string)null);
			return;
		}
		if (EdmLibraryExtensions.IsPrimitiveType(propertyValue.GetType()))
		{
			jsonWriter.WritePrimitiveValue(propertyValue);
			return;
		}
		if (propertyValue is IDictionary<string, object> jsonObjectValue)
		{
			jsonWriter.WriteJsonObjectValue(jsonObjectValue, null);
			return;
		}
		IEnumerable arrayValue = propertyValue as IEnumerable;
		jsonWriter.WriteJsonArrayValue(arrayValue);
	}
}
