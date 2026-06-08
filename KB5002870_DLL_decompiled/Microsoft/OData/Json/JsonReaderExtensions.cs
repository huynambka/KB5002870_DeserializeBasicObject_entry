using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.OData.Json;

internal static class JsonReaderExtensions
{
	internal static void ReadStartObject(this IJsonReader jsonReader)
	{
		jsonReader.ReadNext(JsonNodeType.StartObject);
	}

	internal static void ReadEndObject(this IJsonReader jsonReader)
	{
		jsonReader.ReadNext(JsonNodeType.EndObject);
	}

	internal static void ReadStartArray(this IJsonReader jsonReader)
	{
		jsonReader.ReadNext(JsonNodeType.StartArray);
	}

	internal static void ReadEndArray(this IJsonReader jsonReader)
	{
		jsonReader.ReadNext(JsonNodeType.EndArray);
	}

	internal static string GetPropertyName(this IJsonReader jsonReader)
	{
		return (string)jsonReader.Value;
	}

	internal static string ReadPropertyName(this IJsonReader jsonReader)
	{
		jsonReader.ValidateNodeType(JsonNodeType.Property);
		string propertyName = jsonReader.GetPropertyName();
		jsonReader.ReadNext();
		return propertyName;
	}

	internal static object ReadPrimitiveValue(this IJsonReader jsonReader)
	{
		object value = jsonReader.Value;
		jsonReader.ReadNext(JsonNodeType.PrimitiveValue);
		return value;
	}

	internal static string ReadStringValue(this IJsonReader jsonReader)
	{
		object obj = jsonReader.ReadPrimitiveValue();
		string text = obj as string;
		if (obj == null || text != null)
		{
			return text;
		}
		throw CreateException(Strings.JsonReaderExtensions_CannotReadValueAsString(obj));
	}

	internal static string ReadStringValue(this IJsonReader jsonReader, string propertyName)
	{
		object obj = jsonReader.ReadPrimitiveValue();
		string text = obj as string;
		if (obj == null || text != null)
		{
			return text;
		}
		throw CreateException(Strings.JsonReaderExtensions_CannotReadPropertyValueAsString(obj, propertyName));
	}

	internal static double? ReadDoubleValue(this IJsonReader jsonReader)
	{
		object obj = jsonReader.ReadPrimitiveValue();
		double? result = obj as double?;
		if (obj == null || result.HasValue)
		{
			return result;
		}
		int? num = obj as int?;
		if (num.HasValue)
		{
			return num.Value;
		}
		decimal? num2 = obj as decimal?;
		if (num2.HasValue)
		{
			return (double)num2.Value;
		}
		throw CreateException(Strings.JsonReaderExtensions_CannotReadValueAsDouble(obj));
	}

	internal static void SkipValue(this IJsonReader jsonReader)
	{
		int num = 0;
		do
		{
			switch (jsonReader.NodeType)
			{
			case JsonNodeType.StartObject:
			case JsonNodeType.StartArray:
				num++;
				break;
			case JsonNodeType.EndObject:
			case JsonNodeType.EndArray:
				num--;
				break;
			}
		}
		while (jsonReader.Read() && num > 0);
		if (num > 0)
		{
			throw CreateException(Strings.JsonReader_EndOfInputWithOpenScope);
		}
	}

	internal static void SkipValue(this IJsonReader jsonReader, StringBuilder jsonRawValueStringBuilder)
	{
		using StringWriter writer = new StringWriter(jsonRawValueStringBuilder, CultureInfo.InvariantCulture);
		JsonWriter jsonWriter = new JsonWriter(writer, isIeee754Compatible: false);
		int num = 0;
		do
		{
			switch (jsonReader.NodeType)
			{
			case JsonNodeType.PrimitiveValue:
				if (jsonReader.Value == null)
				{
					jsonWriter.WriteValue((string)null);
				}
				else
				{
					jsonWriter.WritePrimitiveValue(jsonReader.Value);
				}
				break;
			case JsonNodeType.StartArray:
				jsonWriter.StartArrayScope();
				num++;
				break;
			case JsonNodeType.StartObject:
				jsonWriter.StartObjectScope();
				num++;
				break;
			case JsonNodeType.EndArray:
				jsonWriter.EndArrayScope();
				num--;
				break;
			case JsonNodeType.EndObject:
				jsonWriter.EndObjectScope();
				num--;
				break;
			case JsonNodeType.Property:
				jsonWriter.WriteName(jsonReader.GetPropertyName());
				break;
			}
		}
		while (jsonReader.Read() && num > 0);
		if (num > 0)
		{
			throw CreateException(Strings.JsonReader_EndOfInputWithOpenScope);
		}
		jsonWriter.Flush();
	}

	internal static ODataValue ReadAsUntypedOrNullValue(this IJsonReader jsonReader)
	{
		StringBuilder stringBuilder = new StringBuilder();
		jsonReader.SkipValue(stringBuilder);
		ODataUntypedValue oDataUntypedValue = new ODataUntypedValue();
		oDataUntypedValue.RawValue = stringBuilder.ToString();
		return oDataUntypedValue;
	}

	internal static JsonNodeType ReadNext(this IJsonReader jsonReader)
	{
		jsonReader.Read();
		return jsonReader.NodeType;
	}

	internal static bool IsOnValueNode(this IJsonReader jsonReader)
	{
		JsonNodeType nodeType = jsonReader.NodeType;
		if (nodeType != JsonNodeType.PrimitiveValue && nodeType != JsonNodeType.StartObject)
		{
			return nodeType == JsonNodeType.StartArray;
		}
		return true;
	}

	[Conditional("DEBUG")]
	internal static void AssertNotBuffering(this BufferingJsonReader bufferedJsonReader)
	{
	}

	[Conditional("DEBUG")]
	internal static void AssertBuffering(this BufferingJsonReader bufferedJsonReader)
	{
	}

	internal static ODataException CreateException(string exceptionMessage)
	{
		return new ODataException(exceptionMessage);
	}

	private static void ReadNext(this IJsonReader jsonReader, JsonNodeType expectedNodeType)
	{
		jsonReader.ValidateNodeType(expectedNodeType);
		jsonReader.Read();
	}

	private static void ValidateNodeType(this IJsonReader jsonReader, JsonNodeType expectedNodeType)
	{
		if (jsonReader.NodeType != expectedNodeType)
		{
			throw CreateException(Strings.JsonReaderExtensions_UnexpectedNodeDetected(expectedNodeType, jsonReader.NodeType));
		}
	}
}
