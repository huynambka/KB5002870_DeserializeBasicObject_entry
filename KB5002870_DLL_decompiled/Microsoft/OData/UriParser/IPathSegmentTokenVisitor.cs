namespace Microsoft.OData.UriParser;

internal interface IPathSegmentTokenVisitor<T>
{
	T Visit(SystemToken tokenIn);

	T Visit(NonSystemToken tokenIn);
}
internal interface IPathSegmentTokenVisitor
{
	void Visit(SystemToken tokenIn);

	void Visit(NonSystemToken tokenIn);
}
