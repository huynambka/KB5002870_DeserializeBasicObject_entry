using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal abstract class ODataJsonLightDeserializer : ODataDeserializer
{
	internal enum PropertyParsingResult
	{
		EndOfObject,
		PropertyWithValue,
		PropertyWithoutValue,
		ODataInstanceAnnotation,
		CustomInstanceAnnotation,
		MetadataReferenceProperty
	}

	private readonly ODataJsonLightInputContext jsonLightInputContext;

	private IODataMetadataContext metadataContext;

	private ODataJsonLightContextUriParseResult contextUriParseResult;

	private ODataUri odataUri;

	private bool isODataUriRead;

	internal ODataUri ODataUri
	{
		get
		{
			if (isODataUriRead)
			{
				return odataUri;
			}
			if (ContextUriParseResult == null || ContextUriParseResult.NavigationSource == null || !(ContextUriParseResult.NavigationSource is IEdmContainedEntitySet) || contextUriParseResult.Path == null)
			{
				isODataUriRead = true;
				return odataUri = null;
			}
			odataUri = new ODataUri
			{
				Path = ContextUriParseResult.Path
			};
			isODataUriRead = true;
			return odataUri;
		}
	}

	internal IODataMetadataContext MetadataContext => metadataContext ?? (metadataContext = new ODataMetadataContext(base.ReadingResponse, null, JsonLightInputContext.EdmTypeResolver, base.Model, MetadataDocumentUri, ODataUri, JsonLightInputContext.MetadataLevel));

	internal BufferingJsonReader JsonReader => jsonLightInputContext.JsonReader;

	internal ODataJsonLightContextUriParseResult ContextUriParseResult => contextUriParseResult;

	internal ODataJsonLightInputContext JsonLightInputContext => jsonLightInputContext;

	protected Func<PropertyAndAnnotationCollector, string, object> ReadPropertyCustomAnnotationValue { get; set; }

	private Uri MetadataDocumentUri => (ContextUriParseResult != null && ContextUriParseResult.MetadataDocumentUri != null) ? ContextUriParseResult.MetadataDocumentUri : null;

	protected ODataJsonLightDeserializer(ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
		this.jsonLightInputContext = jsonLightInputContext;
	}

	internal static bool TryParsePropertyAnnotation(string propertyAnnotationName, out string propertyName, out string annotationName)
	{
		int num = propertyAnnotationName.IndexOf('@');
		if (num <= 0 || num == propertyAnnotationName.Length - 1)
		{
			propertyName = null;
			annotationName = null;
			return false;
		}
		propertyName = propertyAnnotationName.Substring(0, num);
		annotationName = propertyAnnotationName.Substring(num + 1);
		return true;
	}

	internal void ReadPayloadStart(ODataPayloadKind payloadKind, PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool isReadingNestedPayload, bool allowEmptyPayload)
	{
		string text = ReadPayloadStartImplementation(payloadKind, propertyAndAnnotationCollector, isReadingNestedPayload, allowEmptyPayload);
		ODataJsonLightContextUriParseResult oDataJsonLightContextUriParseResult = null;
		if (!isReadingNestedPayload && payloadKind != ODataPayloadKind.Error && text != null)
		{
			oDataJsonLightContextUriParseResult = ODataJsonLightContextUriParser.Parse(base.Model, text, payloadKind, base.MessageReaderSettings.ClientCustomTypeResolver, JsonLightInputContext.ReadingResponse);
		}
		contextUriParseResult = oDataJsonLightContextUriParseResult;
	}

	internal Task ReadPayloadStartAsync(ODataPayloadKind payloadKind, PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool isReadingNestedPayload, bool allowEmptyPayload)
	{
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			string text = ReadPayloadStartImplementation(payloadKind, propertyAndAnnotationCollector, isReadingNestedPayload, allowEmptyPayload);
			if (!isReadingNestedPayload && payloadKind != ODataPayloadKind.Error && text != null)
			{
				contextUriParseResult = ODataJsonLightContextUriParser.Parse(base.Model, text, payloadKind, base.MessageReaderSettings.ClientCustomTypeResolver, JsonLightInputContext.ReadingResponse);
			}
		});
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Needs to access this in debug only.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "isReadingNestedPayload", Justification = "The parameter is used in debug builds.")]
	internal void ReadPayloadEnd(bool isReadingNestedPayload)
	{
	}

	internal string ReadAndValidateAnnotationStringValue(string annotationName)
	{
		string text = JsonReader.ReadStringValue(annotationName);
		ODataJsonLightReaderUtils.ValidateAnnotationValue(text, annotationName);
		return text;
	}

	internal string ReadAnnotationStringValue(string annotationName)
	{
		return JsonReader.ReadStringValue(annotationName);
	}

	internal Uri ReadAnnotationStringValueAsUri(string annotationName)
	{
		string text = JsonReader.ReadStringValue(annotationName);
		if (text == null)
		{
			return null;
		}
		if (!base.ReadingResponse)
		{
			return new Uri(text, UriKind.RelativeOrAbsolute);
		}
		return ProcessUriFromPayload(text);
	}

	internal Uri ReadAndValidateAnnotationStringValueAsUri(string annotationName)
	{
		string text = ReadAndValidateAnnotationStringValue(annotationName);
		if (!base.ReadingResponse)
		{
			return new Uri(text, UriKind.RelativeOrAbsolute);
		}
		return ProcessUriFromPayload(text);
	}

	internal long ReadAndValidateAnnotationAsLongForIeee754Compatible(string annotationName)
	{
		object obj = JsonReader.ReadPrimitiveValue();
		ODataJsonLightReaderUtils.ValidateAnnotationValue(obj, annotationName);
		if ((obj is string) ^ JsonReader.IsIeee754Compatible)
		{
			throw new ODataException(Strings.ODataJsonReaderUtils_ConflictBetweenInputFormatAndParameter("Edm.Int64"));
		}
		return (long)ODataJsonLightReaderUtils.ConvertValue(obj, EdmCoreModel.Instance.GetInt64(false), base.MessageReaderSettings, validateNullValue: true, annotationName, JsonLightInputContext.PayloadValueConverter);
	}

	internal Uri ProcessUriFromPayload(string uriFromPayload)
	{
		Uri uri = new Uri(uriFromPayload, UriKind.RelativeOrAbsolute);
		Uri metadataDocumentUri = MetadataDocumentUri;
		Uri uri2 = JsonLightInputContext.ResolveUri(metadataDocumentUri, uri);
		if (uri2 != null)
		{
			return uri2;
		}
		if (!uri.IsAbsoluteUri)
		{
			if (metadataDocumentUri == null)
			{
				throw new ODataException(Strings.ODataJsonLightDeserializer_RelativeUriUsedWithouODataMetadataAnnotation(uriFromPayload, "odata.context"));
			}
			uri = UriUtils.UriToAbsoluteUri(metadataDocumentUri, uri);
		}
		return uri;
	}

	internal void ProcessProperty(PropertyAndAnnotationCollector propertyAndAnnotationCollector, Func<string, object> readPropertyAnnotationValue, Action<PropertyParsingResult, string> handleProperty)
	{
		string parsedPropertyName;
		PropertyParsingResult propertyParsingResult = ParseProperty(propertyAndAnnotationCollector, readPropertyAnnotationValue, out parsedPropertyName);
		while (propertyParsingResult == PropertyParsingResult.CustomInstanceAnnotation && ShouldSkipCustomInstanceAnnotation(parsedPropertyName))
		{
			JsonReader.SkipValue();
			propertyParsingResult = ParseProperty(propertyAndAnnotationCollector, readPropertyAnnotationValue, out parsedPropertyName);
		}
		handleProperty(propertyParsingResult, parsedPropertyName);
		if (propertyParsingResult != PropertyParsingResult.EndOfObject && propertyParsingResult != PropertyParsingResult.CustomInstanceAnnotation)
		{
			propertyAndAnnotationCollector.MarkPropertyAsProcessed(parsedPropertyName);
		}
	}

	[Conditional("DEBUG")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Needs access to this in Debug only.")]
	internal void AssertJsonCondition(params JsonNodeType[] allowedNodeTypes)
	{
	}

	internal string ReadContextUriAnnotation(ODataPayloadKind payloadKind, PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool failOnMissingContextUriAnnotation)
	{
		if (JsonReader.NodeType != JsonNodeType.Property)
		{
			if (!failOnMissingContextUriAnnotation || payloadKind == ODataPayloadKind.Unsupported)
			{
				return null;
			}
			throw new ODataException(Strings.ODataJsonLightDeserializer_ContextLinkNotFoundAsFirstProperty);
		}
		string propertyName = JsonReader.GetPropertyName();
		if (string.CompareOrdinal('@' + "odata.context", propertyName) != 0 && !CompareSimplifiedODataAnnotation("@context", propertyName))
		{
			if (!failOnMissingContextUriAnnotation || payloadKind == ODataPayloadKind.Unsupported)
			{
				return null;
			}
			throw new ODataException(Strings.ODataJsonLightDeserializer_ContextLinkNotFoundAsFirstProperty);
		}
		JsonReader.ReadNext();
		return JsonReader.ReadStringValue();
	}

	protected bool CompareSimplifiedODataAnnotation(string simplifiedPropertyName, string propertyName)
	{
		if (JsonLightInputContext.ODataSimplifiedOptions.EnableReadingODataAnnotationWithoutPrefix)
		{
			return string.CompareOrdinal(simplifiedPropertyName, propertyName) == 0;
		}
		return false;
	}

	protected string CompleteSimplifiedODataAnnotation(string annotationName)
	{
		if (JsonLightInputContext.ODataSimplifiedOptions.EnableReadingODataAnnotationWithoutPrefix && annotationName.IndexOf('.') == -1)
		{
			annotationName = "odata." + annotationName;
		}
		return annotationName;
	}

	private bool ShouldSkipCustomInstanceAnnotation(string annotationName)
	{
		if (this is ODataJsonLightErrorDeserializer && base.MessageReaderSettings.ShouldIncludeAnnotation == null)
		{
			return false;
		}
		return base.MessageReaderSettings.ShouldSkipAnnotation(annotationName);
	}

	private static bool IsInstanceAnnotation(string annotationName)
	{
		if (!string.IsNullOrEmpty(annotationName) && annotationName[0] == '@')
		{
			return true;
		}
		return false;
	}

	private bool SkippedOverUnknownODataAnnotation(string annotationName, out object annotationValue)
	{
		if (ODataAnnotationNames.IsUnknownODataAnnotationName(annotationName))
		{
			annotationValue = ReadODataOrCustomInstanceAnnotationValue(annotationName);
			return true;
		}
		annotationValue = null;
		return false;
	}

	private object ReadODataOrCustomInstanceAnnotationValue(string annotationName)
	{
		JsonReader.Read();
		object result;
		if (JsonReader.NodeType != JsonNodeType.PrimitiveValue)
		{
			result = JsonReader.ReadAsUntypedOrNullValue();
		}
		else
		{
			result = JsonReader.Value;
			JsonReader.SkipValue();
		}
		return result;
	}

	private PropertyParsingResult ParseProperty(PropertyAndAnnotationCollector propertyAndAnnotationCollector, Func<string, object> readPropertyAnnotationValue, out string parsedPropertyName)
	{
		string p = null;
		parsedPropertyName = null;
		while (JsonReader.NodeType == JsonNodeType.Property)
		{
			string propertyName = JsonReader.GetPropertyName();
			string propertyName2;
			string annotationName;
			bool flag = TryParsePropertyAnnotation(propertyName, out propertyName2, out annotationName);
			bool flag2 = false;
			if (!flag)
			{
				flag2 = IsInstanceAnnotation(propertyName);
				propertyName2 = (flag2 ? CompleteSimplifiedODataAnnotation(propertyName.Substring(1)) : propertyName);
			}
			if (parsedPropertyName != null && string.CompareOrdinal(parsedPropertyName, propertyName2) != 0)
			{
				if (ODataJsonLightReaderUtils.IsAnnotationProperty(parsedPropertyName))
				{
					throw new ODataException(Strings.ODataJsonLightDeserializer_AnnotationTargetingInstanceAnnotationWithoutValue(p, parsedPropertyName));
				}
				return PropertyParsingResult.PropertyWithoutValue;
			}
			object annotationValue = null;
			if (flag)
			{
				annotationName = CompleteSimplifiedODataAnnotation(annotationName);
				if (!ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName2) && SkippedOverUnknownODataAnnotation(annotationName, out annotationValue))
				{
					propertyAndAnnotationCollector.AddODataPropertyAnnotation(propertyName2, annotationName, annotationValue);
					continue;
				}
				parsedPropertyName = propertyName2;
				p = annotationName;
				ProcessPropertyAnnotation(propertyName2, annotationName, propertyAndAnnotationCollector, readPropertyAnnotationValue);
				continue;
			}
			if (flag2 && SkippedOverUnknownODataAnnotation(propertyName2, out annotationValue))
			{
				propertyAndAnnotationCollector.AddODataScopeAnnotation(propertyName2, annotationValue);
				continue;
			}
			JsonReader.Read();
			parsedPropertyName = propertyName2;
			if (!flag2 && ODataJsonLightUtils.IsMetadataReferenceProperty(propertyName2))
			{
				return PropertyParsingResult.MetadataReferenceProperty;
			}
			if (!flag2 && !ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName2))
			{
				return PropertyParsingResult.PropertyWithValue;
			}
			if (flag2 && ODataJsonLightReaderUtils.IsODataAnnotationName(propertyName2))
			{
				return PropertyParsingResult.ODataInstanceAnnotation;
			}
			return PropertyParsingResult.CustomInstanceAnnotation;
		}
		if (parsedPropertyName != null)
		{
			if (ODataJsonLightReaderUtils.IsAnnotationProperty(parsedPropertyName))
			{
				throw new ODataException(Strings.ODataJsonLightDeserializer_AnnotationTargetingInstanceAnnotationWithoutValue(p, parsedPropertyName));
			}
			return PropertyParsingResult.PropertyWithoutValue;
		}
		return PropertyParsingResult.EndOfObject;
	}

	private void ProcessPropertyAnnotation(string annotatedPropertyName, string annotationName, PropertyAndAnnotationCollector propertyAndAnnotationCollector, Func<string, object> readPropertyAnnotationValue)
	{
		if (ODataJsonLightReaderUtils.IsAnnotationProperty(annotatedPropertyName) && string.CompareOrdinal(annotationName, "odata.type") != 0)
		{
			throw new ODataException(Strings.ODataJsonLightDeserializer_OnlyODataTypeAnnotationCanTargetInstanceAnnotation(annotationName, annotatedPropertyName, "odata.type"));
		}
		ReadODataOrCustomInstanceAnnotationValue(annotatedPropertyName, annotationName, propertyAndAnnotationCollector, readPropertyAnnotationValue);
	}

	private void ReadODataOrCustomInstanceAnnotationValue(string annotatedPropertyName, string annotationName, PropertyAndAnnotationCollector propertyAndAnnotationCollector, Func<string, object> readPropertyAnnotationValue)
	{
		JsonReader.Read();
		if (ODataJsonLightReaderUtils.IsODataAnnotationName(annotationName))
		{
			propertyAndAnnotationCollector.AddODataPropertyAnnotation(annotatedPropertyName, annotationName, readPropertyAnnotationValue(annotationName));
		}
		else if (ShouldSkipCustomInstanceAnnotation(annotationName) || (this is ODataJsonLightErrorDeserializer && base.MessageReaderSettings.ShouldIncludeAnnotation == null))
		{
			propertyAndAnnotationCollector.CheckIfPropertyOpenForAnnotations(annotatedPropertyName, annotationName);
			JsonReader.SkipValue();
		}
		else
		{
			propertyAndAnnotationCollector.AddCustomPropertyAnnotation(annotatedPropertyName, annotationName, ReadPropertyCustomAnnotationValue(propertyAndAnnotationCollector, annotationName));
		}
	}

	private string ReadPayloadStartImplementation(ODataPayloadKind payloadKind, PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool isReadingNestedPayload, bool allowEmptyPayload)
	{
		if (!isReadingNestedPayload)
		{
			JsonReader.Read();
			if (allowEmptyPayload && JsonReader.NodeType == JsonNodeType.EndOfInput)
			{
				return null;
			}
			JsonReader.ReadStartObject();
			if (payloadKind != ODataPayloadKind.Error)
			{
				bool readingResponse = jsonLightInputContext.ReadingResponse;
				return ReadContextUriAnnotation(payloadKind, propertyAndAnnotationCollector, readingResponse);
			}
		}
		return null;
	}
}
