using System;

namespace Microsoft.OData.UriParser;

public abstract class QueryNodeVisitor<T>
{
	public virtual T Visit(AllNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(AnyNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(BinaryOperatorNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CountNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CollectionNavigationNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CollectionPropertyAccessNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CollectionOpenPropertyAccessNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(ConstantNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(ConvertNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CollectionResourceCastNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(ResourceRangeVariableReferenceNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(NonResourceRangeVariableReferenceNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SingleResourceCastNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SingleNavigationNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SingleResourceFunctionCallNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SingleValueFunctionCallNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CollectionResourceFunctionCallNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CollectionFunctionCallNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SingleValueOpenPropertyAccessNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SingleValuePropertyAccessNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(UnaryOperatorNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(NamedFunctionParameterNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(ParameterAliasNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SearchTermNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(SingleComplexNode nodeIn)
	{
		throw new NotImplementedException();
	}

	public virtual T Visit(CollectionComplexNode nodeIn)
	{
		throw new NotImplementedException();
	}
}
