namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmIntegerValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	long Value { get; }
}
