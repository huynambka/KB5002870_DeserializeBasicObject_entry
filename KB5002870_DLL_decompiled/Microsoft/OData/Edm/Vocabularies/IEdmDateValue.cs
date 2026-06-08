namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmDateValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	Date Value { get; }
}
