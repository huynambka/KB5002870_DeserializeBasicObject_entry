using System;
using System.Collections.Generic;

namespace System.Data
{
	// Token: 0x0200001D RID: 29
	public static class TypeNameLexer
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00003744 File Offset: 0x00001944
		public static IList<TypeNameToken> GetTokens(string typeName)
		{
			TypeNameLexer.LexerState lexerState = new TypeNameLexer.LexerState
			{
				value = typeName,
				index = 0
			};
			List<TypeNameToken> list = new List<TypeNameToken>();
			while (!lexerState.AtEnd)
			{
				char c = lexerState.Current;
				TypeNameTokenKind typeNameTokenKind = TypeNameTokenKind.None;
				if (char.IsDigit(c))
				{
					list.Add(TypeNameLexer.ReadNumber(lexerState));
				}
				else if (TypeNameLexer.IsValidIdentifierStart(c))
				{
					list.Add(TypeNameLexer.ReadIdentifier(lexerState));
				}
				else
				{
					if (c < ' ')
					{
						throw new TypeNameParseException();
					}
					char c2 = c;
					if (c2 <= '.')
					{
						if (c2 != '\t' && c2 != ' ')
						{
							switch (c2)
							{
							case '&':
							case '*':
							case '+':
							case ',':
							case '.':
								goto IL_00D8;
							}
						}
						else
						{
							typeNameTokenKind = TypeNameTokenKind.Space;
						}
					}
					else
					{
						if (c2 == '=')
						{
							goto IL_00D8;
						}
						switch (c2)
						{
						case '[':
						case ']':
							goto IL_00D8;
						case '\\':
							break;
						default:
							if (c2 == '`')
							{
								goto IL_00D8;
							}
							break;
						}
					}
					IL_00DA:
					list.Add(new TypeNameToken
					{
						Start = lexerState.index,
						Length = 1,
						Kind = typeNameTokenKind
					});
					lexerState.index++;
					continue;
					IL_00D8:
					typeNameTokenKind = TypeNameTokenKind.Literal;
					goto IL_00DA;
				}
			}
			return list;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003874 File Offset: 0x00001A74
		private static TypeNameToken ReadNumber(TypeNameLexer.LexerState state)
		{
			int index = state.index;
			while (!state.AtEnd && char.IsDigit(state.Current))
			{
				state.index++;
			}
			return new TypeNameToken
			{
				Start = index,
				Length = state.index - index,
				Kind = TypeNameTokenKind.Number
			};
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000038D8 File Offset: 0x00001AD8
		private static TypeNameToken ReadIdentifier(TypeNameLexer.LexerState state)
		{
			int index = state.index;
			state.index++;
			while (!state.AtEnd && TypeNameLexer.IsValidIdentifier(state.Current))
			{
				state.index++;
			}
			return new TypeNameToken
			{
				Start = index,
				Length = state.index - index,
				Kind = TypeNameTokenKind.Identifier
			};
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003947 File Offset: 0x00001B47
		private static bool IsValidIdentifierStart(char c)
		{
			return c == '_' || char.IsLetter(c);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003956 File Offset: 0x00001B56
		private static bool IsValidIdentifier(char c)
		{
			return c == '_' || char.IsLetterOrDigit(c);
		}

		// Token: 0x0200001E RID: 30
		public class LexerState
		{
			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000067 RID: 103 RVA: 0x00003965 File Offset: 0x00001B65
			public bool AtEnd
			{
				get
				{
					return this.index >= this.value.Length;
				}
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000068 RID: 104 RVA: 0x0000397D File Offset: 0x00001B7D
			public char Current
			{
				get
				{
					return this.value[this.index];
				}
			}

			// Token: 0x04000033 RID: 51
			public string value;

			// Token: 0x04000034 RID: 52
			public int index;
		}
	}
}
