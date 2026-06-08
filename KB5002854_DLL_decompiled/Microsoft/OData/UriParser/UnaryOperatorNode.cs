using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class UnaryOperatorNode : SingleValueNode
{
	private readonly SingleValueNode operand;

	private readonly UnaryOperatorKind operatorKind;

	private IEdmTypeReference typeReference;

	public UnaryOperatorKind OperatorKind => operatorKind;

	public SingleValueNode Operand => operand;

	public override IEdmTypeReference TypeReference => typeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.UnaryOperator;

	public UnaryOperatorNode(UnaryOperatorKind operatorKind, SingleValueNode operand)
	{
		ExceptionUtils.CheckArgumentNotNull(operand, "operand");
		this.operand = operand;
		this.operatorKind = operatorKind;
		if (operand == null || operand.TypeReference == null)
		{
			typeReference = null;
		}
		else
		{
			typeReference = operand.TypeReference;
		}
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
