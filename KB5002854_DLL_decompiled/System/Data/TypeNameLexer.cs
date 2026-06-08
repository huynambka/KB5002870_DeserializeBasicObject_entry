using System.Collections.Generic;

namespace System.Data;

public static class TypeNameLexer
{
	public class LexerState
	{
		public string value;

		public int index;

		public bool AtEnd => index >= value.Length;

		public char Current => value[index];
	}

	public static IList<TypeNameToken> GetTokens(string typeName)
	{
		LexerState lexerState = new LexerState();
		lexerState.value = typeName;
		lexerState.index = 0;
		LexerState lexerState2 = lexerState;
		List<TypeNameToken> list = new List<TypeNameToken>();
		while (!lexerState2.AtEnd)
		{
			char current = lexerState2.Current;
			TypeNameTokenKind kind = TypeNameTokenKind.None;
			if (char.IsDigit(current))
			{
				list.Add(ReadNumber(lexerState2));
				continue;
			}
			if (IsValidIdentifierStart(current))
			{
				list.Add(ReadIdentifier(lexerState2));
				continue;
			}
			if (current < ' ')
			{
				throw new TypeNameParseException();
			}
			switch (current)
			{
			case '\t':
			case ' ':
				kind = TypeNameTokenKind.Space;
				break;
			case '&':
			case '*':
			case '+':
			case ',':
			case '.':
			case '=':
			case '[':
			case ']':
			case '`':
				kind = TypeNameTokenKind.Literal;
				break;
			}
			list.Add(new TypeNameToken
			{
				Start = lexerState2.index,
				Length = 1,
				Kind = kind
			});
			lexerState2.index++;
		}
		return list;
	}

	private static TypeNameToken ReadNumber(LexerState state)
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

	private static TypeNameToken ReadIdentifier(LexerState state)
	{
		int index = state.index;
		state.index++;
		while (!state.AtEnd && IsValidIdentifier(state.Current))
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

	private static bool IsValidIdentifierStart(char c)
	{
		if (c != '_')
		{
			return char.IsLetter(c);
		}
		return true;
	}

	private static bool IsValidIdentifier(char c)
	{
		if (c != '_')
		{
			return char.IsLetterOrDigit(c);
		}
		return true;
	}
}
