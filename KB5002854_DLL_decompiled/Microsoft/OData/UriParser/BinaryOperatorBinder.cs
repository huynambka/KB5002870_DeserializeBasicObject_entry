using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class BinaryOperatorBinder
{
	private readonly Func<QueryToken, QueryNode> bindMethod;

	private readonly ODataUriResolver resolver;

	internal BinaryOperatorBinder(Func<QueryToken, QueryNode> bindMethod, ODataUriResolver resolver)
	{
		this.bindMethod = bindMethod;
		this.resolver = resolver;
	}

	internal QueryNode BindBinaryOperator(BinaryOperatorToken binaryOperatorToken)
	{
		ExceptionUtils.CheckArgumentNotNull(binaryOperatorToken, "binaryOperatorToken");
		SingleValueNode leftNode = GetOperandFromToken(binaryOperatorToken.OperatorKind, binaryOperatorToken.Left);
		SingleValueNode rightNode = GetOperandFromToken(binaryOperatorToken.OperatorKind, binaryOperatorToken.Right);
		resolver.PromoteBinaryOperandTypes(binaryOperatorToken.OperatorKind, ref leftNode, ref rightNode, out var typeReference);
		return new BinaryOperatorNode(binaryOperatorToken.OperatorKind, leftNode, rightNode, typeReference);
	}

	internal static void PromoteOperandTypes(BinaryOperatorKind binaryOperatorKind, ref SingleValueNode left, ref SingleValueNode right, TypeFacetsPromotionRules facetsPromotionRules)
	{
		if (!TypePromotionUtils.PromoteOperandTypes(binaryOperatorKind, left, right, out var left2, out var right2, facetsPromotionRules))
		{
			string p = ((left.TypeReference == null) ? "<null>" : ExtensionMethods.FullName(left.TypeReference));
			string p2 = ((right.TypeReference == null) ? "<null>" : ExtensionMethods.FullName(right.TypeReference));
			throw new ODataException(Strings.MetadataBinder_IncompatibleOperandsError(p, p2, binaryOperatorKind));
		}
		left = MetadataBindingUtils.ConvertToTypeIfNeeded(left, left2);
		right = MetadataBindingUtils.ConvertToTypeIfNeeded(right, right2);
	}

	private SingleValueNode GetOperandFromToken(BinaryOperatorKind operatorKind, QueryToken queryToken)
	{
		if (!(bindMethod(queryToken) is SingleValueNode result))
		{
			throw new ODataException(Strings.MetadataBinder_BinaryOperatorOperandNotSingleValue(operatorKind.ToString()));
		}
		return result;
	}
}
