namespace Microsoft.SharePoint.WebPartPages;

internal class TokenStr
{
	private SubString _text;

	private SubString _cur;

	private Token _next;

	private ErrorInfo _errInfo;

	internal TokenStr(SubString text)
	{
		_text = text;
		_cur = new SubString(text);
		_next = new Token();
		_errInfo = new ErrorInfo();
	}

	internal TokenType getNext(Token token)
	{
		if (token == null)
		{
			return TokenType.Null;
		}
		SubString.AdvancePastWhitespace(_cur);
		if (_next.SqlTokenType == TokenType.Null)
		{
			peekNext1(token);
		}
		else
		{
			token.Assign(_next);
		}
		if (token.Text != null)
		{
			_cur.StartIndex += token.Text.Length;
			_cur.Length -= token.Text.Length;
		}
		_next = new Token();
		return token.SqlTokenType;
	}

	public void peekNext2(Token first, Token second)
	{
		SubString s = new SubString(_cur);
		getNext(first);
		getNext(second);
		_next = new Token();
		_cur = new SubString(s);
	}

	public void peekNext3(Token first, Token second, Token third)
	{
		SubString s = new SubString(_cur);
		getNext(first);
		getNext(second);
		getNext(third);
		_next = new Token();
		_cur = new SubString(s);
	}

	public void peekNext4(Token first, Token second, Token third, Token fourth)
	{
		SubString s = new SubString(_cur);
		getNext(first);
		getNext(second);
		getNext(third);
		getNext(fourth);
		_next = new Token();
		_cur = new SubString(s);
	}

	public void peekNext5(Token first, Token second, Token third, Token fourth, Token fifth)
	{
		SubString s = new SubString(_cur);
		getNext(first);
		getNext(second);
		getNext(third);
		getNext(fourth);
		getNext(fifth);
		_next = new Token();
		_cur = new SubString(s);
	}

	public void peekNext6(Token first, Token second, Token third, Token fourth, Token fifth, Token sixth)
	{
		SubString s = new SubString(_cur);
		getNext(first);
		getNext(second);
		getNext(third);
		getNext(fourth);
		getNext(fifth);
		getNext(sixth);
		_next = new Token();
		_cur = new SubString(s);
	}

	public TokenType peekNext1(Token token)
	{
		if (token == null || token.Text == null)
		{
			return TokenType.Null;
		}
		if (_next.SqlTokenType != TokenType.Null)
		{
			token.Assign(_next);
			return token.SqlTokenType;
		}
		SubString subString = new SubString(_cur);
		SubString.AdvancePastWhitespace(subString);
		SubString subString2 = new SubString(subString);
		char c = subString.star();
		if (subString.star() == '\0')
		{
			token.Text.MakeNull();
			token.SqlTokenType = TokenType.EOF;
			return TokenType.EOF;
		}
		switch (subString.star())
		{
		case '=':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Equals;
			break;
		case '<':
			if (subString[1] == '=')
			{
				token.Text.Assign(subString2, 2);
				token.SqlTokenType = TokenType.LessOrEquals;
			}
			else if (subString[1] == '>')
			{
				token.Text.Assign(subString2, 2);
				token.SqlTokenType = TokenType.NotEquals;
			}
			else
			{
				token.Text.Assign(subString2, 1);
				token.SqlTokenType = TokenType.LessThan;
			}
			break;
		case '>':
			if (subString[1] == '=')
			{
				token.Text.Assign(subString2, 2);
				token.SqlTokenType = TokenType.GreaterOrEquals;
			}
			else
			{
				token.Text.Assign(subString2, 1);
				token.SqlTokenType = TokenType.GreaterThan;
			}
			break;
		case '-':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Minus;
			break;
		case '~':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.UnaryNot;
			break;
		case '%':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Modulo;
			break;
		case '+':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Plus;
			break;
		case '*':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Star;
			break;
		case '/':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Slash;
			break;
		case '&':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.And;
			break;
		case '|':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Or;
			break;
		case '^':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Exclude;
			break;
		case ':':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Colon;
			break;
		case '(':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.LeftParen;
			break;
		case ')':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.RightParen;
			break;
		case ',':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Comma;
			break;
		case '.':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Dot;
			break;
		case ';':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Semicolon;
			break;
		case '@':
			if (subString[1] == '@')
			{
				token.Text.Assign(subString2, 2);
				token.SqlTokenType = TokenType.SQLAt;
			}
			else
			{
				token.Text.Assign(subString2, 1);
				token.SqlTokenType = TokenType.AtSign;
			}
			break;
		case '?':
			token.Text.Assign(subString2, 1);
			token.SqlTokenType = TokenType.Question;
			break;
		case '"':
		case '\'':
			c = subString.star();
			do
			{
				++subString;
			}
			while (subString.star() != 0 && subString.star() != c);
			if (subString.star() != 0 && subString[1] == c)
			{
				++subString;
				do
				{
					++subString;
				}
				while (subString.star() != 0 && subString.star() != c);
			}
			if (subString.star() == '\0')
			{
				_errInfo.ErrorType = SqlParserErrorType.UnterminatedString;
				token.Text.MakeNull();
				token.SqlTokenType = TokenType.Error;
			}
			else
			{
				++subString;
				token.Text.Assign(subString2, subString.StartIndex - subString2.StartIndex);
				token.SqlTokenType = TokenType.String;
			}
			break;
		case '[':
			do
			{
				++subString;
			}
			while (subString.star() != 0 && subString.star() != ']');
			if (subString.star() == '\0')
			{
				_errInfo.ErrorType = SqlParserErrorType.UnterminatedString;
				token.Text.MakeNull();
				token.SqlTokenType = TokenType.Error;
			}
			else
			{
				++subString;
				token.Text.Assign(subString2, subString.StartIndex - subString2.StartIndex);
				token.SqlTokenType = TokenType.Name;
			}
			break;
		default:
			if (subString.star() == '0' && (subString[1] == 'x' || subString[1] == 'X'))
			{
				++subString;
				++subString;
				for (; subString.star() != 0 && SqlCharacter.isHexChar(subString.star()); ++subString)
				{
				}
			}
			else if (SqlCharacter.isAsciiDigit(subString.star()))
			{
				bool flag = false;
				do
				{
					++subString;
				}
				while (subString.star() != 0 && (SqlCharacter.isAsciiDigit(subString.star()) || (!flag && (flag = subString.star() == '.'))));
				if (subString.star() == 'e' || subString.star() == 'E')
				{
					++subString;
					if (subString.star() == '+' || subString.star() == '-')
					{
						++subString;
					}
					do
					{
						++subString;
					}
					while (subString.star() != 0 && SqlCharacter.isAsciiDigit(subString.star()));
				}
				token.Text.Assign(subString2, subString.StartIndex - subString2.StartIndex);
				token.SqlTokenType = TokenType.Number;
			}
			else if (SqlCharacter.isStartNameChar(subString.star()))
			{
				do
				{
					++subString;
				}
				while (subString.star() != 0 && SqlCharacter.isNameChar(subString.star()));
				token.Text.Assign(subString2, subString.StartIndex - subString2.StartIndex);
				TokenType tokenType = SqlCharacter.isSqlKeyword(token.Text, token.Text.Length);
				if (tokenType != TokenType.Null)
				{
					token.SqlTokenType = tokenType;
				}
				else
				{
					token.SqlTokenType = TokenType.Name;
				}
			}
			else
			{
				_errInfo.ErrorType = SqlParserErrorType.UnrecognizedToken;
				token.Text.MakeNull();
				token.SqlTokenType = TokenType.Error;
			}
			break;
		}
		_next.Assign(token);
		return token.SqlTokenType;
	}
}
