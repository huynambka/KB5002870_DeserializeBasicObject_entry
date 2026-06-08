using System.Collections.Generic;

namespace Microsoft.OData.UriParser.Aggregation;

public sealed class GroupByTransformationNode : TransformationNode
{
	private readonly CollectionNode source;

	private readonly TransformationNode childTransformations;

	private readonly IEnumerable<GroupByPropertyNode> groupingProperties;

	public IEnumerable<GroupByPropertyNode> GroupingProperties => groupingProperties;

	public TransformationNode ChildTransformations => childTransformations;

	public CollectionNode Source => source;

	public override TransformationNodeKind Kind => TransformationNodeKind.GroupBy;

	public GroupByTransformationNode(IList<GroupByPropertyNode> groupingProperties, TransformationNode childTransformations, CollectionNode source)
	{
		ExceptionUtils.CheckArgumentNotNull(groupingProperties, "groupingProperties");
		this.groupingProperties = groupingProperties;
		this.childTransformations = childTransformations;
		this.source = source;
	}
}
