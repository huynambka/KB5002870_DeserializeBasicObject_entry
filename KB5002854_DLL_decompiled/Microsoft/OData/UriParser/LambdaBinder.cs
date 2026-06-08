using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class LambdaBinder
{
	private readonly MetadataBinder.QueryTokenVisitor bindMethod;

	internal LambdaBinder(MetadataBinder.QueryTokenVisitor bindMethod)
	{
		ExceptionUtils.CheckArgumentNotNull(bindMethod, "bindMethod");
		this.bindMethod = bindMethod;
	}

	internal LambdaNode BindLambdaToken(LambdaToken lambdaToken, BindingState state)
	{
		ExceptionUtils.CheckArgumentNotNull(lambdaToken, "LambdaToken");
		ExceptionUtils.CheckArgumentNotNull(state, "state");
		CollectionNode collectionNode = BindParentToken(lambdaToken.Parent);
		RangeVariable rangeVariable = null;
		if (lambdaToken.Parameter != null)
		{
			rangeVariable = NodeFactory.CreateParameterNode(lambdaToken.Parameter, collectionNode);
			state.RangeVariables.Push(rangeVariable);
		}
		SingleValueNode lambdaExpression = BindExpressionToken(lambdaToken.Expression);
		LambdaNode result = NodeFactory.CreateLambdaNode(state, collectionNode, lambdaExpression, rangeVariable, lambdaToken.Kind);
		if (rangeVariable != null)
		{
			state.RangeVariables.Pop();
		}
		return result;
	}

	private CollectionNode BindParentToken(QueryToken queryToken)
	{
		QueryNode queryNode = bindMethod(queryToken);
		if (!(queryNode is CollectionNode result))
		{
			if (!(queryNode is SingleValueOpenPropertyAccessNode singleValueOpenPropertyAccessNode))
			{
				throw new ODataException(Strings.MetadataBinder_LambdaParentMustBeCollection);
			}
			return new CollectionOpenPropertyAccessNode(singleValueOpenPropertyAccessNode.Source, singleValueOpenPropertyAccessNode.Name);
		}
		return result;
	}

	private SingleValueNode BindExpressionToken(QueryToken queryToken)
	{
		if (!(bindMethod(queryToken) is SingleValueNode singleValueNode))
		{
			throw new ODataException(Strings.MetadataBinder_AnyAllExpressionNotSingleValue);
		}
		IEdmTypeReference edmTypeReference = singleValueNode.GetEdmTypeReference();
		if (edmTypeReference != null && !EdmTypeSemantics.IsBoolean((IEdmTypeReference)(object)EdmTypeSemantics.AsPrimitive(edmTypeReference)))
		{
			throw new ODataException(Strings.MetadataBinder_AnyAllExpressionNotSingleValue);
		}
		return singleValueNode;
	}
}
