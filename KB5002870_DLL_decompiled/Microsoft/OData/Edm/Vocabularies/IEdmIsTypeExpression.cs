namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmIsTypeExpression : IEdmExpression, IEdmElement
{
	IEdmExpression Operand { get; }

	IEdmTypeReference Type { get; }
}
