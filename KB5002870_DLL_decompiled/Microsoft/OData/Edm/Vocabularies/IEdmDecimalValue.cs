namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmDecimalValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	decimal Value { get; }
}
