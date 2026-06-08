namespace Microsoft.OData.Edm;

public interface IEdmDecimalTypeReference : IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	int? Precision { get; }

	int? Scale { get; }
}
