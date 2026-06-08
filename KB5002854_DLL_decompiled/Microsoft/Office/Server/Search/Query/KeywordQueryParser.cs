using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class KeywordQueryParser
{
	private static Dictionary<string, object> s_tblEqualsProps;

	private KeywordQueryLexerOld m_lexer;

	private ParseToken CurrentToken => m_lexer.CurrentToken;

	internal KeywordQueryParser(string keywords, SchemaInfoGetter schemaInfoGetter)
	{
		if (s_tblEqualsProps == null)
		{
			s_tblEqualsProps = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { { "Site", null } };
		}
		m_lexer = new KeywordQueryLexerOld(keywords, schemaInfoGetter);
	}

	internal void Parse(out Constraint richConstraints, out string searchTerms)
	{
		richConstraints = Start();
		searchTerms = m_lexer.SearchTerms;
		if (string.IsNullOrEmpty(searchTerms) && richConstraints == null && m_lexer.TokenCount > 0)
		{
			throw new QueryMalformedException();
		}
	}

	private void NextToken()
	{
		m_lexer.NextToken();
	}

	private Constraint Start()
	{
		return Expr(topLevel: true);
	}

	private Constraint Expr(bool topLevel)
	{
		ConstraintCollection constraintCollection = new AndConstraintCollection();
		Dictionary<string, OrConstraintCollection> dictionary = new Dictionary<string, OrConstraintCollection>(StringComparer.OrdinalIgnoreCase);
		while (CurrentToken.TokenType != ParseTokenType.EOT)
		{
			if (CurrentToken.TokenType == ParseTokenType.RBracket)
			{
				if (!topLevel)
				{
					break;
				}
				NextToken();
			}
			Constraint constraint = Or();
			if (constraint == null)
			{
				continue;
			}
			string text = null;
			if (constraint is ContainsConstraint containsConstraint)
			{
				text = containsConstraint.Property;
			}
			else if (constraint is ValueConstraint valueConstraint)
			{
				text = valueConstraint.Property;
			}
			if (text != null)
			{
				if (!dictionary.ContainsKey(text))
				{
					dictionary.Add(text, new OrConstraintCollection());
				}
				dictionary[text].Add(constraint);
			}
			else
			{
				constraintCollection.Add(constraint);
			}
		}
		foreach (OrConstraintCollection value in dictionary.Values)
		{
			if (value.Count == 1)
			{
				constraintCollection.Add(value[0]);
			}
			else if (value.Count > 1)
			{
				constraintCollection.Add(value);
			}
		}
		if (constraintCollection.Count == 0)
		{
			return null;
		}
		if (constraintCollection.Count == 1)
		{
			return constraintCollection[0];
		}
		return constraintCollection;
	}

	private Constraint Or()
	{
		ConstraintCollection constraintCollection = new OrConstraintCollection();
		bool flag = false;
		while (!flag)
		{
			switch (CurrentToken.TokenType)
			{
			case ParseTokenType.EOT:
			case ParseTokenType.RBracket:
				flag = true;
				continue;
			}
			Constraint constraint = And();
			if (constraint != null)
			{
				constraintCollection.Add(constraint);
			}
			if (CurrentToken.TokenType == ParseTokenType.OR)
			{
				NextToken();
			}
			else
			{
				flag = true;
			}
		}
		if (constraintCollection.Count == 0)
		{
			return null;
		}
		if (constraintCollection.Count == 1)
		{
			return constraintCollection[0];
		}
		return constraintCollection;
	}

	private Constraint And()
	{
		ConstraintCollection constraintCollection = new AndConstraintCollection();
		bool flag = false;
		while (!flag)
		{
			switch (CurrentToken.TokenType)
			{
			case ParseTokenType.EOT:
			case ParseTokenType.RBracket:
				flag = true;
				continue;
			}
			Constraint constraint = Not();
			if (constraint != null)
			{
				constraintCollection.Add(constraint);
			}
			if (CurrentToken.TokenType == ParseTokenType.AND)
			{
				NextToken();
			}
			else
			{
				flag = true;
			}
		}
		if (constraintCollection.Count == 0)
		{
			return null;
		}
		if (constraintCollection.Count == 1)
		{
			return constraintCollection[0];
		}
		return constraintCollection;
	}

	private Constraint Not()
	{
		bool flag = false;
		if (CurrentToken.TokenType == ParseTokenType.NOT)
		{
			flag = true;
			NextToken();
		}
		Constraint constraint = Restr();
		if (flag && constraint != null)
		{
			return new NotConstraint(constraint);
		}
		return constraint;
	}

	private static Constraint CreateConstraintForColonRestriction(ParseTokenProperty tokenProperty)
	{
		Constraint constraint = null;
		ushort num = (ushort)(tokenProperty.DBTYPE & 0xBFFF & 0xEFFF);
		if (num == 130 && (tokenProperty.Flags & 0x100) != 0 && !s_tblEqualsProps.ContainsKey(tokenProperty.Property))
		{
			if (tokenProperty.Value.Type == ParseValueType.QuotedValue)
			{
				string value = tokenProperty.Value.Value;
				constraint = ((value.Length <= 0 || value[value.Length - 1] != '*') ? new ContainsConstraint(tokenProperty.Property, value, ContainsBehavior.Exact) : new ContainsConstraint(tokenProperty.Property, value.Remove(value.Length - 1), ContainsBehavior.Prefix));
			}
			else
			{
				constraint = new ContainsConstraint(tokenProperty.Property, tokenProperty.Value.Value, ContainsBehavior.Prefix);
			}
			if (tokenProperty.Excluded)
			{
				constraint = new NotConstraint(constraint);
			}
		}
		else
		{
			string value2 = tokenProperty.Value.Value;
			if (num != 130 || (tokenProperty.Flags & 0x400) != 0 || (tokenProperty.Flags & 0x200) == 0 || value2.Length <= 0 || value2[value2.Length - 1] != '*')
			{
				constraint = ((!tokenProperty.Excluded) ? ((ValueConstraint)new EqualsConstraint(tokenProperty.Property, value2)) : ((ValueConstraint)new NotEqualsConstraint(tokenProperty.Property, value2)));
			}
			else
			{
				string value3 = value2.Remove(value2.Length - 1).Replace("%", "%%") + "%";
				constraint = new ContainsConstraint(tokenProperty.Property, value3, ContainsBehavior.Like);
				if (tokenProperty.Excluded)
				{
					constraint = new NotConstraint(constraint);
				}
			}
		}
		return constraint;
	}

	private Constraint Restr()
	{
		Constraint result = null;
		switch (CurrentToken.TokenType)
		{
		case ParseTokenType.Property:
		{
			ParseTokenProperty parseTokenProperty = (ParseTokenProperty)CurrentToken;
			switch (parseTokenProperty.Op)
			{
			case ParseOperation.Colon:
				result = CreateConstraintForColonRestriction(parseTokenProperty);
				break;
			case ParseOperation.Equals:
				result = ((!parseTokenProperty.Excluded) ? ((ValueConstraint)new EqualsConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)) : ((ValueConstraint)new NotEqualsConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)));
				break;
			case ParseOperation.NotEquals:
				result = ((!parseTokenProperty.Excluded) ? ((ValueConstraint)new NotEqualsConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)) : ((ValueConstraint)new EqualsConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)));
				break;
			case ParseOperation.GreaterThan:
				result = ((!parseTokenProperty.Excluded) ? ((ValueConstraint)new GreaterThanConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)) : ((ValueConstraint)new LessThanEqualsConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)));
				break;
			case ParseOperation.GreaterThanEquals:
				result = ((!parseTokenProperty.Excluded) ? ((ValueConstraint)new GreaterThanEqualsConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)) : ((ValueConstraint)new LessThanConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)));
				break;
			case ParseOperation.LessThan:
				result = ((!parseTokenProperty.Excluded) ? ((ValueConstraint)new LessThanConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)) : ((ValueConstraint)new GreaterThanEqualsConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)));
				break;
			case ParseOperation.LessThanEquals:
				result = ((!parseTokenProperty.Excluded) ? ((ValueConstraint)new LessThanEqualsConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)) : ((ValueConstraint)new GreaterThanConstraint(parseTokenProperty.Property, parseTokenProperty.Value.Value)));
				break;
			}
			NextToken();
			break;
		}
		case ParseTokenType.LBracket:
			NextToken();
			result = Expr(topLevel: false);
			if (CurrentToken.TokenType == ParseTokenType.RBracket)
			{
				NextToken();
			}
			break;
		default:
			result = null;
			break;
		}
		return result;
	}
}
