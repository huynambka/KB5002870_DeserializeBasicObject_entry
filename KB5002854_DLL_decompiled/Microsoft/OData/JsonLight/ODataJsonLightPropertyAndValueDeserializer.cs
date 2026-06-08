using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal class ODataJsonLightPropertyAndValueDeserializer : ODataJsonLightDeserializer
{
	private static readonly object missingPropertyValue = new object();

	private int recursionDepth;

	internal ODataJsonLightPropertyAndValueDeserializer(ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
	}

	internal ODataProperty ReadTopLevelProperty(IEdmTypeReference expectedPropertyTypeReference)
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		ReadPayloadStart(ODataPayloadKind.Property, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false);
		ODataProperty result = ReadTopLevelPropertyImplementation(expectedPropertyTypeReference, propertyAndAnnotationCollector);
		ReadPayloadEnd(isReadingNestedPayload: false);
		return result;
	}

	internal Task<ODataProperty> ReadTopLevelPropertyAsync(IEdmTypeReference expectedPropertyTypeReference)
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		return ReadPayloadStartAsync(ODataPayloadKind.Property, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false).FollowOnSuccessWith(delegate
		{
			ODataProperty result = ReadTopLevelPropertyImplementation(expectedPropertyTypeReference, propertyAndAnnotationCollector);
			ReadPayloadEnd(isReadingNestedPayload: false);
			return result;
		});
	}

	internal object ReadNonEntityValue(string payloadTypeName, IEdmTypeReference expectedValueTypeReference, PropertyAndAnnotationCollector propertyAndAnnotationCollector, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, bool isTopLevelPropertyValue, bool insideComplexValue, string propertyName, bool? isDynamicProperty = null)
	{
		return ReadNonEntityValueImplementation(payloadTypeName, expectedValueTypeReference, propertyAndAnnotationCollector, collectionValidator, validateNullValue, isTopLevelPropertyValue, insideComplexValue, propertyName, isDynamicProperty);
	}

	internal object ReadCustomInstanceAnnotationValue(PropertyAndAnnotationCollector propertyAndAnnotationCollector, string name)
	{
		string odataType = null;
		if (propertyAndAnnotationCollector.GetODataPropertyAnnotations(name).TryGetValue("odata.type", out var value))
		{
			odataType = ReaderUtils.AddEdmPrefixOfTypeName(ReaderUtils.RemovePrefixOfTypeName((string)value));
		}
		return ReadODataOrCustomInstanceAnnotationValue(name, odataType);
	}

	internal object ReadODataOrCustomInstanceAnnotationValue(string annotationName, string odataType)
	{
		IEdmTypeReference expectedTypeReference = MetadataUtils.LookupTypeOfTerm(annotationName, base.Model);
		return ReadNonEntityValueImplementation(odataType, expectedTypeReference, null, null, validateNullValue: false, isTopLevelPropertyValue: false, insideComplexValue: false, annotationName);
	}

	protected static bool IsKnownValueTypeForEntityOrComplex(JsonNodeType jsonReaderNodeType, object jsonReaderValue, string payloadTypeName, IEdmTypeReference payloadTypeReference)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (string.IsNullOrEmpty(payloadTypeName))
		{
			if (jsonReaderNodeType == JsonNodeType.PrimitiveValue)
			{
				return jsonReaderValue is bool;
			}
			return false;
		}
		if (payloadTypeReference != null)
		{
			return (int)ExtensionMethods.TypeKind(payloadTypeReference) != 8;
		}
		return false;
	}

	protected string TryReadOrPeekPayloadType(PropertyAndAnnotationCollector propertyAndAnnotationCollector, string propertyName, bool insideComplexValue)
	{
		string text = ValidateDataPropertyTypeNameAnnotation(propertyAndAnnotationCollector, propertyName);
		bool flag = base.JsonReader.NodeType == JsonNodeType.StartObject;
		if (string.IsNullOrEmpty(text) && flag)
		{
			try
			{
				base.JsonReader.StartBuffering();
				propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
				if (TryReadPayloadTypeFromObject(propertyAndAnnotationCollector, insideComplexValue, out var payloadTypeName))
				{
					text = payloadTypeName;
				}
			}
			finally
			{
				base.JsonReader.StopBuffering();
			}
		}
		return text;
	}

	protected object InnerReadNonOpenUndeclaredPropertyInComplex(PropertyAndAnnotationCollector propertyAndAnnotationCollector, string propertyName, bool isTopLevelPropertyValue)
	{
		bool insideComplexValue = false;
		string payloadTypeName = ValidateDataPropertyTypeNameAnnotation(propertyAndAnnotationCollector, propertyName);
		string text = TryReadOrPeekPayloadType(propertyAndAnnotationCollector, propertyName, insideComplexValue);
		EdmTypeKind payloadTypeKind;
		IEdmType val = ReaderValidationUtils.ResolvePayloadTypeName(base.Model, null, text, (EdmTypeKind)3, base.MessageReaderSettings.ClientCustomTypeResolver, out payloadTypeKind);
		IEdmTypeReference val2 = null;
		if (!string.IsNullOrEmpty(text) && val != null)
		{
			val2 = ReaderValidator.ResolvePayloadTypeNameAndComputeTargetType((EdmTypeKind)0, null, null, null, text, base.Model, GetNonEntityValueKind, out var _, out var _);
		}
		object obj = null;
		if (IsKnownValueTypeForEntityOrComplex(base.JsonReader.NodeType, base.JsonReader.Value, text, val2))
		{
			return ReadNonEntityValueImplementation(payloadTypeName, val2, null, null, validateNullValue: false, isTopLevelPropertyValue, insideComplexValue, propertyName);
		}
		return base.JsonReader.ReadAsUntypedOrNullValue();
	}

	protected ODataJsonLightReaderNestedResourceInfo InnerReadNonOpenUndeclaredProperty(IODataJsonLightReaderResourceState resourceState, string propertyName, bool isTopLevelPropertyValue)
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = resourceState.PropertyAndAnnotationCollector;
		bool insideComplexValue = false;
		string payloadTypeName = ValidateDataPropertyTypeNameAnnotation(propertyAndAnnotationCollector, propertyName);
		string text = TryReadOrPeekPayloadType(propertyAndAnnotationCollector, propertyName, insideComplexValue);
		EdmTypeKind payloadTypeKind;
		IEdmType val = ReaderValidationUtils.ResolvePayloadTypeName(base.Model, null, text, (EdmTypeKind)3, base.MessageReaderSettings.ClientCustomTypeResolver, out payloadTypeKind);
		IEdmTypeReference val2 = null;
		if (!string.IsNullOrEmpty(text) && val != null)
		{
			val2 = ReaderValidator.ResolvePayloadTypeNameAndComputeTargetType((EdmTypeKind)0, null, null, null, text, base.Model, GetNonEntityValueKind, out var _, out var _);
		}
		object obj = null;
		if (IsKnownValueTypeForEntityOrComplex(base.JsonReader.NodeType, base.JsonReader.Value, text, val2))
		{
			ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = null;
			if (val2 != null && ExtensionMethods.ToStructuredType(val2) != null)
			{
				bool flag = EdmTypeSemantics.IsCollection(val2);
				ValidateExpandedNestedResourceInfoPropertyValue(base.JsonReader, flag, propertyName);
				oDataJsonLightReaderNestedResourceInfo = ((!flag) ? (base.ReadingResponse ? ReadExpandedResourceNestedResourceInfo(resourceState, null, propertyName, base.MessageReaderSettings) : ReadEntityReferenceLinkForSingletonNavigationLinkInRequest(resourceState, null, propertyName, isExpanded: true)) : (base.ReadingResponse ? ReadExpandedResourceSetNestedResourceInfo(resourceState, null, propertyName) : ReadEntityReferenceLinksForCollectionNavigationLinkInRequest(resourceState, null, propertyName, isExpanded: true)));
				resourceState.PropertyAndAnnotationCollector.ValidatePropertyUniquenessOnNestedResourceInfoStart(oDataJsonLightReaderNestedResourceInfo.NestedResourceInfo);
				return oDataJsonLightReaderNestedResourceInfo;
			}
			obj = ReadNonEntityValueImplementation(payloadTypeName, val2, null, null, validateNullValue: false, isTopLevelPropertyValue, insideComplexValue, propertyName);
		}
		else
		{
			obj = base.JsonReader.ReadAsUntypedOrNullValue();
		}
		AddResourceProperty(resourceState, propertyName, obj);
		return null;
	}

	protected static void ValidateExpandedNestedResourceInfoPropertyValue(IJsonReader jsonReader, bool? isCollection, string propertyName)
	{
		JsonNodeType nodeType = jsonReader.NodeType;
		if (nodeType == JsonNodeType.StartArray)
		{
			if (isCollection == false)
			{
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_CannotReadSingletonNestedResource(nodeType, propertyName));
			}
			return;
		}
		if ((nodeType == JsonNodeType.PrimitiveValue && jsonReader.Value == null) || nodeType == JsonNodeType.StartObject)
		{
			if (isCollection == true)
			{
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_CannotReadCollectionNestedResource(nodeType, propertyName));
			}
			return;
		}
		throw new ODataException(Strings.ODataJsonLightResourceDeserializer_CannotReadNestedResource(propertyName));
	}

	protected static ODataJsonLightReaderNestedResourceInfo ReadNonExpandedResourceSetNestedResourceInfo(IODataJsonLightReaderResourceState resourceState, IEdmStructuralProperty collectionProperty, IEdmStructuredType nestedResourceType, string propertyName)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = new ODataNestedResourceInfo();
		oDataNestedResourceInfo.Name = propertyName;
		oDataNestedResourceInfo.IsCollection = true;
		oDataNestedResourceInfo.IsComplex = true;
		ODataNestedResourceInfo oDataNestedResourceInfo2 = oDataNestedResourceInfo;
		ODataResourceSet oDataResourceSet = new ODataResourceSet();
		foreach (KeyValuePair<string, object> oDataPropertyAnnotation in resourceState.PropertyAndAnnotationCollector.GetODataPropertyAnnotations(oDataNestedResourceInfo2.Name))
		{
			switch (oDataPropertyAnnotation.Key)
			{
			case "odata.nextLink":
				oDataResourceSet.NextPageLink = (Uri)oDataPropertyAnnotation.Value;
				break;
			case "odata.count":
				oDataResourceSet.Count = (long?)oDataPropertyAnnotation.Value;
				break;
			case "odata.type":
				oDataResourceSet.TypeName = (string)oDataPropertyAnnotation.Value;
				break;
			default:
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_UnexpectedComplexCollectionPropertyAnnotation(oDataNestedResourceInfo2.Name, oDataPropertyAnnotation.Key));
			}
		}
		if (collectionProperty != null)
		{
			return ODataJsonLightReaderNestedResourceInfo.CreateResourceSetReaderNestedResourceInfo(oDataNestedResourceInfo2, (IEdmProperty)(object)collectionProperty, oDataResourceSet);
		}
		return ODataJsonLightReaderNestedResourceInfo.CreateResourceSetReaderNestedResourceInfo(oDataNestedResourceInfo2, nestedResourceType, oDataResourceSet);
	}

	protected static ODataJsonLightReaderNestedResourceInfo ReadNonExpandedResourceNestedResourceInfo(IODataJsonLightReaderResourceState resourceState, IEdmStructuralProperty complexProperty, IEdmStructuredType nestedResourceType, string propertyName)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = new ODataNestedResourceInfo();
		oDataNestedResourceInfo.Name = propertyName;
		oDataNestedResourceInfo.IsCollection = false;
		oDataNestedResourceInfo.IsComplex = true;
		ODataNestedResourceInfo oDataNestedResourceInfo2 = oDataNestedResourceInfo;
		if (ValidateDataPropertyTypeNameAnnotation(resourceState.PropertyAndAnnotationCollector, oDataNestedResourceInfo2.Name) != null)
		{
			throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_ComplexValueWithPropertyTypeAnnotation("odata.type"));
		}
		if (complexProperty != null)
		{
			return ODataJsonLightReaderNestedResourceInfo.CreateResourceReaderNestedResourceInfo(oDataNestedResourceInfo2, (IEdmProperty)(object)complexProperty);
		}
		return ODataJsonLightReaderNestedResourceInfo.CreateResourceReaderNestedResourceInfo(oDataNestedResourceInfo2, nestedResourceType);
	}

	protected static ODataJsonLightReaderNestedResourceInfo ReadExpandedResourceNestedResourceInfo(IODataJsonLightReaderResourceState resourceState, IEdmNavigationProperty navigationProperty, string propertyName, ODataMessageReaderSettings messageReaderSettings)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = new ODataNestedResourceInfo();
		oDataNestedResourceInfo.Name = propertyName;
		oDataNestedResourceInfo.IsCollection = false;
		ODataNestedResourceInfo oDataNestedResourceInfo2 = oDataNestedResourceInfo;
		foreach (KeyValuePair<string, object> oDataPropertyAnnotation in resourceState.PropertyAndAnnotationCollector.GetODataPropertyAnnotations(oDataNestedResourceInfo2.Name))
		{
			switch (oDataPropertyAnnotation.Key)
			{
			case "odata.navigationLink":
				oDataNestedResourceInfo2.Url = (Uri)oDataPropertyAnnotation.Value;
				continue;
			case "odata.associationLink":
				oDataNestedResourceInfo2.AssociationLinkUrl = (Uri)oDataPropertyAnnotation.Value;
				continue;
			case "odata.context":
				oDataNestedResourceInfo2.ContextUrl = (Uri)oDataPropertyAnnotation.Value;
				continue;
			}
			if (messageReaderSettings.ThrowOnUndeclaredPropertyForNonOpenType)
			{
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_UnexpectedExpandedSingletonNavigationLinkPropertyAnnotation(oDataNestedResourceInfo2.Name, oDataPropertyAnnotation.Key));
			}
		}
		return ODataJsonLightReaderNestedResourceInfo.CreateResourceReaderNestedResourceInfo(oDataNestedResourceInfo2, (IEdmProperty)(object)navigationProperty);
	}

	protected static ODataJsonLightReaderNestedResourceInfo ReadExpandedResourceSetNestedResourceInfo(IODataJsonLightReaderResourceState resourceState, IEdmNavigationProperty navigationProperty, string propertyName)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = new ODataNestedResourceInfo();
		oDataNestedResourceInfo.Name = propertyName;
		oDataNestedResourceInfo.IsCollection = true;
		ODataNestedResourceInfo oDataNestedResourceInfo2 = oDataNestedResourceInfo;
		ODataResourceSet oDataResourceSet = new ODataResourceSet();
		foreach (KeyValuePair<string, object> oDataPropertyAnnotation in resourceState.PropertyAndAnnotationCollector.GetODataPropertyAnnotations(oDataNestedResourceInfo2.Name))
		{
			switch (oDataPropertyAnnotation.Key)
			{
			case "odata.navigationLink":
				oDataNestedResourceInfo2.Url = (Uri)oDataPropertyAnnotation.Value;
				break;
			case "odata.associationLink":
				oDataNestedResourceInfo2.AssociationLinkUrl = (Uri)oDataPropertyAnnotation.Value;
				break;
			case "odata.nextLink":
				oDataResourceSet.NextPageLink = (Uri)oDataPropertyAnnotation.Value;
				break;
			case "odata.count":
				oDataResourceSet.Count = (long?)oDataPropertyAnnotation.Value;
				break;
			case "odata.context":
				oDataNestedResourceInfo2.ContextUrl = (Uri)oDataPropertyAnnotation.Value;
				break;
			case "odata.type":
				oDataResourceSet.TypeName = (string)oDataPropertyAnnotation.Value;
				break;
			default:
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_UnexpectedExpandedCollectionNavigationLinkPropertyAnnotation(oDataNestedResourceInfo2.Name, oDataPropertyAnnotation.Key));
			}
		}
		return ODataJsonLightReaderNestedResourceInfo.CreateResourceSetReaderNestedResourceInfo(oDataNestedResourceInfo2, (IEdmProperty)(object)navigationProperty, oDataResourceSet);
	}

	protected static ODataJsonLightReaderNestedResourceInfo ReadEntityReferenceLinkForSingletonNavigationLinkInRequest(IODataJsonLightReaderResourceState resourceState, IEdmNavigationProperty navigationProperty, string propertyName, bool isExpanded)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = new ODataNestedResourceInfo();
		oDataNestedResourceInfo.Name = propertyName;
		oDataNestedResourceInfo.IsCollection = false;
		ODataNestedResourceInfo oDataNestedResourceInfo2 = oDataNestedResourceInfo;
		ODataEntityReferenceLink entityReferenceLink = null;
		foreach (KeyValuePair<string, object> oDataPropertyAnnotation in resourceState.PropertyAndAnnotationCollector.GetODataPropertyAnnotations(oDataNestedResourceInfo2.Name))
		{
			string key;
			if ((key = oDataPropertyAnnotation.Key) != null && key == "odata.bind")
			{
				if (oDataPropertyAnnotation.Value is LinkedList<ODataEntityReferenceLink>)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_ArrayValueForSingletonBindPropertyAnnotation(oDataNestedResourceInfo2.Name, "odata.bind"));
				}
				if (isExpanded)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_SingletonNavigationPropertyWithBindingAndValue(oDataNestedResourceInfo2.Name, "odata.bind"));
				}
				entityReferenceLink = (ODataEntityReferenceLink)oDataPropertyAnnotation.Value;
				continue;
			}
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_UnexpectedNavigationLinkInRequestPropertyAnnotation(oDataNestedResourceInfo2.Name, oDataPropertyAnnotation.Key, "odata.bind"));
		}
		return ODataJsonLightReaderNestedResourceInfo.CreateSingletonEntityReferenceLinkInfo(oDataNestedResourceInfo2, navigationProperty, entityReferenceLink, isExpanded);
	}

	protected static ODataJsonLightReaderNestedResourceInfo ReadEntityReferenceLinksForCollectionNavigationLinkInRequest(IODataJsonLightReaderResourceState resourceState, IEdmNavigationProperty navigationProperty, string propertyName, bool isExpanded)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = new ODataNestedResourceInfo();
		oDataNestedResourceInfo.Name = propertyName;
		oDataNestedResourceInfo.IsCollection = true;
		ODataNestedResourceInfo oDataNestedResourceInfo2 = oDataNestedResourceInfo;
		LinkedList<ODataEntityReferenceLink> entityReferenceLinks = null;
		foreach (KeyValuePair<string, object> oDataPropertyAnnotation in resourceState.PropertyAndAnnotationCollector.GetODataPropertyAnnotations(oDataNestedResourceInfo2.Name))
		{
			string key;
			if ((key = oDataPropertyAnnotation.Key) != null && key == "odata.bind")
			{
				if (oDataPropertyAnnotation.Value is ODataEntityReferenceLink)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_StringValueForCollectionBindPropertyAnnotation(oDataNestedResourceInfo2.Name, "odata.bind"));
				}
				entityReferenceLinks = (LinkedList<ODataEntityReferenceLink>)oDataPropertyAnnotation.Value;
				continue;
			}
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_UnexpectedNavigationLinkInRequestPropertyAnnotation(oDataNestedResourceInfo2.Name, oDataPropertyAnnotation.Key, "odata.bind"));
		}
		return ODataJsonLightReaderNestedResourceInfo.CreateCollectionEntityReferenceLinksInfo(oDataNestedResourceInfo2, navigationProperty, entityReferenceLinks, isExpanded);
	}

	protected static string ValidateDataPropertyTypeNameAnnotation(PropertyAndAnnotationCollector propertyAndAnnotationCollector, string propertyName)
	{
		string result = null;
		foreach (KeyValuePair<string, object> oDataPropertyAnnotation in propertyAndAnnotationCollector.GetODataPropertyAnnotations(propertyName))
		{
			if (string.CompareOrdinal(oDataPropertyAnnotation.Key, "odata.type") == 0)
			{
				result = (string)oDataPropertyAnnotation.Value;
			}
		}
		return result;
	}

	protected static ODataProperty AddResourceProperty(IODataJsonLightReaderResourceState resourceState, string propertyName, object propertyValue)
	{
		ODataProperty oDataProperty = new ODataProperty();
		oDataProperty.Name = propertyName;
		oDataProperty.Value = propertyValue;
		ODataProperty oDataProperty2 = oDataProperty;
		if (propertyValue != null && propertyValue is ODataUntypedValue)
		{
			AttachODataAnnotations(resourceState, propertyName, oDataProperty2);
		}
		foreach (KeyValuePair<string, object> customPropertyAnnotation in resourceState.PropertyAndAnnotationCollector.GetCustomPropertyAnnotations(propertyName))
		{
			if (customPropertyAnnotation.Value != null)
			{
				oDataProperty2.InstanceAnnotations.Add(new ODataInstanceAnnotation(customPropertyAnnotation.Key, customPropertyAnnotation.Value.ToODataValue()));
			}
		}
		resourceState.PropertyAndAnnotationCollector.CheckForDuplicatePropertyNames(oDataProperty2);
		ODataResource resource = resourceState.Resource;
		resource.Properties = resource.Properties.ConcatToReadOnlyEnumerable("Properties", oDataProperty2);
		return oDataProperty2;
	}

	protected static void AttachODataAnnotations(IODataJsonLightReaderResourceState resourceState, string propertyName, ODataProperty property)
	{
		foreach (KeyValuePair<string, object> item in (propertyName.Length == 0) ? resourceState.PropertyAndAnnotationCollector.GetODataScopeAnnotation() : resourceState.PropertyAndAnnotationCollector.GetODataPropertyAnnotations(propertyName))
		{
			Uri uri;
			ODataValue annotationValue = (((uri = item.Value as Uri) != null) ? new ODataPrimitiveValue(uri.OriginalString) : item.Value.ToODataValue());
			property.InstanceAnnotations.Add(new ODataInstanceAnnotation(item.Key, annotationValue, isCustomAnnotation: true));
		}
	}

	protected bool TryReadODataTypeAnnotationValue(string annotationName, out string value)
	{
		if (string.CompareOrdinal(annotationName, "odata.type") == 0)
		{
			value = ReadODataTypeAnnotationValue();
			return true;
		}
		value = null;
		return false;
	}

	protected string ReadODataTypeAnnotationValue()
	{
		string text = ReaderUtils.AddEdmPrefixOfTypeName(ReaderUtils.RemovePrefixOfTypeName(base.JsonReader.ReadStringValue()));
		if (text == null)
		{
			throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTypeName(text));
		}
		return text;
	}

	protected object ReadTypePropertyAnnotationValue(string propertyAnnotationName)
	{
		if (TryReadODataTypeAnnotationValue(propertyAnnotationName, out var value))
		{
			return value;
		}
		throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyAnnotationName));
	}

	protected EdmTypeKind GetNonEntityValueKind()
	{
		return (EdmTypeKind)(base.JsonReader.NodeType switch
		{
			JsonNodeType.PrimitiveValue => 1, 
			JsonNodeType.StartArray => 4, 
			_ => 3, 
		});
	}

	private bool TryReadODataTypeAnnotation(out string payloadTypeName)
	{
		payloadTypeName = null;
		bool result = false;
		string propertyName = base.JsonReader.GetPropertyName();
		if (string.CompareOrdinal(propertyName, '@' + "odata.type") == 0 || CompareSimplifiedODataAnnotation("@type", propertyName))
		{
			base.JsonReader.ReadNext();
			payloadTypeName = ReadODataTypeAnnotationValue();
			result = true;
		}
		return result;
	}

	private ODataProperty ReadTopLevelPropertyImplementation(IEdmTypeReference expectedPropertyTypeReference, PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		expectedPropertyTypeReference = UpdateExpectedTypeBasedOnContextUri(expectedPropertyTypeReference);
		object propertyValue = missingPropertyValue;
		Collection<ODataInstanceAnnotation> customInstanceAnnotations = new Collection<ODataInstanceAnnotation>();
		string payloadTypeName = null;
		if (ReadingComplexProperty(propertyAndAnnotationCollector, expectedPropertyTypeReference, out payloadTypeName))
		{
			propertyValue = ReadNonEntityValue(payloadTypeName, expectedPropertyTypeReference, propertyAndAnnotationCollector, null, validateNullValue: true, isTopLevelPropertyValue: true, insideComplexValue: true, null);
		}
		else
		{
			bool isReordering = base.JsonReader is ReorderingJsonReader;
			Func<string, object> readPropertyAnnotationValue = delegate(string annotationName)
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedODataPropertyAnnotation(annotationName));
			};
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				ProcessProperty(propertyAndAnnotationCollector, readPropertyAnnotationValue, delegate(PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case PropertyParsingResult.ODataInstanceAnnotation:
						if (string.CompareOrdinal("odata.type", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyName));
						}
						if (isReordering)
						{
							base.JsonReader.SkipValue();
						}
						else
						{
							if (!object.ReferenceEquals(missingPropertyValue, propertyValue))
							{
								throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TypePropertyAfterValueProperty("odata.type", "value"));
							}
							payloadTypeName = ReadODataTypeAnnotationValue();
						}
						break;
					case PropertyParsingResult.CustomInstanceAnnotation:
					{
						ODataAnnotationNames.ValidateIsCustomAnnotationName(propertyName);
						object objectToConvert = ReadCustomInstanceAnnotationValue(propertyAndAnnotationCollector, propertyName);
						customInstanceAnnotations.Add(new ODataInstanceAnnotation(propertyName, objectToConvert.ToODataValue()));
						break;
					}
					case PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyAnnotationWithoutProperty(propertyName));
					case PropertyParsingResult.PropertyWithValue:
						if (string.CompareOrdinal("value", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyName(propertyName, "value"));
						}
						propertyValue = ReadNonEntityValue(payloadTypeName, expectedPropertyTypeReference, null, null, validateNullValue: true, isTopLevelPropertyValue: true, insideComplexValue: false, propertyName);
						break;
					case PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					case PropertyParsingResult.EndOfObject:
						break;
					}
				});
			}
			if (object.ReferenceEquals(missingPropertyValue, propertyValue))
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyPayload);
			}
		}
		ODataProperty oDataProperty = new ODataProperty();
		oDataProperty.Name = null;
		oDataProperty.Value = propertyValue;
		oDataProperty.InstanceAnnotations = customInstanceAnnotations;
		ODataProperty result = oDataProperty;
		base.JsonReader.Read();
		return result;
	}

	private IEdmTypeReference UpdateExpectedTypeBasedOnContextUri(IEdmTypeReference expectedPropertyTypeReference)
	{
		if (base.ContextUriParseResult == null || base.ContextUriParseResult.EdmType == null)
		{
			return expectedPropertyTypeReference;
		}
		IEdmType edmType = base.ContextUriParseResult.EdmType;
		if (expectedPropertyTypeReference != null && !expectedPropertyTypeReference.Definition.IsAssignableFrom(edmType))
		{
			throw new ODataException(Strings.ReaderValidationUtils_TypeInContextUriDoesNotMatchExpectedType(UriUtils.UriToString(base.ContextUriParseResult.ContextUri), ExtensionMethods.FullTypeName(edmType), ExtensionMethods.FullName(expectedPropertyTypeReference)));
		}
		bool nullable = true;
		if (expectedPropertyTypeReference != null)
		{
			nullable = expectedPropertyTypeReference.IsNullable;
		}
		return edmType.ToTypeReference(nullable);
	}

	private ODataCollectionValue ReadCollectionValue(IEdmCollectionTypeReference collectionValueTypeReference, string payloadTypeName, ODataTypeAnnotation typeAnnotation)
	{
		IncreaseRecursionDepth();
		base.JsonReader.ReadStartArray();
		ODataCollectionValue oDataCollectionValue = new ODataCollectionValue();
		oDataCollectionValue.TypeName = ((collectionValueTypeReference != null) ? ExtensionMethods.FullName((IEdmTypeReference)(object)collectionValueTypeReference) : payloadTypeName);
		if (typeAnnotation != null)
		{
			oDataCollectionValue.TypeAnnotation = typeAnnotation;
		}
		List<object> list = new List<object>();
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		IEdmTypeReference val = null;
		if (collectionValueTypeReference != null)
		{
			val = ExtensionMethods.CollectionDefinition(collectionValueTypeReference).ElementType;
		}
		CollectionWithoutExpectedTypeValidator collectionValidator = null;
		while (base.JsonReader.NodeType != JsonNodeType.EndArray)
		{
			object item = ReadNonEntityValueImplementation(null, val, propertyAndAnnotationCollector, collectionValidator, validateNullValue: true, isTopLevelPropertyValue: false, insideComplexValue: false, null);
			ValidationUtils.ValidateCollectionItem(item, val.IsNullable());
			list.Add(item);
		}
		base.JsonReader.ReadEndArray();
		oDataCollectionValue.Items = new ReadOnlyEnumerable<object>(list);
		DecreaseRecursionDepth();
		return oDataCollectionValue;
	}

	private object ReadTypeDefinitionValue(bool insideJsonObjectValue, IEdmTypeDefinitionReference expectedValueTypeReference, bool validateNullValue, string propertyName)
	{
		object obj = ReadPrimitiveValue(insideJsonObjectValue, EdmTypeSemantics.AsPrimitive((IEdmTypeReference)(object)expectedValueTypeReference), validateNullValue, propertyName);
		try
		{
			return ExtensionMethods.GetPrimitiveValueConverter(base.Model, (IEdmTypeReference)(object)expectedValueTypeReference).ConvertFromUnderlyingType(obj);
		}
		catch (OverflowException)
		{
			throw new ODataException(Strings.EdmLibraryExtensions_ValueOverflowForUnderlyingType(obj, ExtensionMethods.FullName((IEdmTypeReference)(object)expectedValueTypeReference)));
		}
	}

	private object ReadPrimitiveValue(bool insideJsonObjectValue, IEdmPrimitiveTypeReference expectedValueTypeReference, bool validateNullValue, string propertyName)
	{
		object obj;
		if (expectedValueTypeReference != null && EdmTypeSemantics.IsSpatial((IEdmTypeReference)(object)expectedValueTypeReference))
		{
			obj = ODataJsonReaderCoreUtils.ReadSpatialValue(base.JsonReader, insideJsonObjectValue, base.JsonLightInputContext, expectedValueTypeReference, validateNullValue, recursionDepth, propertyName);
		}
		else
		{
			if (insideJsonObjectValue)
			{
				throw new ODataException(Strings.JsonReaderExtensions_UnexpectedNodeDetectedWithPropertyName(JsonNodeType.PrimitiveValue, JsonNodeType.StartObject, propertyName));
			}
			obj = base.JsonReader.ReadPrimitiveValue();
			if (expectedValueTypeReference != null)
			{
				if ((EdmTypeSemantics.IsDecimal((IEdmTypeReference)(object)expectedValueTypeReference) || EdmTypeSemantics.IsInt64((IEdmTypeReference)(object)expectedValueTypeReference)) && obj != null && ((obj is string) ^ base.JsonReader.IsIeee754Compatible))
				{
					throw new ODataException(Strings.ODataJsonReaderUtils_ConflictBetweenInputFormatAndParameter(ExtensionMethods.FullName((IEdmTypeReference)(object)expectedValueTypeReference)));
				}
				obj = ODataJsonLightReaderUtils.ConvertValue(obj, expectedValueTypeReference, base.MessageReaderSettings, validateNullValue, propertyName, base.JsonLightInputContext.PayloadValueConverter);
			}
			else if (obj is decimal)
			{
				return Convert.ToDouble((decimal)obj);
			}
		}
		return obj;
	}

	private object ReadEnumValue(bool insideJsonObjectValue, IEdmEnumTypeReference expectedValueTypeReference, bool validateNullValue, string propertyName)
	{
		if (insideJsonObjectValue)
		{
			throw new ODataException(Strings.JsonReaderExtensions_UnexpectedNodeDetectedWithPropertyName(JsonNodeType.PrimitiveValue, JsonNodeType.StartObject, propertyName));
		}
		string value = base.JsonReader.ReadStringValue();
		return new ODataEnumValue(value, ExtensionMethods.FullName((IEdmTypeReference)(object)expectedValueTypeReference));
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "No easy way to refactor.")]
	private object ReadNonEntityValueImplementation(string payloadTypeName, IEdmTypeReference expectedTypeReference, PropertyAndAnnotationCollector propertyAndAnnotationCollector, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, bool isTopLevelPropertyValue, bool insideComplexValue, string propertyName, bool? isDynamicProperty = null)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected I4, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		bool flag = base.JsonReader.NodeType == JsonNodeType.StartObject;
		bool flag2 = false;
		if (flag || insideComplexValue)
		{
			if (propertyAndAnnotationCollector == null)
			{
				propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
			}
			else
			{
				propertyAndAnnotationCollector.Reset();
			}
			if (!insideComplexValue)
			{
				flag2 = TryReadPayloadTypeFromObject(propertyAndAnnotationCollector, insideComplexValue, out var payloadTypeName2);
				if (flag2)
				{
					payloadTypeName = payloadTypeName2;
				}
			}
		}
		EdmTypeKind targetTypeKind;
		ODataTypeAnnotation typeAnnotation;
		IEdmTypeReference val = ReaderValidator.ResolvePayloadTypeNameAndComputeTargetType((EdmTypeKind)0, null, null, expectedTypeReference, payloadTypeName, base.Model, GetNonEntityValueKind, out targetTypeKind, out typeAnnotation);
		object obj;
		if (ODataJsonReaderCoreUtils.TryReadNullValue(base.JsonReader, base.JsonLightInputContext, val, validateNullValue, propertyName, isDynamicProperty))
		{
			if (validateNullValue && val != null && !val.IsNullable && ((int)targetTypeKind != 4 || isDynamicProperty != true))
			{
				throw new ODataException(Strings.ReaderValidationUtils_NullNamedValueForNonNullableType(propertyName, ExtensionMethods.FullName(val)));
			}
			obj = null;
		}
		else
		{
			EdmTypeKind val2 = targetTypeKind;
			switch (val2 - 1)
			{
			case 0:
			{
				IEdmPrimitiveTypeReference expectedValueTypeReference2 = ((val == null) ? null : EdmTypeSemantics.AsPrimitive(val));
				if (flag2)
				{
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_ODataTypeAnnotationInPrimitiveValue("odata.type"));
				}
				obj = ReadPrimitiveValue(flag, expectedValueTypeReference2, validateNullValue, propertyName);
				break;
			}
			case 5:
			{
				IEdmEnumTypeReference expectedValueTypeReference = ((val == null) ? null : EdmTypeSemantics.AsEnum(val));
				obj = ReadEnumValue(flag, expectedValueTypeReference, validateNullValue, propertyName);
				break;
			}
			case 3:
			{
				IEdmCollectionTypeReference collectionValueTypeReference = ValidationUtils.ValidateCollectionType(val);
				if (flag)
				{
					throw new ODataException(Strings.JsonReaderExtensions_UnexpectedNodeDetectedWithPropertyName(JsonNodeType.StartArray, JsonNodeType.StartObject, propertyName));
				}
				obj = ReadCollectionValue(collectionValueTypeReference, payloadTypeName, typeAnnotation);
				break;
			}
			case 6:
				obj = ReadTypeDefinitionValue(flag, EdmTypeSemantics.AsTypeDefinition(expectedTypeReference), validateNullValue, propertyName);
				break;
			case 7:
				obj = base.JsonReader.ReadAsUntypedOrNullValue();
				break;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightPropertyAndValueDeserializer_ReadPropertyValue));
			}
			if (collectionValidator != null)
			{
				string payloadTypeName3 = ODataJsonLightReaderUtils.GetPayloadTypeName(obj);
				collectionValidator.ValidateCollectionItem(payloadTypeName3, targetTypeKind);
			}
		}
		return obj;
	}

	private bool TryReadPayloadTypeFromObject(PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool insideComplexValue, out string payloadTypeName)
	{
		bool flag = false;
		payloadTypeName = null;
		if (!insideComplexValue)
		{
			base.JsonReader.ReadStartObject();
		}
		if (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			flag = TryReadODataTypeAnnotation(out payloadTypeName);
			if (flag)
			{
				propertyAndAnnotationCollector.MarkPropertyAsProcessed("odata.type");
			}
		}
		return flag;
	}

	private bool ReadingComplexProperty(PropertyAndAnnotationCollector propertyAndAnnotationCollector, IEdmTypeReference expectedPropertyTypeReference, out string payloadTypeName)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		payloadTypeName = null;
		bool result = false;
		if (expectedPropertyTypeReference != null)
		{
			result = EdmTypeSemantics.IsComplex(expectedPropertyTypeReference);
		}
		if (base.JsonReader.NodeType == JsonNodeType.Property && TryReadODataTypeAnnotation(out payloadTypeName))
		{
			propertyAndAnnotationCollector.MarkPropertyAsProcessed("odata.type");
			IEdmType expectedType = null;
			if (expectedPropertyTypeReference != null)
			{
				expectedType = expectedPropertyTypeReference.Definition;
			}
			EdmTypeKind typeKind = (EdmTypeKind)0;
			IEdmType val = MetadataUtils.ResolveTypeNameForRead(base.Model, expectedType, payloadTypeName, base.MessageReaderSettings.ClientCustomTypeResolver, out typeKind);
			if (val != null)
			{
				result = val.IsODataComplexTypeKind();
			}
		}
		return result;
	}

	private void IncreaseRecursionDepth()
	{
		ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
	}

	private void DecreaseRecursionDepth()
	{
		recursionDepth--;
	}

	[Conditional("DEBUG")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "The this is needed in DEBUG build.")]
	private void AssertRecursionDepthIsZero()
	{
	}
}
