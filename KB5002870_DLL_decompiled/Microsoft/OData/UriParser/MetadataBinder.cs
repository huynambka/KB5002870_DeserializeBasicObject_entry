using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "Keeping the visitor in one place makes sense.")]
internal class MetadataBinder
{
	internal delegate QueryNode QueryTokenVisitor(QueryToken token);

	private BindingState bindingState;

	internal BindingState BindingState
	{
		get
		{
			return bindingState;
		}
		private set
		{
			bindingState = value;
		}
	}

	internal MetadataBinder(BindingState initialState)
	{
		ExceptionUtils.CheckArgumentNotNull(initialState, "initialState");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(initialState.Model, "initialState.Model");
		BindingState = initialState;
	}

	public static long? ProcessSkip(long? skip)
	{
		if (skip.HasValue)
		{
			if (skip < 0)
			{
				throw new ODataException(Strings.MetadataBinder_SkipRequiresNonNegativeInteger(skip.ToString()));
			}
			return skip;
		}
		return null;
	}

	public static long? ProcessTop(long? top)
	{
		if (top.HasValue)
		{
			if (top < 0)
			{
				throw new ODataException(Strings.MetadataBinder_TopRequiresNonNegativeInteger(top.ToString()));
			}
			return top;
		}
		return null;
	}

	public static List<QueryNode> ProcessQueryOptions(BindingState bindingState, QueryTokenVisitor bindMethod)
	{
		List<QueryNode> list = new List<QueryNode>();
		foreach (CustomQueryOptionToken queryOption in bindingState.QueryOptions)
		{
			QueryNode queryNode = bindMethod(queryOption);
			if (queryNode != null)
			{
				list.Add(queryNode);
			}
		}
		bindingState.QueryOptions = null;
		return list;
	}

	protected internal QueryNode Bind(QueryToken token)
	{
		ExceptionUtils.CheckArgumentNotNull(token, "token");
		BindingState.RecurseEnter();
		QueryNode queryNode = token.Kind switch
		{
			QueryTokenKind.Any => BindAnyAll((AnyToken)token), 
			QueryTokenKind.All => BindAnyAll((AllToken)token), 
			QueryTokenKind.InnerPath => BindInnerPathSegment((InnerPathToken)token), 
			QueryTokenKind.Literal => BindLiteral((LiteralToken)token), 
			QueryTokenKind.StringLiteral => BindStringLiteral((StringLiteralToken)token), 
			QueryTokenKind.BinaryOperator => BindBinaryOperator((BinaryOperatorToken)token), 
			QueryTokenKind.UnaryOperator => BindUnaryOperator((UnaryOperatorToken)token), 
			QueryTokenKind.EndPath => BindEndPath((EndPathToken)token), 
			QueryTokenKind.FunctionCall => BindFunctionCall((FunctionCallToken)token), 
			QueryTokenKind.DottedIdentifier => BindCast((DottedIdentifierToken)token), 
			QueryTokenKind.RangeVariable => BindRangeVariable((RangeVariableToken)token), 
			QueryTokenKind.FunctionParameterAlias => BindParameterAlias((FunctionParameterAliasToken)token), 
			QueryTokenKind.FunctionParameter => BindFunctionParameter((FunctionParameterToken)token), 
			_ => throw new ODataException(Strings.MetadataBinder_UnsupportedQueryTokenKind(token.Kind)), 
		};
		if (queryNode == null)
		{
			throw new ODataException(Strings.MetadataBinder_BoundNodeCannotBeNull(token.Kind));
		}
		BindingState.RecurseLeave();
		return queryNode;
	}

	protected virtual SingleValueNode BindParameterAlias(FunctionParameterAliasToken functionParameterAliasToken)
	{
		ParameterAliasBinder parameterAliasBinder = new ParameterAliasBinder(Bind);
		return parameterAliasBinder.BindParameterAlias(BindingState, functionParameterAliasToken);
	}

	protected virtual QueryNode BindFunctionParameter(FunctionParameterToken token)
	{
		if (token.ParameterName != null)
		{
			return new NamedFunctionParameterNode(token.ParameterName, Bind(token.ValueToken));
		}
		return Bind(token.ValueToken);
	}

	protected virtual QueryNode BindInnerPathSegment(InnerPathToken token)
	{
		InnerPathTokenBinder innerPathTokenBinder = new InnerPathTokenBinder(Bind, BindingState);
		return innerPathTokenBinder.BindInnerPathSegment(token);
	}

	protected virtual SingleValueNode BindRangeVariable(RangeVariableToken rangeVariableToken)
	{
		return RangeVariableBinder.BindRangeVariableToken(rangeVariableToken, BindingState);
	}

	protected virtual QueryNode BindLiteral(LiteralToken literalToken)
	{
		return LiteralBinder.BindLiteral(literalToken);
	}

	protected virtual QueryNode BindBinaryOperator(BinaryOperatorToken binaryOperatorToken)
	{
		BinaryOperatorBinder binaryOperatorBinder = new BinaryOperatorBinder(Bind, BindingState.Configuration.Resolver);
		return binaryOperatorBinder.BindBinaryOperator(binaryOperatorToken);
	}

	protected virtual QueryNode BindUnaryOperator(UnaryOperatorToken unaryOperatorToken)
	{
		UnaryOperatorBinder unaryOperatorBinder = new UnaryOperatorBinder(Bind);
		return unaryOperatorBinder.BindUnaryOperator(unaryOperatorToken);
	}

	protected virtual QueryNode BindCast(DottedIdentifierToken dottedIdentifierToken)
	{
		DottedIdentifierBinder dottedIdentifierBinder = new DottedIdentifierBinder(Bind, BindingState);
		return dottedIdentifierBinder.BindDottedIdentifier(dottedIdentifierToken);
	}

	protected virtual QueryNode BindAnyAll(LambdaToken lambdaToken)
	{
		ExceptionUtils.CheckArgumentNotNull(lambdaToken, "LambdaToken");
		LambdaBinder lambdaBinder = new LambdaBinder(Bind);
		return lambdaBinder.BindLambdaToken(lambdaToken, BindingState);
	}

	protected virtual QueryNode BindEndPath(EndPathToken endPathToken)
	{
		EndPathBinder endPathBinder = new EndPathBinder(Bind, BindingState);
		return endPathBinder.BindEndPath(endPathToken);
	}

	protected virtual QueryNode BindFunctionCall(FunctionCallToken functionCallToken)
	{
		FunctionCallBinder functionCallBinder = new FunctionCallBinder(Bind, BindingState);
		return functionCallBinder.BindFunctionCall(functionCallToken);
	}

	protected virtual QueryNode BindStringLiteral(StringLiteralToken stringLiteralToken)
	{
		return new SearchTermNode(stringLiteralToken.Text);
	}
}
