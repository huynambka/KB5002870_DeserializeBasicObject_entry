namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmBooleanValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	bool Value { get; }
}
