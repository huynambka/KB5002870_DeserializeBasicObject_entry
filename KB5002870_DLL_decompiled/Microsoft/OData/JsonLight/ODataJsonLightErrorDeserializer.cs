using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightErrorDeserializer : ODataJsonLightDeserializer
{
	internal ODataJsonLightErrorDeserializer(ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
	}

	internal ODataError ReadTopLevelError()
	{
		base.JsonReader.DisableInStreamErrorDetection = true;
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		try
		{
			ReadPayloadStart(ODataPayloadKind.Error, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false);
			return ReadTopLevelErrorImplementation();
		}
		finally
		{
			base.JsonReader.DisableInStreamErrorDetection = false;
		}
	}

	internal Task<ODataError> ReadTopLevelErrorAsync()
	{
		base.JsonReader.DisableInStreamErrorDetection = true;
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		return ReadPayloadStartAsync(ODataPayloadKind.Error, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false).FollowOnSuccessWith((Task t) => ReadTopLevelErrorImplementation()).FollowAlwaysWith(delegate
		{
			base.JsonReader.DisableInStreamErrorDetection = false;
		});
	}

	private ODataError ReadTopLevelErrorImplementation()
	{
		ODataError oDataError = null;
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			string text = base.JsonReader.ReadPropertyName();
			if (string.CompareOrdinal("error", text) != 0)
			{
				throw new ODataException(Strings.ODataJsonErrorDeserializer_TopLevelErrorWithInvalidProperty(text));
			}
			if (oDataError != null)
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_MultipleErrorPropertiesWithSameName("error"));
			}
			oDataError = new ODataError();
			ReadODataErrorObject(oDataError);
		}
		base.JsonReader.ReadEndObject();
		ReadPayloadEnd(isReadingNestedPayload: false);
		return oDataError;
	}

	private void ReadJsonObjectInErrorPayload(Action<string, PropertyAndAnnotationCollector> readPropertyWithValue)
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		base.JsonReader.ReadStartObject();
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			ProcessProperty(propertyAndAnnotationCollector, ReadErrorPropertyAnnotationValue, delegate(PropertyParsingResult propertyParsingResult, string propertyName)
			{
				switch (propertyParsingResult)
				{
				case PropertyParsingResult.ODataInstanceAnnotation:
					throw new ODataException(Strings.ODataJsonLightErrorDeserializer_InstanceAnnotationNotAllowedInErrorPayload(propertyName));
				case PropertyParsingResult.CustomInstanceAnnotation:
					readPropertyWithValue(propertyName, propertyAndAnnotationCollector);
					break;
				case PropertyParsingResult.PropertyWithoutValue:
					throw new ODataException(Strings.ODataJsonLightErrorDeserializer_PropertyAnnotationWithoutPropertyForError(propertyName));
				case PropertyParsingResult.PropertyWithValue:
					readPropertyWithValue(propertyName, propertyAndAnnotationCollector);
					break;
				case PropertyParsingResult.MetadataReferenceProperty:
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
				case PropertyParsingResult.EndOfObject:
					break;
				}
			});
		}
		base.JsonReader.ReadEndObject();
	}

	private object ReadErrorPropertyAnnotationValue(string propertyAnnotationName)
	{
		if (string.CompareOrdinal(propertyAnnotationName, "odata.type") == 0)
		{
			string text = ReaderUtils.AddEdmPrefixOfTypeName(ReaderUtils.RemovePrefixOfTypeName(base.JsonReader.ReadStringValue()));
			if (text == null)
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTypeName(propertyAnnotationName));
			}
			return text;
		}
		throw new ODataException(Strings.ODataJsonLightErrorDeserializer_PropertyAnnotationNotAllowedInErrorPayload(propertyAnnotationName));
	}

	private void ReadODataErrorObject(ODataError error)
	{
		ReadJsonObjectInErrorPayload(delegate(string propertyName, PropertyAndAnnotationCollector duplicationPropertyNameChecker)
		{
			ReadPropertyValueInODataErrorObject(error, propertyName, duplicationPropertyNameChecker);
		});
	}

	private ODataInnerError ReadInnerError(int recursionDepth)
	{
		ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
		ODataInnerError innerError = new ODataInnerError();
		ReadJsonObjectInErrorPayload(delegate(string propertyName, PropertyAndAnnotationCollector propertyAndAnnotationCollector)
		{
			ReadPropertyValueInInnerError(recursionDepth, innerError, propertyName);
		});
		return innerError;
	}

	private void ReadPropertyValueInInnerError(int recursionDepth, ODataInnerError innerError, string propertyName)
	{
		switch (propertyName)
		{
		case "message":
			innerError.Message = base.JsonReader.ReadStringValue("message");
			break;
		case "type":
			innerError.TypeName = base.JsonReader.ReadStringValue("type");
			break;
		case "stacktrace":
			innerError.StackTrace = base.JsonReader.ReadStringValue("stacktrace");
			break;
		case "internalexception":
			innerError.InnerError = ReadInnerError(recursionDepth);
			break;
		default:
			base.JsonReader.SkipValue();
			break;
		}
	}

	private void ReadPropertyValueInODataErrorObject(ODataError error, string propertyName, PropertyAndAnnotationCollector duplicationPropertyNameChecker)
	{
		switch (propertyName)
		{
		case "code":
			error.ErrorCode = base.JsonReader.ReadStringValue("code");
			return;
		case "message":
			error.Message = base.JsonReader.ReadStringValue("message");
			return;
		case "target":
			error.Target = base.JsonReader.ReadStringValue("target");
			return;
		case "details":
			error.Details = ReadDetails();
			return;
		case "innererror":
			error.InnerError = ReadInnerError(0);
			return;
		}
		if (ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName))
		{
			ODataJsonLightPropertyAndValueDeserializer oDataJsonLightPropertyAndValueDeserializer = new ODataJsonLightPropertyAndValueDeserializer(base.JsonLightInputContext);
			object value = null;
			duplicationPropertyNameChecker.GetODataPropertyAnnotations(propertyName).TryGetValue("odata.type", out value);
			object objectToConvert = oDataJsonLightPropertyAndValueDeserializer.ReadNonEntityValue(value as string, null, null, null, validateNullValue: false, isTopLevelPropertyValue: false, insideComplexValue: false, propertyName);
			error.GetInstanceAnnotations().Add(new ODataInstanceAnnotation(propertyName, objectToConvert.ToODataValue()));
			return;
		}
		throw new ODataException(Strings.ODataJsonLightErrorDeserializer_TopLevelErrorValueWithInvalidProperty(propertyName));
	}

	private ICollection<ODataErrorDetail> ReadDetails()
	{
		List<ODataErrorDetail> list = new List<ODataErrorDetail>();
		base.JsonReader.ReadStartArray();
		while (base.JsonReader.NodeType == JsonNodeType.StartObject)
		{
			ODataErrorDetail item = ReadDetail();
			list.Add(item);
		}
		base.JsonReader.ReadEndArray();
		return list;
	}

	private ODataErrorDetail ReadDetail()
	{
		ODataErrorDetail detail = new ODataErrorDetail();
		ReadJsonObjectInErrorPayload(delegate(string propertyName, PropertyAndAnnotationCollector duplicationPropertyNameChecker)
		{
			ReadPropertyValueInODataErrorDetailObject(detail, propertyName);
		});
		return detail;
	}

	private void ReadPropertyValueInODataErrorDetailObject(ODataErrorDetail detail, string propertyName)
	{
		switch (propertyName)
		{
		case "code":
			detail.ErrorCode = base.JsonReader.ReadStringValue("code");
			break;
		case "message":
			detail.Message = base.JsonReader.ReadStringValue("message");
			break;
		case "target":
			detail.Target = base.JsonReader.ReadStringValue("target");
			break;
		default:
			base.JsonReader.SkipValue();
			break;
		}
	}
}
