namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmLabeledExpression : IEdmNamedElement, IEdmExpression, IEdmElement
{
	IEdmExpression Expression { get; }
}
