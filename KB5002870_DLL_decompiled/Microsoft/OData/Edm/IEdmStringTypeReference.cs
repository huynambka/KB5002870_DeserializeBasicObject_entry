namespace Microsoft.OData.Edm;

public interface IEdmStringTypeReference : IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	bool IsUnbounded { get; }

	int? MaxLength { get; }

	bool? IsUnicode { get; }
}
