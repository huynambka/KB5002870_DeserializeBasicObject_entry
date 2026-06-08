using Microsoft.OData.UriParser.Aggregation;

namespace Microsoft.OData.UriParser;

internal interface ISyntacticTreeVisitor<T>
{
	T Visit(AllToken tokenIn);

	T Visit(AnyToken tokenIn);

	T Visit(BinaryOperatorToken tokenIn);

	T Visit(DottedIdentifierToken tokenIn);

	T Visit(ExpandToken tokenIn);

	T Visit(ExpandTermToken tokenIn);

	T Visit(FunctionCallToken tokenIn);

	T Visit(LambdaToken tokenIn);

	T Visit(LiteralToken tokenIn);

	T Visit(InnerPathToken tokenIn);

	T Visit(OrderByToken tokenIn);

	T Visit(EndPathToken tokenIn);

	T Visit(CustomQueryOptionToken tokenIn);

	T Visit(RangeVariableToken tokenIn);

	T Visit(SelectToken tokenIn);

	T Visit(StarToken tokenIn);

	T Visit(UnaryOperatorToken tokenIn);

	T Visit(FunctionParameterToken tokenIn);

	T Visit(AggregateToken tokenIn);

	T Visit(AggregateExpressionToken tokenIn);

	T Visit(GroupByToken tokenIn);
}
