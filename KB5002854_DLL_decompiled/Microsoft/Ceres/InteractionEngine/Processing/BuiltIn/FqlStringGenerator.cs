using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class FqlStringGenerator : IQueryTreeNodeVisitor
{
	private readonly StringBuilder fqlBuilder = new StringBuilder();

	private bool visitChildren = true;

	private readonly Stack<bool> appendCommaStack = new Stack<bool>();

	private bool appendComma;

	public bool VisitChildren => visitChildren;

	public override string ToString()
	{
		return fqlBuilder.ToString();
	}

	public void Visit(GeneralTreeNode node)
	{
		visitChildren = false;
	}

	public void Exit(GeneralTreeNode node)
	{
		visitChildren = true;
	}

	public void Visit(GeneralGroupNode node)
	{
		visitChildren = false;
	}

	public void Exit(GeneralGroupNode node)
	{
		visitChildren = true;
	}

	public void Visit(GeneralOrderedGroupNode node)
	{
		visitChildren = false;
	}

	public void Exit(GeneralOrderedGroupNode node)
	{
		visitChildren = true;
	}

	public void Visit(GeneralUnaryNode node)
	{
		visitChildren = false;
	}

	public void Exit(GeneralUnaryNode node)
	{
		visitChildren = true;
	}

	public void Visit(AndNode node)
	{
		VisitParentNode("and(");
	}

	public void Exit(AndNode node)
	{
		ExitParentNode();
	}

	public void Visit<T>(GraphNode<T> node)
	{
		visitChildren = false;
	}

	public void Exit<T>(GraphNode<T> node)
	{
		visitChildren = true;
	}

	public void Visit(OrNode node)
	{
		VisitParentNode("or(");
	}

	public void Exit(OrNode node)
	{
		ExitParentNode();
	}

	public void Visit(RankNode node)
	{
		VisitParentNode("rank(");
	}

	public void Exit(RankNode node)
	{
		ExitParentNode();
	}

	public void Visit(XRankNode node)
	{
		VisitParentNode("xrank(");
	}

	public void Exit(XRankNode node)
	{
		fqlBuilder.Append(string.Format(CultureInfo.InvariantCulture, ",pb={0},rb={1},cb={2},avgb={3},stdb={4},nb={5},n={6}", node.Pb, node.Rb, node.Cb, node.Avgb, node.Stdb, node.Nb, node.N));
		ExitParentNode();
	}

	public void Visit(ActorNode node)
	{
		visitChildren = false;
	}

	public void Exit(ActorNode node)
	{
		visitChildren = true;
	}

	public void Visit(AndNotNode node)
	{
		VisitParentNode("andnot(");
	}

	public void Exit(AndNotNode node)
	{
		ExitParentNode();
	}

	public void Visit(AlterationNode node)
	{
		visitChildren = false;
	}

	public void Exit(AlterationNode node)
	{
		visitChildren = true;
	}

	public void Visit(ScopeNode node)
	{
		VisitParentNode(string.Empty);
		fqlBuilder.Append(node.Scope).Append(":");
	}

	public void Exit(ScopeNode node)
	{
		appendComma = appendCommaStack.Pop();
	}

	public void Visit(FilterNode node)
	{
		VisitParentNode("filter(");
	}

	public void Exit(FilterNode node)
	{
		ExitParentNode();
	}

	public void Visit(NotNode node)
	{
		VisitParentNode("not(");
	}

	public void Exit(NotNode node)
	{
		ExitParentNode();
	}

	public void Visit(TokenNode node)
	{
		VisitLeafNode();
		fqlBuilder.Append(node.Token);
	}

	public void Exit(TokenNode node)
	{
	}

	public void Visit(WildcardNode node)
	{
		VisitLeafNode();
		fqlBuilder.Append("string(\"").Append(node.Token).Append("*\")");
	}

	public void Exit(WildcardNode node)
	{
	}

	public void Visit(BoundaryNode node)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		BoundaryOperatorMode boundaryMode = node.BoundaryMode;
		switch ((int)boundaryMode)
		{
		case 2:
			VisitParentNode("equals(");
			break;
		case 0:
			VisitParentNode("starts-with(");
			break;
		case 1:
			VisitParentNode("ends-with(");
			break;
		}
	}

	public void Exit(BoundaryNode node)
	{
		ExitParentNode();
	}

	public void Visit(CountNode node)
	{
		VisitParentNode("count(");
	}

	public void Exit(CountNode node)
	{
		if (node.Min.HasValue)
		{
			fqlBuilder.Append(string.Format(CultureInfo.InvariantCulture, ",from={0}", new object[1] { node.Min.Value }));
		}
		if (node.Max.HasValue)
		{
			fqlBuilder.Append(string.Format(CultureInfo.InvariantCulture, ",to={0}", new object[1] { node.Max.Value }));
		}
		ExitParentNode();
	}

	public void Visit(StringNode node)
	{
		VisitLeafNode();
		fqlBuilder.Append(string.Format(CultureInfo.InvariantCulture, "string(\"{0}\",mode=\"{1}\",wildcard=\"{2}\",linguistics=\"{3}\")", node.Text, GetStringMode(node), node.Wildcard ? "on" : "off", node.Linguistics ? "on" : "off"));
		visitChildren = false;
	}

	private string GetStringMode(StringNode node)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		StringOperatorMode mode = node.Mode;
		return (int)mode switch
		{
			1 => "and", 
			3 => "any", 
			4 => "kql", 
			2 => "or", 
			0 => "phrase", 
			_ => string.Empty, 
		};
	}

	public void Exit(StringNode node)
	{
		visitChildren = true;
	}

	public void Visit(NearNode node)
	{
		VisitParentNode("near(");
	}

	public void Exit(NearNode node)
	{
		fqlBuilder.Append(string.Format(CultureInfo.InvariantCulture, ",N={0}", new object[1] { node.ExtraTermsAllowed }));
		ExitParentNode();
	}

	public void Visit(OnearNode node)
	{
		VisitParentNode("onear(");
	}

	public void Exit(OnearNode node)
	{
		fqlBuilder.Append(string.Format(CultureInfo.InvariantCulture, ",N={0}", new object[1] { node.ExtraTermsAllowed }));
		ExitParentNode();
	}

	public void Visit<T>(RangeNode<T> node)
	{
		VisitLeafNode();
		fqlBuilder.Append(string.Format(CultureInfo.InvariantCulture, "range({0},{1},from={2},to={3})", GetNumericStringValue(node.Start), GetNumericStringValue(node.End), (!node.StartInclusive.HasValue) ? "\"GT\"" : (node.StartInclusive.Value ? "\"GE\"" : "\"GT\""), (!node.EndInclusive.HasValue) ? "\"LT\"" : (node.EndInclusive.Value ? "\"LE\"" : "\"LT\"")));
	}

	private static string GetNumericStringValue<T>(T value)
	{
		Type type = value.GetType();
		if (type == typeof(decimal))
		{
			return string.Format(CultureInfo.InvariantCulture, "decimal({0})", new object[1] { value });
		}
		if (type == typeof(DateTime))
		{
			return string.Format("{0}Z", ((DateTime)(object)value).ToString("o"));
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { value });
	}

	public void Exit<T>(RangeNode<T> node)
	{
	}

	public void Visit<T>(NumericNode<T> node)
	{
		VisitLeafNode();
		fqlBuilder.Append(GetNumericStringValue(node.Value));
	}

	public void Exit<T>(NumericNode<T> node)
	{
	}

	public void Visit(WordsNode node)
	{
		VisitParentNode("words(");
	}

	public void Exit(WordsNode node)
	{
		ExitParentNode();
	}

	private void VisitParentNode(string prefix)
	{
		if (appendComma)
		{
			fqlBuilder.Append(",");
		}
		else
		{
			appendComma = true;
		}
		appendCommaStack.Push(appendComma);
		appendComma = false;
		fqlBuilder.Append(prefix);
	}

	private void VisitLeafNode()
	{
		if (appendComma)
		{
			fqlBuilder.Append(",");
		}
		else
		{
			appendComma = true;
		}
	}

	private void ExitParentNode()
	{
		fqlBuilder.Append(")");
		appendComma = appendCommaStack.Pop();
	}
}
