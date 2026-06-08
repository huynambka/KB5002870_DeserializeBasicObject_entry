using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

internal sealed class NodeToStringBuilder : QueryNodeVisitor<string>
{
	private bool searchFlag;

	public override string Visit(AllNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslateNode(node.Source) + "/" + "all" + "(" + node.CurrentRangeVariable.Name + ":" + TranslateNode(node.Body) + ")";
	}

	public override string Visit(AnyNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		if (node.CurrentRangeVariable == null && node.Body.Kind == QueryNodeKind.Constant)
		{
			return TranslateNode(node.Source) + "/" + "any" + "(" + ")";
		}
		return TranslateNode(node.Source) + "/" + "any" + "(" + node.CurrentRangeVariable.Name + ":" + TranslateNode(node.Body) + ")";
	}

	public override string Visit(BinaryOperatorNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		string text = TranslateNode(node.Left);
		if (node.Left.Kind == QueryNodeKind.BinaryOperator && TranslateBinaryOperatorPriority(((BinaryOperatorNode)node.Left).OperatorKind) < TranslateBinaryOperatorPriority(node.OperatorKind))
		{
			text = "(" + text + ")";
		}
		string text2 = TranslateNode(node.Right);
		if (node.Right.Kind == QueryNodeKind.BinaryOperator && TranslateBinaryOperatorPriority(((BinaryOperatorNode)node.Right).OperatorKind) < TranslateBinaryOperatorPriority(node.OperatorKind))
		{
			text2 = "(" + text2 + ")";
		}
		return text + ' ' + BinaryOperatorNodeToString(node.OperatorKind) + ' ' + text2;
	}

	public override string Visit(CountNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		string text = TranslateNode(node.Source);
		return text + "/" + "$count";
	}

	public override string Visit(CollectionNavigationNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, ((IEdmNamedElement)node.NavigationProperty).Name, node.NavigationSource);
	}

	public override string Visit(CollectionPropertyAccessNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, ((IEdmNamedElement)node.Property).Name);
	}

	public override string Visit(CollectionComplexNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, ((IEdmNamedElement)node.Property).Name);
	}

	public override string Visit(ConstantNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		if (node.Value == null)
		{
			return "null";
		}
		return node.LiteralText;
	}

	public override string Visit(ConvertNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslateNode(node.Source);
	}

	public override string Visit(CollectionResourceCastNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, ((object)((IEdmTypeReference)node.ItemStructuredType).Definition).ToString());
	}

	public override string Visit(ResourceRangeVariableReferenceNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		if (node.Name == "$it")
		{
			return string.Empty;
		}
		return node.Name;
	}

	public override string Visit(NonResourceRangeVariableReferenceNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return node.Name;
	}

	public override string Visit(SingleResourceCastNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, ((object)((IEdmTypeReference)node.StructuredTypeReference).Definition).ToString());
	}

	public override string Visit(SingleNavigationNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, ((IEdmNamedElement)node.NavigationProperty).Name, node.NavigationSource);
	}

	public override string Visit(SingleResourceFunctionCallNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		string text = node.Name;
		if (node.Source != null)
		{
			text = TranslatePropertyAccess(node.Source, text);
		}
		return TranslateFunctionCall(text, node.Parameters);
	}

	public override string Visit(SingleValueFunctionCallNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		string text = node.Name;
		if (node.Source != null)
		{
			text = TranslatePropertyAccess(node.Source, text);
		}
		return TranslateFunctionCall(text, node.Parameters);
	}

	public override string Visit(CollectionFunctionCallNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		string text = node.Name;
		if (node.Source != null)
		{
			text = TranslatePropertyAccess(node.Source, text);
		}
		return TranslateFunctionCall(text, node.Parameters);
	}

	public override string Visit(CollectionResourceFunctionCallNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		string text = node.Name;
		if (node.Source != null)
		{
			text = TranslatePropertyAccess(node.Source, text);
		}
		return TranslateFunctionCall(text, node.Parameters);
	}

	public override string Visit(SingleValueOpenPropertyAccessNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, node.Name);
	}

	public override string Visit(CollectionOpenPropertyAccessNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, node.Name);
	}

	public override string Visit(SingleValuePropertyAccessNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, ((IEdmNamedElement)node.Property).Name);
	}

	public override string Visit(SingleComplexNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return TranslatePropertyAccess(node.Source, ((IEdmNamedElement)node.Property).Name);
	}

	public override string Visit(ParameterAliasNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return node.Alias;
	}

	public override string Visit(NamedFunctionParameterNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		return node.Name + "=" + TranslateNode(node.Value);
	}

	public override string Visit(SearchTermNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		if (!IsValidSearchWord(node.Text))
		{
			return "\"" + node.Text + "\"";
		}
		return node.Text;
	}

	public override string Visit(UnaryOperatorNode node)
	{
		ExceptionUtils.CheckArgumentNotNull(node, "node");
		string text = null;
		if (node.OperatorKind == UnaryOperatorKind.Negate)
		{
			text = "-";
		}
		if (node.OperatorKind == UnaryOperatorKind.Not)
		{
			text = ((!searchFlag) ? "not" : "NOT");
		}
		if (node.Operand.Kind == QueryNodeKind.Constant || node.Operand.Kind == QueryNodeKind.SearchTerm)
		{
			return text + ' ' + TranslateNode(node.Operand);
		}
		return text + "(" + TranslateNode(node.Operand) + ")";
	}

	internal static string TranslateLevelsClause(LevelsClause levelsClause)
	{
		return levelsClause.IsMaxLevel ? "max" : levelsClause.Level.ToString(CultureInfo.InvariantCulture);
	}

	internal string TranslateNode(QueryNode node)
	{
		return node.Accept(this);
	}

	internal string TranslateFilterClause(FilterClause filterClause)
	{
		return TranslateNode(filterClause.Expression);
	}

	internal string TranslateOrderByClause(OrderByClause orderByClause)
	{
		string text = TranslateNode(orderByClause.Expression);
		if (orderByClause.Direction == OrderByDirection.Descending)
		{
			text = text + ' ' + "desc";
		}
		orderByClause = orderByClause.ThenBy;
		if (orderByClause == null)
		{
			return text;
		}
		return text + "," + TranslateOrderByClause(orderByClause);
	}

	internal string TranslateSearchClause(SearchClause searchClause)
	{
		searchFlag = true;
		string result = TranslateNode(searchClause.Expression);
		searchFlag = false;
		return result;
	}

	[SuppressMessage("DataWeb.Usage", "AC0018:SystemUriEscapeDataStringRule", Justification = "Values passed to this method are property names and not literals.")]
	internal string TranslateParameterAliasNodes(IDictionary<string, SingleValueNode> dictionary)
	{
		string text = null;
		if (dictionary != null)
		{
			foreach (KeyValuePair<string, SingleValueNode> item in dictionary)
			{
				if (item.Value != null)
				{
					string text2 = TranslateNode(item.Value);
					text = (string.IsNullOrEmpty(text2) ? text : (text + (string.IsNullOrEmpty(text) ? null : "&") + item.Key + "=" + Uri.EscapeDataString(text2)));
				}
			}
		}
		return text;
	}

	private string TranslatePropertyAccess(QueryNode sourceNode, string edmPropertyName, IEdmNavigationSource navigationSource = null)
	{
		ExceptionUtils.CheckArgumentNotNull(sourceNode, "sourceNode");
		ExceptionUtils.CheckArgumentNotNull(edmPropertyName, "edmPropertyName");
		string text = TranslateNode(sourceNode);
		if (!string.IsNullOrEmpty(text))
		{
			return text + "/" + edmPropertyName;
		}
		return edmPropertyName;
	}

	private string TranslateFunctionCall(string functionName, IEnumerable<QueryNode> argumentNodes)
	{
		ExceptionUtils.CheckArgumentNotNull(functionName, "functionName");
		string text = string.Empty;
		foreach (QueryNode argumentNode in argumentNodes)
		{
			text = text + (string.IsNullOrEmpty(text) ? null : ",") + TranslateNode(argumentNode);
		}
		return functionName + "(" + text + ")";
	}

	private string BinaryOperatorNodeToString(BinaryOperatorKind operatorKind)
	{
		switch (operatorKind)
		{
		case BinaryOperatorKind.Has:
			return "has";
		case BinaryOperatorKind.Equal:
			return "eq";
		case BinaryOperatorKind.NotEqual:
			return "ne";
		case BinaryOperatorKind.GreaterThan:
			return "gt";
		case BinaryOperatorKind.GreaterThanOrEqual:
			return "ge";
		case BinaryOperatorKind.LessThan:
			return "lt";
		case BinaryOperatorKind.LessThanOrEqual:
			return "le";
		case BinaryOperatorKind.And:
			if (searchFlag)
			{
				return "AND";
			}
			return "and";
		case BinaryOperatorKind.Or:
			if (searchFlag)
			{
				return "OR";
			}
			return "or";
		case BinaryOperatorKind.Add:
			return "add";
		case BinaryOperatorKind.Subtract:
			return "sub";
		case BinaryOperatorKind.Multiply:
			return "mul";
		case BinaryOperatorKind.Divide:
			return "div";
		case BinaryOperatorKind.Modulo:
			return "mod";
		default:
			return null;
		}
	}

	private static int TranslateBinaryOperatorPriority(BinaryOperatorKind operatorKind)
	{
		switch (operatorKind)
		{
		case BinaryOperatorKind.Or:
			return 1;
		case BinaryOperatorKind.And:
			return 2;
		case BinaryOperatorKind.Equal:
		case BinaryOperatorKind.NotEqual:
		case BinaryOperatorKind.GreaterThan:
		case BinaryOperatorKind.GreaterThanOrEqual:
		case BinaryOperatorKind.LessThan:
		case BinaryOperatorKind.LessThanOrEqual:
			return 3;
		case BinaryOperatorKind.Add:
		case BinaryOperatorKind.Subtract:
			return 4;
		case BinaryOperatorKind.Multiply:
		case BinaryOperatorKind.Divide:
		case BinaryOperatorKind.Modulo:
			return 5;
		case BinaryOperatorKind.Has:
			return 6;
		default:
			return -1;
		}
	}

	private static bool IsValidSearchWord(string text)
	{
		Match match = SearchLexer.InvalidWordPattern.Match(text);
		if (match.Success || string.Equals(text, "AND") || string.Equals(text, "OR") || string.Equals(text, "NOT"))
		{
			return false;
		}
		return true;
	}
}
