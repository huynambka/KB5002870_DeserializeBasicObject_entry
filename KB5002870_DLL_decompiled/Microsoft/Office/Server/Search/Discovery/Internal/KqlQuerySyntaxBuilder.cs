using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal class KqlQuerySyntaxBuilder : IAstNodeVisitor
{
	internal const string SubTreeQueryPropertyName = "SubTreeQuery";

	public const int DefaultTokenDistance = 8;

	private string AnnotatedQuery;

	public TreeNode Value { get; private set; }

	public KqlQuerySyntaxBuilder()
	{
		AnnotatedQuery = string.Empty;
	}

	public void Visit(AstAllNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNode val = new AndNode();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AstNode operand in astNode.Operands)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(" AND ");
			}
			operand.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			((GroupNode)val).AddNode(Value);
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		((TreeNode)val)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstAndNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNode val = new AndNode();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AstNode operand in astNode.Operands)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(" AND ");
			}
			operand.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			((GroupNode)val).AddNode(Value);
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		((TreeNode)val)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstImplicitNode astNode)
	{
		StringBuilder stringBuilder = new StringBuilder();
		GetCollapsedAndSortedOperands(astNode, (StringOperatorMode)1, out var nonPropertyNodes, out var propertyNodes);
		TreeNode inputTree = CreateTreeFromNonPropertyNodes(nonPropertyNodes);
		if (!string.IsNullOrEmpty(AnnotatedQuery))
		{
			stringBuilder.Append(AnnotatedQuery);
		}
		inputTree = CreateTreeFromPropertyNodes(inputTree, propertyNodes);
		if (!string.IsNullOrEmpty(AnnotatedQuery) && !string.IsNullOrEmpty(stringBuilder.ToString()))
		{
			stringBuilder.Append(" AND ");
			stringBuilder.Append(AnnotatedQuery);
		}
		Value = inputTree;
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		Value["SubTreeQuery"] = AnnotatedQuery;
	}

	public void Visit(AstAnyNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OrNode val = new OrNode();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AstNode operand in astNode.Operands)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(" OR ");
			}
			operand.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			((GroupNode)val).AddNode(Value);
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		((TreeNode)val)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstArgumentsNode node)
	{
	}

	public void Visit(AstNoneNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		NotNode val = new NotNode();
		OrNode val2 = new OrNode();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AstNode operand in astNode.Operands)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(" OR ");
			}
			operand.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			((GroupNode)val2).AddNode(Value);
		}
		EncloseWithParantheses(stringBuilder);
		stringBuilder.Insert(0, "NOT");
		AnnotatedQuery = stringBuilder.ToString();
		((UnaryNode)val).Node = (TreeNode)(object)val2;
		((TreeNode)val)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstNearNode astNode)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		int num = 8;
		if (astNode.MaxTokenDistance != null)
		{
			num = ParseInteger(astNode.MaxTokenDistance, "max token distance", astNode.ParameterPosition);
		}
		if (num < 0)
		{
			throw new ParseException(astNode.ParameterPosition, "Illegal negative value for max token distance: " + astNode.MaxTokenDistance);
		}
		NearNode val = new NearNode();
		val.ExtraTermsAllowed = num;
		NearNode val2 = val;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AstNode operand in astNode.Operands)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append($" NEAR(n={num}) ");
			}
			operand.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			if (!IsLegalProximityOperand(Value))
			{
				throw new ParseException(astNode.ParameterPosition, "Only terms, phrases, ANY-/OR-/NEAR-/WORDS-expressions may be used as operands for NEAR");
			}
			((GroupNode)val2).AddNode(Value);
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		((TreeNode)val2)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val2;
	}

	public void Visit(AstOnearNode astNode)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		int num = 8;
		if (astNode.MaxTokenDistance != null)
		{
			num = ParseInteger(astNode.MaxTokenDistance, "max token distance", astNode.ParameterPosition);
		}
		if (num < 0)
		{
			throw new ParseException(astNode.ParameterPosition, "Illegal negative value for max token distance: " + astNode.MaxTokenDistance);
		}
		OnearNode val = new OnearNode();
		val.ExtraTermsAllowed = 8;
		OnearNode val2 = val;
		StringBuilder stringBuilder = new StringBuilder();
		astNode.Operands[0].Accept(this);
		if (!IsLegalProximityOperand(Value))
		{
			throw new ParseException(astNode.ParameterPosition, "Only terms, phrases, ANY-/OR-/NEAR-/WORDS-expressions may be used as operands for ONEAR");
		}
		stringBuilder.Append(AnnotatedQuery);
		((OrderedGroupNode)val2).PrimaryNode = Value;
		for (int i = 1; i < astNode.Operands.Count; i++)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append($" ONEAR(n={num}) ");
			}
			AstNode astNode2 = astNode.Operands[i];
			astNode2.Accept(this);
			if (!IsLegalProximityOperand(Value))
			{
				throw new ParseException(astNode.ParameterPosition, "Only terms, phrases, ANY-/OR-/NEAR-/WORDS-expressions may be used as operands for ONEAR");
			}
			stringBuilder.Append(AnnotatedQuery);
			((OrderedGroupNode)val2).AddSecondaryNode(Value);
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		((TreeNode)val2)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val2;
	}

	public void Visit(AstOrNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OrNode val = new OrNode();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AstNode operand in astNode.Operands)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(" OR ");
			}
			operand.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			((GroupNode)val).AddNode(Value);
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		((TreeNode)val)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstNotNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		NotNode val = new NotNode();
		astNode.Operands[0].Accept(this);
		StringBuilder stringBuilder = new StringBuilder(AnnotatedQuery);
		stringBuilder.Insert(0, "NOT");
		AnnotatedQuery = stringBuilder.ToString();
		((UnaryNode)val).Node = Value;
		((TreeNode)val)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstPropertyNode astNode)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		Value = (TreeNode)new StringNode(astNode.TextValue);
		AnnotatedQuery = astNode.TextValue;
		Value["SubTreeQuery"] = AnnotatedQuery;
	}

	public void Visit(AstStringNode astNode)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Value = (TreeNode)new StringNode(astNode.TextValue);
		AnnotatedQuery = astNode.TextValue;
		if ((int)astNode.StringMode == 0 && astNode.Quoted)
		{
			AnnotatedQuery = "\"" + AnnotatedQuery + "\"";
		}
		Value["SubTreeQuery"] = AnnotatedQuery;
	}

	public void Visit(AstWordsNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		WordsNode val = new WordsNode();
		StringBuilder stringBuilder = new StringBuilder();
		astNode.Operands[0].Accept(this);
		stringBuilder.Append(AnnotatedQuery);
		((OrderedGroupNode)val).PrimaryNode = Value;
		for (int i = 1; i < astNode.Operands.Count; i++)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(" OR ");
			}
			AstNode astNode2 = astNode.Operands[i];
			astNode2.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			((OrderedGroupNode)val).AddSecondaryNode(Value);
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		((TreeNode)val)["SubTreeQuery"] = AnnotatedQuery;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstXrankNode astNode)
	{
		throw new ParseException("The query contains XRANK operator and cannot be parsed");
	}

	private static TreeNode CreateAnd(TreeNode first, TreeNode second)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (first == null)
		{
			return second;
		}
		if (second == null)
		{
			return first;
		}
		AndNode val = (AndNode)(object)((first is AndNode) ? first : null);
		if (val == null)
		{
			val = new AndNode();
			((GroupNode)val).AddNode(first);
		}
		((GroupNode)val).AddNode(second);
		return (TreeNode)(object)val;
	}

	private static void EncloseWithParantheses(StringBuilder str)
	{
		if (!string.IsNullOrEmpty(str.ToString().Trim()))
		{
			str.Insert(0, "(");
			str.Append(")");
		}
	}

	private void GetCollapsedAndSortedOperands(AstImplicitNode implNode, StringOperatorMode mode, out List<AstNode> nonPropertyNodes, out List<AstPropertyNode> propertyNodes)
	{
		nonPropertyNodes = new List<AstNode>();
		propertyNodes = new List<AstPropertyNode>();
		List<AstNode> list = new List<AstNode>();
		List<AstNode> list2 = new List<AstNode>();
		foreach (AstNode operand in implNode.Operands)
		{
			if (!(operand is AstPropertyNode astPropertyNode))
			{
				if (!(operand is AstStringNode astStringNode))
				{
					list2.Add(operand);
				}
				else if (astStringNode.Qualified != QualifiedMode.None)
				{
					list.Add(operand);
				}
				else
				{
					list2.Add(operand);
				}
				continue;
			}
			int i;
			for (i = 0; i < propertyNodes.Count; i++)
			{
				AstPropertyNode astPropertyNode2 = propertyNodes[i];
				if (string.Compare(astPropertyNode.Name, astPropertyNode2.Name, StringComparison.OrdinalIgnoreCase) < 0)
				{
					break;
				}
			}
			propertyNodes.Insert(i, astPropertyNode);
		}
		nonPropertyNodes.AddRange(list2);
		nonPropertyNodes.AddRange(list);
	}

	private TreeNode CreateTreeFromNonPropertyNodes(List<AstNode> operands)
	{
		if (operands.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		AstNode astNode = operands[0];
		astNode.Accept(this);
		if (!string.IsNullOrEmpty(AnnotatedQuery))
		{
			stringBuilder.Append(AnnotatedQuery);
		}
		TreeNode val = Value;
		for (int i = 1; i < operands.Count; i++)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(" AND ");
			}
			AstNode astNode2 = operands[i];
			astNode2.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			val = CreateAnd(val, Value);
			astNode = astNode2;
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		val["SubTreeQuery"] = AnnotatedQuery;
		Value = val;
		return val;
	}

	private TreeNode CreateTreeFromPropertyNodes(TreeNode inputTree, List<AstPropertyNode> operands)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		TreeNode val = inputTree;
		for (int i = 0; i < operands.Count; i++)
		{
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.Append(" AND ");
			}
			AstPropertyNode astPropertyNode = operands[i];
			astPropertyNode.Accept(this);
			stringBuilder.Append(AnnotatedQuery);
			TreeNode value = Value;
			if (i == operands.Count - 1)
			{
				val = CreateAnd(val, value);
				break;
			}
			string name = astPropertyNode.Name;
			if (!operands[i + 1].Name.Equals(name))
			{
				val = CreateAnd(val, value);
				continue;
			}
			OrNode val2 = new OrNode();
			((GroupNode)val2).AddNode(value);
			do
			{
				if (!string.IsNullOrEmpty(stringBuilder.ToString()))
				{
					stringBuilder.Append(" OR ");
				}
				i++;
				astPropertyNode = operands[i];
				astPropertyNode.Accept(this);
				stringBuilder.Append(AnnotatedQuery);
				((GroupNode)val2).AddNode(Value);
			}
			while (i != operands.Count - 1 && operands[i + 1].Name.Equals(name));
			EncloseWithParantheses(stringBuilder);
			AnnotatedQuery = stringBuilder.ToString();
			((TreeNode)val2)["SubTreeQuery"] = AnnotatedQuery;
			val = CreateAnd(val, (TreeNode)(object)val2);
		}
		EncloseWithParantheses(stringBuilder);
		AnnotatedQuery = stringBuilder.ToString();
		val["SubTreeQuery"] = AnnotatedQuery;
		return val;
	}

	private int ParseInteger(string value, string name, int pos)
	{
		if (!int.TryParse(value, out var result))
		{
			throw new ParseException(pos, "Unable to parse '" + value + "' as an integer for " + name);
		}
		return result;
	}

	private static bool IsLegalProximityOperand(TreeNode node)
	{
		if (!(node is StringNode) && !(node is NearNode) && !(node is OrNode))
		{
			return node is WordsNode;
		}
		return true;
	}
}
