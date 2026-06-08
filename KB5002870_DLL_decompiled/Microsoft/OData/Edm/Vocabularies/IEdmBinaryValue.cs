namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmBinaryValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	byte[] Value { get; }
}
