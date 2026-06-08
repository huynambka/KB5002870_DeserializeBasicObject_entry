using System;
using Microsoft.OData.UriParser.Aggregation;

namespace Microsoft.OData.UriParser;

internal abstract class SyntacticTreeVisitor<T> : ISyntacticTreeVisitor<T>
{
	public virtual T Visit(AllToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(AnyToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(BinaryOperatorToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(DottedIdentifierToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(ExpandToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(ExpandTermToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(FunctionCallToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(LiteralToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(AggregateToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(GroupByToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(AggregateExpressionToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(LambdaToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(InnerPathToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(OrderByToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(EndPathToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CustomQueryOptionToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(RangeVariableToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SelectToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(StarToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(UnaryOperatorToken tokenIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(FunctionParameterToken tokenIn)
	{
		throw new NotImplementedException();
	}
}
