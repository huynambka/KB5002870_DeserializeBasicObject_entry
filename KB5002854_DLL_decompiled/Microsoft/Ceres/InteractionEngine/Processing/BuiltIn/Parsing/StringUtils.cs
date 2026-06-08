using System.Text;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

public sealed class StringUtils
{
	public static string Unescape(string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		for (int i = 0; i < str.Length; i++)
		{
			char c = str[i];
			if (c == '\\')
			{
				i++;
				if (i < str.Length)
				{
					c = str[i];
					switch (c)
					{
					case 'n':
						stringBuilder.Append('\n');
						break;
					case 'r':
						stringBuilder.Append('\r');
						break;
					case 't':
						stringBuilder.Append('\t');
						break;
					case 'b':
						stringBuilder.Append('\b');
						break;
					case 'f':
						stringBuilder.Append('\f');
						break;
					case '"':
						stringBuilder.Append('"');
						break;
					case '\'':
						stringBuilder.Append('\'');
						break;
					case '\\':
						stringBuilder.Append('\\');
						break;
					default:
						throw new ParseException("Unrecognized escape sequence: \\" + c);
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}
}
