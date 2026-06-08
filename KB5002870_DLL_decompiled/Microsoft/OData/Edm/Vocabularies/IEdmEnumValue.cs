namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmEnumValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	IEdmEnumMemberValue Value { get; }
}
