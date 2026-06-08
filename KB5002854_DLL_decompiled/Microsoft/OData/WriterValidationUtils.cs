using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal static class WriterValidationUtils
{
	internal static void ValidateMessageWriterSettings(ODataMessageWriterSettings messageWriterSettings, bool writingResponse)
	{
		if (messageWriterSettings.BaseUri != null && !messageWriterSettings.BaseUri.IsAbsoluteUri)
		{
			throw new ODataException(Strings.WriterValidationUtils_MessageWriterSettingsBaseUriMustBeNullOrAbsolute(UriUtils.UriToString(messageWriterSettings.BaseUri)));
		}
		if (messageWriterSettings.HasJsonPaddingFunction() && !writingResponse)
		{
			throw new ODataException(Strings.WriterValidationUtils_MessageWriterSettingsJsonPaddingOnRequestMessage);
		}
	}

	internal static void ValidatePropertyNotNull(ODataProperty property)
	{
		if (property == null)
		{
			throw new ODataException(Strings.WriterValidationUtils_PropertyMustNotBeNull);
		}
	}

	internal static void ValidatePropertyName(string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ODataException(Strings.WriterValidationUtils_PropertiesMustHaveNonEmptyName);
		}
		ValidationUtils.ValidatePropertyName(propertyName);
	}

	internal static IEdmProperty ValidatePropertyDefined(string propertyName, IEdmStructuredType owningStructuredType, bool throwOnUndeclaredProperty)
	{
		if (owningStructuredType == null)
		{
			return null;
		}
		IEdmProperty val = owningStructuredType.FindProperty(propertyName);
		if (throwOnUndeclaredProperty && !owningStructuredType.IsOpen && val == null)
		{
			throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, ExtensionMethods.FullTypeName((IEdmType)(object)owningStructuredType)));
		}
		return val;
	}

	internal static void ValidatePropertyDefined(PropertySerializationInfo propertyInfo, bool throwOnUndeclaredProperty)
	{
		if (propertyInfo.MetadataType.OwningType == null || !throwOnUndeclaredProperty || !propertyInfo.MetadataType.IsUndeclaredProperty || propertyInfo.MetadataType.IsOpenProperty)
		{
			return;
		}
		throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyInfo.PropertyName, ExtensionMethods.FullTypeName((IEdmType)(object)propertyInfo.MetadataType.OwningType)));
	}

	internal static IEdmNavigationProperty ValidateNavigationPropertyDefined(string propertyName, IEdmStructuredType owningType, bool throwOnUndeclaredProperty)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (owningType == null)
		{
			return null;
		}
		IEdmProperty val = ValidatePropertyDefined(propertyName, owningType, throwOnUndeclaredProperty);
		if (val == null)
		{
			return null;
		}
		if ((int)val.PropertyKind != 2)
		{
			throw new ODataException(Strings.ValidationUtils_NavigationPropertyExpected(propertyName, ExtensionMethods.FullTypeName((IEdmType)(object)owningType), ((object)val.PropertyKind).ToString()));
		}
		return (IEdmNavigationProperty)val;
	}

	internal static void ValidateNestedResource(IEdmStructuredType resourceType, IEdmStructuredType parentNavigationPropertyType)
	{
		if (parentNavigationPropertyType == null || parentNavigationPropertyType.IsAssignableFrom(resourceType))
		{
			return;
		}
		throw new ODataException(Strings.WriterValidationUtils_NestedResourceTypeNotCompatibleWithParentPropertyType(ExtensionMethods.FullTypeName((IEdmType)(object)resourceType), ExtensionMethods.FullTypeName((IEdmType)(object)parentNavigationPropertyType)));
	}

	internal static void ValidateCanWriteOperation(ODataOperation operation, bool writingResponse)
	{
		if (!writingResponse)
		{
			throw new ODataException(Strings.WriterValidationUtils_OperationInRequest(operation.Metadata));
		}
	}

	internal static void ValidateResourceSetAtEnd(ODataResourceSet resourceSet, bool writingRequest)
	{
		if (resourceSet.NextPageLink != null && writingRequest)
		{
			throw new ODataException(Strings.WriterValidationUtils_NextPageLinkInRequest);
		}
	}

	internal static void ValidateResourceAtStart(ODataResource resource)
	{
		ValidateResourceId(resource.Id);
	}

	internal static void ValidateResourceAtEnd(ODataResource resource)
	{
		ValidateResourceId(resource.Id);
	}

	internal static void ValidateStreamReferenceValue(ODataStreamReferenceValue streamReference, bool isDefaultStream)
	{
		if (streamReference.ContentType != null && streamReference.ContentType.Length == 0)
		{
			throw new ODataException(Strings.WriterValidationUtils_StreamReferenceValueEmptyContentType);
		}
		if (isDefaultStream && streamReference.ReadLink == null && streamReference.ContentType != null)
		{
			throw new ODataException(Strings.WriterValidationUtils_DefaultStreamWithContentTypeWithoutReadLink);
		}
		if (isDefaultStream && streamReference.ReadLink != null && streamReference.ContentType == null)
		{
			throw new ODataException(Strings.WriterValidationUtils_DefaultStreamWithReadLinkWithoutContentType);
		}
		if (streamReference.EditLink == null && streamReference.ReadLink == null && !isDefaultStream)
		{
			throw new ODataException(Strings.WriterValidationUtils_StreamReferenceValueMustHaveEditLinkOrReadLink);
		}
		if (streamReference.EditLink == null && streamReference.ETag != null)
		{
			throw new ODataException(Strings.WriterValidationUtils_StreamReferenceValueMustHaveEditLinkToHaveETag);
		}
	}

	internal static void ValidateStreamReferenceProperty(ODataProperty streamProperty, IEdmProperty edmProperty, bool writingResponse)
	{
		ValidationUtils.ValidateStreamReferenceProperty(streamProperty, edmProperty);
		if (!writingResponse)
		{
			throw new ODataException(Strings.WriterValidationUtils_StreamPropertyInRequest(streamProperty.Name));
		}
	}

	internal static void ValidateEntityReferenceLinkNotNull(ODataEntityReferenceLink entityReferenceLink)
	{
		if (entityReferenceLink == null)
		{
			throw new ODataException(Strings.WriterValidationUtils_EntityReferenceLinksLinkMustNotBeNull);
		}
	}

	internal static void ValidateEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink)
	{
		if (entityReferenceLink.Url == null)
		{
			throw new ODataException(Strings.WriterValidationUtils_EntityReferenceLinkUrlMustNotBeNull);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Keeping the validation code for nested resource info multiplicity in one place.")]
	internal static IEdmNavigationProperty ValidateNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmStructuredType declaringStructuredType, ODataPayloadKind? expandedPayloadKind, bool throwOnUndeclaredProperty)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		if (string.IsNullOrEmpty(nestedResourceInfo.Name))
		{
			throw new ODataException(Strings.ValidationUtils_LinkMustSpecifyName);
		}
		bool flag = expandedPayloadKind == ODataPayloadKind.EntityReferenceLink;
		ODataPayloadKind? oDataPayloadKind = expandedPayloadKind;
		bool flag2 = oDataPayloadKind.GetValueOrDefault() == ODataPayloadKind.ResourceSet && oDataPayloadKind.HasValue;
		Func<object, string> func = null;
		if (!flag && nestedResourceInfo.IsCollection.HasValue && expandedPayloadKind.HasValue && flag2 != nestedResourceInfo.IsCollection.Value)
		{
			func = ((expandedPayloadKind.Value == ODataPayloadKind.ResourceSet) ? new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkIsCollectionFalseWithResourceSetContent) : new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkIsCollectionTrueWithResourceContent));
		}
		IEdmNavigationProperty val = null;
		if (func == null && declaringStructuredType != null)
		{
			val = ValidateNavigationPropertyDefined(nestedResourceInfo.Name, declaringStructuredType, throwOnUndeclaredProperty);
			if (val != null)
			{
				bool flag3 = (int)ExtensionMethods.TypeKind(((IEdmProperty)val).Type) == 4;
				if (nestedResourceInfo.IsCollection.HasValue && flag3 != nestedResourceInfo.IsCollection)
				{
					bool? isCollection = nestedResourceInfo.IsCollection;
					if (isCollection == true || !isCollection.HasValue || !flag)
					{
						func = (flag3 ? new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkIsCollectionFalseWithResourceSetMetadata) : new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkIsCollectionTrueWithResourceMetadata));
					}
				}
				if (!flag && expandedPayloadKind.HasValue && flag3 != flag2)
				{
					func = (flag3 ? new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkWithResourcePayloadAndResourceSetMetadata) : new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkWithResourceSetPayloadAndResourceMetadata));
				}
			}
		}
		if (func != null)
		{
			string arg = ((nestedResourceInfo.Url == null) ? "null" : UriUtils.UriToString(nestedResourceInfo.Url));
			throw new ODataException(func(arg));
		}
		return val;
	}

	internal static void ValidateNestedResourceInfoHasCardinality(ODataNestedResourceInfo nestedResourceInfo)
	{
		if (!nestedResourceInfo.IsCollection.HasValue)
		{
			throw new ODataException(Strings.WriterValidationUtils_NestedResourceInfoMustSpecifyIsCollection(nestedResourceInfo.Name));
		}
	}

	internal static void ValidateNullPropertyValue(IEdmTypeReference expectedPropertyTypeReference, string propertyName, IEdmModel model)
	{
		if (expectedPropertyTypeReference == null)
		{
			return;
		}
		if (expectedPropertyTypeReference.IsNonEntityCollectionType())
		{
			throw new ODataException(Strings.WriterValidationUtils_CollectionPropertiesMustNotHaveNullValue(propertyName));
		}
		if (expectedPropertyTypeReference.IsODataPrimitiveTypeKind() && !expectedPropertyTypeReference.IsNullable)
		{
			throw new ODataException(Strings.WriterValidationUtils_NonNullablePropertiesMustNotHaveNullValue(propertyName, ExtensionMethods.FullName(expectedPropertyTypeReference)));
		}
		if (expectedPropertyTypeReference.IsODataEnumTypeKind() && !expectedPropertyTypeReference.IsNullable)
		{
			throw new ODataException(Strings.WriterValidationUtils_NonNullablePropertiesMustNotHaveNullValue(propertyName, ExtensionMethods.FullName(expectedPropertyTypeReference)));
		}
		if (EdmTypeSemantics.IsStream(expectedPropertyTypeReference))
		{
			throw new ODataException(Strings.WriterValidationUtils_StreamPropertiesMustNotHaveNullValue(propertyName));
		}
		if (expectedPropertyTypeReference.IsODataComplexTypeKind())
		{
			IEdmComplexTypeReference val = EdmTypeSemantics.AsComplex(expectedPropertyTypeReference);
			if (!((IEdmTypeReference)val).IsNullable)
			{
				throw new ODataException(Strings.WriterValidationUtils_NonNullablePropertiesMustNotHaveNullValue(propertyName, ExtensionMethods.FullName(expectedPropertyTypeReference)));
			}
		}
	}

	private static void ValidateResourceId(Uri id)
	{
		if (id != null && UriUtils.UriToString(id).Length == 0)
		{
			throw new ODataException(Strings.WriterValidationUtils_EntriesMustHaveNonEmptyId);
		}
	}
}
