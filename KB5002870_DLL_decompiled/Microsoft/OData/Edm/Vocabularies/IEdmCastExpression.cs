namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmCastExpression : IEdmExpression, IEdmElement
{
	IEdmExpression Operand { get; }

	IEdmTypeReference Type { get; }
}
