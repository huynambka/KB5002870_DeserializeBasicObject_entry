using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;

namespace Microsoft.Web.CommandUI;

internal class WCUIHttpUtility
{
	internal static class HtmlStrings
	{
		public const string Empty = "";

		public const string Quot = "&quot;";

		public const string Amp = "&amp;";

		public const string Apostrophe = "&#39;";

		public const string Lt = "&lt;";

		public const string Gt = "&gt;";

		public const string Space = " ";

		public const string Br = "<br />";

		public const string Nbsp = "&#160;";

		public const string B = "<b>";

		public const string I = "<i>";

		public const string U = "<u>";

		public const string BClose = "</b>";

		public const string IClose = "</i>";

		public const string UClose = "</u>";

		public const string Wbr = "<wbr />";

		public const string Style = "<style>";

		public const string StyleClose = "</style>";

		public const string Cdata = "<![CDATA[";

		public const string CdataClose = "]]>";
	}

	private const int bufferSize = 255;

	private static readonly ushort[] HTMLCharMap1 = new ushort[64]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 1, 0, 0, 0, 2, 3,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		4, 0, 5, 0
	};

	private static readonly ushort[] HTMLCharMap2 = new ushort[64]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		7, 0, 0, 6, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 8, 0, 1, 0, 0, 0, 2, 3,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		4, 0, 5, 0
	};

	internal static readonly string[] HTMLData = new string[16]
	{
		"", "&quot;", "&amp;", "&#39;", "&lt;", "&gt;", " ", "<br />", "&#160;", "<b>",
		"<i>", "<u>", "</b>", "</i>", "</u>", "<wbr />"
	};

	private static readonly ushort[] ScriptCharMap = new ushort[96]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		1, 0, 0, 2, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 3, 0, 0, 4, 5, 6,
		7, 8, 0, 9, 0, 0, 0, 10, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		11, 0, 12, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 13, 0, 0, 0
	};

	private static readonly string[] ScriptEncodedChars = new string[14]
	{
		"", "\\n", "\\r", "\\u0022", "\\u0025", "\\u0026", "\\u0027", "\\u0028", "\\u0029", "\\u002b",
		"\\u002f", "\\u003c", "\\u003e", "\\\\"
	};

	private static readonly string[] s_crgstrUrlHexValue = new string[256]
	{
		"%00", "%01", "%02", "%03", "%04", "%05", "%06", "%07", "%08", "%09",
		"%0A", "%0B", "%0C", "%0D", "%0E", "%0F", "%10", "%11", "%12", "%13",
		"%14", "%15", "%16", "%17", "%18", "%19", "%1A", "%1B", "%1C", "%1D",
		"%1E", "%1F", "%20", "%21", "%22", "%23", "%24", "%25", "%26", "%27",
		"%28", "%29", "%2A", "%2B", "%2C", "%2D", "%2E", "%2F", "%30", "%31",
		"%32", "%33", "%34", "%35", "%36", "%37", "%38", "%39", "%3A", "%3B",
		"%3C", "%3D", "%3E", "%3F", "%40", "%41", "%42", "%43", "%44", "%45",
		"%46", "%47", "%48", "%49", "%4A", "%4B", "%4C", "%4D", "%4E", "%4F",
		"%50", "%51", "%52", "%53", "%54", "%55", "%56", "%57", "%58", "%59",
		"%5A", "%5B", "%5C", "%5D", "%5E", "%5F", "%60", "%61", "%62", "%63",
		"%64", "%65", "%66", "%67", "%68", "%69", "%6A", "%6B", "%6C", "%6D",
		"%6E", "%6F", "%70", "%71", "%72", "%73", "%74", "%75", "%76", "%77",
		"%78", "%79", "%7A", "%7B", "%7C", "%7D", "%7E", "%7F", "%80", "%81",
		"%82", "%83", "%84", "%85", "%86", "%87", "%88", "%89", "%8A", "%8B",
		"%8C", "%8D", "%8E", "%8F", "%90", "%91", "%92", "%93", "%94", "%95",
		"%96", "%97", "%98", "%99", "%9A", "%9B", "%9C", "%9D", "%9E", "%9F",
		"%A0", "%A1", "%A2", "%A3", "%A4", "%A5", "%A6", "%A7", "%A8", "%A9",
		"%AA", "%AB", "%AC", "%AD", "%AE", "%AF", "%B0", "%B1", "%B2", "%B3",
		"%B4", "%B5", "%B6", "%B7", "%B8", "%B9", "%BA", "%BB", "%BC", "%BD",
		"%BE", "%BF", "%C0", "%C1", "%C2", "%C3", "%C4", "%C5", "%C6", "%C7",
		"%C8", "%C9", "%CA", "%CB", "%CC", "%CD", "%CE", "%CF", "%D0", "%D1",
		"%D2", "%D3", "%D4", "%D5", "%D6", "%D7", "%D8", "%D9", "%DA", "%DB",
		"%DC", "%DD", "%DE", "%DF", "%E0", "%E1", "%E2", "%E3", "%E4", "%E5",
		"%E6", "%E7", "%E8", "%E9", "%EA", "%EB", "%EC", "%ED", "%EE", "%EF",
		"%F0", "%F1", "%F2", "%F3", "%F4", "%F5", "%F6", "%F7", "%F8", "%F9",
		"%FA", "%FB", "%FC", "%FD", "%FE", "%FF"
	};

	protected WCUIHttpUtility()
	{
	}

	public static string HtmlEncode(string valueToEncode)
	{
		if (valueToEncode == null || valueToEncode.Length == 0)
		{
			return valueToEncode;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		HtmlTextWriter output = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		HtmlEncode(valueToEncode, output);
		return stringBuilder.ToString();
	}

	public static void HtmlEncode(string valueToEncode, TextWriter output)
	{
		if (valueToEncode == null || valueToEncode.Length == 0 || output == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int length = valueToEncode.Length;
		for (int i = 0; i < length; i++)
		{
			int num3 = valueToEncode[i];
			int num4 = ((num3 < 63) ? HTMLCharMap1[num3] : 0);
			if (num4 != 0)
			{
				if (num2 > 0)
				{
					output.Write(valueToEncode.Substring(num, num2));
					num2 = 0;
				}
				num = i + 1;
				output.Write(HTMLData[num4]);
			}
			else
			{
				num2++;
			}
		}
		if (num < length)
		{
			output.Write(valueToEncode.Substring(num));
		}
	}

	public static string EcmaScriptStringLiteralEncode(string scriptLiteralToEncode)
	{
		if (scriptLiteralToEncode == null || scriptLiteralToEncode.Length == 0)
		{
			return scriptLiteralToEncode;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		HtmlTextWriter output = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		EcmaScriptStringLiteralEncode(scriptLiteralToEncode, output);
		return stringBuilder.ToString();
	}

	public static void EcmaScriptStringLiteralEncode(string scriptLiteralToEncode, TextWriter output)
	{
		if (scriptLiteralToEncode == null || scriptLiteralToEncode.Length == 0 || output == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int length = scriptLiteralToEncode.Length;
		for (int i = 0; i < length; i++)
		{
			int num3 = scriptLiteralToEncode[i];
			if (num3 > 127)
			{
				if (num2 > 0)
				{
					output.Write(scriptLiteralToEncode.Substring(num, num2));
					num2 = 0;
				}
				num = i + 1;
				output.Write("\\u");
				int num4 = num3 >> 8;
				if (num4 == 0)
				{
					output.Write("00");
				}
				else if (num4 < 16)
				{
					output.Write('0');
					output.Write(num4.ToString("X", CultureInfo.InvariantCulture));
				}
				else
				{
					output.Write(num4.ToString("X", CultureInfo.InvariantCulture));
				}
				num4 = num3 & 0xFF;
				if (num4 < 16)
				{
					output.Write('0');
					output.Write(num4.ToString("X", CultureInfo.InvariantCulture));
				}
				else
				{
					output.Write(num4.ToString("X", CultureInfo.InvariantCulture));
				}
				continue;
			}
			ushort num5 = (ushort)((num3 < 95) ? ScriptCharMap[num3] : 0);
			if (num5 > 0)
			{
				if (num2 > 0)
				{
					output.Write(scriptLiteralToEncode.Substring(num, num2));
					num2 = 0;
				}
				num = i + 1;
				output.Write(ScriptEncodedChars[num5]);
			}
			else
			{
				num2++;
			}
		}
		if (num < length)
		{
			output.Write(scriptLiteralToEncode.Substring(num));
		}
	}

	public static string HtmlDecode(string valueToDecode)
	{
		return HtmlDecode(valueToDecode, decodeNbsp: false);
	}

	public static string HtmlDecode(string valueToDecode, bool decodeNbsp)
	{
		if (valueToDecode == null || valueToDecode.Length == 0)
		{
			return valueToDecode;
		}
		if (decodeNbsp)
		{
			valueToDecode = valueToDecode.Replace("&nbsp;", " ").Replace("&#160;", " ");
		}
		return HttpUtility.HtmlDecode(valueToDecode);
	}

	public static string HtmlEncodeAllowSimpleTextFormatting(string valueToEncode)
	{
		return HtmlEncodeAllowSimpleTextFormatting(valueToEncode, allowHtmlTags: true);
	}

	internal static string HtmlEncodeAllowSimpleTextFormatting(string valueToEncode, bool allowHtmlTags)
	{
		if (valueToEncode == null || valueToEncode.Length == 0)
		{
			return valueToEncode;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		HtmlTextWriter output = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		HtmlEncodeAllowSimpleTextFormatting(valueToEncode, output, allowHtmlTags);
		return stringBuilder.ToString();
	}

	public static void HtmlEncodeAllowSimpleTextFormatting(string valueToEncode, TextWriter output)
	{
		HtmlEncodeAllowSimpleTextFormatting(valueToEncode, output, allowHtmlTags: true);
	}

	internal static void HtmlEncodeAllowSimpleTextFormatting(string valueToEncode, TextWriter output, bool allowHtmlTags)
	{
		if (valueToEncode == null || valueToEncode.Length == 0 || output == null)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int length = valueToEncode.Length;
		while (num3 < length)
		{
			int num4 = valueToEncode[num3];
			int num5 = ((num4 < 63) ? HTMLCharMap2[num4] : 0);
			if (num5 != 0)
			{
				if (num2 > 0)
				{
					output.Write(valueToEncode.Substring(num, num2));
					num2 = 0;
				}
				num = num3 + 1;
				if (num5 == 8)
				{
					char charAt = GetCharAt(ref valueToEncode, num3 + 1);
					if (charAt == ' ' || flag)
					{
						output.Write(HTMLData[num5]);
					}
					else
					{
						output.Write(' ');
					}
				}
				else
				{
					if (num5 == 2 && allowHtmlTags)
					{
						if (num3 + 5 < length && valueToEncode[num3 + 1] == 'n' && valueToEncode[num3 + 2] == 'b' && valueToEncode[num3 + 3] == 's' && valueToEncode[num3 + 4] == 'p' && valueToEncode[num3 + 5] == ';')
						{
							output.Write(HTMLData[8]);
							num3 += 6;
							num += 5;
							continue;
						}
						if (num3 + 5 < length && valueToEncode[num3 + 1] == '#' && valueToEncode[num3 + 2] == '1' && valueToEncode[num3 + 3] == '6' && valueToEncode[num3 + 4] == '0' && valueToEncode[num3 + 5] == ';')
						{
							output.Write(HTMLData[8]);
							num3 += 6;
							num += 5;
							continue;
						}
					}
					else if (num5 != 4 || !allowHtmlTags)
					{
						flag = num5 == 7;
					}
					else
					{
						char charAt2 = GetCharAt(ref valueToEncode, num3 + 1);
						if ('b' == charAt2 || 'B' == charAt2)
						{
							char charAt3 = GetCharAt(ref valueToEncode, num3 + 2);
							if ('>' == charAt3)
							{
								output.Write(HTMLData[9]);
								num3 += 3;
								num += 2;
								continue;
							}
							if ('r' == charAt3 || 'R' == charAt3)
							{
								char charAt4 = GetCharAt(ref valueToEncode, num3 + 3);
								if ('>' == charAt4)
								{
									output.Write(HTMLData[7]);
									num3 += 4;
									num += 3;
									continue;
								}
								if ('/' == charAt4)
								{
									char charAt5 = GetCharAt(ref valueToEncode, num3 + 4);
									if (charAt5 == '>')
									{
										output.Write(HTMLData[7]);
										num3 += 5;
										num += 4;
										continue;
									}
								}
								if (' ' == charAt4)
								{
									char charAt6 = GetCharAt(ref valueToEncode, num3 + 4);
									char charAt7 = GetCharAt(ref valueToEncode, num3 + 5);
									if (charAt6 == '/' && charAt7 == '>')
									{
										output.Write(HTMLData[7]);
										num3 += 6;
										num += 5;
										continue;
									}
								}
							}
						}
						else if ('i' == charAt2 || 'I' == charAt2)
						{
							char charAt3 = GetCharAt(ref valueToEncode, num3 + 2);
							if ('>' == charAt3)
							{
								output.Write(HTMLData[10]);
								num3 += 3;
								num += 2;
								continue;
							}
						}
						else if ('u' == charAt2 || 'U' == charAt2)
						{
							char charAt3 = GetCharAt(ref valueToEncode, num3 + 2);
							if ('>' == charAt3)
							{
								output.Write(HTMLData[11]);
								num3 += 3;
								num += 2;
								continue;
							}
						}
						else if ('w' == charAt2 || 'W' == charAt2)
						{
							char charAt3 = GetCharAt(ref valueToEncode, num3 + 4);
							if ('>' == charAt3)
							{
								output.Write(HTMLData[15]);
								num3 += 5;
								num += 4;
								continue;
							}
						}
						else if ('/' == charAt2)
						{
							char charAt4 = GetCharAt(ref valueToEncode, num3 + 3);
							if ('>' == charAt4)
							{
								char charAt3 = GetCharAt(ref valueToEncode, num3 + 2);
								if ('b' == charAt3 || 'B' == charAt3)
								{
									output.Write(HTMLData[12]);
									num3 += 4;
									num += 3;
									continue;
								}
								if ('i' == charAt3 || 'I' == charAt3)
								{
									output.Write(HTMLData[13]);
									num3 += 4;
									num += 3;
									continue;
								}
								if ('u' == charAt3 || 'U' == charAt3)
								{
									output.Write(HTMLData[14]);
									num3 += 4;
									num += 3;
									continue;
								}
							}
						}
					}
					output.Write(HTMLData[num5]);
				}
			}
			else
			{
				flag = false;
				num2++;
			}
			num3++;
		}
		if (num < length)
		{
			output.Write(valueToEncode.Substring(num));
		}
	}

	public static void HtmlUrlAttributeEncode(string urlAttributeToEncode, TextWriter output)
	{
		if (urlAttributeToEncode != null && urlAttributeToEncode.Length != 0 && output != null && WCUIUrlUtility.IsProtocolAllowed(urlAttributeToEncode))
		{
			HtmlEncode(urlAttributeToEncode, output);
		}
	}

	public static string HtmlUrlAttributeEncode(string urlAttributeToEncode)
	{
		if (urlAttributeToEncode == null || urlAttributeToEncode.Length == 0)
		{
			return urlAttributeToEncode;
		}
		if (!WCUIUrlUtility.IsProtocolAllowed(urlAttributeToEncode))
		{
			return string.Empty;
		}
		return HtmlEncode(urlAttributeToEncode);
	}

	public static string UrlPathDecode(string urlToDecode, bool allowHashParameter)
	{
		if (string.IsNullOrEmpty(urlToDecode))
		{
			return urlToDecode;
		}
		int length = urlToDecode.Length;
		int num = urlToDecode.IndexOf('?');
		if (num == -1)
		{
			num = length;
		}
		if (allowHashParameter)
		{
			int num2 = urlToDecode.IndexOf('#');
			if (num2 != -1 && num2 < num)
			{
				num = num2;
			}
		}
		return UrlDecodeHelper(urlToDecode, num, decodePlus: false);
	}

	public static string UrlKeyValueEncode(string keyToEncode, string valueToEncode)
	{
		return UrlKeyValueEncode(keyToEncode) + "=" + UrlKeyValueEncode(valueToEncode);
	}

	public static void UrlKeyValueEncode(string keyToEncode, string valueToEncode, TextWriter output)
	{
		UrlKeyValueEncode(keyToEncode, output);
		output.Write("=");
		UrlKeyValueEncode(valueToEncode, output);
	}

	public static string UrlKeyValueEncode(string keyOrValueToEncode)
	{
		if (keyOrValueToEncode == null || keyOrValueToEncode.Length == 0)
		{
			return keyOrValueToEncode;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		HtmlTextWriter output = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		UrlKeyValueEncode(keyOrValueToEncode, output);
		return stringBuilder.ToString();
	}

	public static string UrlKeyValueEncode(Guid guidKeyOrValueToEncode)
	{
		return guidKeyOrValueToEncode.ToString("B").ToUpper(CultureInfo.InvariantCulture);
	}

	public static string UrlKeyValueEncode(int keyOrValueToEncode)
	{
		return keyOrValueToEncode.ToString(CultureInfo.InvariantCulture);
	}

	public static void UrlKeyValueEncode(string keyOrValueToEncode, TextWriter output)
	{
		if (keyOrValueToEncode == null || keyOrValueToEncode.Length == 0 || output == null)
		{
			return;
		}
		bool fUsedNextChar = false;
		int num = 0;
		int num2 = 0;
		int length = keyOrValueToEncode.Length;
		for (int i = 0; i < length; i++)
		{
			char c = keyOrValueToEncode[i];
			if (('0' <= c && c <= '9') || ('a' <= c && c <= 'z') || ('A' <= c && c <= 'Z'))
			{
				num2++;
				continue;
			}
			if (num2 > 0)
			{
				output.Write(keyOrValueToEncode.Substring(num, num2));
				num2 = 0;
			}
			UrlEncodeUnicodeChar(output, keyOrValueToEncode[i], (i < length - 1) ? keyOrValueToEncode[i + 1] : '\0', out fUsedNextChar);
			if (fUsedNextChar)
			{
				i++;
			}
			num = i + 1;
		}
		if (num < length)
		{
			output?.Write(keyOrValueToEncode.Substring(num));
		}
	}

	public static string UrlKeyValueDecode(string keyOrValueToDecode)
	{
		if (string.IsNullOrEmpty(keyOrValueToDecode))
		{
			return keyOrValueToDecode;
		}
		return UrlDecodeHelper(keyOrValueToDecode, keyOrValueToDecode.Length, decodePlus: true);
	}

	public static string UrlPathEncode(string urlToEncode, bool allowHashParameter)
	{
		return UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters: false);
	}

	public static string UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters)
	{
		return UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, rfcCompliant: false);
	}

	public static string UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, bool rfcCompliant)
	{
		bool invalidUnicode = false;
		return UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, ref invalidUnicode, rfcCompliant);
	}

	internal static string UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, ref bool invalidUnicode)
	{
		return UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, ref invalidUnicode, rfcCompliant: false);
	}

	internal static string UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, ref bool invalidUnicode, bool rfcCompliant)
	{
		if (urlToEncode == null || urlToEncode.Length == 0)
		{
			return urlToEncode;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		HtmlTextWriter output = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, output, ref invalidUnicode, rfcCompliant);
		return stringBuilder.ToString();
	}

	public static void UrlPathEncode(string urlToEncode, bool allowHashParameter, TextWriter output)
	{
		UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters: false, output);
	}

	public static void UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, TextWriter output)
	{
		bool invalidUnicode = false;
		UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, output, ref invalidUnicode, rfcCompliant: false);
	}

	private static void UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, TextWriter output, ref bool invalidUnicode, bool rfcCompliant)
	{
		if (urlToEncode == null || urlToEncode.Length == 0 || output == null)
		{
			return;
		}
		bool fUsedNextChar = false;
		int i = 0;
		int length;
		for (length = urlToEncode.Length; i < length && urlToEncode[i] == ' '; i++)
		{
		}
		int num = i;
		int num2 = 0;
		for (; i < length; i++)
		{
			char c = urlToEncode[i];
			if (c == '?' || (allowHashParameter && c == '#'))
			{
				break;
			}
			if ((c & 0xFFE0) == 0 || c == ' ' || c == '"' || c == '#' || c == '%' || c == '<' || c == '>' || c == '\'' || c == '&' || (rfcCompliant && (c == '|' || c == '\\' || c == '`' || c == '[' || c == ']' || c == '^' || c == '{' || c == '}')))
			{
				if (num2 > 0)
				{
					output.Write(urlToEncode.Substring(num, num2));
					num2 = 0;
				}
				num = i + 1;
				int num3 = c & 0xFF;
				if (num3 < 16)
				{
					output.Write("%0");
					output.Write(num3.ToString("X", CultureInfo.InvariantCulture));
				}
				else
				{
					output.Write('%');
					output.Write(num3.ToString("X", CultureInfo.InvariantCulture));
				}
			}
			else if (encodeUnicodeCharacters && c > '\u007f')
			{
				if (num2 > 0)
				{
					output.Write(urlToEncode.Substring(num, num2));
					num2 = 0;
				}
				UrlEncodeUnicodeChar(output, urlToEncode[i], (i < length - 1) ? urlToEncode[i + 1] : '\0', ref invalidUnicode, out fUsedNextChar);
				if (fUsedNextChar)
				{
					i++;
				}
				num = i + 1;
			}
			else
			{
				num2++;
			}
		}
		if (num < length)
		{
			output.Write(urlToEncode.Substring(num));
		}
	}

	public static string NoEncode(object valueToEncode)
	{
		return valueToEncode?.ToString();
	}

	public static string NoEncode(string valueToEncode)
	{
		return valueToEncode;
	}

	public static void NoEncode(object valueToEncode, TextWriter output)
	{
		if (valueToEncode != null)
		{
			output?.Write(valueToEncode.ToString());
		}
	}

	private static string UrlDecodeHelper(string stringToDecode, int length, bool decodePlus)
	{
		if (stringToDecode == null || stringToDecode.Length == 0)
		{
			return stringToDecode;
		}
		StringBuilder stringBuilder = new StringBuilder(length);
		byte[] array = null;
		int num = 0;
		while (num < length)
		{
			char c = stringToDecode[num];
			if (c < ' ')
			{
				num++;
			}
			else if (decodePlus && c == '+')
			{
				stringBuilder.Append(" ");
				num++;
			}
			else if (IsHexEscapedChar(stringToDecode, num, length))
			{
				if (array == null)
				{
					array = new byte[(length - num) / 3];
				}
				int count = 0;
				do
				{
					int num2 = FromHexNoCheck(stringToDecode[num + 1]) * 16 + FromHexNoCheck(stringToDecode[num + 2]);
					array[count++] = (byte)num2;
					num += 3;
				}
				while (IsHexEscapedChar(stringToDecode, num, length));
				stringBuilder.Append(Encoding.UTF8.GetChars(array, 0, count));
			}
			else
			{
				stringBuilder.Append(c);
				num++;
			}
		}
		if (length < stringToDecode.Length)
		{
			stringBuilder.Append(stringToDecode.Substring(length));
		}
		return stringBuilder.ToString();
	}

	private static string UrlEncodeUnicodeChar(char ch, char chNext, out bool fUsedNextChar)
	{
		int num = 192;
		int num2 = 224;
		int num3 = 240;
		int num4 = 128;
		int num5 = 55296;
		int num6 = 64512;
		int num7 = 65536;
		StringBuilder stringBuilder = new StringBuilder(12);
		fUsedNextChar = false;
		int num8 = ch;
		if (num8 <= 127)
		{
			stringBuilder.Append(s_crgstrUrlHexValue[num8]);
		}
		else if (num8 <= 2047)
		{
			int num9 = num | (num8 >> 6);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
		}
		else if ((num8 & num6) != num5)
		{
			int num9 = num2 | (num8 >> 12);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0xFC0) >> 6);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
		}
		else if (chNext != 0)
		{
			num8 = (num8 & 0x3FF) << 10;
			fUsedNextChar = true;
			num8 |= chNext & 0x3FF;
			num8 += num7;
			int num9 = num3 | (num8 >> 18);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0x3F000) >> 12);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0xFC0) >> 6);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			stringBuilder.Append(s_crgstrUrlHexValue[num9]);
		}
		return stringBuilder.ToString();
	}

	private static void UrlEncodeUnicodeChar(TextWriter output, char ch, char chNext, out bool fUsedNextChar)
	{
		bool fInvalidUnicode = false;
		UrlEncodeUnicodeChar(output, ch, chNext, ref fInvalidUnicode, out fUsedNextChar);
	}

	private static void UrlEncodeUnicodeChar(TextWriter output, char ch, char chNext, ref bool fInvalidUnicode, out bool fUsedNextChar)
	{
		int num = 192;
		int num2 = 224;
		int num3 = 240;
		int num4 = 128;
		int num5 = 55296;
		int num6 = 64512;
		int num7 = 65536;
		fUsedNextChar = false;
		int num8 = ch;
		if (num8 <= 127)
		{
			output.Write(s_crgstrUrlHexValue[num8]);
		}
		else if (num8 <= 2047)
		{
			int num9 = num | (num8 >> 6);
			output.Write(s_crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			output.Write(s_crgstrUrlHexValue[num9]);
		}
		else if ((num8 & num6) != num5)
		{
			int num9 = num2 | (num8 >> 12);
			output.Write(s_crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0xFC0) >> 6);
			output.Write(s_crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			output.Write(s_crgstrUrlHexValue[num9]);
		}
		else if (chNext != 0)
		{
			num8 = (num8 & 0x3FF) << 10;
			fUsedNextChar = true;
			num8 |= chNext & 0x3FF;
			num8 += num7;
			int num9 = num3 | (num8 >> 18);
			output.Write(s_crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0x3F000) >> 12);
			output.Write(s_crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0xFC0) >> 6);
			output.Write(s_crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			output.Write(s_crgstrUrlHexValue[num9]);
		}
		else
		{
			fInvalidUnicode = true;
		}
	}

	private static bool IsHexEscapedChar(string str, int nIndex, int nPathLength)
	{
		if (nIndex + 2 < nPathLength && str[nIndex] == '%' && IsHexDigit(str[nIndex + 1]) && IsHexDigit(str[nIndex + 2]))
		{
			if (str[nIndex + 1] == '0')
			{
				return str[nIndex + 2] != '0';
			}
			return true;
		}
		return false;
	}

	private static int FromHexNoCheck(char digit)
	{
		if (digit > '9')
		{
			if (digit <= 'F')
			{
				return digit - 65 + 10;
			}
			return digit - 97 + 10;
		}
		return digit - 48;
	}

	private static bool IsHexDigit(char digit)
	{
		if (('0' > digit || digit > '9') && ('a' > digit || digit > 'f'))
		{
			if ('A' <= digit)
			{
				return digit <= 'F';
			}
			return false;
		}
		return true;
	}

	private static char GetCharAt(ref string value, int index)
	{
		int length = value.Length;
		if (index < length)
		{
			return value[index];
		}
		return '\0';
	}
}
