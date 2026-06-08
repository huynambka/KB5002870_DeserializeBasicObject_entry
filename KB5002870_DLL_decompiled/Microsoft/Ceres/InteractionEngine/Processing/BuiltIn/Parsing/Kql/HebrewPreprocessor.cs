using System.Text;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

internal class HebrewPreprocessor
{
	private const char DoubleQuote = '"';

	private const char LessThan = '<';

	private const char GreaterThan = '>';

	private const char Equal = '=';

	private const char Colon = ':';

	private const char Plus = '+';

	private const char Minus = '-';

	private const char Comma = ',';

	private const char LeftParen = '(';

	private const char RightParen = ')';

	private const char Space = ' ';

	private const char Tab = '\t';

	private const char LineFeed = '\n';

	private const char CarriageReturn = '\r';

	internal string Process(string query)
	{
		int length = query.Length;
		StringBuilder stringBuilder = new StringBuilder(query.Length);
		int num = 0;
		while (num < length)
		{
			char c = query[num];
			if (c == '"')
			{
				num = ReadPhrase(query, length, num, stringBuilder);
				if (num < length - 1)
				{
					c = query[num];
					if (IsPropertyOperatorChar(c))
					{
						num = ReadPropertyOperatorAndValue(query, length, num, stringBuilder);
					}
				}
				continue;
			}
			if (IsWhitespace(c))
			{
				stringBuilder.Append(c);
			}
			else
			{
				if (!IsSpecialCharacter(c))
				{
					num = ReadToken(query, length, num, stringBuilder);
					if (num < length - 1)
					{
						c = query[num];
						if (IsPropertyOperatorChar(c))
						{
							num = ReadPropertyOperatorAndValue(query, length, num, stringBuilder);
						}
					}
					continue;
				}
				stringBuilder.Append(c);
			}
			num++;
		}
		return stringBuilder.ToString();
	}

	private int ReadPhrase(string input, int len, int startPos, StringBuilder builder)
	{
		builder.Append('"');
		int i = startPos + 1;
		bool flag = false;
		for (; i < len; i++)
		{
			if (flag)
			{
				break;
			}
			char c = input[i];
			if (c == '"' && i < len - 1)
			{
				char c2 = input[i + 1];
				if (c2 == '"')
				{
					builder.Append('"');
					i++;
				}
				else if (IsWhitespace(c2) || IsSpecialCharacter(c2))
				{
					flag = true;
				}
				else
				{
					builder.Append('"');
				}
			}
			builder.Append(c);
		}
		return i;
	}

	private int ReadPropertyOperatorAndValue(string input, int len, int startPos, StringBuilder builder)
	{
		char c = input[startPos];
		builder.Append(c);
		int num = startPos + 1;
		if (num >= len)
		{
			return num;
		}
		switch (c)
		{
		case '<':
		{
			char c3 = input[num];
			if (c3 == '>' || c3 == '=')
			{
				builder.Append(c3);
				num++;
			}
			break;
		}
		case '>':
		{
			char c2 = input[num];
			if (c2 == '=')
			{
				builder.Append(c2);
				num++;
			}
			break;
		}
		}
		if (num < len)
		{
			return ReadPropertyValue(input, len, num, builder);
		}
		return num;
	}

	private int ReadPropertyValue(string input, int len, int startPos, StringBuilder builder)
	{
		char c = input[startPos];
		if (IsWhitespace(c))
		{
			builder.Append(c);
			return startPos + 1;
		}
		if (c != '"')
		{
			return ReadToken(input, len, startPos, builder, isPropertyToken: true);
		}
		return ReadPhrase(input, len, startPos, builder);
	}

	private int ReadToken(string input, int len, int startPos, StringBuilder builder, bool isPropertyToken = false)
	{
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder(20);
		stringBuilder.Append(input[startPos]);
		int i;
		for (i = startPos + 1; i < len; i++)
		{
			char c = input[i];
			if (c == '"')
			{
				flag = true;
				stringBuilder.Append('"');
			}
			else if (IsWhitespace(c) || (IsSpecialCharacter(c) && (!isPropertyToken || !IsSpecialCharAllowedInPropertyValue(c))))
			{
				break;
			}
			stringBuilder.Append(c);
		}
		if (flag)
		{
			builder.Append('"').Append(stringBuilder.ToString()).Append('"');
		}
		else
		{
			builder.Append(stringBuilder.ToString());
		}
		return i;
	}

	internal bool IsWhitespace(char c)
	{
		if (c != ' ' && c != '\t' && c != '\r')
		{
			return c == '\n';
		}
		return true;
	}

	internal bool IsSpecialCharacter(char c)
	{
		if (c != '+' && c != '-' && c != '(' && c != ')' && c != ':' && c != '=' && c != '<' && c != '>')
		{
			return c == ',';
		}
		return true;
	}

	internal bool IsSpecialCharAllowedInPropertyValue(char c)
	{
		if (c != '+' && c != '-' && c != ':')
		{
			return c == ',';
		}
		return true;
	}

	internal bool IsPropertyOperatorChar(char c)
	{
		if (c != ':' && c != '=' && c != '<')
		{
			return c == '>';
		}
		return true;
	}
}
