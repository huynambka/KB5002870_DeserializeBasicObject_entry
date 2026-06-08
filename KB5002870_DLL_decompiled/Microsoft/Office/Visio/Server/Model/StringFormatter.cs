using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Visio.Server.Calculation;
using Microsoft.Office.Visio.Server.Common;

namespace Microsoft.Office.Visio.Server.Model;

internal class StringFormatter
{
	internal const char DefaultStringFormat = '@';

	internal const string EscZeroFormat = "esc(0)";

	internal static string Format(FormulaToken token, string format, CultureInfo culture, EntryContext context)
	{
		string text = TString.ValueFromToken(token, context);
		StringBuilder stringBuilder = new StringBuilder();
		format = format.Replace("esc(0)", '@'.ToString());
		int num = 0;
		checked
		{
			while (num < format.Length)
			{
				switch (format[num])
				{
				case '\'':
				{
					int num2 = format.IndexOf('\'', num + 1);
					if (num2 > num)
					{
						stringBuilder.Append(format.Substring(num + 1, num2 - num - 1));
						num = num2 + 1;
						break;
					}
					Logger.Current.LogMessageTag(21554569u, LogCategory.VisioGraphicsService, LogTraceLevel.Monitorable, "Invalid format : format contains odd number of single quotes.");
					throw new FormulaParseException("Format contains odd number of single quotes");
				}
				case '\\':
					if (++num < format.Length)
					{
						stringBuilder.Append(format[num]);
					}
					break;
				case ' ':
					stringBuilder.Append(format[num++]);
					break;
				case '@':
					if (num + 1 == format.Length)
					{
						stringBuilder.Append(string.Format(culture, "{0}", new object[1] { text }));
					}
					else if (format[num + 1] == '+')
					{
						stringBuilder.Append(string.Format(culture, "{0}", new object[1] { text.ToUpper(culture) }));
					}
					else if (format[num + 1] == '-')
					{
						stringBuilder.Append(string.Format(culture, "{0}", new object[1] { text.ToLower(culture) }));
					}
					else
					{
						stringBuilder.Append(string.Format(culture, "{0}", new object[1] { text }));
					}
					num++;
					break;
				default:
					num++;
					break;
				}
			}
			return stringBuilder.ToString();
		}
	}

	internal static bool IsStringFormat(FormulaToken token, string format)
	{
		if (format.Contains('@'.ToString()))
		{
			return true;
		}
		if (token.TokenType == TokenType.String && IsEscZeroFormat(format))
		{
			return true;
		}
		return false;
	}

	internal static bool IsEscZeroFormat(string format)
	{
		if (format.IndexOf("esc(0)", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}
}
