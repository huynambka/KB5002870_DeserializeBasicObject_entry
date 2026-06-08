namespace Microsoft.OData.Edm;

public interface IEdmBinaryTypeReference : IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	bool IsUnbounded { get; }

	int? MaxLength { get; }
}
