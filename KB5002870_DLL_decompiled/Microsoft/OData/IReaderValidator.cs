using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal interface IReaderValidator
{
	void ValidateMediaResource(ODataResource resource, IEdmEntityType resourceType);

	PropertyAndAnnotationCollector CreatePropertyAndAnnotationCollector();

	void ValidateNullValue(IEdmTypeReference expectedTypeReference, bool validateNullValue, string propertyName, bool? isDynamicProperty);

	IEdmTypeReference ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind expectedTypeKind, bool? expectStructuredType, IEdmType defaultPrimitivePayloadType, IEdmTypeReference expectedTypeReference, string payloadTypeName, IEdmModel model, Func<EdmTypeKind> typeKindFromPayloadFunc, out EdmTypeKind targetTypeKind, out ODataTypeAnnotation typeAnnotation);

	IEdmProperty ValidatePropertyDefined(string propertyName, IEdmStructuredType owningStructuredType);

	void ValidateStreamReferenceProperty(ODataProperty streamProperty, IEdmStructuredType structuredType, IEdmProperty streamEdmProperty);
}
