namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmIfExpression : IEdmExpression, IEdmElement
{
	IEdmExpression TestExpression { get; }

	IEdmExpression TrueExpression { get; }

	IEdmExpression FalseExpression { get; }
}
