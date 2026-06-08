using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal interface IWriterValidator
{
	IDuplicatePropertyNameChecker CreateDuplicatePropertyNameChecker();

	void ValidateResourceInNestedResourceInfo(IEdmStructuredType resourceType, IEdmStructuredType parentNavigationPropertyType);

	void ValidateNestedResourceInfoHasCardinality(ODataNestedResourceInfo nestedResourceInfo);

	void ValidateOpenPropertyValue(string propertyName, object value);

	void ValidateIsExpectedPrimitiveType(object value, IEdmPrimitiveTypeReference valuePrimitiveTypeReference, IEdmTypeReference expectedTypeReference);

	void ValidateTypeReference(IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue);

	void ValidateTypeKind(EdmTypeKind actualTypeKind, EdmTypeKind expectedTypeKind, bool? expectStructuredType, IEdmType edmType);

	void ValidateMetadataResource(ODataResource resource, IEdmEntityType resourceType);

	void ValidateNullPropertyValue(IEdmTypeReference expectedPropertyTypeReference, string propertyName, IEdmModel model);

	void ValidateNullCollectionItem(IEdmTypeReference expectedItemType);

	IEdmProperty ValidatePropertyDefined(string propertyName, IEdmStructuredType owningStructuredType);

	IEdmNavigationProperty ValidateNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmStructuredType declaringStructuredType, ODataPayloadKind? expandedPayloadKind);
}
