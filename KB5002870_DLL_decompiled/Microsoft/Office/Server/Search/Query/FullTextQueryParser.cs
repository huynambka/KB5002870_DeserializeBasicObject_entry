using System;
using System.Linq;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class FullTextQueryParser
{
	private FullTextQueryLexer m_lexer;

	private FullTextParseToken CurrentToken => m_lexer.CurrentToken;

	internal FullTextQueryParser(FullTextQueryLexer lexer)
	{
		m_lexer = lexer;
	}

	internal TreeNode CreateRestrictionTree()
	{
		return Start();
	}

	private void VerifyCondition(bool fCondition, string sComment)
	{
		if (!fCondition)
		{
			throw new InvalidOperationException(sComment);
		}
	}

	private void NextToken()
	{
		m_lexer.NextToken();
	}

	private TreeNode Start()
	{
		TreeNode result = null;
		if (CurrentToken.TokenType != FullTextParseTokenType.EOT)
		{
			result = Expr(fTopLevel: true);
		}
		VerifyCondition(CurrentToken.TokenType == FullTextParseTokenType.EOT, "Start: no EOT");
		return result;
	}

	private TreeNode Expr(bool fTopLevel)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		GroupNode val = null;
		TreeNode val2 = null;
		while (CurrentToken.TokenType != FullTextParseTokenType.EOT)
		{
			if (CurrentToken.TokenType == FullTextParseTokenType.RBracket)
			{
				if (!fTopLevel)
				{
					break;
				}
				NextToken();
			}
			TreeNode val3 = Or();
			if (val3 != null)
			{
				if (val != null)
				{
					val.AddNode(val3);
				}
				else if (val2 != null)
				{
					val = (GroupNode)new AndNode();
					val.AddNode(val2);
					val.AddNode(val3);
					val2 = null;
				}
				else
				{
					val2 = val3;
				}
			}
		}
		if (val != null)
		{
			return (TreeNode)(object)val;
		}
		return val2;
	}

	private TreeNode Or()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		GroupNode val = null;
		TreeNode val2 = null;
		bool flag = false;
		while (!flag)
		{
			switch (CurrentToken.TokenType)
			{
			case FullTextParseTokenType.EOT:
			case FullTextParseTokenType.RBracket:
				flag = true;
				continue;
			}
			TreeNode val3 = And();
			if (val3 != null)
			{
				if (val != null)
				{
					val.AddNode(val3);
				}
				else if (val2 != null)
				{
					val = (GroupNode)new OrNode();
					val.AddNode(val2);
					val.AddNode(val3);
					val2 = null;
				}
				else
				{
					val2 = val3;
				}
			}
			if (CurrentToken.TokenType == FullTextParseTokenType.OR)
			{
				NextToken();
			}
			else
			{
				flag = true;
			}
		}
		if (val != null)
		{
			return (TreeNode)(object)val;
		}
		return val2;
	}

	private TreeNode And()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		GroupNode val = null;
		TreeNode val2 = null;
		bool flag = false;
		while (!flag)
		{
			switch (CurrentToken.TokenType)
			{
			case FullTextParseTokenType.EOT:
			case FullTextParseTokenType.RBracket:
				flag = true;
				continue;
			}
			TreeNode val3 = Not();
			if (val3 != null)
			{
				if (val != null)
				{
					val.AddNode(val3);
				}
				else if (val2 != null)
				{
					val = (GroupNode)new AndNode();
					val.AddNode(val2);
					val.AddNode(val3);
					val2 = null;
				}
				else
				{
					val2 = val3;
				}
			}
			if (CurrentToken.TokenType == FullTextParseTokenType.AND)
			{
				NextToken();
			}
			else
			{
				flag = true;
			}
		}
		if (val != null)
		{
			return (TreeNode)(object)val;
		}
		return val2;
	}

	private TreeNode Not()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		TreeNode result = null;
		FullTextParseTokenType tokenType = CurrentToken.TokenType;
		if (tokenType == FullTextParseTokenType.NOT)
		{
			NextToken();
			TreeNode val = Restr();
			if (val != null)
			{
				if (((object)val).GetType() == typeof(NotNode))
				{
					NotNode val2 = (NotNode)(object)((val is NotNode) ? val : null);
					result = ((UnaryNode)val2).Node;
				}
				else
				{
					NotNode val3 = new NotNode();
					((UnaryNode)val3).Node = val;
					result = (TreeNode)(object)val3;
				}
			}
		}
		else
		{
			result = Restr();
		}
		return result;
	}

	private TreeNode Restr()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		TreeNode result = null;
		switch (CurrentToken.TokenType)
		{
		case FullTextParseTokenType.LBracket:
			NextToken();
			result = Expr(fTopLevel: false);
			VerifyCondition(CurrentToken.TokenType == FullTextParseTokenType.RBracket || CurrentToken.TokenType == FullTextParseTokenType.EOT, "Restr: unexpected token after Expr");
			if (CurrentToken.TokenType == FullTextParseTokenType.RBracket)
			{
				NextToken();
			}
			break;
		case FullTextParseTokenType.WORDS:
		case FullTextParseTokenType.Word:
		case FullTextParseTokenType.Phrase:
		case FullTextParseTokenType.Prefix:
			if (CurrentToken.TokenType == FullTextParseTokenType.Phrase)
			{
				StringNode val = new StringNode(CurrentToken.RawString);
				val.Mode = (StringOperatorMode)0;
				result = (TreeNode)(object)val;
				NextToken();
			}
			else
			{
				result = Near();
			}
			break;
		case FullTextParseTokenType.ALL:
			result = AllAny(FullTextParseTokenType.ALL);
			break;
		case FullTextParseTokenType.ANY:
			result = AllAny(FullTextParseTokenType.ANY);
			break;
		case FullTextParseTokenType.NONE:
			result = None();
			break;
		case FullTextParseTokenType.NEAR:
			throw new InvalidOperationException("Invalid restriction");
		}
		return result;
	}

	private TreeNode CollectTList(WordsNode parentNode)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		NextToken();
		VerifyCondition(CurrentToken.TokenType == FullTextParseTokenType.LBracket, "Invalid TList grammar - no LBracket");
		do
		{
			NextToken();
			StringNode val = new StringNode(CurrentToken.RawString);
			switch (CurrentToken.TokenType)
			{
			case FullTextParseTokenType.Word:
				val.Mode = (StringOperatorMode)1;
				break;
			case FullTextParseTokenType.Phrase:
				val.Mode = (StringOperatorMode)0;
				break;
			case FullTextParseTokenType.Prefix:
				val.Mode = (StringOperatorMode)1;
				val.Wildcard = true;
				break;
			case FullTextParseTokenType.RBracket:
				val = null;
				break;
			default:
				throw new InvalidOperationException("Invalid TList grammar - unknown token");
			}
			if (val != null)
			{
				if (((OrderedGroupNode)parentNode).PrimaryNode == null)
				{
					((OrderedGroupNode)parentNode).PrimaryNode = (TreeNode)(object)val;
				}
				else
				{
					((OrderedGroupNode)parentNode).AddSecondaryNode((TreeNode)(object)val);
				}
			}
		}
		while (CurrentToken.TokenType != FullTextParseTokenType.RBracket);
		NextToken();
		TreeNode result = (TreeNode)(object)parentNode;
		int num = 0;
		if (((OrderedGroupNode)parentNode).PrimaryNode != null)
		{
			num = 1 + ((OrderedGroupNode)parentNode).SecondaryNodes.Count();
		}
		switch (num)
		{
		case 0:
			result = null;
			break;
		case 1:
			result = ((OrderedGroupNode)parentNode).PrimaryNode;
			break;
		}
		return result;
	}

	private TreeNode None()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		VerifyCondition(CurrentToken.TokenType == FullTextParseTokenType.NONE, "Invalid restriction - NONE token is expected");
		NotNode val = null;
		if (!string.IsNullOrEmpty(CurrentToken.RawString))
		{
			val = new NotNode();
			StringNode val2 = new StringNode(CurrentToken.RawString);
			val2.Mode = (StringOperatorMode)2;
			((UnaryNode)val).Node = (TreeNode)(object)val2;
		}
		NextToken();
		return (TreeNode)(object)val;
	}

	private TreeNode AllAny(FullTextParseTokenType op)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		VerifyCondition(op == FullTextParseTokenType.ALL || op == FullTextParseTokenType.ANY, "Invalid grammar - ANY or ALL tokens are expected");
		StringNode val = null;
		if (!string.IsNullOrEmpty(CurrentToken.RawString))
		{
			val = new StringNode(CurrentToken.RawString);
			if (op == FullTextParseTokenType.ALL)
			{
				val.Mode = (StringOperatorMode)1;
			}
			else
			{
				val.Mode = (StringOperatorMode)2;
			}
		}
		NextToken();
		return (TreeNode)(object)val;
	}

	private TreeNode Words()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		VerifyCondition(CurrentToken.TokenType == FullTextParseTokenType.WORDS, "Invalid grammar - WORDS token is expected");
		WordsNode parentNode = new WordsNode();
		return CollectTList(parentNode);
	}

	private TreeNode TailNear(TreeNode firstNearNode)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		VerifyCondition(((object)firstNearNode).GetType() == typeof(StringNode) || ((object)firstNearNode).GetType() == typeof(WordsNode), "Invalid TailNear");
		OnearNode val = new OnearNode();
		val.ExtraTermsAllowed = 8;
		((OrderedGroupNode)val).PrimaryNode = firstNearNode;
		while (CurrentToken.TokenType == FullTextParseTokenType.NEAR)
		{
			NextToken();
			TreeNode val2 = STerm();
			VerifyCondition(((object)val2).GetType() == typeof(StringNode) || ((object)val2).GetType() == typeof(WordsNode), "Invalid TailNear 2");
			((OrderedGroupNode)val).AddSecondaryNode(val2);
		}
		return (TreeNode)(object)val;
	}

	private TreeNode Near()
	{
		TreeNode val = STerm();
		if (CurrentToken.TokenType == FullTextParseTokenType.NEAR)
		{
			return TailNear(val);
		}
		return val;
	}

	private void TailWord(StringNode textNode)
	{
		NextToken();
		if (CurrentToken.TokenType == FullTextParseTokenType.Word)
		{
			while (CurrentToken.TokenType == FullTextParseTokenType.Word)
			{
				textNode.Text = textNode.Text + " " + CurrentToken.RawString;
				NextToken();
			}
		}
	}

	private TreeNode STerm()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		TreeNode result;
		switch (CurrentToken.TokenType)
		{
		case FullTextParseTokenType.Word:
		{
			StringNode val3 = new StringNode(CurrentToken.RawString);
			val3.Mode = (StringOperatorMode)1;
			if (!CurrentToken.Excluded)
			{
				TailWord(val3);
			}
			else
			{
				NextToken();
			}
			result = (TreeNode)(object)val3;
			break;
		}
		case FullTextParseTokenType.Phrase:
		{
			StringNode val2 = new StringNode(CurrentToken.RawString);
			val2.Mode = (StringOperatorMode)0;
			result = (TreeNode)(object)val2;
			NextToken();
			break;
		}
		case FullTextParseTokenType.Prefix:
		{
			StringNode val = new StringNode(CurrentToken.RawString);
			val.Mode = (StringOperatorMode)1;
			val.Wildcard = true;
			result = (TreeNode)(object)val;
			NextToken();
			break;
		}
		case FullTextParseTokenType.WORDS:
			result = Words();
			break;
		default:
			throw new InvalidOperationException("Invalid STerm");
		}
		return result;
	}
}
