using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class BinaryOperatorNode : SingleValueNode
{
	private readonly BinaryOperatorKind operatorKind;

	private readonly SingleValueNode left;

	private readonly SingleValueNode right;

	private IEdmTypeReference typeReference;

	public BinaryOperatorKind OperatorKind => operatorKind;

	public SingleValueNode Left => left;

	public SingleValueNode Right => right;

	public override IEdmTypeReference TypeReference => typeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.BinaryOperator;

	public BinaryOperatorNode(BinaryOperatorKind operatorKind, SingleValueNode left, SingleValueNode right)
		: this(operatorKind, left, right, null)
	{
	}

	internal BinaryOperatorNode(BinaryOperatorKind operatorKind, SingleValueNode left, SingleValueNode right, IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull(left, "left");
		ExceptionUtils.CheckArgumentNotNull(right, "right");
		this.operatorKind = operatorKind;
		this.left = left;
		this.right = right;
		if (typeReference != null)
		{
			this.typeReference = typeReference;
			return;
		}
		if (Left == null || Right == null || Left.TypeReference == null || Right.TypeReference == null)
		{
			this.typeReference = null;
			return;
		}
		IEdmPrimitiveTypeReference val = EdmTypeSemantics.AsPrimitive(Left.TypeReference);
		IEdmPrimitiveTypeReference val2 = EdmTypeSemantics.AsPrimitive(Right.TypeReference);
		this.typeReference = (IEdmTypeReference)(object)QueryNodeUtils.GetBinaryOperatorResultType(val, val2, OperatorKind);
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
