using System.Collections.Generic;
using System.Reflection;

namespace System.Data;

public class TypeNameParserImpl : ITypeNameParser
{
	public class TypeBuilder
	{
		private ParsedType _type = new ParsedType();

		public TypeNameToken Start { get; set; }

		public ParsedType Type
		{
			get
			{
				return _type;
			}
			set
			{
				_type = value;
			}
		}

		public void CommitTypeName(ParserState state)
		{
			Type.TypeName = state.Read(Start, state.Previous);
		}

		public void CommitBaseName(ParserState state)
		{
			Type.BaseName = state.Read(Start, state.Previous);
		}
	}

	public class ParserState
	{
		private readonly string _input;

		private readonly IList<TypeNameToken> _tokens;

		private int _index;

		private int _depth;

		public int Depth
		{
			get
			{
				return _depth;
			}
			set
			{
				_depth = value;
			}
		}

		public bool AtEnd => _index >= _tokens.Count;

		public TypeNameToken Previous
		{
			get
			{
				if (_index > 0)
				{
					return _tokens[_index - 1];
				}
				throw new InvalidOperationException();
			}
		}

		public TypeNameToken Current => _tokens[_index];

		public TypeNameToken? Next
		{
			get
			{
				if (_index + 1 < _tokens.Count)
				{
					return _tokens[_index + 1];
				}
				return null;
			}
		}

		public ParserState(string input)
		{
			_input = input;
			_tokens = TypeNameLexer.GetTokens(input);
		}

		public void Consume()
		{
			_index++;
		}

		public bool ConsumeIf(char ch)
		{
			if (!CurrentIs(ch))
			{
				return false;
			}
			Consume();
			return true;
		}

		public bool ConsumeIf(TypeNameTokenKind kind)
		{
			if (!CurrentIs(kind))
			{
				return false;
			}
			Consume();
			return true;
		}

		public bool CurrentIs(char ch)
		{
			if (!AtEnd)
			{
				return CharAt(Current) == ch;
			}
			return false;
		}

		public bool CurrentIs(TypeNameTokenKind kind)
		{
			if (!AtEnd)
			{
				return Current.Kind == kind;
			}
			return false;
		}

		public bool NextIs(char ch)
		{
			if (Next.HasValue)
			{
				return CharAt(Next.Value) == ch;
			}
			return false;
		}

		public string ReadCurrent()
		{
			return Current.Read(_input);
		}

		public string Read(TypeNameToken startToken, TypeNameToken endToken)
		{
			int start = startToken.Start;
			int num = endToken.Start + endToken.Length;
			return _input.Substring(start, num - start);
		}

		private char? CharAt(TypeNameToken token)
		{
			if (token.Length == 1)
			{
				return _input[token.Start];
			}
			return null;
		}
	}

	public static readonly int MaxRecursionDepth = 50;

	public static ITypeNameParser Default = new TypeNameParserImpl();

	public ParsedType ParseTypeName(string typeName)
	{
		ParserState parserState = new ParserState(typeName.Trim());
		AssertOrThrow(!parserState.AtEnd);
		TypeBuilder typeBuilder = new TypeBuilder();
		typeBuilder.Start = parserState.Current;
		TypeBuilder typeBuilder2 = typeBuilder;
		ParseAQN(parserState, typeBuilder2);
		AssertOrThrow(parserState.AtEnd);
		AssertOrThrow(parserState.Depth == 0);
		return typeBuilder2.Type;
	}

	private static void ParseAQN(ParserState state, TypeBuilder builder)
	{
		AssertOrThrow(state.Depth++ < MaxRecursionDepth);
		ParseFullName(state, builder);
		if (state.ConsumeIf(','))
		{
			ParseAssemblyName(state, builder);
		}
		AssertOrThrow(!string.IsNullOrWhiteSpace(builder.Type.TypeName));
		state.Depth--;
	}

	private static void ParseFullName(ParserState state, TypeBuilder builder)
	{
		ParseSimpleFullName(state, builder);
		if (state.ConsumeIf('&'))
		{
			builder.Type.HasReference = true;
		}
		builder.CommitTypeName(state);
	}

	private static void ParseSimpleFullName(ParserState state, TypeBuilder builder)
	{
		ParseNestedName(state, builder);
		if (state.CurrentIs('`'))
		{
			ParseGenericParams(state, builder);
		}
		else
		{
			builder.CommitBaseName(state);
		}
		ParsePointerOrArray(state, builder);
	}

	private static void ParseIdentifier(ParserState state, TypeBuilder builder)
	{
		bool flag = true;
		AssertOrThrow(state.CurrentIs(TypeNameTokenKind.Identifier));
		while (!state.AtEnd)
		{
			if (state.ConsumeIf(TypeNameTokenKind.Identifier))
			{
				flag = false;
				continue;
			}
			if (!state.ConsumeIf('.'))
			{
				break;
			}
			flag = true;
		}
		AssertOrThrow(!flag);
	}

	private static void ParseNestedName(ParserState state, TypeBuilder builder)
	{
		ParseIdentifier(state, builder);
		while (state.ConsumeIf('+'))
		{
			ParseIdentifier(state, builder);
		}
	}

	private static void ParseGenericParams(ParserState state, TypeBuilder builder)
	{
		AssertOrThrow(state.ConsumeIf('`'));
		AssertOrThrow(state.CurrentIs(TypeNameTokenKind.Number));
		int num = int.Parse(state.ReadCurrent());
		state.Consume();
		builder.CommitBaseName(state);
		if (!state.CurrentIs('[') || !state.NextIs('['))
		{
			return;
		}
		AssertOrThrow(state.ConsumeIf('['));
		for (int i = 0; i < num; i++)
		{
			ParseGenericArg(state, builder);
			if (!state.ConsumeIf(','))
			{
				break;
			}
		}
		AssertOrThrow(state.ConsumeIf(']'));
		AssertOrThrow(builder.Type.InnerTypes.Count == num);
		builder.Type.HasGenericArgs = true;
	}

	private static void ParseGenericArg(ParserState state, TypeBuilder builder)
	{
		AssertOrThrow(state.ConsumeIf('['));
		TypeBuilder typeBuilder = new TypeBuilder();
		typeBuilder.Start = state.Current;
		TypeBuilder typeBuilder2 = typeBuilder;
		ParseAQN(state, typeBuilder2);
		builder.Type.InnerTypes.Add(typeBuilder2.Type);
		AssertOrThrow(state.ConsumeIf(']'));
	}

	private static void ParsePointerOrArray(ParserState state, TypeBuilder builder)
	{
		while (!state.AtEnd)
		{
			if (state.ConsumeIf('*'))
			{
				builder.Type.HasPointer = true;
				continue;
			}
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
			AssertOrThrow(state.ConsumeIf(']'));
			builder.Type.HasArray = true;
		}
	}

	private static void ParseAssemblyName(ParserState state, TypeBuilder builder)
	{
		TypeNameToken current = state.Current;
		ConsumeWhitespace(state);
		AssertOrThrow(state.CurrentIs(TypeNameTokenKind.Identifier));
		while (!state.CurrentIs(']') && !state.AtEnd)
		{
			state.Consume();
		}
		builder.Type.AssemblyName = new AssemblyName(state.Read(current, state.Previous));
	}

	private static void AssertOrThrow(bool test)
	{
		if (!test)
		{
			throw new TypeNameParseException();
		}
	}

	private static void ConsumeWhitespace(ParserState state)
	{
		while (state.CurrentIs(TypeNameTokenKind.Space))
		{
			state.Consume();
		}
	}
}
