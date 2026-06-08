namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmPropertyConstructor : IEdmElement
{
	string Name { get; }

	IEdmExpression Value { get; }
}
