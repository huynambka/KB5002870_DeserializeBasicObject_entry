namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmStringValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	string Value { get; }
}
