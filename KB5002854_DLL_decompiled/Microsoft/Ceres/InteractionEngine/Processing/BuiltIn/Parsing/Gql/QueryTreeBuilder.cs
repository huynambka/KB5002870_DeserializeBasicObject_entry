using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql;

public class QueryTreeBuilder : IAstNodeVisitor
{
	internal const int MaxTreeDepth = 100;

	private const bool DefaultLinguistics = true;

	private readonly List<StringNode> nodesWithUnspecifiedLinguistics = new List<StringNode>();

	public TreeNode Value { get; private set; }

	public void Visit(AstAndNode astNode)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		if (astNode == null)
		{
			return;
		}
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
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		if (astNode != null)
		{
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
	}

	public void Visit(AstArgumentsNode astNode)
	{
		throw new NotImplementedException();
	}

	public void Visit(AstDateTimeNode astNode)
	{
		if (astNode != null)
		{
			if (astNode.IsTimeSpecified)
			{
				Value = (TreeNode)(object)new NumericNode<long>
				{
					Value = astNode.Value
				};
				return;
			}
			RangeNode<long> val = new RangeNode<long>();
			val.Start = astNode.Value;
			val.End = new DateTime(astNode.Value).AddDays(1.0).Ticks;
			val.StartInclusive = true;
			val.EndInclusive = false;
			RangeNode<long> value = val;
			Value = (TreeNode)(object)value;
		}
	}

	public void Visit(AstFloatNode astNode)
	{
		if (astNode != null)
		{
			Value = (TreeNode)(object)new NumericNode<double>
			{
				Value = astNode.Value
			};
		}
	}

	public void Visit(AstDecimalNode astNode)
	{
		if (astNode != null)
		{
			Value = (TreeNode)(object)new NumericNode<decimal>
			{
				Value = astNode.Value
			};
		}
	}

	public void Visit(AstIntegerNode astNode)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (astNode == null)
		{
			return;
		}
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

	public void Visit(AstNotNode astNode)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		if (astNode != null)
		{
			NotNode val = new NotNode();
			SetTreeLevel(astNode.Expression, astNode.Level + 1);
			astNode.Expression.Accept(this);
			((UnaryNode)val).Node = Value;
			Value = (TreeNode)(object)val;
		}
	}

	public void Visit(AstOrNode astNode)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		if (astNode == null)
		{
			return;
		}
		OrNode val = new OrNode();
		foreach (AstNode argument in astNode.Arguments.arguments)
		{
			SetTreeLevel(argument, astNode.Level + 1);
			argument.Accept(this);
			((GroupNode)val).AddNode(Value);
		}
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstRangeNode astNode)
	{
		if (astNode == null)
		{
			return;
		}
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
			RangeNode<long> val4 = new RangeNode<long>();
			if (astNode.Start is AstDateTimeNode astDateTimeNode)
			{
				val4.Start = astDateTimeNode.Value;
			}
			else
			{
				val4.Start = long.MinValue;
			}
			if (astNode.End is AstDateTimeNode astDateTimeNode2)
			{
				val4.End = astDateTimeNode2.Value;
			}
			else
			{
				val4.End = long.MaxValue;
			}
			val4.StartInclusive = astNode.StartInclusive;
			val4.EndInclusive = astNode.EndInclusive;
			Value = (TreeNode)(object)val4;
			return;
		}
		throw new ParseException(astNode.Position, "unable to establish type of expression");
	}

	public void Visit(AstScopeNode astNode)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (astNode == null)
		{
			return;
		}
		ScopeNode val = new ScopeNode(astNode.PropertyName);
		if (astNode.TextValue.Equals("action", StringComparison.InvariantCultureIgnoreCase) || astNode.TextValue.Equals("source", StringComparison.InvariantCultureIgnoreCase) || astNode.TextValue.Equals("weight", StringComparison.InvariantCultureIgnoreCase))
		{
			if (!(astNode.Expression is AstIntegerNode astIntegerNode))
			{
				throw new ParseException(astNode.Position, $"Scope value is not an integer - {astNode.TextValue}");
			}
			if (astIntegerNode.Value < 0)
			{
				throw new ParseException(astNode.Position, $"Scope value is negative - {astNode.TextValue}:{astIntegerNode.Value}");
			}
		}
		else if (!astNode.TextValue.Equals("time", StringComparison.InvariantCultureIgnoreCase))
		{
			throw new ParseException(astNode.Position, $"Invalid scope - {astNode.TextValue}");
		}
		SetTreeLevel(astNode.Expression, astNode.Level + 1);
		astNode.Expression.Accept(this);
		((UnaryNode)val).Node = Value;
		Value = (TreeNode)(object)val;
	}

	public void Visit(AstStringNode astNode)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (astNode != null)
		{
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
	}

	public void Visit(AstMeNode node)
	{
		throw new NotImplementedException();
	}

	public void Visit(AstGuidNode astNode)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (astNode != null)
		{
			Value = (TreeNode)new StringNode(astNode.Value.ToString());
		}
	}

	public void Visit(AstActorNode astNode)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (astNode == null)
		{
			return;
		}
		AstMeNode astMeNode = astNode.Arguments[0] as AstMeNode;
		ActorNode val = new ActorNode();
		if (astMeNode != null)
		{
			val.ActorId = long.MinValue;
			val.Importance = astNode.Importance.Value;
		}
		else if (astNode.Arguments[0] is AstIntegerNode astIntegerNode)
		{
			if (astIntegerNode.Value < 0)
			{
				throw new ParseException(astNode.Position, "Actor id must be a positive value, if it's an integer.");
			}
			val.ActorId = astIntegerNode.Value;
			val.Importance = astNode.Importance.Value;
		}
		else
		{
			if (!(astNode.Arguments[0] is AstGuidNode astGuidNode))
			{
				throw new ParseException(astNode.Position, "Actor id must be an integer, guid or me");
			}
			val.ActorId = -9223372036854775807L;
			val.Importance = astNode.Importance.Value;
			val.ActorGuid = astGuidNode.Value;
		}
		if (astNode.Arguments.Count == 2)
		{
			SetTreeLevel(astNode.Arguments[1], astNode.Level + 1);
			astNode.Arguments[1].Accept(this);
			val.Filter = Value;
		}
		Value = (TreeNode)(object)val;
	}

	private static bool ContainsWildcardCharacter(string text)
	{
		return text.IndexOf('*') >= 0;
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
