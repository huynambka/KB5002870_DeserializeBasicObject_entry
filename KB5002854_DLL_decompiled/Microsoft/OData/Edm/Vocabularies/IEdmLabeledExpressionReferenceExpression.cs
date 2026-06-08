namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmLabeledExpressionReferenceExpression : IEdmExpression, IEdmElement
{
	IEdmLabeledExpression ReferencedLabeledExpression { get; }
}
