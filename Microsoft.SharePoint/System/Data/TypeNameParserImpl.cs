using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.Data
{
	// Token: 0x0200001F RID: 31
	public class TypeNameParserImpl : ITypeNameParser
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00003998 File Offset: 0x00001B98
		public ParsedType ParseTypeName(string typeName)
		{
			TypeNameParserImpl.ParserState parserState = new TypeNameParserImpl.ParserState(typeName.Trim());
			TypeNameParserImpl.AssertOrThrow(!parserState.AtEnd);
			TypeNameParserImpl.TypeBuilder typeBuilder = new TypeNameParserImpl.TypeBuilder
			{
				Start = parserState.Current
			};
			TypeNameParserImpl.ParseAQN(parserState, typeBuilder);
			TypeNameParserImpl.AssertOrThrow(parserState.AtEnd);
			TypeNameParserImpl.AssertOrThrow(parserState.Depth == 0);
			return typeBuilder.Type;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000039FC File Offset: 0x00001BFC
		private static void ParseAQN(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			TypeNameParserImpl.AssertOrThrow(state.Depth++ < TypeNameParserImpl.MaxRecursionDepth);
			TypeNameParserImpl.ParseFullName(state, builder);
			if (state.ConsumeIf(','))
			{
				TypeNameParserImpl.ParseAssemblyName(state, builder);
			}
			TypeNameParserImpl.AssertOrThrow(!string.IsNullOrWhiteSpace(builder.Type.TypeName));
			state.Depth--;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003A64 File Offset: 0x00001C64
		private static void ParseFullName(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			TypeNameParserImpl.ParseSimpleFullName(state, builder);
			if (state.ConsumeIf('&'))
			{
				builder.Type.HasReference = true;
			}
			builder.CommitTypeName(state);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003A8A File Offset: 0x00001C8A
		private static void ParseSimpleFullName(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			TypeNameParserImpl.ParseNestedName(state, builder);
			if (state.CurrentIs('`'))
			{
				TypeNameParserImpl.ParseGenericParams(state, builder);
			}
			else
			{
				builder.CommitBaseName(state);
			}
			TypeNameParserImpl.ParsePointerOrArray(state, builder);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003AB4 File Offset: 0x00001CB4
		private static void ParseIdentifier(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			bool flag = true;
			TypeNameParserImpl.AssertOrThrow(state.CurrentIs(TypeNameTokenKind.Identifier));
			while (!state.AtEnd)
			{
				if (state.ConsumeIf(TypeNameTokenKind.Identifier))
				{
					flag = false;
				}
				else
				{
					if (!state.ConsumeIf('.'))
					{
						break;
					}
					flag = true;
				}
			}
			TypeNameParserImpl.AssertOrThrow(!flag);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003AFB File Offset: 0x00001CFB
		private static void ParseNestedName(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			TypeNameParserImpl.ParseIdentifier(state, builder);
			while (state.ConsumeIf('+'))
			{
				TypeNameParserImpl.ParseIdentifier(state, builder);
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003B18 File Offset: 0x00001D18
		private static void ParseGenericParams(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			TypeNameParserImpl.AssertOrThrow(state.ConsumeIf('`'));
			TypeNameParserImpl.AssertOrThrow(state.CurrentIs(TypeNameTokenKind.Number));
			int num = int.Parse(state.ReadCurrent());
			state.Consume();
			builder.CommitBaseName(state);
			if (!state.CurrentIs('[') || !state.NextIs('['))
			{
				return;
			}
			TypeNameParserImpl.AssertOrThrow(state.ConsumeIf('['));
			for (int i = 0; i < num; i++)
			{
				TypeNameParserImpl.ParseGenericArg(state, builder);
				if (!state.ConsumeIf(','))
				{
					break;
				}
			}
			TypeNameParserImpl.AssertOrThrow(state.ConsumeIf(']'));
			TypeNameParserImpl.AssertOrThrow(builder.Type.InnerTypes.Count == num);
			builder.Type.HasGenericArgs = true;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003BC8 File Offset: 0x00001DC8
		private static void ParseGenericArg(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			TypeNameParserImpl.AssertOrThrow(state.ConsumeIf('['));
			TypeNameParserImpl.TypeBuilder typeBuilder = new TypeNameParserImpl.TypeBuilder
			{
				Start = state.Current
			};
			TypeNameParserImpl.ParseAQN(state, typeBuilder);
			builder.Type.InnerTypes.Add(typeBuilder.Type);
			TypeNameParserImpl.AssertOrThrow(state.ConsumeIf(']'));
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003C20 File Offset: 0x00001E20
		private static void ParsePointerOrArray(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			while (!state.AtEnd)
			{
				if (state.ConsumeIf('*'))
				{
					builder.Type.HasPointer = true;
				}
				else
				{
					if (!state.ConsumeIf('['))
					{
						break;
					}
					if (state.CurrentIs('*'))
					{
						state.Consume();
					}
					else if (state.CurrentIs(','))
					{
						while (state.CurrentIs(','))
						{
							state.Consume();
						}
					}
					TypeNameParserImpl.AssertOrThrow(state.ConsumeIf(']'));
					builder.Type.HasArray = true;
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003CA0 File Offset: 0x00001EA0
		private static void ParseAssemblyName(TypeNameParserImpl.ParserState state, TypeNameParserImpl.TypeBuilder builder)
		{
			TypeNameToken typeNameToken = state.Current;
			TypeNameParserImpl.ConsumeWhitespace(state);
			TypeNameParserImpl.AssertOrThrow(state.CurrentIs(TypeNameTokenKind.Identifier));
			while (!state.CurrentIs(']') && !state.AtEnd)
			{
				state.Consume();
			}
			builder.Type.AssemblyName = new AssemblyName(state.Read(typeNameToken, state.Previous));
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003CFD File Offset: 0x00001EFD
		private static void AssertOrThrow(bool test)
		{
			if (!test)
			{
				throw new TypeNameParseException();
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003D08 File Offset: 0x00001F08
		private static void ConsumeWhitespace(TypeNameParserImpl.ParserState state)
		{
			while (state.CurrentIs(TypeNameTokenKind.Space))
			{
				state.Consume();
			}
		}

		// Token: 0x04000035 RID: 53
		public static readonly int MaxRecursionDepth = 50;

		// Token: 0x04000036 RID: 54
		public static ITypeNameParser Default = new TypeNameParserImpl();

		// Token: 0x02000020 RID: 32
		public class TypeBuilder
		{
			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000078 RID: 120 RVA: 0x00003D36 File Offset: 0x00001F36
			// (set) Token: 0x06000079 RID: 121 RVA: 0x00003D3E File Offset: 0x00001F3E
			public TypeNameToken Start { get; set; }

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x0600007A RID: 122 RVA: 0x00003D47 File Offset: 0x00001F47
			// (set) Token: 0x0600007B RID: 123 RVA: 0x00003D4F File Offset: 0x00001F4F
			public ParsedType Type
			{
				get
				{
					return this._type;
				}
				set
				{
					this._type = value;
				}
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00003D58 File Offset: 0x00001F58
			public void CommitTypeName(TypeNameParserImpl.ParserState state)
			{
				this.Type.TypeName = state.Read(this.Start, state.Previous);
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00003D77 File Offset: 0x00001F77
			public void CommitBaseName(TypeNameParserImpl.ParserState state)
			{
				this.Type.BaseName = state.Read(this.Start, state.Previous);
			}

			// Token: 0x04000037 RID: 55
			private ParsedType _type = new ParsedType();
		}

		// Token: 0x02000021 RID: 33
		public class ParserState
		{
			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600007F RID: 127 RVA: 0x00003DA9 File Offset: 0x00001FA9
			// (set) Token: 0x06000080 RID: 128 RVA: 0x00003DB1 File Offset: 0x00001FB1
			public int Depth
			{
				get
				{
					return this._depth;
				}
				set
				{
					this._depth = value;
				}
			}

			// Token: 0x06000081 RID: 129 RVA: 0x00003DBA File Offset: 0x00001FBA
			public ParserState(string input)
			{
				this._input = input;
				this._tokens = TypeNameLexer.GetTokens(input);
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000082 RID: 130 RVA: 0x00003DD5 File Offset: 0x00001FD5
			public bool AtEnd
			{
				get
				{
					return this._index >= this._tokens.Count;
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000083 RID: 131 RVA: 0x00003DED File Offset: 0x00001FED
			public TypeNameToken Previous
			{
				get
				{
					if (this._index > 0)
					{
						return this._tokens[this._index - 1];
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000084 RID: 132 RVA: 0x00003E11 File Offset: 0x00002011
			public TypeNameToken Current
			{
				get
				{
					return this._tokens[this._index];
				}
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000085 RID: 133 RVA: 0x00003E24 File Offset: 0x00002024
			public TypeNameToken? Next
			{
				get
				{
					if (this._index + 1 < this._tokens.Count)
					{
						return new TypeNameToken?(this._tokens[this._index + 1]);
					}
					return null;
				}
			}

			// Token: 0x06000086 RID: 134 RVA: 0x00003E68 File Offset: 0x00002068
			public void Consume()
			{
				this._index++;
			}

			// Token: 0x06000087 RID: 135 RVA: 0x00003E78 File Offset: 0x00002078
			public bool ConsumeIf(char ch)
			{
				if (!this.CurrentIs(ch))
				{
					return false;
				}
				this.Consume();
				return true;
			}

			// Token: 0x06000088 RID: 136 RVA: 0x00003E8C File Offset: 0x0000208C
			public bool ConsumeIf(TypeNameTokenKind kind)
			{
				if (!this.CurrentIs(kind))
				{
					return false;
				}
				this.Consume();
				return true;
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00003EA0 File Offset: 0x000020A0
			public bool CurrentIs(char ch)
			{
				return !this.AtEnd && this.CharAt(this.Current) == ch;
			}

			// Token: 0x0600008A RID: 138 RVA: 0x00003ED9 File Offset: 0x000020D9
			public bool CurrentIs(TypeNameTokenKind kind)
			{
				return !this.AtEnd && this.Current.Kind == kind;
			}

			// Token: 0x0600008B RID: 139 RVA: 0x00003EF4 File Offset: 0x000020F4
			public bool NextIs(char ch)
			{
				return this.Next != null && this.CharAt(this.Next.Value) == ch;
			}

			// Token: 0x0600008C RID: 140 RVA: 0x00003F40 File Offset: 0x00002140
			public string ReadCurrent()
			{
				TypeNameToken typeNameToken = this.Current;
				return typeNameToken.Read(this._input);
			}

			// Token: 0x0600008D RID: 141 RVA: 0x00003F64 File Offset: 0x00002164
			public string Read(TypeNameToken startToken, TypeNameToken endToken)
			{
				int start = startToken.Start;
				int num = endToken.Start + endToken.Length;
				return this._input.Substring(start, num - start);
			}

			// Token: 0x0600008E RID: 142 RVA: 0x00003F98 File Offset: 0x00002198
			private char? CharAt(TypeNameToken token)
			{
				if (token.Length == 1)
				{
					return new char?(this._input[token.Start]);
				}
				return null;
			}

			// Token: 0x04000039 RID: 57
			private readonly string _input;

			// Token: 0x0400003A RID: 58
			private readonly IList<TypeNameToken> _tokens;

			// Token: 0x0400003B RID: 59
			private int _index;

			// Token: 0x0400003C RID: 60
			private int _depth;
		}
	}
}
