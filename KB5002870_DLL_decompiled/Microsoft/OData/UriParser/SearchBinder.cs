namespace Microsoft.OData.UriParser;

internal sealed class SearchBinder
{
	private readonly MetadataBinder.QueryTokenVisitor bindMethod;

	internal SearchBinder(MetadataBinder.QueryTokenVisitor bindMethod)
	{
		this.bindMethod = bindMethod;
	}

	internal SearchClause BindSearch(QueryToken search)
	{
		ExceptionUtils.CheckArgumentNotNull(search, "filter");
		QueryNode queryNode = bindMethod(search);
		SingleValueNode expression = queryNode as SingleValueNode;
		return new SearchClause(expression);
	}
}
