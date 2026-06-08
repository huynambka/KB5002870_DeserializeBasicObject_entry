using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F44 RID: 12100
	internal class TokenStr
	{
		// Token: 0x0601D592 RID: 120210 RVA: 0x00A0E0F3 File Offset: 0x00A0C2F3
		internal TokenStr(SubString text)
		{
			this._text = text;
			this._cur = new SubString(text);
			this._next = new Token();
			this._errInfo = new ErrorInfo();
		}

		// Token: 0x0601D593 RID: 120211 RVA: 0x00A0E124 File Offset: 0x00A0C324
		internal TokenType getNext(Token token)
		{
			if (token == null)
			{
				return TokenType.Null;
			}
			SubString.AdvancePastWhitespace(this._cur);
			if (this._next.SqlTokenType == TokenType.Null)
			{
				this.peekNext1(token);
			}
			else
			{
				token.Assign(this._next);
			}
			if (token.Text != null)
			{
				this._cur.StartIndex += token.Text.Length;
				this._cur.Length -= token.Text.Length;
			}
			this._next = new Token();
			return token.SqlTokenType;
		}

		// Token: 0x0601D594 RID: 120212 RVA: 0x00A0E1B8 File Offset: 0x00A0C3B8
		public void peekNext2(Token first, Token second)
		{
			SubString subString = new SubString(this._cur);
			this.getNext(first);
			this.getNext(second);
			this._next = new Token();
			this._cur = new SubString(subString);
		}

		// Token: 0x0601D595 RID: 120213 RVA: 0x00A0E1F8 File Offset: 0x00A0C3F8
		public void peekNext3(Token first, Token second, Token third)
		{
			SubString subString = new SubString(this._cur);
			this.getNext(first);
			this.getNext(second);
			this.getNext(third);
			this._next = new Token();
			this._cur = new SubString(subString);
		}

		// Token: 0x0601D596 RID: 120214 RVA: 0x00A0E240 File Offset: 0x00A0C440
		public void peekNext4(Token first, Token second, Token third, Token fourth)
		{
			SubString subString = new SubString(this._cur);
			this.getNext(first);
			this.getNext(second);
			this.getNext(third);
			this.getNext(fourth);
			this._next = new Token();
			this._cur = new SubString(subString);
		}

		// Token: 0x0601D597 RID: 120215 RVA: 0x00A0E294 File Offset: 0x00A0C494
		public void peekNext5(Token first, Token second, Token third, Token fourth, Token fifth)
		{
			SubString subString = new SubString(this._cur);
			this.getNext(first);
			this.getNext(second);
			this.getNext(third);
			this.getNext(fourth);
			this.getNext(fifth);
			this._next = new Token();
			this._cur = new SubString(subString);
		}

		// Token: 0x0601D598 RID: 120216 RVA: 0x00A0E2F0 File Offset: 0x00A0C4F0
		public void peekNext6(Token first, Token second, Token third, Token fourth, Token fifth, Token sixth)
		{
			SubString subString = new SubString(this._cur);
			this.getNext(first);
			this.getNext(second);
			this.getNext(third);
			this.getNext(fourth);
			this.getNext(fifth);
			this.getNext(sixth);
			this._next = new Token();
			this._cur = new SubString(subString);
		}

		// Token: 0x0601D599 RID: 120217 RVA: 0x00A0E354 File Offset: 0x00A0C554
		public TokenType peekNext1(Token token)
		{
			if (token == null || token.Text == null)
			{
				return TokenType.Null;
			}
			if (this._next.SqlTokenType != TokenType.Null)
			{
				token.Assign(this._next);
				return token.SqlTokenType;
			}
			SubString subString = new SubString(this._cur);
			SubString.AdvancePastWhitespace(subString);
			SubString subString2 = new SubString(subString);
			char c = subString.star();
			if (subString.star() == '\0')
			{
				token.Text.MakeNull();
				token.SqlTokenType = TokenType.EOF;
				return TokenType.EOF;
			}
			char c2 = subString.star();
			if (c2 <= '[')
			{
				switch (c2)
				{
				case '"':
				case '\'':
					c = subString.star();
					do
					{
						subString = SubString.op_Increment(subString);
					}
					while (subString.star() != '\0' && subString.star() != c);
					if (subString.star() != '\0' && subString[1] == c)
					{
						subString = SubString.op_Increment(subString);
						do
						{
							subString = SubString.op_Increment(subString);
						}
						while (subString.star() != '\0' && subString.star() != c);
					}
					if (subString.star() == '\0')
					{
						this._errInfo.ErrorType = SqlParserErrorType.UnterminatedString;
						token.Text.MakeNull();
						token.SqlTokenType = TokenType.Error;
						goto IL_0690;
					}
					subString = SubString.op_Increment(subString);
					token.Text.Assign(subString2, subString.StartIndex - subString2.StartIndex);
					token.SqlTokenType = TokenType.String;
					goto IL_0690;
				case '#':
				case '$':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
					break;
				case '%':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Modulo;
					goto IL_0690;
				case '&':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.And;
					goto IL_0690;
				case '(':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.LeftParen;
					goto IL_0690;
				case ')':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.RightParen;
					goto IL_0690;
				case '*':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Star;
					goto IL_0690;
				case '+':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Plus;
					goto IL_0690;
				case ',':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Comma;
					goto IL_0690;
				case '-':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Minus;
					goto IL_0690;
				case '.':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Dot;
					goto IL_0690;
				case '/':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Slash;
					goto IL_0690;
				case ':':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Colon;
					goto IL_0690;
				case ';':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Semicolon;
					goto IL_0690;
				case '<':
					if (subString[1] == '=')
					{
						token.Text.Assign(subString2, 2);
						token.SqlTokenType = TokenType.LessOrEquals;
						goto IL_0690;
					}
					if (subString[1] == '>')
					{
						token.Text.Assign(subString2, 2);
						token.SqlTokenType = TokenType.NotEquals;
						goto IL_0690;
					}
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.LessThan;
					goto IL_0690;
				case '=':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Equals;
					goto IL_0690;
				case '>':
					if (subString[1] == '=')
					{
						token.Text.Assign(subString2, 2);
						token.SqlTokenType = TokenType.GreaterOrEquals;
						goto IL_0690;
					}
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.GreaterThan;
					goto IL_0690;
				case '?':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Question;
					goto IL_0690;
				case '@':
					if (subString[1] == '@')
					{
						token.Text.Assign(subString2, 2);
						token.SqlTokenType = TokenType.SQLAt;
						goto IL_0690;
					}
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.AtSign;
					goto IL_0690;
				default:
					if (c2 == '[')
					{
						do
						{
							subString = SubString.op_Increment(subString);
						}
						while (subString.star() != '\0' && subString.star() != ']');
						if (subString.star() == '\0')
						{
							this._errInfo.ErrorType = SqlParserErrorType.UnterminatedString;
							token.Text.MakeNull();
							token.SqlTokenType = TokenType.Error;
							goto IL_0690;
						}
						subString = SubString.op_Increment(subString);
						token.Text.Assign(subString2, subString.StartIndex - subString2.StartIndex);
						token.SqlTokenType = TokenType.Name;
						goto IL_0690;
					}
					break;
				}
			}
			else
			{
				if (c2 == '^')
				{
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Exclude;
					goto IL_0690;
				}
				switch (c2)
				{
				case '|':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.Or;
					goto IL_0690;
				case '~':
					token.Text.Assign(subString2, 1);
					token.SqlTokenType = TokenType.UnaryNot;
					goto IL_0690;
				}
			}
			if (subString.star() == '0' && (subString[1] == 'x' || subString[1] == 'X'))
			{
				subString = SubString.op_Increment(subString);
				subString = SubString.op_Increment(subString);
				while (subString.star() != '\0')
				{
					if (!SqlCharacter.isHexChar(subString.star()))
					{
						break;
					}
					subString = SubString.op_Increment(subString);
				}
			}
			else if (SqlCharacter.isAsciiDigit(subString.star()))
			{
				bool flag = false;
				do
				{
					subString = SubString.op_Increment(subString);
				}
				while (subString.star() != '\0' && (SqlCharacter.isAsciiDigit(subString.star()) || (!flag && (flag = subString.star() == '.'))));
				if (subString.star() == 'e' || subString.star() == 'E')
				{
					subString = SubString.op_Increment(subString);
					if (subString.star() == '+' || subString.star() == '-')
					{
						subString = SubString.op_Increment(subString);
					}
					do
					{
						subString = SubString.op_Increment(subString);
					}
					while (subString.star() != '\0' && SqlCharacter.isAsciiDigit(subString.star()));
				}
				token.Text.Assign(subString2, subString.StartIndex - subString2.StartIndex);
				token.SqlTokenType = TokenType.Number;
			}
			else if (SqlCharacter.isStartNameChar(subString.star()))
			{
				do
				{
					subString = SubString.op_Increment(subString);
				}
				while (subString.star() != '\0' && SqlCharacter.isNameChar(subString.star()));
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
				this._errInfo.ErrorType = SqlParserErrorType.UnrecognizedToken;
				token.Text.MakeNull();
				token.SqlTokenType = TokenType.Error;
			}
			IL_0690:
			this._next.Assign(token);
			return token.SqlTokenType;
		}

		// Token: 0x040189D2 RID: 100818
		private SubString _text;

		// Token: 0x040189D3 RID: 100819
		private SubString _cur;

		// Token: 0x040189D4 RID: 100820
		private Token _next;

		// Token: 0x040189D5 RID: 100821
		private ErrorInfo _errInfo;
	}
}
