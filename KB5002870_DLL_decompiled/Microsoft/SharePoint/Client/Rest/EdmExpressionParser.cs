using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client.Rest;

internal class EdmExpressionParser
{
	private Scanner m_scanner;

	private ParserContext m_currentParserContext;

	private string m_inputForErrorMessage;

	private EdmExpressionParserFlags m_flags;

	private static Tokens[] s_orderByTokenTypes = new Tokens[2]
	{
		Tokens.Asc,
		Tokens.Desc
	};

	private static Tokens[] s_literalTokenTypes = new Tokens[16]
	{
		Tokens.Binary,
		Tokens.DateTime,
		Tokens.DateTimeOffset,
		Tokens.Decimal,
		Tokens.Double,
		Tokens.False,
		Tokens.Guid,
		Tokens.Inf,
		Tokens.Integer,
		Tokens.Integer64,
		Tokens.Nan,
		Tokens.NegInf,
		Tokens.Null,
		Tokens.Single,
		Tokens.String,
		Tokens.True
	};

	private static Tokens[] s_idTokenTypes = new Tokens[11]
	{
		Tokens.Id,
		Tokens.And,
		Tokens.Or,
		Tokens.Gt,
		Tokens.Ge,
		Tokens.Lt,
		Tokens.Le,
		Tokens.Eq,
		Tokens.Ne,
		Tokens.Asc,
		Tokens.Desc
	};

	private static Tokens[] s_comparisonOpTokens = new Tokens[4]
	{
		Tokens.Le,
		Tokens.Lt,
		Tokens.Ge,
		Tokens.Gt
	};

	private static Tokens[] s_equityOpTokens = new Tokens[2]
	{
		Tokens.Eq,
		Tokens.Ne
	};

	public EdmExpressionParser(string input, string inputForErrorMessage)
	{
		m_inputForErrorMessage = inputForErrorMessage;
		m_scanner = new Scanner();
		m_scanner.SetSource(input, 0);
		m_currentParserContext = new ParserContext();
		m_currentParserContext.Type = Tokens.Begin;
		Accept(Tokens.Begin);
	}

	public EdmParserNode ParseFilter()
	{
		m_flags = EdmExpressionParserFlags.AllowSlashInId | EdmExpressionParserFlags.AllowMemberAccess;
		if (ParseExpression(out var node))
		{
			Expect(Tokens.EOF);
			return node;
		}
		return null;
	}

	public IList<EdmParserNode> ParseOrderBy()
	{
		m_flags = EdmExpressionParserFlags.AllowSlashInId;
		IList<EdmParserNode> list = new List<EdmParserNode>();
		if (ParseExpression(out var node))
		{
			if (Accept(s_orderByTokenTypes))
			{
				EdmParserNode edmParserNode = new EdmParserNode(EdmParserNodeType.OrderByOp, m_currentParserContext);
				edmParserNode.Exp1 = node;
				node = edmParserNode;
			}
			else
			{
				EdmParserNode edmParserNode2 = new EdmParserNode(EdmParserNodeType.OrderByOp, m_currentParserContext);
				edmParserNode2.TokenType = Tokens.Asc;
				edmParserNode2.TokenValue = "asc";
				edmParserNode2.Exp1 = node;
				node = edmParserNode2;
			}
			list.Add(node);
			while (Accept(Tokens.Comma))
			{
				if (!ParseExpression(out node))
				{
					throw CreateSyntaxException();
				}
				if (Accept(s_orderByTokenTypes))
				{
					EdmParserNode edmParserNode3 = new EdmParserNode(EdmParserNodeType.OrderByOp, m_currentParserContext);
					edmParserNode3.Exp1 = node;
					node = edmParserNode3;
				}
				else
				{
					EdmParserNode edmParserNode4 = new EdmParserNode(EdmParserNodeType.OrderByOp, m_currentParserContext);
					edmParserNode4.TokenType = Tokens.Asc;
					edmParserNode4.TokenValue = "asc";
					edmParserNode4.Exp1 = node;
					node = edmParserNode4;
				}
				list.Add(node);
			}
			Expect(Tokens.EOF);
			return list;
		}
		throw CreateSyntaxException();
	}

	public List<EdmParserNode> ParsePath()
	{
		m_flags = EdmExpressionParserFlags.ForUrlPath;
		List<EdmParserNode> list = new List<EdmParserNode>();
		EdmParserNode node = null;
		if (ParseIdentifier(allowMethodCall: true, out node))
		{
			list.Add(node);
			while (Accept(Tokens.Slash))
			{
				if (!ParseIdentifier(allowMethodCall: true, out node))
				{
					throw CreateSyntaxException();
				}
				list.Add(node);
			}
		}
		Expect(Tokens.EOF);
		return list;
	}

	public List<string> ParsePropertyList(bool allowWildcard)
	{
		m_flags = EdmExpressionParserFlags.AllowSlashInId;
		if (allowWildcard)
		{
			m_flags |= EdmExpressionParserFlags.AllowStarAsId;
		}
		List<string> list = new List<string>();
		if (ParseIdentifier(allowMethodCall: false, out var node))
		{
			list.Add(node.Value);
			while (Accept(Tokens.Comma))
			{
				if (!ParseIdentifier(allowMethodCall: false, out node))
				{
					throw CreateSyntaxException();
				}
				list.Add(node.Value);
			}
			Expect(Tokens.EOF);
			return list;
		}
		throw CreateSyntaxException();
	}

	public bool TryParseLiteral(out EdmParserNode node)
	{
		if (ParseLiteral(allowQueryStringRef: false, out node) && Accept(Tokens.EOF))
		{
			return true;
		}
		node = null;
		return false;
	}

	private bool ParseExpression(out EdmParserNode node)
	{
		return ParseLogicOr(out node);
	}

	private bool ParsePrimaryExpression(out EdmParserNode node)
	{
		node = null;
		EdmParserNode node2;
		if (Accept(Tokens.OpenParen))
		{
			if (!ParseExpression(out node2))
			{
				throw CreateSyntaxException();
			}
			Expect(Tokens.CloseParen);
			node = node2;
		}
		else if (ParseMemberAccessIdentifier(allowMethodCall: true, out node2))
		{
			node = node2;
		}
		else if (ParseLiteral(out node2))
		{
			node = node2;
		}
		return node != null;
	}

	private bool ParseMemberAccessIdentifier(bool allowMethodCall, out EdmParserNode node)
	{
		node = null;
		if (ParseIdentifier(allowMethodCall, out var node2))
		{
			node = node2;
			if ((m_flags & EdmExpressionParserFlags.AllowMemberAccess) != EdmExpressionParserFlags.None)
			{
				while (Accept(Tokens.Slash))
				{
					node2 = new EdmParserNode(EdmParserNodeType.MemberAccess, m_currentParserContext);
					node2.Exp1 = node;
					node = node2;
					if (!ParseIdentifier(allowMethodCall: false, out node2))
					{
						throw CreateSyntaxException();
					}
					node.Exp2 = node2;
				}
			}
		}
		return node != null;
	}

	private bool ParseIdentifier(bool allowMethodCall, out EdmParserNode node)
	{
		if ((m_flags & EdmExpressionParserFlags.AllowStarAsId) != EdmExpressionParserFlags.None && Accept(Tokens.Star))
		{
			node = new EdmParserNode(EdmParserNodeType.Id, m_currentParserContext);
			return true;
		}
		if (Accept(s_idTokenTypes))
		{
			if ((m_flags & EdmExpressionParserFlags.AllowSlashInId) != EdmExpressionParserFlags.None && m_currentParserContext.Type == Tokens.Slash)
			{
				ParserContext parserContext = new ParserContext();
				parserContext.LastTokenType = m_currentParserContext.LastTokenType;
				parserContext.LastTokenValue = m_currentParserContext.LastTokenValue;
				parserContext.Type = m_currentParserContext.Type;
				parserContext.Value = m_currentParserContext.Value;
				string text = m_currentParserContext.LastTokenValue;
				while (Accept(Tokens.Slash))
				{
					text += "/";
					if (Accept(s_idTokenTypes) || (m_flags.HasFlag(EdmExpressionParserFlags.AllowStarAsId) && Accept(Tokens.Star)))
					{
						text += m_currentParserContext.LastTokenValue;
						continue;
					}
					throw CreateSyntaxException();
				}
				m_currentParserContext.LastTokenType = parserContext.LastTokenType;
				m_currentParserContext.LastTokenValue = text;
				node = new EdmParserNode(EdmParserNodeType.Id, m_currentParserContext);
			}
			else if (allowMethodCall && m_currentParserContext.Type == Tokens.OpenParen)
			{
				EdmParserNode edmParserNode = new EdmParserNode(EdmParserNodeType.MethodCall, m_currentParserContext);
				Expect(Tokens.OpenParen);
				EdmParserNode node2;
				if ((m_flags & EdmExpressionParserFlags.ForUrlPath) != EdmExpressionParserFlags.None)
				{
					if (ParseLiteral(out node2))
					{
						edmParserNode.NodeList.Add(node2);
					}
					else if (ParseIdentifier(allowMethodCall: false, out node2))
					{
						edmParserNode.NodeList.Add(node2);
						Expect(Tokens.Assign);
						if (!ParseLiteral(out node2))
						{
							throw CreateSyntaxException();
						}
						edmParserNode.NodeList.Add(node2);
						while (Accept(Tokens.Comma))
						{
							if (!ParseIdentifier(allowMethodCall: false, out node2))
							{
								throw CreateSyntaxException();
							}
							edmParserNode.NodeList.Add(node2);
							Expect(Tokens.Assign);
							if (!ParseLiteral(out node2))
							{
								throw CreateSyntaxException();
							}
							edmParserNode.NodeList.Add(node2);
						}
					}
				}
				else if (ParseExpression(out node2))
				{
					edmParserNode.NodeList.Add(node2);
					while (Accept(Tokens.Comma))
					{
						if (ParseExpression(out node2))
						{
							edmParserNode.NodeList.Add(node2);
							continue;
						}
						throw CreateSyntaxException();
					}
				}
				Expect(Tokens.CloseParen);
				node = edmParserNode;
			}
			else
			{
				node = new EdmParserNode(EdmParserNodeType.Id, m_currentParserContext);
			}
			return true;
		}
		node = null;
		return false;
	}

	private bool ParseLiteral(bool allowQueryStringRef, out EdmParserNode node)
	{
		if (Accept(s_literalTokenTypes))
		{
			node = new EdmParserNode(EdmParserNodeType.Literal, m_currentParserContext);
			return true;
		}
		if (allowQueryStringRef && Accept(Tokens.QueryStringRef))
		{
			node = new EdmParserNode(EdmParserNodeType.Literal, m_currentParserContext);
			return true;
		}
		node = null;
		return false;
	}

	private bool ParseLiteral(out EdmParserNode node)
	{
		return ParseLiteral(allowQueryStringRef: true, out node);
	}

	private bool ParseUnary(out EdmParserNode node)
	{
		if (Accept(Tokens.Not))
		{
			node = new EdmParserNode(EdmParserNodeType.UnaryOp, m_currentParserContext);
			if (!ParseUnary(out var node2))
			{
				throw CreateSyntaxException();
			}
			node.Exp1 = node2;
			return true;
		}
		return ParsePrimaryExpression(out node);
	}

	private bool ParseComparison(out EdmParserNode node)
	{
		if (ParseUnary(out var node2))
		{
			node = node2;
			while (Accept(s_comparisonOpTokens))
			{
				EdmParserNode edmParserNode = new EdmParserNode(EdmParserNodeType.BinaryOp, m_currentParserContext);
				if (!ParseUnary(out node2))
				{
					throw CreateSyntaxException();
				}
				edmParserNode.Exp1 = node;
				edmParserNode.Exp2 = node2;
				node = edmParserNode;
			}
			return true;
		}
		node = null;
		return false;
	}

	private bool ParseEquity(out EdmParserNode node)
	{
		if (ParseComparison(out var node2))
		{
			node = node2;
			while (Accept(s_equityOpTokens))
			{
				EdmParserNode edmParserNode = new EdmParserNode(EdmParserNodeType.BinaryOp, m_currentParserContext);
				if (!ParseComparison(out node2))
				{
					throw CreateSyntaxException();
				}
				edmParserNode.Exp1 = node;
				edmParserNode.Exp2 = node2;
				node = edmParserNode;
			}
			return true;
		}
		node = null;
		return false;
	}

	private bool ParseLogicAnd(out EdmParserNode node)
	{
		if (ParseEquity(out var node2))
		{
			node = node2;
			while (Accept(Tokens.And))
			{
				EdmParserNode edmParserNode = new EdmParserNode(EdmParserNodeType.BinaryOp, m_currentParserContext);
				if (!ParseEquity(out node2))
				{
					throw CreateSyntaxException();
				}
				edmParserNode.Exp1 = node;
				edmParserNode.Exp2 = node2;
				node = edmParserNode;
			}
			return true;
		}
		node = null;
		return false;
	}

	private bool ParseLogicOr(out EdmParserNode node)
	{
		if (ParseLogicAnd(out var node2))
		{
			node = node2;
			while (Accept(Tokens.Or))
			{
				EdmParserNode edmParserNode = new EdmParserNode(EdmParserNodeType.BinaryOp, m_currentParserContext);
				if (!ParseLogicAnd(out node2))
				{
					throw CreateSyntaxException();
				}
				edmParserNode.Exp1 = node;
				edmParserNode.Exp2 = node2;
				node = edmParserNode;
			}
			return true;
		}
		node = null;
		return false;
	}

	private bool Accept(Tokens[] tokTypes)
	{
		if (Array.IndexOf(tokTypes, m_currentParserContext.Type) >= 0)
		{
			if (m_currentParserContext.Type != Tokens.EOF)
			{
				GetToken();
			}
			return true;
		}
		return false;
	}

	private bool Accept(Tokens tokType)
	{
		if (tokType == m_currentParserContext.Type)
		{
			if (m_currentParserContext.Type != Tokens.EOF)
			{
				GetToken();
			}
			return true;
		}
		return false;
	}

	private void Expect(Tokens tokType)
	{
		if (tokType == m_currentParserContext.Type)
		{
			if (m_currentParserContext.Type != Tokens.EOF)
			{
				GetToken();
			}
			return;
		}
		throw CreateSyntaxException();
	}

	private void GetToken()
	{
		Tokens type;
		while ((type = (Tokens)m_scanner.yylex()) == Tokens.WhiteSpace)
		{
		}
		m_currentParserContext.LastTokenType = m_currentParserContext.Type;
		m_currentParserContext.LastTokenValue = m_currentParserContext.Value;
		m_currentParserContext.LastTokenPosition = m_currentParserContext.Position;
		m_currentParserContext.Type = type;
		m_currentParserContext.Value = m_scanner.yytext;
		m_currentParserContext.Position = m_scanner.yypos;
	}

	private Exception CreateSyntaxException()
	{
		return CreateSyntaxException(m_inputForErrorMessage);
	}

	private Exception CreateSyntaxException(string expression)
	{
		return new InvalidClientQueryException(Resources.GetString("InvalidQueryExpression", expression));
	}
}
