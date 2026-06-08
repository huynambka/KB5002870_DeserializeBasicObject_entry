namespace Microsoft.OData.Edm;

public interface IEdmSpatialTypeReference : IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	int? SpatialReferenceIdentifier { get; }
}
