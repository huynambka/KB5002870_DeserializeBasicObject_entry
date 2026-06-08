namespace Microsoft.OData.UriParser.Aggregation;

public sealed class FilterTransformationNode : TransformationNode
{
	private readonly FilterClause filterClause;

	public FilterClause FilterClause => filterClause;

	public override TransformationNodeKind Kind => TransformationNodeKind.Filter;

	public FilterTransformationNode(FilterClause filterClause)
	{
		ExceptionUtils.CheckArgumentNotNull(filterClause, "filterClause");
		this.filterClause = filterClause;
	}
}
