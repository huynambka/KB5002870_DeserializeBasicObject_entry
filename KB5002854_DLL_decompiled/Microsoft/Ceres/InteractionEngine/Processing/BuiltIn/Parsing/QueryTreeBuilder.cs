using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

public class QueryTreeBuilder : IAstNodeVisitor
{
	public const int DefaultProximityDistance = 4;

	internal const int MaxTreeDepth = 100;

	private const int DefaultXrankBoost = 100;

	private const bool DefaultLinguistics = true;

	private ISchemaCatalogLookup SchemaLookup;

	private Guid TenantId = Guid.Empty;

	private Guid SiteCollectionId = Guid.Empty;

	private string IndexSystem = string.Empty;

	private readonly List<StringNode> nodesWithUnspecifiedLinguistics = new List<StringNode>();

	public TreeNode Value { get; private set; }

	public QueryTreeBuilder()
	{
	}

	public QueryTreeBuilder(ISchemaCatalogLookup schemaLookup, Guid tenantId, Guid siteCollectionId, string indexSystem)
	{
		SchemaLookup = schemaLookup;
		TenantId = tenantId;
		SiteCollectionId = siteCollectionId;
		IndexSystem = indexSystem;
	}

	public void Visit(AstAndNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNode val = new AndNode();
		foreach (AstNode argument in astNode.Arguments.arguments)
		{
			SetTreeLevel(argument, astNode.Level + 1);
			argument.Accept(this);
			((GroupNode)val).AddNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstAndNotNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNotNode val = new AndNotNode();
		SetTreeLevel(astNode.Arguments[0], astNode.Level + 1);
		astNode.Arguments[0].Accept(this);
		((OrderedGroupNode)val).PrimaryNode = Value;
		for (int i = 1; i < astNode.Arguments.Count; i++)
		{
			SetTreeLevel(astNode.Arguments[i], astNode.Level + 1);
			astNode.Arguments[i].Accept(this);
			((OrderedGroupNode)val).AddSecondaryNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstAnyNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OrNode val = new OrNode();
		foreach (AstNode argument in astNode.Arguments.arguments)
		{
			SetTreeLevel(argument, astNode.Level + 1);
			argument.Accept(this);
			((GroupNode)val).AddNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstArgumentsNode astNode)
	{
		throw new NotImplementedException();
	}

	public void Visit(AstCountNode astNode)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		SetTreeLevel(astNode.Expression, astNode.Level + 1);
		astNode.Expression.Accept(this);
		TreeNode value = Value;
		ScopeNode val = (ScopeNode)(object)((value is ScopeNode) ? value : null);
		if (val != null)
		{
			TreeNode node = ((UnaryNode)val).Node;
			StringNode val2 = (StringNode)(object)((node is StringNode) ? node : null);
			if (val2 == null)
			{
				throw new ParseException(astNode.Position, "expected string token as operand");
			}
			CountNode val3 = new CountNode();
			val3.Min = astNode.From;
			val3.Max = astNode.To;
			CountNode val4 = val3;
			((UnaryNode)val4).Node = (TreeNode)(object)val2;
			((UnaryNode)val).Node = (TreeNode)(object)val4;
			Value = (TreeNode)(object)val;
		}
		else
		{
			StringNode val5 = (StringNode)(object)((value is StringNode) ? value : null);
			if (val5 == null)
			{
				throw new ParseException(astNode.Position, "expected string token as operand");
			}
			CountNode val6 = new CountNode();
			val6.Min = astNode.From;
			val6.Max = astNode.To;
			CountNode val7 = val6;
			((UnaryNode)val7).Node = (TreeNode)(object)val5;
			Value = (TreeNode)(object)val7;
		}
	}

	public void Visit(AstDateTimeNode astNode)
	{
		if (astNode.IsTimeSpecified)
		{
			Value = (TreeNode)(object)new NumericNode<DateTime>
			{
				Value = astNode.Value
			};
			return;
		}
		RangeNode<DateTime> val = new RangeNode<DateTime>();
		val.Start = astNode.Value;
		val.End = astNode.Value.AddDays(1.0);
		val.StartInclusive = true;
		val.EndInclusive = false;
		RangeNode<DateTime> value = val;
		Value = (TreeNode)(object)value;
	}

	public void Visit(AstEndsWithNode astNode)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		SetTreeLevel(astNode.Expression, astNode.Level + 1);
		astNode.Expression.Accept(this);
		TreeNode value = Value;
		ScopeNode val = (ScopeNode)(object)((value is ScopeNode) ? value : null);
		if (val != null)
		{
			TreeNode node = ((UnaryNode)val).Node;
			StringNode val2 = (StringNode)(object)((node is StringNode) ? node : null);
			if (val2 == null)
			{
				throw new ParseException(astNode.Position, "expected string token");
			}
			BoundaryNode val3 = new BoundaryNode();
			val3.BoundaryMode = (BoundaryOperatorMode)1;
			((UnaryNode)val3).Node = (TreeNode)(object)val2;
			BoundaryNode node2 = val3;
			((UnaryNode)val).Node = (TreeNode)(object)node2;
			Value = (TreeNode)(object)val;
		}
		else
		{
			StringNode val4 = (StringNode)(object)((value is StringNode) ? value : null);
			if (val4 == null)
			{
				throw new ParseException(astNode.Position, "expected string token");
			}
			BoundaryNode val5 = new BoundaryNode();
			val5.BoundaryMode = (BoundaryOperatorMode)1;
			((UnaryNode)val5).Node = (TreeNode)(object)val4;
			BoundaryNode node2 = val5;
			Value = (TreeNode)(object)node2;
		}
	}

	public void Visit(AstEqualsNode astNode)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		SetTreeLevel(astNode.Expression, astNode.Level + 1);
		astNode.Expression.Accept(this);
		TreeNode value = Value;
		ScopeNode val = (ScopeNode)(object)((value is ScopeNode) ? value : null);
		if (val != null)
		{
			TreeNode node = ((UnaryNode)val).Node;
			StringNode val2 = (StringNode)(object)((node is StringNode) ? node : null);
			if (val2 == null)
			{
				throw new ParseException(astNode.Position, "expected string token");
			}
			BoundaryNode val3 = new BoundaryNode();
			val3.BoundaryMode = (BoundaryOperatorMode)2;
			((UnaryNode)val3).Node = (TreeNode)(object)val2;
			BoundaryNode node2 = val3;
			((UnaryNode)val).Node = (TreeNode)(object)node2;
			Value = (TreeNode)(object)val;
		}
		else
		{
			StringNode val4 = (StringNode)(object)((value is StringNode) ? value : null);
			if (val4 == null)
			{
				throw new ParseException(astNode.Position, "expected string token");
			}
			BoundaryNode val5 = new BoundaryNode();
			val5.BoundaryMode = (BoundaryOperatorMode)2;
			((UnaryNode)val5).Node = (TreeNode)(object)val4;
			BoundaryNode node2 = val5;
			Value = (TreeNode)(object)node2;
		}
	}

	public void Visit(AstFilterNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FilterNode val = new FilterNode();
		SetTreeLevel(astNode.Expression, astNode.Level + 1);
		astNode.Expression.Accept(this);
		((UnaryNode)val).Node = Value;
		UnsetLinguisticsPropertyOfDescendants((TreeNode)(object)val);
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstFloatNode astNode)
	{
		Value = (TreeNode)(object)new NumericNode<double>
		{
			Value = astNode.Value
		};
	}

	public void Visit(AstDecimalNode astNode)
	{
		Value = (TreeNode)(object)new NumericNode<decimal>
		{
			Value = astNode.Value
		};
	}

	public void Visit(AstIntegerNode astNode)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (!astNode.NumericOrMode)
		{
			Value = (TreeNode)(object)new NumericNode<long>
			{
				Value = astNode.Value
			};
			return;
		}
		OrNode val = new OrNode();
		foreach (long value in astNode.ValueList)
		{
			((GroupNode)val).AddNode((TreeNode)(object)new NumericNode<long>
			{
				Value = value
			});
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstNearNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		NearNode val = new NearNode();
		val.ExtraTermsAllowed = astNode.N ?? 4;
		NearNode val2 = val;
		foreach (AstNode argument in astNode.Arguments.arguments)
		{
			SetTreeLevel(argument, astNode.Level + 1);
			argument.Accept(this);
			((GroupNode)val2).AddNode(Value);
		}
		Value = (TreeNode)(object)val2;
	}

	public void Visit(AstNotNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		NotNode val = new NotNode();
		SetTreeLevel(astNode.Expression, astNode.Level + 1);
		astNode.Expression.Accept(this);
		((UnaryNode)val).Node = Value;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstOnearNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OnearNode val = new OnearNode();
		val.ExtraTermsAllowed = astNode.N ?? 4;
		OnearNode val2 = val;
		SetTreeLevel(astNode.Arguments[0], astNode.Level + 1);
		astNode.Arguments[0].Accept(this);
		((OrderedGroupNode)val2).PrimaryNode = Value;
		for (int i = 1; i < astNode.Arguments.Count; i++)
		{
			SetTreeLevel(astNode.Arguments[i], astNode.Level + 1);
			astNode.Arguments[i].Accept(this);
			((OrderedGroupNode)val2).AddSecondaryNode(Value);
		}
		Value = (TreeNode)(object)val2;
	}

	public void Visit(AstOrNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OrNode val = new OrNode();
		foreach (AstNode argument in astNode.Arguments.arguments)
		{
			SetTreeLevel(argument, astNode.Level + 1);
			argument.Accept(this);
			((GroupNode)val).AddNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstPhraseNode astNode)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		List<TreeNode> list = new List<TreeNode>();
		foreach (AstNode argument in astNode.Arguments.arguments)
		{
			SetTreeLevel(argument, astNode.Level + 1);
			argument.Accept(this);
			list.Add(Value);
		}
		string[] phraseValues = GetPhraseValues(list, astNode.Position);
		StringNode val;
		if (phraseValues[1] == null)
		{
			val = (StringNode)(object)(Value = (TreeNode)new StringNode(phraseValues[0]));
		}
		else
		{
			ScopeNode val3 = new ScopeNode(phraseValues[1]);
			val = (StringNode)(object)(((UnaryNode)val3).Node = (TreeNode)new StringNode(phraseValues[0]));
			Value = (TreeNode)(object)val3;
		}
		val.Weight = astNode.Weight;
		if (!astNode.Linguistics.HasValue)
		{
			nodesWithUnspecifiedLinguistics.Add(val);
			val.Linguistics = true;
		}
		else
		{
			val.Linguistics = astNode.Linguistics.Value;
		}
		val.Wildcard = astNode.Wildcard && ContainsWildcardCharacter(val.Text);
		val.Mode = (StringOperatorMode)0;
	}

	public void Visit(AstRangeNode astNode)
	{
		if (astNode.RangeType.Equals(typeof(AstIntegerNode)))
		{
			RangeNode<long> val = new RangeNode<long>();
			if (astNode.Start is AstIntegerNode astIntegerNode)
			{
				val.Start = astIntegerNode.Value;
			}
			else
			{
				val.Start = long.MinValue;
			}
			if (astNode.End is AstIntegerNode astIntegerNode2)
			{
				val.End = astIntegerNode2.Value;
			}
			else
			{
				val.End = long.MaxValue;
			}
			val.StartInclusive = astNode.StartInclusive;
			val.EndInclusive = astNode.EndInclusive;
			Value = (TreeNode)(object)val;
			return;
		}
		if (astNode.RangeType.Equals(typeof(AstFloatNode)))
		{
			RangeNode<double> val2 = new RangeNode<double>();
			if (astNode.Start is AstFloatNode astFloatNode)
			{
				val2.Start = astFloatNode.Value;
			}
			else
			{
				val2.Start = double.MinValue;
			}
			if (astNode.End is AstFloatNode astFloatNode2)
			{
				val2.End = astFloatNode2.Value;
			}
			else
			{
				val2.End = double.MaxValue;
			}
			val2.StartInclusive = astNode.StartInclusive;
			val2.EndInclusive = astNode.EndInclusive;
			Value = (TreeNode)(object)val2;
			return;
		}
		if (astNode.RangeType.Equals(typeof(AstDecimalNode)))
		{
			RangeNode<decimal> val3 = new RangeNode<decimal>();
			if (astNode.Start is AstDecimalNode astDecimalNode)
			{
				val3.Start = astDecimalNode.Value;
			}
			else
			{
				val3.Start = decimal.MinValue;
			}
			if (astNode.End is AstDecimalNode astDecimalNode2)
			{
				val3.End = astDecimalNode2.Value;
			}
			else
			{
				val3.End = decimal.MaxValue;
			}
			val3.StartInclusive = astNode.StartInclusive;
			val3.EndInclusive = astNode.EndInclusive;
			Value = (TreeNode)(object)val3;
			return;
		}
		if (astNode.RangeType.Equals(typeof(AstDateTimeNode)))
		{
			RangeNode<DateTime> val4 = new RangeNode<DateTime>();
			if (astNode.Start is AstDateTimeNode astDateTimeNode)
			{
				val4.Start = astDateTimeNode.Value;
			}
			else
			{
				val4.Start = DateTime.MinValue;
			}
			if (astNode.End is AstDateTimeNode astDateTimeNode2)
			{
				val4.End = astDateTimeNode2.Value;
			}
			else
			{
				val4.End = DateTime.MaxValue;
			}
			val4.StartInclusive = astNode.StartInclusive;
			val4.EndInclusive = astNode.EndInclusive;
			Value = (TreeNode)(object)val4;
			return;
		}
		throw new ParseException(astNode.Position, "unable to establish type of expression");
	}

	public void Visit(AstRankNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		RankNode val = new RankNode();
		SetTreeLevel(astNode.Expression, astNode.Level + 1);
		astNode.Expression.Accept(this);
		((OrderedGroupNode)val).PrimaryNode = Value;
		for (int i = 0; i < astNode.Arguments.Count; i++)
		{
			SetTreeLevel(astNode.Arguments[i], astNode.Level + 1);
			astNode.Arguments[i].Accept(this);
			((OrderedGroupNode)val).AddSecondaryNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstScopeNode astNode)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		if (!astNode.Checked)
		{
			CheckScopeNode(astNode);
		}
		ScopeNode val = new ScopeNode(astNode.PropertyName);
		AstNode astNode2 = astNode.Expression;
		string text = string.Empty;
		if ("true".Equals(astNode.Expression.TextValue, StringComparison.InvariantCultureIgnoreCase))
		{
			text = "1";
		}
		else if ("false".Equals(astNode.Expression.TextValue, StringComparison.InvariantCultureIgnoreCase))
		{
			text = "0";
		}
		if (text == "1" || text == "0")
		{
			int position = astNode.Expression.Position;
			AstArgumentsNode astArgumentsNode = new AstArgumentsNode(position);
			AstStringNode node = new AstStringNode(position, astNode.Expression.TextValue);
			AstStringNode node2 = new AstStringNode(position, text);
			astArgumentsNode.Add(node);
			astArgumentsNode.Add(node2);
			astNode2 = new AstWordsNode(position, astArgumentsNode);
		}
		SetTreeLevel(astNode2, astNode.Level + 1);
		astNode2.Accept(this);
		((UnaryNode)val).Node = Value;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstStartsWithNode astNode)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		SetTreeLevel(astNode.Expression, astNode.Level + 1);
		astNode.Expression.Accept(this);
		TreeNode value = Value;
		ScopeNode val = (ScopeNode)(object)((value is ScopeNode) ? value : null);
		if (val != null)
		{
			TreeNode node = ((UnaryNode)val).Node;
			StringNode val2 = (StringNode)(object)((node is StringNode) ? node : null);
			if (val2 == null)
			{
				throw new ParseException(astNode.Position, "expected string token");
			}
			BoundaryNode val3 = new BoundaryNode();
			val3.BoundaryMode = (BoundaryOperatorMode)0;
			((UnaryNode)val3).Node = (TreeNode)(object)val2;
			BoundaryNode node2 = val3;
			((UnaryNode)val).Node = (TreeNode)(object)node2;
			Value = (TreeNode)(object)val;
		}
		else
		{
			StringNode val4 = (StringNode)(object)((value is StringNode) ? value : null);
			if (val4 == null)
			{
				throw new ParseException(astNode.Position, "expected string token");
			}
			BoundaryNode val5 = new BoundaryNode();
			val5.BoundaryMode = (BoundaryOperatorMode)0;
			((UnaryNode)val5).Node = (TreeNode)(object)val4;
			BoundaryNode node2 = val5;
			Value = (TreeNode)(object)node2;
		}
	}

	public void Visit(AstStringNode astNode)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		StringNode val = new StringNode(astNode.TextValue);
		val.Weight = astNode.Weight;
		if (!astNode.Linguistics.HasValue)
		{
			nodesWithUnspecifiedLinguistics.Add(val);
			val.Linguistics = true;
		}
		else
		{
			val.Linguistics = astNode.Linguistics.Value;
		}
		val.Wildcard = astNode.Wildcard && ContainsWildcardCharacter(val.Text);
		val.Mode = (StringOperatorMode)0;
		if (astNode.Mode.Equals("AND"))
		{
			val.Mode = (StringOperatorMode)1;
		}
		else if (astNode.Mode.Equals("OR"))
		{
			val.Mode = (StringOperatorMode)2;
		}
		else if (astNode.Mode.Equals("ANY"))
		{
			val.Mode = (StringOperatorMode)3;
		}
		else if (astNode.Mode.Equals("NEAR"))
		{
			val.Mode = (StringOperatorMode)1;
		}
		else if (astNode.Mode.Equals("ONEAR"))
		{
			val.Mode = (StringOperatorMode)1;
		}
		else if (astNode.Mode.Equals("SIMPLEALL"))
		{
			val.Mode = (StringOperatorMode)4;
		}
		else if (astNode.Mode.Equals("SIMPLEANY"))
		{
			val.Mode = (StringOperatorMode)4;
		}
		else if (astNode.Mode.Equals("KQL"))
		{
			val.Mode = (StringOperatorMode)4;
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstWordsNode astNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		WordsNode val = new WordsNode();
		SetTreeLevel(astNode.Arguments[0], astNode.Level + 1);
		astNode.Arguments[0].Accept(this);
		((OrderedGroupNode)val).PrimaryNode = Value;
		for (int i = 1; i < astNode.Arguments.Count; i++)
		{
			SetTreeLevel(astNode.Arguments[i], astNode.Level + 1);
			astNode.Arguments[i].Accept(this);
			((OrderedGroupNode)val).AddSecondaryNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstXrankNode astNode)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		double avgb = astNode.AverageBoost ?? 0.0;
		double cb = (astNode.UsesOldSyntax ? ((double)(astNode.Boost ?? 100)) : (astNode.ConstantBoost ?? 0.0));
		double nb = astNode.NormalizedBoost ?? 0.0;
		double pb = astNode.PercentageBoost ?? 0.0;
		double rb = astNode.RangeBoost ?? 0.0;
		double stdb = astNode.StandardDevBoost ?? 0.0;
		long n = astNode.N ?? 0;
		XRankNode val = null;
		int num = 0;
		do
		{
			XRankNode val2 = new XRankNode();
			val2.Avgb = avgb;
			val2.Cb = cb;
			val2.Nb = nb;
			val2.Pb = pb;
			val2.Rb = rb;
			val2.Stdb = stdb;
			val2.N = n;
			XRankNode val3 = val2;
			SetTreeLevel(astNode.Arguments[num], astNode.Level + 1);
			astNode.Arguments[num].Accept(this);
			if (val == null)
			{
				((OrderedGroupNode)val3).PrimaryNode = Value;
				if (astNode.Arguments.Count > 1)
				{
					num++;
					SetTreeLevel(astNode.Arguments[num], astNode.Level + 1);
					astNode.Arguments[num].Accept(this);
					((OrderedGroupNode)val3).AddSecondaryNode(Value);
				}
			}
			else
			{
				((OrderedGroupNode)val3).PrimaryNode = (TreeNode)(object)val;
				((OrderedGroupNode)val3).AddSecondaryNode(Value);
			}
			val = val3;
			num++;
		}
		while (num < astNode.Arguments.Count);
		Value = (TreeNode)(object)val;
	}

	private static bool ContainsWildcardCharacter(string text)
	{
		return text.IndexOf('*') >= 0;
	}

	private void CheckScopeNode(AstScopeNode astNode)
	{
		Type scopeNodeType = GetScopeNodeType(astNode);
		if (scopeNodeType != null)
		{
			ValidateExpressionNodeType(astNode, scopeNodeType);
		}
		astNode.Checked = true;
	}

	private bool IsSameOrSubclass(Type potentialDescendant, Type potentialBase)
	{
		if (!potentialDescendant.IsSubclassOf(potentialBase))
		{
			return potentialDescendant == potentialBase;
		}
		return true;
	}

	private Type GetAstNodeType(AstNode astNode)
	{
		if (astNode is AstStringNode)
		{
			return typeof(string);
		}
		if (astNode is AstIntegerNode || astNode is AstFloatNode || astNode is AstDecimalNode)
		{
			return typeof(decimal);
		}
		if (astNode is AstDateTimeNode)
		{
			return typeof(DateTime);
		}
		return null;
	}

	private void ValidateAstNodeType(AstNode astNode, Type expectedType)
	{
		Type astNodeType = GetAstNodeType(astNode);
		if (astNodeType != null && expectedType != null && !IsSameOrSubclass(astNodeType, expectedType))
		{
			throw new ParseException("Expected type is not valid in scope node.");
		}
	}

	private void ValidateOperatorNodeType(AstOperatorNode astNode, Type expectedType)
	{
		if (astNode == null || astNode.Arguments == null)
		{
			return;
		}
		foreach (AstNode argument in astNode.Arguments.arguments)
		{
			if (argument is AstScopeNode astNode2)
			{
				CheckScopeNode(astNode2);
			}
			else if (argument is AstOperatorNode astNode3)
			{
				ValidateOperatorNodeType(astNode3, expectedType);
			}
			else
			{
				ValidateAstNodeType(argument, expectedType);
			}
		}
	}

	private void ValidateExpressionNodeType(AstScopeNode astNode, Type expectedType)
	{
		AstNode expression = astNode.Expression;
		if (expression != null)
		{
			if (expression is AstScopeNode astNode2)
			{
				CheckScopeNode(astNode2);
			}
			else if (expression is AstOperatorNode astNode3)
			{
				ValidateOperatorNodeType(astNode3, expectedType);
			}
			else
			{
				ValidateAstNodeType(expression, expectedType);
			}
		}
	}

	private Type GetScopeNodeType(AstScopeNode astNode)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected I4, but got Unknown
		Type result = null;
		string propertyName = astNode.PropertyName;
		if (SchemaLookup == null)
		{
			return null;
		}
		int num = int.MinValue;
		num = SchemaLookup.GetSchemaId(TenantId, SiteCollectionId, IndexSystem);
		if (num == int.MinValue)
		{
			return null;
		}
		IndexSystemField indexField = SchemaLookup.GetIndexField(num, propertyName);
		if (indexField == null)
		{
			return null;
		}
		IndexSystemFieldType type = indexField.Type;
		switch (type - 1)
		{
		case 0:
		case 5:
			result = typeof(string);
			break;
		case 1:
		case 2:
		case 3:
			result = typeof(decimal);
			break;
		case 4:
			result = typeof(DateTime);
			break;
		}
		return result;
	}

	private void UnsetLinguisticsPropertyOfDescendants(TreeNode node)
	{
		for (TreeNode val = node.FirstChild; val != null; val = val.NextSibling)
		{
			StringNode val2 = (StringNode)(object)((val is StringNode) ? val : null);
			if (val2 != null && nodesWithUnspecifiedLinguistics.Contains(val2))
			{
				val2.Linguistics = false;
			}
			UnsetLinguisticsPropertyOfDescendants(val);
		}
	}

	private static string[] GetPhraseValues(List<TreeNode> operands, int pos)
	{
		string text = null;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < operands.Count; i++)
		{
			TreeNode obj = operands[i];
			ScopeNode val = (ScopeNode)(object)((obj is ScopeNode) ? obj : null);
			StringNode val2;
			if (val != null)
			{
				if (text == null)
				{
					text = val.Scope;
				}
				else if (!text.Equals(val.Scope))
				{
					throw new ParseException(pos, "operands of phrase must have same scope");
				}
				TreeNode node = ((UnaryNode)val).Node;
				val2 = (StringNode)(object)((node is StringNode) ? node : null);
			}
			else
			{
				TreeNode obj2 = operands[i];
				val2 = (StringNode)(object)((obj2 is StringNode) ? obj2 : null);
			}
			if (val2 == null)
			{
				throw new ParseException(pos, "operands of phrase must be string tokens");
			}
			if (i > 0)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(val2.Text);
		}
		return new string[2]
		{
			stringBuilder.ToString(),
			text
		};
	}

	private static void SetTreeLevel(AstNode node, int level)
	{
		if (level >= 100)
		{
			throw new ParseException(0, "Maximum tree depth exceeded: " + level);
		}
		node.Level = level;
	}
}
