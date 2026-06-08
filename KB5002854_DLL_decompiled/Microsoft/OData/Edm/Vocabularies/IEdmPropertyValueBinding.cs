namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmPropertyValueBinding : IEdmElement
{
	IEdmProperty BoundProperty { get; }

	IEdmExpression Value { get; }
}
