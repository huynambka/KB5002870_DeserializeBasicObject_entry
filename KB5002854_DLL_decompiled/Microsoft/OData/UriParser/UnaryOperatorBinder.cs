using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class UnaryOperatorBinder
{
	private readonly Func<QueryToken, QueryNode> bindMethod;

	internal UnaryOperatorBinder(Func<QueryToken, QueryNode> bindMethod)
	{
		this.bindMethod = bindMethod;
	}

	internal QueryNode BindUnaryOperator(UnaryOperatorToken unaryOperatorToken)
	{
		ExceptionUtils.CheckArgumentNotNull(unaryOperatorToken, "unaryOperatorToken");
		SingleValueNode operandFromToken = GetOperandFromToken(unaryOperatorToken);
		IEdmTypeReference targetTypeReference = PromoteOperandType(operandFromToken, unaryOperatorToken.OperatorKind);
		operandFromToken = MetadataBindingUtils.ConvertToTypeIfNeeded(operandFromToken, targetTypeReference);
		return new UnaryOperatorNode(unaryOperatorToken.OperatorKind, operandFromToken);
	}

	private static IEdmTypeReference PromoteOperandType(SingleValueNode operand, UnaryOperatorKind unaryOperatorKind)
	{
		IEdmTypeReference typeReference = operand.TypeReference;
		if (!TypePromotionUtils.PromoteOperandType(unaryOperatorKind, ref typeReference))
		{
			string p = ((operand.TypeReference == null) ? "<null>" : ExtensionMethods.FullName(operand.TypeReference));
			throw new ODataException(Strings.MetadataBinder_IncompatibleOperandError(p, unaryOperatorKind));
		}
		return typeReference;
	}

	private SingleValueNode GetOperandFromToken(UnaryOperatorToken unaryOperatorToken)
	{
		if (!(bindMethod(unaryOperatorToken.Operand) is SingleValueNode result))
		{
			throw new ODataException(Strings.MetadataBinder_UnaryOperatorOperandNotSingleValue(unaryOperatorToken.OperatorKind.ToString()));
		}
		return result;
	}
}
