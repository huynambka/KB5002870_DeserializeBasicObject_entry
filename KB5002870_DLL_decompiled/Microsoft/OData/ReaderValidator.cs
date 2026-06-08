using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal class ReaderValidator : IReaderValidator
{
	private readonly ODataMessageReaderSettings settings;

	internal ReaderValidator(ODataMessageReaderSettings settings)
	{
		this.settings = settings;
	}

	public virtual void ValidateMediaResource(ODataResource resource, IEdmEntityType resourceType)
	{
		ValidationUtils.ValidateMediaResource(resource, resourceType);
	}

	public PropertyAndAnnotationCollector CreatePropertyAndAnnotationCollector()
	{
		return new PropertyAndAnnotationCollector(settings.ThrowOnDuplicatePropertyNames);
	}

	public void ValidateNullValue(IEdmTypeReference expectedTypeReference, bool validateNullValue, string propertyName, bool? isDynamicProperty)
	{
		if (settings.ThrowIfTypeConflictsWithMetadata)
		{
			ReaderValidationUtils.ValidateNullValue(expectedTypeReference, settings.EnablePrimitiveTypeConversion, validateNullValue, propertyName, isDynamicProperty);
		}
	}

	public IEdmTypeReference ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind expectedTypeKind, bool? expectStructuredType, IEdmType defaultPrimitivePayloadType, IEdmTypeReference expectedTypeReference, string payloadTypeName, IEdmModel model, Func<EdmTypeKind> typeKindFromPayloadFunc, out EdmTypeKind targetTypeKind, out ODataTypeAnnotation typeAnnotation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ReaderValidationUtils.ResolvePayloadTypeNameAndComputeTargetType(expectedTypeKind, expectStructuredType, defaultPrimitivePayloadType, expectedTypeReference, payloadTypeName, model, settings.ClientCustomTypeResolver, settings.ThrowIfTypeConflictsWithMetadata, settings.EnablePrimitiveTypeConversion, typeKindFromPayloadFunc, out targetTypeKind, out typeAnnotation);
	}

	public IEdmProperty ValidatePropertyDefined(string propertyName, IEdmStructuredType owningStructuredType)
	{
		return ReaderValidationUtils.ValidatePropertyDefined(propertyName, owningStructuredType, settings.ThrowOnUndeclaredPropertyForNonOpenType);
	}

	public void ValidateStreamReferenceProperty(ODataProperty streamProperty, IEdmStructuredType structuredType, IEdmProperty streamEdmProperty)
	{
		ReaderValidationUtils.ValidateStreamReferenceProperty(streamProperty, structuredType, streamEdmProperty, settings.ThrowOnUndeclaredPropertyForNonOpenType);
	}
}
