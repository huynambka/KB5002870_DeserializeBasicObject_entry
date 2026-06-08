using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Routing;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public class ParameterAliasNodeTranslator : QueryNodeVisitor<QueryNode>
{
	private IDictionary<string, SingleValueNode> _parameterAliasNode;

	public ParameterAliasNodeTranslator(IDictionary<string, SingleValueNode> parameterAliasNodes)
	{
		if (parameterAliasNodes == null)
		{
			throw Error.ArgumentNull("parameterAliasNodes");
		}
		_parameterAliasNode = parameterAliasNodes;
	}

	public override QueryNode Visit(AllNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		AllNode val = new AllNode(((LambdaNode)nodeIn).RangeVariables, ((LambdaNode)nodeIn).CurrentRangeVariable);
		if (((LambdaNode)nodeIn).Source != null)
		{
			((LambdaNode)val).Source = (CollectionNode)((QueryNode)((LambdaNode)nodeIn).Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this);
		}
		if (((LambdaNode)nodeIn).Body != null)
		{
			((LambdaNode)val).Body = (SingleValueNode)((QueryNode)((LambdaNode)nodeIn).Body).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this);
		}
		return (QueryNode)(object)val;
	}

	public override QueryNode Visit(AnyNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		AnyNode val = new AnyNode(((LambdaNode)nodeIn).RangeVariables, ((LambdaNode)nodeIn).CurrentRangeVariable);
		if (((LambdaNode)nodeIn).Source != null)
		{
			((LambdaNode)val).Source = (CollectionNode)((QueryNode)((LambdaNode)nodeIn).Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this);
		}
		if (((LambdaNode)nodeIn).Body != null)
		{
			((LambdaNode)val).Body = (SingleValueNode)((QueryNode)((LambdaNode)nodeIn).Body).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this);
		}
		return (QueryNode)(object)val;
	}

	public override QueryNode Visit(BinaryOperatorNode nodeIn)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_002d: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		return (QueryNode)new BinaryOperatorNode(nodeIn.OperatorKind, (SingleValueNode)((QueryNode)nodeIn.Left).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), (SingleValueNode)((QueryNode)nodeIn.Right).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this));
	}

	public override QueryNode Visit(CollectionFunctionCallNode nodeIn)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		return (QueryNode)new CollectionFunctionCallNode(nodeIn.Name, nodeIn.Functions, nodeIn.Parameters.Select((QueryNode p) => p.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this)), ((CollectionNode)nodeIn).CollectionType, (nodeIn.Source == null) ? null : nodeIn.Source.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this));
	}

	public override QueryNode Visit(CollectionNavigationNode nodeIn)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (nodeIn.Source != null)
		{
			return (QueryNode)new CollectionNavigationNode((SingleResourceNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), nodeIn.NavigationProperty, (IEdmPathExpression)(((object)nodeIn.BindingPath) ?? ((object)new EdmPathExpression(((IEdmNamedElement)nodeIn.NavigationProperty).Name))));
		}
		return (QueryNode)(object)nodeIn;
	}

	public override QueryNode Visit(CollectionOpenPropertyAccessNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		return (QueryNode)new CollectionOpenPropertyAccessNode((SingleValueNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), nodeIn.Name);
	}

	public override QueryNode Visit(CollectionComplexNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		return (QueryNode)new CollectionComplexNode((SingleResourceNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), nodeIn.Property);
	}

	public override QueryNode Visit(CollectionPropertyAccessNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		return (QueryNode)new CollectionPropertyAccessNode((SingleValueNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), nodeIn.Property);
	}

	public override QueryNode Visit(ConstantNode nodeIn)
	{
		return (QueryNode)(object)nodeIn;
	}

	public override QueryNode Visit(ConvertNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		return (QueryNode)new ConvertNode((SingleValueNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), ((SingleValueNode)nodeIn).TypeReference);
	}

	public override QueryNode Visit(CollectionResourceCastNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0026: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		return (QueryNode)new CollectionResourceCastNode((CollectionResourceNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), (IEdmStructuredType)((CollectionNode)nodeIn).ItemType.Definition);
	}

	public override QueryNode Visit(CollectionResourceFunctionCallNode nodeIn)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		return (QueryNode)new CollectionResourceFunctionCallNode(nodeIn.Name, nodeIn.Functions, nodeIn.Parameters.Select((QueryNode p) => p.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this)), ((CollectionNode)nodeIn).CollectionType, (IEdmEntitySetBase)((CollectionResourceNode)nodeIn).NavigationSource, (nodeIn.Source == null) ? null : nodeIn.Source.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this));
	}

	public override QueryNode Visit(ResourceRangeVariableReferenceNode nodeIn)
	{
		return (QueryNode)(object)nodeIn;
	}

	public override QueryNode Visit(NamedFunctionParameterNode nodeIn)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		return (QueryNode)new NamedFunctionParameterNode(nodeIn.Name, (nodeIn.Value == null) ? null : nodeIn.Value.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this));
	}

	public override QueryNode Visit(NonResourceRangeVariableReferenceNode nodeIn)
	{
		return (QueryNode)(object)nodeIn;
	}

	public override QueryNode Visit(ParameterAliasNode nodeIn)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SingleValueNode val = ODataPathSegmentTranslator.TranslateParameterAlias((SingleValueNode)(object)nodeIn, _parameterAliasNode);
		if (val == null)
		{
			return (QueryNode)new ConstantNode((object)null);
		}
		return ((QueryNode)val).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this);
	}

	public override QueryNode Visit(SearchTermNode nodeIn)
	{
		return (QueryNode)(object)nodeIn;
	}

	public override QueryNode Visit(SingleResourceCastNode nodeIn)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002e: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (nodeIn.Source != null)
		{
			return (QueryNode)new SingleResourceCastNode((SingleResourceNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), (IEdmStructuredType)((SingleValueNode)nodeIn).TypeReference.Definition);
		}
		return (QueryNode)(object)nodeIn;
	}

	public override QueryNode Visit(SingleResourceFunctionCallNode nodeIn)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		return (QueryNode)new SingleResourceFunctionCallNode(nodeIn.Name, nodeIn.Functions, nodeIn.Parameters.Select((QueryNode p) => p.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this)), ((SingleResourceNode)nodeIn).StructuredTypeReference, ((SingleResourceNode)nodeIn).NavigationSource, (nodeIn.Source == null) ? null : nodeIn.Source.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this));
	}

	public override QueryNode Visit(SingleNavigationNode nodeIn)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (nodeIn.Source != null)
		{
			return (QueryNode)new SingleNavigationNode((SingleResourceNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), nodeIn.NavigationProperty, (IEdmPathExpression)(((object)nodeIn.BindingPath) ?? ((object)new EdmPathExpression(((IEdmNamedElement)nodeIn.NavigationProperty).Name))));
		}
		return (QueryNode)(object)nodeIn;
	}

	public override QueryNode Visit(SingleValueFunctionCallNode nodeIn)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		return (QueryNode)new SingleValueFunctionCallNode(nodeIn.Name, nodeIn.Functions, nodeIn.Parameters.Select((QueryNode p) => p.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this)), ((SingleValueNode)nodeIn).TypeReference, (nodeIn.Source == null) ? null : nodeIn.Source.Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this));
	}

	public override QueryNode Visit(SingleValueOpenPropertyAccessNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		return (QueryNode)new SingleValueOpenPropertyAccessNode((SingleValueNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), nodeIn.Name);
	}

	public override QueryNode Visit(SingleValuePropertyAccessNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		return (QueryNode)new SingleValuePropertyAccessNode((SingleValueNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), nodeIn.Property);
	}

	public override QueryNode Visit(SingleComplexNode nodeIn)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		return (QueryNode)new SingleComplexNode((SingleResourceNode)((QueryNode)nodeIn.Source).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this), nodeIn.Property);
	}

	public override QueryNode Visit(UnaryOperatorNode nodeIn)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		return (QueryNode)new UnaryOperatorNode(nodeIn.OperatorKind, (SingleValueNode)((QueryNode)nodeIn.Operand).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)this));
	}
}
