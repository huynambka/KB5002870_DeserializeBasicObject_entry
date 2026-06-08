namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmFloatingValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	double Value { get; }
}
