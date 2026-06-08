using System.IO;
using System.Text;

namespace Microsoft.Spatial;

internal abstract class TextLexerBase
{
	private TextReader reader;

	private LexerToken currentToken;

	private LexerToken peekToken;

	public LexerToken CurrentToken => currentToken;

	protected TextLexerBase(TextReader text)
	{
		reader = text;
	}

	public bool Peek(out LexerToken token)
	{
		if (peekToken != null)
		{
			token = peekToken;
			return true;
		}
		LexerToken lexerToken = currentToken;
		if (Next())
		{
			peekToken = currentToken;
			token = currentToken;
			currentToken = lexerToken;
			return true;
		}
		peekToken = null;
		token = null;
		currentToken = lexerToken;
		return false;
	}

	public bool Next()
	{
		if (peekToken != null)
		{
			currentToken = peekToken;
			peekToken = null;
			return true;
		}
		LexerToken lexerToken = CurrentToken;
		int? num = null;
		StringBuilder stringBuilder = null;
		bool flag = false;
		int num2;
		while (!flag && (num2 = reader.Peek()) >= 0)
		{
			char c = (char)num2;
			flag = MatchTokenType(c, num, out var type);
			if (!num.HasValue)
			{
				num = type;
				stringBuilder = new StringBuilder();
				stringBuilder.Append(c);
				reader.Read();
			}
			else if (num == type)
			{
				stringBuilder.Append(c);
				reader.Read();
			}
			else
			{
				flag = true;
			}
		}
		if (num.HasValue)
		{
			currentToken = new LexerToken
			{
				Text = stringBuilder.ToString(),
				Type = num.Value
			};
		}
		return lexerToken != currentToken;
	}

	protected abstract bool MatchTokenType(char nextChar, int? currentType, out int type);
}
