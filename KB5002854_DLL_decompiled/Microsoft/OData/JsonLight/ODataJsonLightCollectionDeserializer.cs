using System;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightCollectionDeserializer : ODataJsonLightPropertyAndValueDeserializer
{
	private readonly PropertyAndAnnotationCollector propertyAndAnnotationCollector;

	internal ODataJsonLightCollectionDeserializer(ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
		propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
	}

	internal ODataCollectionStart ReadCollectionStart(PropertyAndAnnotationCollector collectionStartPropertyAndAnnotationCollector, bool isReadingNestedPayload, IEdmTypeReference expectedItemTypeReference, out IEdmTypeReference actualItemTypeReference)
	{
		actualItemTypeReference = expectedItemTypeReference;
		ODataCollectionStart collectionStart = null;
		if (isReadingNestedPayload)
		{
			collectionStart = new ODataCollectionStart
			{
				Name = null
			};
		}
		else
		{
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				IEdmTypeReference actualItemTypeRef = expectedItemTypeReference;
				ProcessProperty(collectionStartPropertyAndAnnotationCollector, base.ReadTypePropertyAnnotationValue, delegate(PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case PropertyParsingResult.ODataInstanceAnnotation:
						if (!IsValidODataAnnotationOfCollection(propertyName))
						{
							throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyName));
						}
						base.JsonReader.SkipValue();
						break;
					case PropertyParsingResult.CustomInstanceAnnotation:
						base.JsonReader.SkipValue();
						break;
					case PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyAnnotationWithoutProperty(propertyName));
					case PropertyParsingResult.PropertyWithValue:
					{
						if (string.CompareOrdinal("value", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyName(propertyName, "value"));
						}
						string text = ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(collectionStartPropertyAndAnnotationCollector, propertyName);
						if (text != null)
						{
							string collectionItemTypeName = EdmLibraryExtensions.GetCollectionItemTypeName(text);
							if (collectionItemTypeName == null)
							{
								throw new ODataException(Strings.ODataJsonLightCollectionDeserializer_InvalidCollectionTypeName(text));
							}
							Func<EdmTypeKind> typeKindFromPayloadFunc = delegate
							{
								throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightCollectionDeserializer_ReadCollectionStart_TypeKindFromPayloadFunc));
							};
							actualItemTypeRef = ReaderValidator.ResolvePayloadTypeNameAndComputeTargetType((EdmTypeKind)0, null, null, expectedItemTypeReference, collectionItemTypeName, base.Model, typeKindFromPayloadFunc, out var _, out var _);
						}
						collectionStart = new ODataCollectionStart
						{
							Name = null
						};
						break;
					}
					case PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightCollectionDeserializer_ReadCollectionStart));
					case PropertyParsingResult.EndOfObject:
						break;
					}
				});
				actualItemTypeReference = actualItemTypeRef;
			}
			if (collectionStart == null)
			{
				throw new ODataException(Strings.ODataJsonLightCollectionDeserializer_ExpectedCollectionPropertyNotFound("value"));
			}
		}
		if (base.JsonReader.NodeType != JsonNodeType.StartArray)
		{
			throw new ODataException(Strings.ODataJsonLightCollectionDeserializer_CannotReadCollectionContentStart(base.JsonReader.NodeType));
		}
		return collectionStart;
	}

	internal object ReadCollectionItem(IEdmTypeReference expectedItemTypeReference, CollectionWithoutExpectedTypeValidator collectionValidator)
	{
		return ReadNonEntityValue(null, expectedItemTypeReference, propertyAndAnnotationCollector, collectionValidator, validateNullValue: true, isTopLevelPropertyValue: false, insideComplexValue: false, null);
	}

	internal void ReadCollectionEnd(bool isReadingNestedPayload)
	{
		base.JsonReader.ReadEndArray();
		if (isReadingNestedPayload)
		{
			return;
		}
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			ProcessProperty(propertyAndAnnotationCollector, base.ReadTypePropertyAnnotationValue, delegate(PropertyParsingResult propertyParsingResult, string propertyName)
			{
				switch (propertyParsingResult)
				{
				case PropertyParsingResult.CustomInstanceAnnotation:
					base.JsonReader.SkipValue();
					break;
				case PropertyParsingResult.ODataInstanceAnnotation:
					if (!IsValidODataAnnotationOfCollection(propertyName))
					{
						throw new ODataException(Strings.ODataJsonLightCollectionDeserializer_CannotReadCollectionEnd(propertyName));
					}
					base.JsonReader.SkipValue();
					break;
				case PropertyParsingResult.PropertyWithValue:
				case PropertyParsingResult.PropertyWithoutValue:
				case PropertyParsingResult.MetadataReferenceProperty:
					throw new ODataException(Strings.ODataJsonLightCollectionDeserializer_CannotReadCollectionEnd(propertyName));
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightCollectionDeserializer_ReadCollectionEnd));
				case PropertyParsingResult.EndOfObject:
					break;
				}
			});
		}
		base.JsonReader.ReadEndObject();
	}

	private static bool IsValidODataAnnotationOfCollection(string propertyName)
	{
		if (string.CompareOrdinal("odata.count", propertyName) != 0)
		{
			return string.CompareOrdinal("odata.nextLink", propertyName) == 0;
		}
		return true;
	}
}
