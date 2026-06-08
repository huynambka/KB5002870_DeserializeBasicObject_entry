using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.JsonLight;
using Microsoft.OData.Metadata;
using Microsoft.Spatial;

namespace Microsoft.OData.Json;

internal static class ODataJsonReaderCoreUtils
{
	internal static ISpatial ReadSpatialValue(IJsonReader jsonReader, bool insideJsonObjectValue, ODataInputContext inputContext, IEdmPrimitiveTypeReference expectedValueTypeReference, bool validateNullValue, int recursionDepth, string propertyName)
	{
		if (!insideJsonObjectValue && TryReadNullValue(jsonReader, inputContext, (IEdmTypeReference)(object)expectedValueTypeReference, validateNullValue, propertyName))
		{
			return null;
		}
		ISpatial val = null;
		if (insideJsonObjectValue || jsonReader.NodeType == JsonNodeType.StartObject)
		{
			IDictionary<string, object> dictionary = ReadObjectValue(jsonReader, insideJsonObjectValue, inputContext, recursionDepth);
			GeoJsonObjectFormatter val2 = SpatialImplementation.CurrentImplementation.CreateGeoJsonObjectFormatter();
			val = (ISpatial)((!((IEdmTypeReference)(object)expectedValueTypeReference).IsGeographyType()) ? ((object)val2.Read<Geometry>(dictionary)) : ((object)val2.Read<Geography>(dictionary)));
		}
		if (val == null)
		{
			throw new ODataException(Strings.ODataJsonReaderCoreUtils_CannotReadSpatialPropertyValue);
		}
		return val;
	}

	internal static bool TryReadNullValue(IJsonReader jsonReader, ODataInputContext inputContext, IEdmTypeReference expectedTypeReference, bool validateNullValue, string propertyName, bool? isDynamicProperty = null)
	{
		if (jsonReader.NodeType == JsonNodeType.PrimitiveValue && jsonReader.Value == null)
		{
			jsonReader.ReadNext();
			inputContext.MessageReaderSettings.Validator.ValidateNullValue(expectedTypeReference, validateNullValue, propertyName, isDynamicProperty);
			return true;
		}
		return false;
	}

	private static IDictionary<string, object> ReadObjectValue(IJsonReader jsonReader, bool insideJsonObjectValue, ODataInputContext inputContext, int recursionDepth)
	{
		ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, inputContext.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
		IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		if (!insideJsonObjectValue)
		{
			jsonReader.ReadNext();
		}
		while (jsonReader.NodeType != JsonNodeType.EndObject)
		{
			string annotationName = jsonReader.ReadPropertyName();
			object obj = null;
			switch (jsonReader.NodeType)
			{
			case JsonNodeType.PrimitiveValue:
				obj = jsonReader.ReadPrimitiveValue();
				break;
			case JsonNodeType.StartArray:
				obj = ReadArrayValue(jsonReader, inputContext, recursionDepth);
				break;
			case JsonNodeType.StartObject:
				obj = ReadObjectValue(jsonReader, insideJsonObjectValue: false, inputContext, recursionDepth);
				break;
			default:
				return null;
			}
			dictionary.Add(ODataAnnotationNames.RemoveAnnotationPrefix(annotationName), obj);
		}
		jsonReader.ReadEndObject();
		return dictionary;
	}

	private static IEnumerable<object> ReadArrayValue(IJsonReader jsonReader, ODataInputContext inputContext, int recursionDepth)
	{
		ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, inputContext.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
		List<object> list = new List<object>();
		jsonReader.ReadNext();
		while (jsonReader.NodeType != JsonNodeType.EndArray)
		{
			switch (jsonReader.NodeType)
			{
			case JsonNodeType.PrimitiveValue:
				list.Add(jsonReader.ReadPrimitiveValue());
				break;
			case JsonNodeType.StartObject:
				list.Add(ReadObjectValue(jsonReader, insideJsonObjectValue: false, inputContext, recursionDepth));
				break;
			case JsonNodeType.StartArray:
				list.Add(ReadArrayValue(jsonReader, inputContext, recursionDepth));
				break;
			default:
				return null;
			}
		}
		jsonReader.ReadEndArray();
		return list;
	}
}
