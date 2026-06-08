using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.OData.UriParser.Aggregation;

public sealed class ApplyClause
{
	private readonly IEnumerable<TransformationNode> transformations;

	private readonly IEnumerable<AggregateExpression> lastAggregateExpressions;

	private readonly IEnumerable<GroupByPropertyNode> lastGroupByPropertyNodes;

	public IEnumerable<TransformationNode> Transformations => transformations;

	public ApplyClause(IList<TransformationNode> transformations)
	{
		ExceptionUtils.CheckArgumentNotNull(transformations, "transformations");
		this.transformations = transformations;
		for (int num = transformations.Count - 1; num >= 0; num--)
		{
			if (transformations[num].Kind == TransformationNodeKind.Aggregate)
			{
				lastAggregateExpressions = (transformations[num] as AggregateTransformationNode).Expressions;
				break;
			}
			if (transformations[num].Kind == TransformationNodeKind.GroupBy)
			{
				GroupByTransformationNode groupByTransformationNode = transformations[num] as GroupByTransformationNode;
				lastGroupByPropertyNodes = groupByTransformationNode.GroupingProperties;
				TransformationNode childTransformations = groupByTransformationNode.ChildTransformations;
				if (childTransformations != null && childTransformations.Kind == TransformationNodeKind.Aggregate)
				{
					lastAggregateExpressions = (childTransformations as AggregateTransformationNode).Expressions;
				}
				break;
			}
		}
	}

	internal string GetContextUri()
	{
		return CreatePropertiesUriSegment(lastGroupByPropertyNodes, lastAggregateExpressions);
	}

	internal List<string> GetLastAggregatedPropertyNames()
	{
		if (lastAggregateExpressions != null)
		{
			return lastAggregateExpressions.Select((AggregateExpression statement) => statement.Alias).ToList();
		}
		return null;
	}

	private string CreatePropertiesUriSegment(IEnumerable<GroupByPropertyNode> groupByPropertyNodes, IEnumerable<AggregateExpression> aggregateExpressions)
	{
		string empty = string.Empty;
		if (groupByPropertyNodes != null)
		{
			string[] value = groupByPropertyNodes.Select((GroupByPropertyNode prop) => prop.Name + CreatePropertiesUriSegment(prop.ChildTransformations, null)).ToArray();
			empty = string.Join(",", value);
			empty = ((aggregateExpressions == null) ? empty : string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2]
			{
				empty,
				CreateAggregatePropertiesUriSegment(aggregateExpressions)
			}));
		}
		else
		{
			empty = ((aggregateExpressions == null) ? string.Empty : CreateAggregatePropertiesUriSegment(aggregateExpressions));
		}
		if (!string.IsNullOrEmpty(empty))
		{
			return '(' + empty + ')';
		}
		return empty;
	}

	private static string CreateAggregatePropertiesUriSegment(IEnumerable<AggregateExpression> aggregateExpressions)
	{
		if (aggregateExpressions != null)
		{
			return string.Join(",", aggregateExpressions.Select((AggregateExpression statement) => statement.Alias).ToArray());
		}
		return string.Empty;
	}
}
