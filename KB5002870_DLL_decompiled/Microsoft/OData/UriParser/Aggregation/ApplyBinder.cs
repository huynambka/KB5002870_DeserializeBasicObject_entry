using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser.Aggregation;

internal sealed class ApplyBinder
{
	private MetadataBinder.QueryTokenVisitor bindMethod;

	private BindingState state;

	private FilterBinder filterBinder;

	private IEnumerable<AggregateExpression> aggregateExpressionsCache;

	public ApplyBinder(MetadataBinder.QueryTokenVisitor bindMethod, BindingState state)
	{
		this.bindMethod = bindMethod;
		this.state = state;
		filterBinder = new FilterBinder(bindMethod, state);
	}

	public ApplyClause BindApply(IEnumerable<QueryToken> tokens)
	{
		ExceptionUtils.CheckArgumentNotNull(tokens, "tokens");
		List<TransformationNode> list = new List<TransformationNode>();
		foreach (QueryToken token in tokens)
		{
			switch (token.Kind)
			{
			case QueryTokenKind.Aggregate:
			{
				AggregateTransformationNode aggregateTransformationNode = BindAggregateToken((AggregateToken)token);
				list.Add(aggregateTransformationNode);
				aggregateExpressionsCache = aggregateTransformationNode.Expressions;
				state.AggregatedPropertyNames = aggregateTransformationNode.Expressions.Select((AggregateExpression statement) => statement.Alias).ToList();
				break;
			}
			case QueryTokenKind.AggregateGroupBy:
			{
				GroupByTransformationNode item2 = BindGroupByToken((GroupByToken)token);
				list.Add(item2);
				break;
			}
			default:
			{
				FilterClause filterClause = filterBinder.BindFilter(token);
				FilterTransformationNode item = new FilterTransformationNode(filterClause);
				list.Add(item);
				break;
			}
			}
		}
		return new ApplyClause(list);
	}

	private AggregateTransformationNode BindAggregateToken(AggregateToken token)
	{
		List<AggregateExpression> list = new List<AggregateExpression>();
		foreach (AggregateExpressionToken expression in token.Expressions)
		{
			list.Add(BindAggregateExpressionToken(expression));
		}
		return new AggregateTransformationNode(list);
	}

	private AggregateExpression BindAggregateExpressionToken(AggregateExpressionToken token)
	{
		if (!(bindMethod(token.Expression) is SingleValueNode expression))
		{
			throw new ODataException(Strings.ApplyBinder_AggregateExpressionNotSingleValue(token.Expression));
		}
		IEdmTypeReference typeReference = CreateAggregateExpressionTypeReference(expression, token.Method);
		return new AggregateExpression(expression, token.Method, token.Alias, typeReference);
	}

	private IEdmTypeReference CreateAggregateExpressionTypeReference(SingleValueNode expression, AggregationMethod withVerb)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected I4, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		IEdmTypeReference val = expression.TypeReference;
		if (val == null && aggregateExpressionsCache != null && expression is SingleValueOpenPropertyAccessNode singleValueOpenPropertyAccessNode)
		{
			val = GetTypeReferenceByPropertyName(singleValueOpenPropertyAccessNode.Name);
		}
		switch (withVerb)
		{
		case AggregationMethod.Average:
		{
			EdmPrimitiveTypeKind val2 = EdmTypeSemantics.PrimitiveKind(val);
			EdmPrimitiveTypeKind val3 = val2;
			switch (val3 - 5)
			{
			case 1:
			case 4:
			case 5:
				return (IEdmTypeReference)(object)EdmCoreModel.Instance.GetPrimitive((EdmPrimitiveTypeKind)6, val.IsNullable);
			case 0:
				return (IEdmTypeReference)(object)EdmCoreModel.Instance.GetPrimitive((EdmPrimitiveTypeKind)5, val.IsNullable);
			default:
				throw new ODataException(Strings.ApplyBinder_AggregateExpressionIncompatibleTypeForMethod(expression, val2));
			}
		}
		case AggregationMethod.CountDistinct:
			return (IEdmTypeReference)(object)EdmCoreModel.Instance.GetPrimitive((EdmPrimitiveTypeKind)10, false);
		case AggregationMethod.Sum:
		case AggregationMethod.Min:
		case AggregationMethod.Max:
			return val;
		default:
			throw new ODataException(Strings.ApplyBinder_UnsupportedAggregateMethod(withVerb));
		}
	}

	private IEdmTypeReference GetTypeReferenceByPropertyName(string name)
	{
		return aggregateExpressionsCache.First((AggregateExpression statement) => statement.Alias.Equals(name)).TypeReference;
	}

	private GroupByTransformationNode BindGroupByToken(GroupByToken token)
	{
		List<GroupByPropertyNode> list = new List<GroupByPropertyNode>();
		foreach (EndPathToken property in token.Properties)
		{
			QueryNode queryNode = bindMethod(property);
			SingleValuePropertyAccessNode singleValuePropertyAccessNode = queryNode as SingleValuePropertyAccessNode;
			SingleComplexNode singleComplexNode = queryNode as SingleComplexNode;
			if (singleValuePropertyAccessNode != null)
			{
				RegisterProperty(list, ReversePropertyPath(singleValuePropertyAccessNode));
				continue;
			}
			if (singleComplexNode != null)
			{
				RegisterProperty(list, ReversePropertyPath(singleComplexNode));
				continue;
			}
			if (queryNode is SingleValueOpenPropertyAccessNode singleValueOpenPropertyAccessNode)
			{
				IEdmTypeReference typeReferenceByPropertyName = GetTypeReferenceByPropertyName(singleValueOpenPropertyAccessNode.Name);
				list.Add(new GroupByPropertyNode(singleValueOpenPropertyAccessNode.Name, singleValueOpenPropertyAccessNode, typeReferenceByPropertyName));
				continue;
			}
			throw new ODataException(Strings.ApplyBinder_GroupByPropertyNotPropertyAccessValue(property.Identifier));
		}
		TransformationNode transformationNode = null;
		if (token.Child != null)
		{
			if (token.Child.Kind != QueryTokenKind.Aggregate)
			{
				throw new ODataException(Strings.ApplyBinder_UnsupportedGroupByChild(token.Child.Kind));
			}
			transformationNode = BindAggregateToken((AggregateToken)token.Child);
			aggregateExpressionsCache = ((AggregateTransformationNode)transformationNode).Expressions;
			state.AggregatedPropertyNames = aggregateExpressionsCache.Select((AggregateExpression statement) => statement.Alias).ToList();
		}
		return new GroupByTransformationNode(list, transformationNode, null);
	}

	private static bool IsPropertyNode(SingleValueNode node)
	{
		if (node.Kind != QueryNodeKind.SingleValuePropertyAccess && node.Kind != QueryNodeKind.SingleComplexNode)
		{
			return node.Kind == QueryNodeKind.SingleNavigationNode;
		}
		return true;
	}

	private static Stack<SingleValueNode> ReversePropertyPath(SingleValueNode node)
	{
		Stack<SingleValueNode> stack = new Stack<SingleValueNode>();
		do
		{
			stack.Push(node);
			if (node.Kind == QueryNodeKind.SingleValuePropertyAccess)
			{
				node = ((SingleValuePropertyAccessNode)node).Source;
			}
			else if (node.Kind == QueryNodeKind.SingleComplexNode)
			{
				node = ((SingleComplexNode)node).Source;
			}
			else if (node.Kind == QueryNodeKind.SingleNavigationNode)
			{
				node = ((SingleNavigationNode)node).NavigationSource as SingleValueNode;
			}
		}
		while (node != null && IsPropertyNode(node));
		return stack;
	}

	private static void RegisterProperty(IList<GroupByPropertyNode> properties, Stack<SingleValueNode> propertyStack)
	{
		SingleValueNode singleValueNode = propertyStack.Pop();
		string propertyName = GetNodePropertyName(singleValueNode);
		if (propertyStack.Count != 0)
		{
			GroupByPropertyNode groupByPropertyNode = properties.FirstOrDefault((GroupByPropertyNode p) => p.Name == propertyName);
			if (groupByPropertyNode == null)
			{
				groupByPropertyNode = new GroupByPropertyNode(propertyName, null);
				properties.Add(groupByPropertyNode);
			}
			RegisterProperty(groupByPropertyNode.ChildTransformations, propertyStack);
		}
		else
		{
			properties.Add(new GroupByPropertyNode(propertyName, singleValueNode, singleValueNode.TypeReference));
		}
	}

	private static string GetNodePropertyName(SingleValueNode property)
	{
		if (property.Kind == QueryNodeKind.SingleValuePropertyAccess)
		{
			return ((IEdmNamedElement)((SingleValuePropertyAccessNode)property).Property).Name;
		}
		if (property.Kind == QueryNodeKind.SingleComplexNode)
		{
			return ((IEdmNamedElement)((SingleComplexNode)property).Property).Name;
		}
		if (property.Kind == QueryNodeKind.SingleNavigationNode)
		{
			return ((IEdmNamedElement)((SingleNavigationNode)property).NavigationProperty).Name;
		}
		throw new NotSupportedException();
	}
}
