using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal class WriterValidator : IWriterValidator
{
	private readonly ODataMessageWriterSettings settings;

	internal WriterValidator(ODataMessageWriterSettings settings)
	{
		this.settings = settings;
	}

	public IDuplicatePropertyNameChecker CreateDuplicatePropertyNameChecker()
	{
		if (!settings.ThrowOnDuplicatePropertyNames)
		{
			return new NullDuplicatePropertyNameChecker();
		}
		return new DuplicatePropertyNameChecker();
	}

	public virtual void ValidateResourceInNestedResourceInfo(IEdmStructuredType resourceType, IEdmStructuredType parentNavigationPropertyType)
	{
		if (settings.ThrowIfTypeConflictsWithMetadata)
		{
			WriterValidationUtils.ValidateNestedResource(resourceType, parentNavigationPropertyType);
		}
	}

	public virtual void ValidateNestedResourceInfoHasCardinality(ODataNestedResourceInfo nestedResourceInfo)
	{
		WriterValidationUtils.ValidateNestedResourceInfoHasCardinality(nestedResourceInfo);
	}

	public virtual void ValidateOpenPropertyValue(string propertyName, object value)
	{
		ValidationUtils.ValidateOpenPropertyValue(propertyName, value);
	}

	public virtual void ValidateIsExpectedPrimitiveType(object value, IEdmPrimitiveTypeReference valuePrimitiveTypeReference, IEdmTypeReference expectedTypeReference)
	{
		if (settings.ThrowIfTypeConflictsWithMetadata)
		{
			ValidationUtils.ValidateIsExpectedPrimitiveType(value, valuePrimitiveTypeReference, expectedTypeReference);
		}
	}

	public virtual void ValidateTypeReference(IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0039: Expected O, but got Unknown
		if (!settings.ThrowIfTypeConflictsWithMetadata)
		{
			return;
		}
		if (typeReferenceFromValue.IsODataPrimitiveTypeKind())
		{
			ValidationUtils.ValidateMetadataPrimitiveType(typeReferenceFromMetadata, typeReferenceFromValue);
		}
		else if (EdmTypeSemantics.IsEntity(typeReferenceFromMetadata))
		{
			ValidationUtils.ValidateEntityTypeIsAssignable((IEdmEntityTypeReference)typeReferenceFromMetadata, (IEdmEntityTypeReference)typeReferenceFromValue);
		}
		else if (EdmTypeSemantics.IsComplex(typeReferenceFromMetadata))
		{
			IEdmType definition = typeReferenceFromMetadata.Definition;
			IEdmType expectedComplexType = ((definition is IEdmComplexType) ? definition : null);
			IEdmType definition2 = typeReferenceFromValue.Definition;
			ValidationUtils.ValidateComplexTypeIsAssignable((IEdmComplexType)(object)expectedComplexType, (IEdmComplexType)(object)((definition2 is IEdmComplexType) ? definition2 : null));
		}
		else if (EdmTypeSemantics.IsCollection(typeReferenceFromMetadata))
		{
			if (!typeReferenceFromMetadata.Definition.IsElementTypeEquivalentTo(typeReferenceFromValue.Definition))
			{
				throw new ODataException(Strings.ValidationUtils_IncompatibleType(ExtensionMethods.FullName(typeReferenceFromValue), ExtensionMethods.FullName(typeReferenceFromMetadata)));
			}
		}
		else if (ExtensionMethods.FullName(typeReferenceFromMetadata) != ExtensionMethods.FullName(typeReferenceFromValue))
		{
			throw new ODataException(Strings.ValidationUtils_IncompatibleType(ExtensionMethods.FullName(typeReferenceFromValue), ExtensionMethods.FullName(typeReferenceFromMetadata)));
		}
	}

	public virtual void ValidateTypeKind(EdmTypeKind actualTypeKind, EdmTypeKind expectedTypeKind, bool? expectStructuredType, IEdmType edmType)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (settings.ThrowIfTypeConflictsWithMetadata)
		{
			ValidationUtils.ValidateTypeKind(actualTypeKind, expectedTypeKind, expectStructuredType, (edmType == null) ? null : ExtensionMethods.FullTypeName(edmType));
		}
	}

	public virtual void ValidateMetadataResource(ODataResource resource, IEdmEntityType resourceType)
	{
		ValidationUtils.ValidateMediaResource(resource, resourceType);
	}

	public void ValidateNullPropertyValue(IEdmTypeReference expectedPropertyTypeReference, string propertyName, IEdmModel model)
	{
		if (settings.ThrowIfTypeConflictsWithMetadata)
		{
			WriterValidationUtils.ValidateNullPropertyValue(expectedPropertyTypeReference, propertyName, model);
		}
	}

	public void ValidateNullCollectionItem(IEdmTypeReference expectedItemType)
	{
		if (settings.ThrowIfTypeConflictsWithMetadata)
		{
			ValidationUtils.ValidateNullCollectionItem(expectedItemType);
		}
	}

	public IEdmProperty ValidatePropertyDefined(string propertyName, IEdmStructuredType owningStructuredType)
	{
		return WriterValidationUtils.ValidatePropertyDefined(propertyName, owningStructuredType, settings.ThrowOnUndeclaredPropertyForNonOpenType);
	}

	public IEdmNavigationProperty ValidateNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmStructuredType declaringStructuredType, ODataPayloadKind? expandedPayloadKind)
	{
		return WriterValidationUtils.ValidateNestedResourceInfo(nestedResourceInfo, declaringStructuredType, expandedPayloadKind, settings.ThrowOnUndeclaredPropertyForNonOpenType);
	}
}
