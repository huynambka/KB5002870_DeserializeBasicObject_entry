namespace Microsoft.OData.Edm;

public interface IEdmTemporalTypeReference : IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	int? Precision { get; }
}
