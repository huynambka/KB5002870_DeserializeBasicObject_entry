using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightServiceDocumentDeserializer : ODataJsonLightDeserializer
{
	internal ODataJsonLightServiceDocumentDeserializer(ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
	}

	internal ODataServiceDocument ReadServiceDocument()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		ReadPayloadStart(ODataPayloadKind.ServiceDocument, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false);
		ODataServiceDocument result = ReadServiceDocumentImplementation(propertyAndAnnotationCollector);
		ReadPayloadEnd(isReadingNestedPayload: false);
		return result;
	}

	internal Task<ODataServiceDocument> ReadServiceDocumentAsync()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		return ReadPayloadStartAsync(ODataPayloadKind.ServiceDocument, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false).FollowOnSuccessWith(delegate
		{
			ODataServiceDocument result = ReadServiceDocumentImplementation(propertyAndAnnotationCollector);
			ReadPayloadEnd(isReadingNestedPayload: false);
			return result;
		});
	}

	private ODataServiceDocument ReadServiceDocumentImplementation(PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		List<ODataServiceDocumentElement>[] array = new List<ODataServiceDocumentElement>[1];
		List<ODataServiceDocumentElement>[] serviceDocumentElements = array;
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			Func<string, object> readPropertyAnnotationValue = delegate(string annotationName)
			{
				throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationInServiceDocument(annotationName, "value"));
			};
			ProcessProperty(propertyAndAnnotationCollector, readPropertyAnnotationValue, delegate(PropertyParsingResult propertyParsingResult, string propertyName)
			{
				switch (propertyParsingResult)
				{
				case PropertyParsingResult.ODataInstanceAnnotation:
					throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_InstanceAnnotationInServiceDocument(propertyName, "value"));
				case PropertyParsingResult.CustomInstanceAnnotation:
					base.JsonReader.SkipValue();
					break;
				case PropertyParsingResult.PropertyWithoutValue:
					throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationWithoutProperty(propertyName));
				case PropertyParsingResult.PropertyWithValue:
				{
					if (string.CompareOrdinal("value", propertyName) != 0)
					{
						throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_UnexpectedPropertyInServiceDocument(propertyName, "value"));
					}
					if (serviceDocumentElements[0] != null)
					{
						throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInServiceDocument("value"));
					}
					serviceDocumentElements[0] = new List<ODataServiceDocumentElement>();
					base.JsonReader.ReadStartArray();
					PropertyAndAnnotationCollector propertyAndAnnotationCollector2 = CreatePropertyAndAnnotationCollector();
					while (base.JsonReader.NodeType != JsonNodeType.EndArray)
					{
						ODataServiceDocumentElement oDataServiceDocumentElement = ReadServiceDocumentElement(propertyAndAnnotationCollector2);
						if (oDataServiceDocumentElement != null)
						{
							serviceDocumentElements[0].Add(oDataServiceDocumentElement);
						}
						propertyAndAnnotationCollector2.Reset();
					}
					base.JsonReader.ReadEndArray();
					break;
				}
				case PropertyParsingResult.MetadataReferenceProperty:
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
				case PropertyParsingResult.EndOfObject:
					break;
				}
			});
		}
		if (serviceDocumentElements[0] == null)
		{
			throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_MissingValuePropertyInServiceDocument("value"));
		}
		base.JsonReader.ReadEndObject();
		ODataServiceDocument oDataServiceDocument = new ODataServiceDocument();
		oDataServiceDocument.EntitySets = new ReadOnlyEnumerable<ODataEntitySetInfo>(serviceDocumentElements[0].OfType<ODataEntitySetInfo>().ToList());
		oDataServiceDocument.FunctionImports = new ReadOnlyEnumerable<ODataFunctionImportInfo>(serviceDocumentElements[0].OfType<ODataFunctionImportInfo>().ToList());
		oDataServiceDocument.Singletons = new ReadOnlyEnumerable<ODataSingletonInfo>(serviceDocumentElements[0].OfType<ODataSingletonInfo>().ToList());
		return oDataServiceDocument;
	}

	private ODataServiceDocumentElement ReadServiceDocumentElement(PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		base.JsonReader.ReadStartObject();
		string[] array = new string[1];
		string[] name = array;
		string[] array2 = new string[1];
		string[] url = array2;
		string[] array3 = new string[1];
		string[] kind = array3;
		string[] array4 = new string[1];
		string[] title = array4;
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			Func<string, object> readPropertyAnnotationValue = delegate(string annotationName)
			{
				throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationInServiceDocumentElement(annotationName));
			};
			ProcessProperty(propertyAndAnnotationCollector, readPropertyAnnotationValue, delegate(PropertyParsingResult propertyParsingResult, string propertyName)
			{
				switch (propertyParsingResult)
				{
				case PropertyParsingResult.ODataInstanceAnnotation:
					throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_InstanceAnnotationInServiceDocumentElement(propertyName));
				case PropertyParsingResult.CustomInstanceAnnotation:
					base.JsonReader.SkipValue();
					break;
				case PropertyParsingResult.PropertyWithoutValue:
					throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationWithoutProperty(propertyName));
				case PropertyParsingResult.MetadataReferenceProperty:
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
				case PropertyParsingResult.PropertyWithValue:
					if (string.CompareOrdinal("name", propertyName) == 0)
					{
						if (name[0] != null)
						{
							throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInServiceDocumentElement("name"));
						}
						name[0] = base.JsonReader.ReadStringValue();
					}
					else if (string.CompareOrdinal("url", propertyName) == 0)
					{
						if (url[0] != null)
						{
							throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInServiceDocumentElement("url"));
						}
						url[0] = base.JsonReader.ReadStringValue();
						ValidationUtils.ValidateServiceDocumentElementUrl(url[0]);
					}
					else if (string.CompareOrdinal("kind", propertyName) == 0)
					{
						if (kind[0] != null)
						{
							throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInServiceDocumentElement("kind"));
						}
						kind[0] = base.JsonReader.ReadStringValue();
					}
					else
					{
						if (string.CompareOrdinal("title", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_UnexpectedPropertyInServiceDocumentElement(propertyName, "name", "url"));
						}
						if (title[0] != null)
						{
							throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInServiceDocumentElement("title"));
						}
						title[0] = base.JsonReader.ReadStringValue();
					}
					break;
				}
			});
		}
		if (string.IsNullOrEmpty(name[0]))
		{
			throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_MissingRequiredPropertyInServiceDocumentElement("name"));
		}
		if (string.IsNullOrEmpty(url[0]))
		{
			throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_MissingRequiredPropertyInServiceDocumentElement("url"));
		}
		ODataServiceDocumentElement oDataServiceDocumentElement = null;
		if (kind[0] != null)
		{
			if (kind[0].Equals("EntitySet", StringComparison.Ordinal))
			{
				oDataServiceDocumentElement = new ODataEntitySetInfo();
			}
			else if (kind[0].Equals("FunctionImport", StringComparison.Ordinal))
			{
				oDataServiceDocumentElement = new ODataFunctionImportInfo();
			}
			else if (kind[0].Equals("Singleton", StringComparison.Ordinal))
			{
				oDataServiceDocumentElement = new ODataSingletonInfo();
			}
		}
		else
		{
			oDataServiceDocumentElement = new ODataEntitySetInfo();
		}
		if (oDataServiceDocumentElement != null)
		{
			oDataServiceDocumentElement.Url = ProcessUriFromPayload(url[0]);
			oDataServiceDocumentElement.Name = name[0];
			oDataServiceDocumentElement.Title = title[0];
		}
		base.JsonReader.ReadEndObject();
		return oDataServiceDocumentElement;
	}
}
