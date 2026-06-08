using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "Need to keep the logic together for better readability.")]
internal sealed class ODataJsonLightResourceDeserializer : ODataJsonLightPropertyAndValueDeserializer
{
	private sealed class OperationsDeserializerContext : IODataJsonOperationsDeserializerContext
	{
		private ODataResource resource;

		private ODataJsonLightResourceDeserializer jsonLightResourceDeserializer;

		public IJsonReader JsonReader => jsonLightResourceDeserializer.JsonReader;

		public OperationsDeserializerContext(ODataResource resource, ODataJsonLightResourceDeserializer jsonLightResourceDeserializer)
		{
			this.resource = resource;
			this.jsonLightResourceDeserializer = jsonLightResourceDeserializer;
		}

		public Uri ProcessUriFromPayload(string uriFromPayload)
		{
			return jsonLightResourceDeserializer.ProcessUriFromPayload(uriFromPayload);
		}

		public void AddActionToResource(ODataAction action)
		{
			resource.AddAction(action);
		}

		public void AddFunctionToResource(ODataFunction function)
		{
			resource.AddFunction(function);
		}
	}

	internal ODataJsonLightResourceDeserializer(ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
	}

	internal void ReadResourceSetContentStart()
	{
		if (base.JsonReader.NodeType != JsonNodeType.StartArray)
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_CannotReadResourceSetContentStart(base.JsonReader.NodeType));
		}
		base.JsonReader.ReadStartArray();
		if (base.JsonReader.NodeType != JsonNodeType.EndArray && base.JsonReader.NodeType != JsonNodeType.StartObject && (base.JsonReader.NodeType != JsonNodeType.PrimitiveValue || base.JsonReader.Value != null))
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_InvalidNodeTypeForItemsInResourceSet(base.JsonReader.NodeType));
		}
	}

	internal void ReadResourceSetContentEnd()
	{
		base.JsonReader.ReadEndArray();
	}

	internal void ReadResourceTypeName(IODataJsonLightReaderResourceState resourceState)
	{
		if (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			string propertyName = base.JsonReader.GetPropertyName();
			if (string.CompareOrdinal('@' + "odata.type", propertyName) == 0 || CompareSimplifiedODataAnnotation("@type", propertyName))
			{
				base.JsonReader.Read();
				resourceState.Resource.TypeName = ReadODataTypeAnnotationValue();
			}
		}
	}

	internal ODataJsonLightReaderNestedResourceInfo ReadResourceContent(IODataJsonLightReaderResourceState resourceState)
	{
		ODataJsonLightReaderNestedResourceInfo readerNestedResourceInfo = null;
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			base.ReadPropertyCustomAnnotationValue = base.ReadCustomInstanceAnnotationValue;
			ProcessProperty(resourceState.PropertyAndAnnotationCollector, ReadEntryPropertyAnnotationValue, delegate(PropertyParsingResult propertyParsingResult, string propertyName)
			{
				switch (propertyParsingResult)
				{
				case PropertyParsingResult.ODataInstanceAnnotation:
				case PropertyParsingResult.CustomInstanceAnnotation:
				{
					object annotationValue = ReadODataOrCustomInstanceAnnotationValue(resourceState, propertyParsingResult, propertyName);
					ApplyEntryInstanceAnnotation(resourceState, propertyName, annotationValue);
					break;
				}
				case PropertyParsingResult.PropertyWithoutValue:
					resourceState.AnyPropertyFound = true;
					readerNestedResourceInfo = ReadPropertyWithoutValue(resourceState, propertyName);
					break;
				case PropertyParsingResult.PropertyWithValue:
					resourceState.AnyPropertyFound = true;
					readerNestedResourceInfo = ReadPropertyWithValue(resourceState, propertyName);
					break;
				case PropertyParsingResult.MetadataReferenceProperty:
					ReadMetadataReferencePropertyValue(resourceState, propertyName);
					break;
				case PropertyParsingResult.EndOfObject:
					break;
				}
			});
			if (readerNestedResourceInfo != null)
			{
				break;
			}
		}
		return readerNestedResourceInfo;
	}

	internal object ReadODataOrCustomInstanceAnnotationValue(IODataJsonLightReaderResourceState resourceState, PropertyParsingResult propertyParsingResult, string annotationName)
	{
		object obj = ReadEntryInstanceAnnotation(annotationName, resourceState.AnyPropertyFound, typeAnnotationFound: true, resourceState.PropertyAndAnnotationCollector);
		if (propertyParsingResult == PropertyParsingResult.ODataInstanceAnnotation)
		{
			resourceState.PropertyAndAnnotationCollector.AddODataScopeAnnotation(annotationName, obj);
		}
		else
		{
			resourceState.PropertyAndAnnotationCollector.AddCustomScopeAnnotation(annotationName, obj);
		}
		return obj;
	}

	internal void ValidateMediaEntity(IODataJsonLightReaderResourceState resourceState)
	{
		ODataResource resource = resourceState.Resource;
		if (resource == null)
		{
			return;
		}
		IEdmStructuredType resourceType = resourceState.ResourceType;
		IEdmEntityType val = (IEdmEntityType)(object)((resourceType is IEdmEntityType) ? resourceType : null);
		if (val != null)
		{
			if (!base.ReadingResponse && val.HasStream && resource.MediaResource == null)
			{
				ODataStreamReferenceValue instance = resource.MediaResource;
				ODataJsonLightReaderUtils.EnsureInstance(ref instance);
				SetEntryMediaResource(resourceState, instance);
			}
			ReaderValidator.ValidateMediaResource(resource, val);
		}
	}

	internal void ReadTopLevelResourceSetAnnotations(ODataResourceSetBase resourceSet, PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool forResourceSetStart, bool readAllResourceSetProperties)
	{
		bool buffering = false;
		try
		{
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				bool foundValueProperty = false;
				if (!forResourceSetStart && readAllResourceSetProperties)
				{
					propertyAndAnnotationCollector = new PropertyAndAnnotationCollector(throwOnDuplicateProperty: false);
				}
				ProcessProperty(propertyAndAnnotationCollector, base.ReadTypePropertyAnnotationValue, delegate(PropertyParsingResult propertyParseResult, string propertyName)
				{
					switch (propertyParseResult)
					{
					case PropertyParsingResult.ODataInstanceAnnotation:
					case PropertyParsingResult.CustomInstanceAnnotation:
						ReadODataOrCustomInstanceAnnotationValue(resourceSet, propertyAndAnnotationCollector, forResourceSetStart, readAllResourceSetProperties, propertyParseResult, propertyName);
						break;
					case PropertyParsingResult.PropertyWithValue:
						if (string.CompareOrdinal("value", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightResourceDeserializer_InvalidPropertyInTopLevelResourceSet(propertyName, "value"));
						}
						if (readAllResourceSetProperties)
						{
							base.JsonReader.StartBuffering();
							buffering = true;
							base.JsonReader.SkipValue();
						}
						else
						{
							foundValueProperty = true;
						}
						break;
					case PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightResourceDeserializer_InvalidPropertyAnnotationInTopLevelResourceSet(propertyName));
					case PropertyParsingResult.MetadataReferenceProperty:
						if (!(resourceSet is ODataResourceSet))
						{
							throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
						}
						ReadMetadataReferencePropertyValue((ODataResourceSet)resourceSet, propertyName);
						break;
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightResourceDeserializer_ReadTopLevelResourceSetAnnotations));
					case PropertyParsingResult.EndOfObject:
						break;
					}
				});
				if (foundValueProperty)
				{
					return;
				}
			}
		}
		finally
		{
			if (buffering)
			{
				base.JsonReader.StopBuffering();
			}
		}
		if (forResourceSetStart && !readAllResourceSetProperties)
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_ExpectedResourceSetPropertyNotFound("value"));
		}
	}

	internal void ReadODataOrCustomInstanceAnnotationValue(ODataResourceSetBase resourceSet, PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool forResourceSetStart, bool readAllResourceSetProperties, PropertyParsingResult propertyParseResult, string annotationName)
	{
		if (propertyParseResult == PropertyParsingResult.ODataInstanceAnnotation)
		{
			propertyAndAnnotationCollector.AddODataScopeAnnotation(annotationName, base.JsonReader.Value);
		}
		if (forResourceSetStart || !readAllResourceSetProperties)
		{
			ReadAndApplyResourceSetInstanceAnnotationValue(annotationName, resourceSet, propertyAndAnnotationCollector);
		}
		else
		{
			base.JsonReader.SkipValue();
		}
	}

	internal object ReadEntryPropertyAnnotationValue(string propertyAnnotationName)
	{
		if (TryReadODataTypeAnnotationValue(propertyAnnotationName, out var value))
		{
			return value;
		}
		switch (propertyAnnotationName)
		{
		case "odata.navigationLink":
		case "odata.associationLink":
		case "odata.nextLink":
		case "odata.mediaEditLink":
		case "odata.mediaReadLink":
		case "odata.context":
			return ReadAndValidateAnnotationStringValueAsUri(propertyAnnotationName);
		case "odata.count":
			return ReadAndValidateAnnotationAsLongForIeee754Compatible(propertyAnnotationName);
		case "odata.mediaEtag":
		case "odata.mediaContentType":
			return ReadAndValidateAnnotationStringValue(propertyAnnotationName);
		case "odata.bind":
		{
			if (base.JsonReader.NodeType != JsonNodeType.StartArray)
			{
				ODataEntityReferenceLink oDataEntityReferenceLink = new ODataEntityReferenceLink();
				oDataEntityReferenceLink.Url = ReadAndValidateAnnotationStringValueAsUri("odata.bind");
				return oDataEntityReferenceLink;
			}
			LinkedList<ODataEntityReferenceLink> linkedList = new LinkedList<ODataEntityReferenceLink>();
			base.JsonReader.Read();
			while (base.JsonReader.NodeType != JsonNodeType.EndArray)
			{
				linkedList.AddLast(new ODataEntityReferenceLink
				{
					Url = ReadAndValidateAnnotationStringValueAsUri("odata.bind")
				});
			}
			base.JsonReader.Read();
			if (linkedList.Count == 0)
			{
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_EmptyBindArray("odata.bind"));
			}
			return linkedList;
		}
		default:
			throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyAnnotationName));
		}
	}

	internal object ReadEntryInstanceAnnotation(string annotationName, bool anyPropertyFound, bool typeAnnotationFound, PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		switch (annotationName)
		{
		case "odata.type":
			if (!typeAnnotationFound)
			{
				return ReadODataTypeAnnotationValue();
			}
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_ResourceTypeAnnotationNotFirst);
		case "odata.id":
			if (anyPropertyFound)
			{
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_ResourceInstanceAnnotationPrecededByProperty(annotationName));
			}
			return ReadAnnotationStringValueAsUri(annotationName);
		case "odata.etag":
			if (anyPropertyFound)
			{
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_ResourceInstanceAnnotationPrecededByProperty(annotationName));
			}
			return ReadAndValidateAnnotationStringValue(annotationName);
		case "odata.editLink":
		case "odata.readLink":
		case "odata.mediaEditLink":
		case "odata.mediaReadLink":
			return ReadAndValidateAnnotationStringValueAsUri(annotationName);
		case "odata.mediaContentType":
		case "odata.mediaEtag":
			return ReadAndValidateAnnotationStringValue(annotationName);
		default:
			ODataAnnotationNames.ValidateIsCustomAnnotationName(annotationName);
			return ReadCustomInstanceAnnotationValue(propertyAndAnnotationCollector, annotationName);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "The casts aren't actually being done multiple times, since they occur in different cases of the switch statement.")]
	internal void ApplyEntryInstanceAnnotation(IODataJsonLightReaderResourceState resourceState, string annotationName, object annotationValue)
	{
		ODataResource resource = resourceState.Resource;
		ODataStreamReferenceValue instance = resource.MediaResource;
		switch (annotationName)
		{
		case "odata.type":
			resource.TypeName = ReaderUtils.AddEdmPrefixOfTypeName(ReaderUtils.RemovePrefixOfTypeName((string)annotationValue));
			break;
		case "odata.id":
			if (annotationValue == null)
			{
				resource.IsTransient = true;
			}
			else
			{
				resource.Id = (Uri)annotationValue;
			}
			break;
		case "odata.etag":
			resource.ETag = (string)annotationValue;
			break;
		case "odata.editLink":
			resource.EditLink = (Uri)annotationValue;
			break;
		case "odata.readLink":
			resource.ReadLink = (Uri)annotationValue;
			break;
		case "odata.mediaEditLink":
			ODataJsonLightReaderUtils.EnsureInstance(ref instance);
			instance.EditLink = (Uri)annotationValue;
			break;
		case "odata.mediaReadLink":
			ODataJsonLightReaderUtils.EnsureInstance(ref instance);
			instance.ReadLink = (Uri)annotationValue;
			break;
		case "odata.mediaContentType":
			ODataJsonLightReaderUtils.EnsureInstance(ref instance);
			instance.ContentType = (string)annotationValue;
			break;
		case "odata.mediaEtag":
			ODataJsonLightReaderUtils.EnsureInstance(ref instance);
			instance.ETag = (string)annotationValue;
			break;
		default:
			ODataAnnotationNames.ValidateIsCustomAnnotationName(annotationName);
			resource.InstanceAnnotations.Add(new ODataInstanceAnnotation(annotationName, annotationValue.ToODataValue()));
			break;
		}
		if (instance != null && resource.MediaResource == null)
		{
			SetEntryMediaResource(resourceState, instance);
		}
	}

	internal void ReadAndApplyResourceSetInstanceAnnotationValue(string annotationName, ODataResourceSetBase resourceSet, PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		switch (annotationName)
		{
		case "odata.count":
			resourceSet.Count = ReadAndValidateAnnotationAsLongForIeee754Compatible("odata.count");
			return;
		case "odata.nextLink":
			resourceSet.NextPageLink = ReadAndValidateAnnotationStringValueAsUri("odata.nextLink");
			return;
		case "odata.deltaLink":
			resourceSet.DeltaLink = ReadAndValidateAnnotationStringValueAsUri("odata.deltaLink");
			return;
		case "odata.type":
			ReadAndValidateAnnotationStringValue("odata.type");
			return;
		}
		ODataAnnotationNames.ValidateIsCustomAnnotationName(annotationName);
		object objectToConvert = ReadCustomInstanceAnnotationValue(propertyAndAnnotationCollector, annotationName);
		resourceSet.InstanceAnnotations.Add(new ODataInstanceAnnotation(annotationName, objectToConvert.ToODataValue()));
	}

	internal ODataJsonLightReaderNestedResourceInfo ReadPropertyWithoutValue(IODataJsonLightReaderResourceState resourceState, string propertyName)
	{
		ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = null;
		IEdmStructuredType resourceType = resourceState.ResourceType;
		IEdmProperty val = ReaderValidator.ValidatePropertyDefined(propertyName, resourceType);
		if (val != null && !EdmTypeSemantics.IsUntyped(val.Type))
		{
			IEdmNavigationProperty val2 = (IEdmNavigationProperty)(object)((val is IEdmNavigationProperty) ? val : null);
			if (val2 != null)
			{
				if (base.ReadingResponse)
				{
					oDataJsonLightReaderNestedResourceInfo = ReadDeferredNestedResourceInfo(resourceState, propertyName, val2);
				}
				else
				{
					oDataJsonLightReaderNestedResourceInfo = (EdmTypeSemantics.IsCollection(((IEdmProperty)val2).Type) ? ODataJsonLightPropertyAndValueDeserializer.ReadEntityReferenceLinksForCollectionNavigationLinkInRequest(resourceState, val2, propertyName, isExpanded: false) : ODataJsonLightPropertyAndValueDeserializer.ReadEntityReferenceLinkForSingletonNavigationLinkInRequest(resourceState, val2, propertyName, isExpanded: false));
					if (!oDataJsonLightReaderNestedResourceInfo.HasEntityReferenceLink)
					{
						throw new ODataException(Strings.ODataJsonLightResourceDeserializer_NavigationPropertyWithoutValueAndEntityReferenceLink(propertyName, "odata.bind"));
					}
				}
				resourceState.PropertyAndAnnotationCollector.ValidatePropertyUniquenessOnNestedResourceInfoStart(oDataJsonLightReaderNestedResourceInfo.NestedResourceInfo);
			}
			else
			{
				IEdmTypeReference type = val.Type;
				if (!EdmTypeSemantics.IsStream(type))
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_PropertyWithoutValueWithWrongType(propertyName, ExtensionMethods.FullName(type)));
				}
				ODataStreamReferenceValue propertyValue = ReadStreamPropertyValue(resourceState, propertyName);
				ODataJsonLightPropertyAndValueDeserializer.AddResourceProperty(resourceState, ((IEdmNamedElement)val).Name, propertyValue);
			}
		}
		else
		{
			oDataJsonLightReaderNestedResourceInfo = ReadUndeclaredProperty(resourceState, propertyName, propertyWithValue: false);
		}
		return oDataJsonLightReaderNestedResourceInfo;
	}

	internal void ReadNextLinkAnnotationAtResourceSetEnd(ODataResourceSetBase resourceSet, ODataJsonLightReaderNestedResourceInfo expandedNestedResourceInfo, PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		if (expandedNestedResourceInfo != null)
		{
			ReadExpandedResourceSetAnnotationsAtResourceSetEnd(resourceSet, expandedNestedResourceInfo);
			return;
		}
		bool readAllResourceSetProperties = base.JsonReader is ReorderingJsonReader;
		ReadTopLevelResourceSetAnnotations(resourceSet, propertyAndAnnotationCollector, forResourceSetStart: false, readAllResourceSetProperties);
	}

	private static ODataJsonLightReaderNestedResourceInfo ReadDeferredNestedResourceInfo(IODataJsonLightReaderResourceState resourceState, string navigationPropertyName, IEdmNavigationProperty navigationProperty)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = new ODataNestedResourceInfo();
		oDataNestedResourceInfo.Name = navigationPropertyName;
		oDataNestedResourceInfo.IsCollection = ((navigationProperty == null) ? ((bool?)null) : new bool?(EdmTypeSemantics.IsCollection(((IEdmProperty)navigationProperty).Type)));
		ODataNestedResourceInfo oDataNestedResourceInfo2 = oDataNestedResourceInfo;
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
			default:
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_UnexpectedDeferredLinkPropertyAnnotation(oDataNestedResourceInfo2.Name, oDataPropertyAnnotation.Key));
			}
		}
		return ODataJsonLightReaderNestedResourceInfo.CreateDeferredLinkInfo(oDataNestedResourceInfo2, navigationProperty);
	}

	private void ReadExpandedResourceSetAnnotationsAtResourceSetEnd(ODataResourceSetBase resourceSet, ODataJsonLightReaderNestedResourceInfo expandedNestedResourceInfo)
	{
		string propertyName;
		string annotationName;
		while (base.JsonReader.NodeType == JsonNodeType.Property && ODataJsonLightDeserializer.TryParsePropertyAnnotation(base.JsonReader.GetPropertyName(), out propertyName, out annotationName) && string.CompareOrdinal(propertyName, expandedNestedResourceInfo.NestedResourceInfo.Name) == 0)
		{
			if (!base.ReadingResponse)
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedPropertyAnnotation(propertyName, annotationName));
			}
			base.JsonReader.Read();
			switch (CompleteSimplifiedODataAnnotation(annotationName))
			{
			case "odata.nextLink":
				if (resourceSet.NextPageLink != null)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_DuplicateNestedResourceSetAnnotation("odata.nextLink", expandedNestedResourceInfo.NestedResourceInfo.Name));
				}
				resourceSet.NextPageLink = ReadAndValidateAnnotationStringValueAsUri("odata.nextLink");
				break;
			case "odata.count":
				if (resourceSet.Count.HasValue)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_DuplicateNestedResourceSetAnnotation("odata.count", expandedNestedResourceInfo.NestedResourceInfo.Name));
				}
				resourceSet.Count = ReadAndValidateAnnotationAsLongForIeee754Compatible("odata.count");
				break;
			default:
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_UnexpectedPropertyAnnotationAfterExpandedResourceSet(annotationName, expandedNestedResourceInfo.NestedResourceInfo.Name));
			}
		}
	}

	private void SetEntryMediaResource(IODataJsonLightReaderResourceState resourceState, ODataStreamReferenceValue mediaResource)
	{
		ODataResource resource = resourceState.Resource;
		ODataResourceMetadataBuilder resourceMetadataBuilderForReader = base.MetadataContext.GetResourceMetadataBuilderForReader(resourceState, base.JsonLightInputContext.ODataSimplifiedOptions.EnableReadingKeyAsSegment);
		mediaResource.SetMetadataBuilder(resourceMetadataBuilderForReader, null);
		resource.MediaResource = mediaResource;
	}

	private ODataJsonLightReaderNestedResourceInfo ReadPropertyWithValue(IODataJsonLightReaderResourceState resourceState, string propertyName)
	{
		ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = null;
		IEdmStructuredType resourceType = resourceState.ResourceType;
		IEdmProperty val = ReaderValidator.ValidatePropertyDefined(propertyName, resourceType);
		if (val != null && !EdmTypeSemantics.IsUntyped(val.Type))
		{
			IEdmStructuralProperty val2 = (IEdmStructuralProperty)(object)((val is IEdmStructuralProperty) ? val : null);
			IEdmStructuredType val3 = ((val2 == null) ? null : ExtensionMethods.ToStructuredType(((IEdmProperty)val2).Type));
			IEdmNavigationProperty val4 = (IEdmNavigationProperty)(object)((val is IEdmNavigationProperty) ? val : null);
			if (val3 != null)
			{
				bool flag = EdmTypeSemantics.IsCollection(((IEdmProperty)val2).Type);
				ODataJsonLightPropertyAndValueDeserializer.ValidateExpandedNestedResourceInfoPropertyValue(base.JsonReader, flag, propertyName);
				oDataJsonLightReaderNestedResourceInfo = ((!flag) ? ODataJsonLightPropertyAndValueDeserializer.ReadNonExpandedResourceNestedResourceInfo(resourceState, val2, val3, ((IEdmNamedElement)val2).Name) : ODataJsonLightPropertyAndValueDeserializer.ReadNonExpandedResourceSetNestedResourceInfo(resourceState, val2, val3, ((IEdmNamedElement)val2).Name));
				resourceState.PropertyAndAnnotationCollector.ValidatePropertyUniquenessOnNestedResourceInfoStart(oDataJsonLightReaderNestedResourceInfo.NestedResourceInfo);
			}
			else if (val4 != null)
			{
				bool flag2 = EdmTypeSemantics.IsCollection(((IEdmProperty)val4).Type);
				ODataJsonLightPropertyAndValueDeserializer.ValidateExpandedNestedResourceInfoPropertyValue(base.JsonReader, flag2, propertyName);
				oDataJsonLightReaderNestedResourceInfo = ((!flag2) ? (base.ReadingResponse ? ODataJsonLightPropertyAndValueDeserializer.ReadExpandedResourceNestedResourceInfo(resourceState, val4, propertyName, base.MessageReaderSettings) : ODataJsonLightPropertyAndValueDeserializer.ReadEntityReferenceLinkForSingletonNavigationLinkInRequest(resourceState, val4, propertyName, isExpanded: true)) : (base.ReadingResponse ? ODataJsonLightPropertyAndValueDeserializer.ReadExpandedResourceSetNestedResourceInfo(resourceState, val4, propertyName) : ODataJsonLightPropertyAndValueDeserializer.ReadEntityReferenceLinksForCollectionNavigationLinkInRequest(resourceState, val4, propertyName, isExpanded: true)));
				resourceState.PropertyAndAnnotationCollector.ValidatePropertyUniquenessOnNestedResourceInfoStart(oDataJsonLightReaderNestedResourceInfo.NestedResourceInfo);
			}
			else
			{
				IEdmTypeReference type = val.Type;
				if (EdmTypeSemantics.IsStream(type))
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_StreamPropertyWithValue(propertyName));
				}
				ReadEntryDataProperty(resourceState, val, ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(resourceState.PropertyAndAnnotationCollector, propertyName));
			}
		}
		else
		{
			oDataJsonLightReaderNestedResourceInfo = ReadUndeclaredProperty(resourceState, propertyName, propertyWithValue: true);
		}
		return oDataJsonLightReaderNestedResourceInfo;
	}

	private void ReadEntryDataProperty(IODataJsonLightReaderResourceState resourceState, IEdmProperty edmProperty, string propertyTypeName)
	{
		ODataNullValueBehaviorKind oDataNullValueBehaviorKind = ((!base.ReadingResponse) ? base.Model.NullValueReadBehaviorKind(edmProperty) : ODataNullValueBehaviorKind.Default);
		object obj = ReadNonEntityValue(propertyTypeName, edmProperty.Type, null, null, oDataNullValueBehaviorKind == ODataNullValueBehaviorKind.Default, isTopLevelPropertyValue: false, insideComplexValue: false, ((IEdmNamedElement)edmProperty).Name);
		if (oDataNullValueBehaviorKind != ODataNullValueBehaviorKind.IgnoreValue || obj != null)
		{
			ODataJsonLightPropertyAndValueDeserializer.AddResourceProperty(resourceState, ((IEdmNamedElement)edmProperty).Name, obj);
		}
	}

	private ODataJsonLightReaderNestedResourceInfo InnerReadOpenUndeclaredProperty(IODataJsonLightReaderResourceState resourceState, IEdmStructuredType owningStructuredType, string propertyName, bool propertyWithValue)
	{
		if (!propertyWithValue)
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_OpenPropertyWithoutValue(propertyName));
		}
		object obj = null;
		bool insideComplexValue = false;
		string payloadTypeName = ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(resourceState.PropertyAndAnnotationCollector, propertyName);
		string text = TryReadOrPeekPayloadType(resourceState.PropertyAndAnnotationCollector, propertyName, insideComplexValue);
		EdmTypeKind payloadTypeKind;
		IEdmType val = ReaderValidationUtils.ResolvePayloadTypeName(base.Model, null, text, (EdmTypeKind)3, base.MessageReaderSettings.ClientCustomTypeResolver, out payloadTypeKind);
		IEdmTypeReference val2 = null;
		if (!string.IsNullOrEmpty(text) && val != null)
		{
			val2 = ReaderValidator.ResolvePayloadTypeNameAndComputeTargetType((EdmTypeKind)0, null, null, null, text, base.Model, base.GetNonEntityValueKind, out var _, out var _);
		}
		if (ODataJsonLightPropertyAndValueDeserializer.IsKnownValueTypeForEntityOrComplex(base.JsonReader.NodeType, base.JsonReader.Value, text, val2))
		{
			IEdmStructuredType val3 = ((val2 == null) ? null : ExtensionMethods.ToStructuredType(val2));
			if (val3 != null)
			{
				bool flag = EdmTypeSemantics.IsCollection(val2);
				ODataJsonLightPropertyAndValueDeserializer.ValidateExpandedNestedResourceInfoPropertyValue(base.JsonReader, flag, propertyName);
				if (flag)
				{
					return ODataJsonLightPropertyAndValueDeserializer.ReadNonExpandedResourceSetNestedResourceInfo(resourceState, null, val3, propertyName);
				}
				return ODataJsonLightPropertyAndValueDeserializer.ReadNonExpandedResourceNestedResourceInfo(resourceState, null, val3, propertyName);
			}
			obj = ReadNonEntityValue(payloadTypeName, null, null, null, validateNullValue: true, isTopLevelPropertyValue: false, insideComplexValue: false, propertyName, true);
		}
		else
		{
			obj = base.JsonReader.ReadAsUntypedOrNullValue();
		}
		ValidationUtils.ValidateOpenPropertyValue(propertyName, obj);
		ODataJsonLightPropertyAndValueDeserializer.AddResourceProperty(resourceState, propertyName, obj);
		return null;
	}

	private ODataJsonLightReaderNestedResourceInfo ReadUndeclaredProperty(IODataJsonLightReaderResourceState resourceState, string propertyName, bool propertyWithValue)
	{
		IDictionary<string, object> oDataPropertyAnnotations = resourceState.PropertyAndAnnotationCollector.GetODataPropertyAnnotations(propertyName);
		if (oDataPropertyAnnotations.TryGetValue("odata.navigationLink", out var value) || oDataPropertyAnnotations.TryGetValue("odata.associationLink", out value))
		{
			ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = ReadDeferredNestedResourceInfo(resourceState, propertyName, null);
			resourceState.PropertyAndAnnotationCollector.ValidatePropertyUniquenessOnNestedResourceInfoStart(oDataJsonLightReaderNestedResourceInfo.NestedResourceInfo);
			if (propertyWithValue)
			{
				ODataJsonLightPropertyAndValueDeserializer.ValidateExpandedNestedResourceInfoPropertyValue(base.JsonReader, null, propertyName);
				base.JsonReader.SkipValue();
			}
			return oDataJsonLightReaderNestedResourceInfo;
		}
		if (oDataPropertyAnnotations.TryGetValue("odata.mediaEditLink", out value) || oDataPropertyAnnotations.TryGetValue("odata.mediaReadLink", out value) || oDataPropertyAnnotations.TryGetValue("odata.mediaContentType", out value) || oDataPropertyAnnotations.TryGetValue("odata.mediaEtag", out value))
		{
			if (propertyWithValue)
			{
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_StreamPropertyWithValue(propertyName));
			}
			ODataStreamReferenceValue propertyValue = ReadStreamPropertyValue(resourceState, propertyName);
			ODataJsonLightPropertyAndValueDeserializer.AddResourceProperty(resourceState, propertyName, propertyValue);
			return null;
		}
		if (resourceState.ResourceType.IsOpen)
		{
			return InnerReadOpenUndeclaredProperty(resourceState, resourceState.ResourceType, propertyName, propertyWithValue);
		}
		if (!propertyWithValue)
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_PropertyWithoutValueWithUnknownType(propertyName));
		}
		ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(resourceState.PropertyAndAnnotationCollector, propertyName);
		if (!base.MessageReaderSettings.ThrowOnUndeclaredPropertyForNonOpenType)
		{
			bool isTopLevelPropertyValue = false;
			return InnerReadNonOpenUndeclaredProperty(resourceState, propertyName, isTopLevelPropertyValue);
		}
		return null;
	}

	private ODataStreamReferenceValue ReadStreamPropertyValue(IODataJsonLightReaderResourceState resourceState, string streamPropertyName)
	{
		if (!base.ReadingResponse)
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_StreamPropertyInRequest);
		}
		ODataStreamReferenceValue oDataStreamReferenceValue = new ODataStreamReferenceValue();
		foreach (KeyValuePair<string, object> oDataPropertyAnnotation in resourceState.PropertyAndAnnotationCollector.GetODataPropertyAnnotations(streamPropertyName))
		{
			switch (oDataPropertyAnnotation.Key)
			{
			case "odata.mediaEditLink":
				oDataStreamReferenceValue.EditLink = (Uri)oDataPropertyAnnotation.Value;
				break;
			case "odata.mediaReadLink":
				oDataStreamReferenceValue.ReadLink = (Uri)oDataPropertyAnnotation.Value;
				break;
			case "odata.mediaEtag":
				oDataStreamReferenceValue.ETag = (string)oDataPropertyAnnotation.Value;
				break;
			case "odata.mediaContentType":
				oDataStreamReferenceValue.ContentType = (string)oDataPropertyAnnotation.Value;
				break;
			default:
				throw new ODataException(Strings.ODataJsonLightResourceDeserializer_UnexpectedStreamPropertyAnnotation(streamPropertyName, oDataPropertyAnnotation.Key));
			}
		}
		ODataResourceMetadataBuilder resourceMetadataBuilderForReader = base.MetadataContext.GetResourceMetadataBuilderForReader(resourceState, base.JsonLightInputContext.ODataSimplifiedOptions.EnableReadingKeyAsSegment);
		oDataStreamReferenceValue.SetMetadataBuilder(resourceMetadataBuilderForReader, streamPropertyName);
		return oDataStreamReferenceValue;
	}

	private void ReadSingleOperationValue(IODataJsonOperationsDeserializerContext readerContext, IODataJsonLightReaderResourceState resourceState, string metadataReferencePropertyName, bool insideArray)
	{
		if (readerContext.JsonReader.NodeType != JsonNodeType.StartObject)
		{
			throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_OperationsPropertyMustHaveObjectValue(metadataReferencePropertyName, readerContext.JsonReader.NodeType));
		}
		readerContext.JsonReader.ReadStartObject();
		ODataOperation oDataOperation = CreateODataOperationAndAddToEntry(readerContext, metadataReferencePropertyName);
		if (oDataOperation == null)
		{
			while (readerContext.JsonReader.NodeType == JsonNodeType.Property)
			{
				readerContext.JsonReader.ReadPropertyName();
				readerContext.JsonReader.SkipValue();
			}
			readerContext.JsonReader.ReadEndObject();
			return;
		}
		while (readerContext.JsonReader.NodeType == JsonNodeType.Property)
		{
			string text = ODataAnnotationNames.RemoveAnnotationPrefix(readerContext.JsonReader.ReadPropertyName());
			switch (text)
			{
			case "title":
			{
				if (oDataOperation.Title != null)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_MultipleOptionalPropertiesInOperation(text, metadataReferencePropertyName));
				}
				string text3 = readerContext.JsonReader.ReadStringValue("title");
				ODataJsonLightValidationUtils.ValidateOperationPropertyValueIsNotNull(text3, text, metadataReferencePropertyName);
				oDataOperation.Title = text3;
				break;
			}
			case "target":
			{
				if (oDataOperation.Target != null)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_MultipleOptionalPropertiesInOperation(text, metadataReferencePropertyName));
				}
				string text2 = readerContext.JsonReader.ReadStringValue("target");
				ODataJsonLightValidationUtils.ValidateOperationPropertyValueIsNotNull(text2, text, metadataReferencePropertyName);
				oDataOperation.Target = readerContext.ProcessUriFromPayload(text2);
				break;
			}
			default:
				readerContext.JsonReader.SkipValue();
				break;
			}
		}
		if (oDataOperation.Target == null && insideArray)
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_OperationMissingTargetProperty(metadataReferencePropertyName));
		}
		readerContext.JsonReader.ReadEndObject();
		SetMetadataBuilder(resourceState, oDataOperation);
	}

	private void ReadSingleOperationValue(ODataResourceSet resourceSet, string metadataReferencePropertyName, bool insideArray)
	{
		if (base.JsonReader.NodeType != JsonNodeType.StartObject)
		{
			throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_OperationsPropertyMustHaveObjectValue(metadataReferencePropertyName, base.JsonReader.NodeType));
		}
		base.JsonReader.ReadStartObject();
		ODataOperation oDataOperation = CreateODataOperationAndAddToResourceSet(resourceSet, metadataReferencePropertyName);
		if (oDataOperation == null)
		{
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				base.JsonReader.ReadPropertyName();
				base.JsonReader.SkipValue();
			}
			base.JsonReader.ReadEndObject();
			return;
		}
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			string text = ODataAnnotationNames.RemoveAnnotationPrefix(base.JsonReader.ReadPropertyName());
			switch (text)
			{
			case "title":
			{
				if (oDataOperation.Title != null)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_MultipleOptionalPropertiesInOperation(text, metadataReferencePropertyName));
				}
				string text3 = base.JsonReader.ReadStringValue("title");
				ODataJsonLightValidationUtils.ValidateOperationPropertyValueIsNotNull(text3, text, metadataReferencePropertyName);
				oDataOperation.Title = text3;
				break;
			}
			case "target":
			{
				if (oDataOperation.Target != null)
				{
					throw new ODataException(Strings.ODataJsonLightResourceDeserializer_MultipleOptionalPropertiesInOperation(text, metadataReferencePropertyName));
				}
				string text2 = base.JsonReader.ReadStringValue("target");
				ODataJsonLightValidationUtils.ValidateOperationPropertyValueIsNotNull(text2, text, metadataReferencePropertyName);
				oDataOperation.Target = ProcessUriFromPayload(text2);
				break;
			}
			default:
				base.JsonReader.SkipValue();
				break;
			}
		}
		if (oDataOperation.Target == null && insideArray)
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_OperationMissingTargetProperty(metadataReferencePropertyName));
		}
		base.JsonReader.ReadEndObject();
	}

	private void SetMetadataBuilder(IODataJsonLightReaderResourceState resourceState, ODataOperation operation)
	{
		ODataResourceMetadataBuilder resourceMetadataBuilderForReader = base.MetadataContext.GetResourceMetadataBuilderForReader(resourceState, base.JsonLightInputContext.ODataSimplifiedOptions.EnableReadingKeyAsSegment);
		operation.SetMetadataBuilder(resourceMetadataBuilderForReader, base.ContextUriParseResult.MetadataDocumentUri);
	}

	private ODataOperation CreateODataOperationAndAddToEntry(IODataJsonOperationsDeserializerContext readerContext, string metadataReferencePropertyName)
	{
		string uriFragmentFromMetadataReferencePropertyName = ODataJsonLightUtils.GetUriFragmentFromMetadataReferencePropertyName(base.ContextUriParseResult.MetadataDocumentUri, metadataReferencePropertyName);
		IEdmOperation val = base.JsonLightInputContext.Model.ResolveOperations(uriFragmentFromMetadataReferencePropertyName).FirstOrDefault();
		if (val == null)
		{
			return null;
		}
		bool isAction;
		ODataOperation oDataOperation = ODataJsonLightUtils.CreateODataOperation(base.ContextUriParseResult.MetadataDocumentUri, metadataReferencePropertyName, val, out isAction);
		if (isAction)
		{
			readerContext.AddActionToResource((ODataAction)oDataOperation);
		}
		else
		{
			readerContext.AddFunctionToResource((ODataFunction)oDataOperation);
		}
		return oDataOperation;
	}

	private ODataOperation CreateODataOperationAndAddToResourceSet(ODataResourceSet resourceSet, string metadataReferencePropertyName)
	{
		string uriFragmentFromMetadataReferencePropertyName = ODataJsonLightUtils.GetUriFragmentFromMetadataReferencePropertyName(base.ContextUriParseResult.MetadataDocumentUri, metadataReferencePropertyName);
		IEdmOperation val = base.JsonLightInputContext.Model.ResolveOperations(uriFragmentFromMetadataReferencePropertyName).FirstOrDefault();
		if (val == null)
		{
			return null;
		}
		bool isAction;
		ODataOperation oDataOperation = ODataJsonLightUtils.CreateODataOperation(base.ContextUriParseResult.MetadataDocumentUri, metadataReferencePropertyName, val, out isAction);
		if (isAction)
		{
			resourceSet.AddAction((ODataAction)oDataOperation);
		}
		else
		{
			resourceSet.AddFunction((ODataFunction)oDataOperation);
		}
		return oDataOperation;
	}

	private void ReadMetadataReferencePropertyValue(IODataJsonLightReaderResourceState resourceState, string metadataReferencePropertyName)
	{
		ValidateCanReadMetadataReferenceProperty();
		ODataJsonLightValidationUtils.ValidateMetadataReferencePropertyName(base.ContextUriParseResult.MetadataDocumentUri, metadataReferencePropertyName);
		IODataJsonOperationsDeserializerContext iODataJsonOperationsDeserializerContext = new OperationsDeserializerContext(resourceState.Resource, this);
		bool flag = false;
		if (iODataJsonOperationsDeserializerContext.JsonReader.NodeType == JsonNodeType.StartArray)
		{
			iODataJsonOperationsDeserializerContext.JsonReader.ReadStartArray();
			flag = true;
		}
		do
		{
			ReadSingleOperationValue(iODataJsonOperationsDeserializerContext, resourceState, metadataReferencePropertyName, flag);
		}
		while (flag && iODataJsonOperationsDeserializerContext.JsonReader.NodeType != JsonNodeType.EndArray);
		if (flag)
		{
			iODataJsonOperationsDeserializerContext.JsonReader.ReadEndArray();
		}
	}

	private void ReadMetadataReferencePropertyValue(ODataResourceSet resourceSet, string metadataReferencePropertyName)
	{
		ValidateCanReadMetadataReferenceProperty();
		ODataJsonLightValidationUtils.ValidateMetadataReferencePropertyName(base.ContextUriParseResult.MetadataDocumentUri, metadataReferencePropertyName);
		bool flag = false;
		if (base.JsonReader.NodeType == JsonNodeType.StartArray)
		{
			base.JsonReader.ReadStartArray();
			flag = true;
		}
		do
		{
			ReadSingleOperationValue(resourceSet, metadataReferencePropertyName, flag);
		}
		while (flag && base.JsonReader.NodeType != JsonNodeType.EndArray);
		if (flag)
		{
			base.JsonReader.ReadEndArray();
		}
	}

	private void ValidateCanReadMetadataReferenceProperty()
	{
		if (!base.ReadingResponse)
		{
			throw new ODataException(Strings.ODataJsonLightResourceDeserializer_MetadataReferencePropertyInRequest);
		}
	}
}
