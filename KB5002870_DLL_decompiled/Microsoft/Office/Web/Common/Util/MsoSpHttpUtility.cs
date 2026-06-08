using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.Office.OpenWebApplication;
using Microsoft.Office.ServiceInfrastructure.Runtime.Util;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.CookieCompliance;

namespace Microsoft.Office.Web.Common.Util;

public static class MsoSpHttpUtility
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

	private const string PostDataCookiePrefix = "pdc";

	private const string AuthKeyParamName = "ak";

	private const string AccessTokenParamName = "access_token";

	private const string CookieConsentMarkupKeyName = "CookieConsentMarkup";

	private const string CookieConsentStylesheetKeyName = "CookieConsentStylesheet";

	private const string CookieConsentJavascriptKeyName = "CookieConsentJavascript";

	private const string LoggableOwnerIdKeyName = "loggable_owner_id";

	private const string LoggableUserIdKeyName = "loggable_user_id";

	internal const int PostDataCookieExpiryInSeconds = 600;

	private static readonly HashSet<string> HeaderKeysValueToSkip = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "X-AccessToken", "Cookie", "Set-Cookie", "Referer", "PodSID", "si", "ETag", "X-Original-URL" };

	private static readonly Random Rnd = new Random();

	private static readonly List<string> ArrServerFarmAliasList = new List<string>(ServerFarmInfo.CreateServerFarmCollection().Select((ServerFarmInfo serverFarmItem, int index) => serverFarmItem.AppAlias.ToUpperInvariant()));

	public const string UserTypeQueryParam = "WacUserType";

	public const string UserTypeHeaderParam = "X-UserType";

	public static readonly string UserTypeWopi = "WOPI";

	public static readonly string UserTypeWshi = "WSHI";

	public static readonly string UserTypeUnknown = "UNKNOWN";

	public const string PostDataCookieNameParam = "pdcn";

	public const string PostDataCookieDomainParam = "pdcd";

	public const string UrlEncodedContentType = "application/x-www-form-urlencoded";

	public const string FileTypeWopi = "WOPIsrc";

	public const string FileTypeWshi = "Fi";

	public const string RichClientCorrelationIdName = "wdLOR";

	public const string HideHeaderParamName = "hh";

	public const int CorrelationIdStringMaxLength = 100;

	private const int LargeCookieOrHeaderSize = 200;

	internal static string[][] ValueBookendsInAllEncodings = new string[3][]
	{
		new string[2] { "=", "&" },
		new string[2] { "%3d", "%26" },
		new string[2] { "%253d", "%2526" }
	};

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
		checked
		{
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
		checked
		{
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
				ushort num5 = unchecked((ushort)((num3 < 95) ? ScriptCharMap[num3] : 0));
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
		checked
		{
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
						unchecked
						{
							if (GetCharAt(ref valueToEncode, checked(num3 + 1)) == ' ' || flag)
							{
								output.Write(HTMLData[num5]);
							}
							else
							{
								output.Write(' ');
							}
						}
					}
					else
					{
						if (unchecked(num5 == 2 && allowHtmlTags))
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
						else if (!unchecked(num5 == 4 && allowHtmlTags))
						{
							flag = num5 == 7;
						}
						else
						{
							char charAt = GetCharAt(ref valueToEncode, num3 + 1);
							if ('b' == charAt || 'B' == charAt)
							{
								char charAt2 = GetCharAt(ref valueToEncode, num3 + 2);
								if ('>' == charAt2)
								{
									output.Write(HTMLData[9]);
									num3 += 3;
									num += 2;
									continue;
								}
								if ('r' == charAt2 || 'R' == charAt2)
								{
									char charAt3 = GetCharAt(ref valueToEncode, num3 + 3);
									if ('>' == charAt3)
									{
										output.Write(HTMLData[7]);
										num3 += 4;
										num += 3;
										continue;
									}
									if ('/' == charAt3 && GetCharAt(ref valueToEncode, num3 + 4) == '>')
									{
										output.Write(HTMLData[7]);
										num3 += 5;
										num += 4;
										continue;
									}
									if (' ' == charAt3)
									{
										char charAt4 = GetCharAt(ref valueToEncode, num3 + 4);
										char charAt5 = GetCharAt(ref valueToEncode, num3 + 5);
										if (charAt4 == '/' && charAt5 == '>')
										{
											output.Write(HTMLData[7]);
											num3 += 6;
											num += 5;
											continue;
										}
									}
								}
							}
							else if ('i' == charAt || 'I' == charAt)
							{
								char charAt2 = GetCharAt(ref valueToEncode, num3 + 2);
								if ('>' == charAt2)
								{
									output.Write(HTMLData[10]);
									num3 += 3;
									num += 2;
									continue;
								}
							}
							else if ('u' == charAt || 'U' == charAt)
							{
								char charAt2 = GetCharAt(ref valueToEncode, num3 + 2);
								if ('>' == charAt2)
								{
									output.Write(HTMLData[11]);
									num3 += 3;
									num += 2;
									continue;
								}
							}
							else if ('w' == charAt || 'W' == charAt)
							{
								char charAt2 = GetCharAt(ref valueToEncode, num3 + 4);
								if ('>' == charAt2)
								{
									output.Write(HTMLData[15]);
									num3 += 5;
									num += 4;
									continue;
								}
							}
							else if ('/' == charAt)
							{
								char charAt3 = GetCharAt(ref valueToEncode, num3 + 3);
								if ('>' == charAt3)
								{
									char charAt2 = GetCharAt(ref valueToEncode, num3 + 2);
									if ('b' == charAt2 || 'B' == charAt2)
									{
										output.Write(HTMLData[12]);
										num3 += 4;
										num += 3;
										continue;
									}
									if ('i' == charAt2 || 'I' == charAt2)
									{
										output.Write(HTMLData[13]);
										num3 += 4;
										num += 3;
										continue;
									}
									if ('u' == charAt2 || 'U' == charAt2)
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
	}

	public static void HtmlUrlAttributeEncode(string urlAttributeToEncode, TextWriter output)
	{
		if (urlAttributeToEncode != null && urlAttributeToEncode.Length != 0 && output != null && MsoSpUrlUtility.IsProtocolAllowed(urlAttributeToEncode))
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
		if (!MsoSpUrlUtility.IsProtocolAllowed(urlAttributeToEncode))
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
		checked
		{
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
		checked
		{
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

	public static string UrlEncodeFilenameForHttpHeader(string fileName)
	{
		string text = UrlEncodeForFilename(Path.GetExtension(fileName), 128, encodeForHttpHeader: true);
		string text2 = string.Empty;
		if (text.Length < 128)
		{
			text2 = UrlEncodeForFilename(Path.GetFileNameWithoutExtension(fileName), checked(128 - text.Length), encodeForHttpHeader: true);
		}
		return text2 + text;
	}

	internal static string UrlEncodeForFilename(string str, int lengthLimit, bool encodeForHttpHeader)
	{
		if (str == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(lengthLimit);
		checked
		{
			for (int i = 0; i < str.Length; i++)
			{
				if (stringBuilder.Length >= lengthLimit)
				{
					break;
				}
				char c = str[i];
				bool fUsedNextChar = false;
				if (c == '\n' || c == '\r')
				{
					continue;
				}
				if (encodeForHttpHeader && c == ';')
				{
					c = ' ';
				}
				if (c > '\u007f')
				{
					string text = UrlEncodeUnicodeChar(str[i], (i < str.Length - 1) ? str[i + 1] : '\0', out fUsedNextChar);
					if (text.Length + stringBuilder.Length > lengthLimit)
					{
						break;
					}
					stringBuilder.Append(text);
					if (fUsedNextChar)
					{
						i++;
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

	private static string UrlDecodeHelper(string stringToDecode, int length, bool decodePlus)
	{
		if (stringToDecode == null || stringToDecode.Length == 0)
		{
			return stringToDecode;
		}
		StringBuilder stringBuilder = new StringBuilder(length);
		byte[] array = null;
		int num = 0;
		checked
		{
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
					int count;
					unchecked
					{
						if (array == null)
						{
							array = new byte[checked(length - num) / 3];
						}
						count = 0;
					}
					do
					{
						int num2 = FromHexNoCheck(stringToDecode[num + 1]) * 16 + FromHexNoCheck(stringToDecode[num + 2]);
						array[count++] = unchecked((byte)num2);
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
			num8 = checked(num8 + num7);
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
			num8 = checked(num8 + num7);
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
		checked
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
	}

	private static int FromHexNoCheck(char digit)
	{
		checked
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

	public static void AddCommonContentHeaders(HttpResponse response)
	{
		if (response != null)
		{
			AddCommonHttpHeaders(response);
			response.AddHeader("X-Download-Options", "noopen");
			response.AddHeader("Content-Disposition", "attachment");
		}
	}

	private static void AddCommonHttpHeaders(HttpResponse response)
	{
		response.AddHeader("X-Content-Type-Options", "nosniff");
	}

	public static bool CryptSafeEquals(string a, string b)
	{
		if (a == null || b == null || a.Length != b.Length)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < a.Length; i = checked(i + 1))
		{
			num |= a[i] ^ b[i];
		}
		return num == 0;
	}

	public static NameValueCollection ParseQueryStringNoDecode(string query)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (!string.IsNullOrEmpty(query))
		{
			string[] array = query.Split('&');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2.Length > 1)
				{
					nameValueCollection.Add(array2[0], array2[1]);
				}
			}
		}
		return nameValueCollection;
	}

	public static string AppendQueryString(string originalQueryString, string parameterName, string parameterValue)
	{
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(originalQueryString);
		if (nameValueCollection[parameterName] == null)
		{
			nameValueCollection[parameterName] = parameterValue;
		}
		return nameValueCollection.ToString();
	}

	internal static bool ContainsAt(this string s, string substring, ref int index)
	{
		int num = index;
		checked
		{
			int num2 = num + substring.Length;
			if (num2 > s.Length)
			{
				return false;
			}
			int num3 = 0;
			for (int i = num; i < num2; i++)
			{
				if (char.ToLowerInvariant(s[i]) != substring[num3++])
				{
					return false;
				}
			}
			index = num2;
			return true;
		}
	}

	internal static bool ContainsValueStartAt(this string s, int i, out int startOfValue, out int endOfValue)
	{
		string[][] valueBookendsInAllEncodings = ValueBookendsInAllEncodings;
		foreach (string[] array in valueBookendsInAllEncodings)
		{
			if (s.ContainsAt(array[0], ref i))
			{
				startOfValue = i;
				endOfValue = s.IndexOf(array[1], startOfValue, StringComparison.Ordinal);
				if (endOfValue < 0)
				{
					endOfValue = s.Length;
				}
				return true;
			}
		}
		startOfValue = -1;
		endOfValue = -1;
		return false;
	}

	public static bool FindNextAccessTokenKey(string s, int i, out int startOfValue, out int endOfValue)
	{
		startOfValue = -1;
		endOfValue = -1;
		while (i >= 0 && i < s.Length)
		{
			i = s.IndexOf("a", i, StringComparison.OrdinalIgnoreCase);
			if (i < 0)
			{
				return false;
			}
			i = checked(i + 1);
			bool flag = false;
			if (s.ContainsAt("k", ref i))
			{
				flag = true;
			}
			if (s.ContainsAt("ccess", ref i))
			{
				if (s.ContainsAt("_token", ref i))
				{
					flag = true;
				}
				if (s.ContainsAt("%5ftoken", ref i))
				{
					flag = true;
				}
			}
			if (flag && s.ContainsValueStartAt(i, out startOfValue, out endOfValue))
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindNextProofTokenKey(string s, int i, out int startOfValue, out int endOfValue)
	{
		startOfValue = -1;
		endOfValue = -1;
		checked
		{
			while (i >= 0 && i < s.Length)
			{
				i = s.IndexOf("p", i, StringComparison.OrdinalIgnoreCase);
				if (i < 0)
				{
					break;
				}
				i++;
				if (s.ContainsAt("rooftoken", ref i) && s.ContainsValueStartAt(i, out startOfValue, out endOfValue))
				{
					int num = endOfValue;
					endOfValue = startOfValue;
					while (endOfValue < num && IsValidQueryParamChar(s[endOfValue]))
					{
						endOfValue++;
					}
					if (startOfValue < endOfValue)
					{
						return true;
					}
				}
			}
			endOfValue = -1;
			startOfValue = -1;
			return false;
		}
	}

	internal static bool IsValidQueryParamChar(char c)
	{
		if ((c < 'A' || c > 'Z') && (c < 'a' || c > 'z') && (c < '0' || c > '9') && c != '-' && c != '_' && c != '.' && c != '~' && c != '%')
		{
			return c == '+';
		}
		return true;
	}

	public static T ExecuteWithSoftAuthDisabled<T>(HttpContextBase context, Func<T> func)
	{
		return ExecuteWithHttpContextValue<bool, T>(context, func, "DoNotRefreshExpiredToken", true);
	}

	public static T ExecuteWithoutWritingRpsHeaders<T>(HttpContextBase context, Func<T> func)
	{
		return ExecuteWithHttpContextValue<bool, T>(context, func, "DoNotWriteRpsHeaders", true);
	}

	private static TResult ExecuteWithHttpContextValue<T, TResult>(HttpContextBase context, Func<TResult> func, string httpContextItemName, T? value) where T : struct
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (func == null)
		{
			throw new ArgumentNullException("func");
		}
		T? val = null;
		try
		{
			if (context.Items.Contains(httpContextItemName))
			{
				val = (T)context.Items[httpContextItemName];
			}
			context.Items[httpContextItemName] = value;
			return func();
		}
		finally
		{
			if (!val.HasValue)
			{
				context.Items.Remove(httpContextItemName);
			}
			else
			{
				context.Items[httpContextItemName] = val;
			}
		}
	}

	public static bool SanitizeStringForLogging(uint tag, string categoryName, ref string traceMessage)
	{
		bool result = false;
		try
		{
			result = LogSanitizer.Instance.SanitizeLogStatement(tag, ref traceMessage);
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex2)
		{
			LogSanitizationExceptionRecorder.Instance.ReportException(ex2, tag, "Failed to sanitize the log message");
		}
		return result;
	}

	public static string RedactAccessTokens(string s)
	{
		if (s == null)
		{
			return null;
		}
		checked
		{
			try
			{
				bool flag = false;
				int i = 0;
				int startOfValue;
				int j;
				while (FindNextAccessTokenKey(s, i, out startOfValue, out j))
				{
					int num = j;
					for (j = startOfValue; j < num && IsValidQueryParamChar(s[j]); j++)
					{
					}
					string text = "";
					if (j > startOfValue)
					{
						text = string.Format(CultureInfo.InvariantCulture, "REDACTED_{0}", new object[1] { j - startOfValue });
						s = s.Remove(startOfValue, j - startOfValue).Insert(startOfValue, text);
						flag = true;
					}
					i = startOfValue + text.Length;
				}
				return flag ? s : null;
			}
			catch (Exception)
			{
			}
			return null;
		}
	}

	public static NameValueCollection ParseWacData(string wacDataValue)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (!string.IsNullOrEmpty(wacDataValue))
		{
			while ((wacDataValue = ParseNextParam(wacDataValue, nameValueCollection)) != string.Empty)
			{
			}
		}
		return nameValueCollection;
	}

	private static string ParseNextParam(string wacDataString, NameValueCollection output)
	{
		int num = wacDataString.IndexOf('(');
		if (num == -1)
		{
			Log.ShipAssertTag(98902u, (LogCategory)385, condition: false, Pii.Scrub("Bad WacData format--attempted to parse '{0}'", Pii.GenericTag(wacDataString)));
			return string.Empty;
		}
		string name = wacDataString.Substring(0, num);
		string value = string.Empty;
		bool flag = false;
		checked
		{
			int num2 = num + 1;
			int i;
			for (i = num2; i < wacDataString.Length; i++)
			{
				if (!flag && wacDataString[i] == '\\')
				{
					flag = true;
					continue;
				}
				if (!flag && wacDataString[i] == ')')
				{
					value = wacDataString.Substring(num2, i - num2);
					break;
				}
				flag = false;
			}
			if (i == wacDataString.Length)
			{
				Log.ShipAssertTag(98903u, (LogCategory)385, false, "Bad WacData format--missing ')' at end. [WacData={0}]", wacDataString);
				return string.Empty;
			}
			output[name] = value;
			return wacDataString.Substring(i + 1);
		}
	}

	public static string GetUrlQueryString(HttpRequestBase request)
	{
		string query = request.Url.Query;
		if (!string.IsNullOrEmpty(query) && query.StartsWith("?"))
		{
			return query.Substring(1);
		}
		return query;
	}

	public static string GetQueryParameter(HttpRequestBase request, string parameterName, bool required)
	{
		if (string.IsNullOrEmpty(parameterName))
		{
			throw new ArgumentException("parameterName");
		}
		string text = request.QueryString[parameterName];
		if (required && string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException("Required parameter missing: " + parameterName);
		}
		return text;
	}

	public static string GetFormOrQueryStringParam(HttpRequest request, string key, bool deserializeNullStrings = false)
	{
		return GetFormOrQueryStringParam(new HttpRequestWrapper(request), key, deserializeNullStrings);
	}

	public static string GetFormOrQueryStringParam(HttpRequestBase request, string key, bool deserializeNullStrings = false)
	{
		string text = request.QueryString[key];
		if (string.IsNullOrEmpty(text))
		{
			text = GetPostForm(request)[key];
		}
		if (deserializeNullStrings && text != null && text.Equals("null", StringComparison.InvariantCultureIgnoreCase))
		{
			return null;
		}
		return text;
	}

	public static bool GetFormOrQueryStringBooleanParam(HttpRequest httpRequest, string lcSessionUrlParam, bool defaultValue)
	{
		if (!bool.TryParse(GetFormOrQueryStringParam(httpRequest, lcSessionUrlParam, deserializeNullStrings: true), out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static int GetFormOrQueryStringIntegerParam(HttpRequest httpRequest, string lcSessionUrlParam, int defaultValue)
	{
		if (httpRequest == null)
		{
			return defaultValue;
		}
		if (!int.TryParse(GetFormOrQueryStringParam(httpRequest, lcSessionUrlParam, deserializeNullStrings: true), out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static void AddCommonPageHeaders(HttpResponse response)
	{
		if (response != null)
		{
			AddCommonHttpHeaders(response);
		}
	}

	public static void AddStaticContentHostOverrideToRequest()
	{
		if (Config.GetClusterSpecificValueWithFallback("ShouldOverrideStaticContentHost", defaultValue: false))
		{
			string empty = string.Empty;
			empty = Config.GetClusterSpecificValueWithFallback("StaticContentHost", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				HttpContext.Current.Items.Add("StaticContentHost", empty);
			}
		}
	}

	public static void SetCacheControlHeader(HttpResponse response, bool noCache = false, bool noCacheNoStore = false)
	{
		HttpCachePolicy cache = response.Cache;
		if (noCache || noCacheNoStore)
		{
			cache.SetCacheability(HttpCacheability.NoCache);
			if (noCacheNoStore)
			{
				cache.SetNoStore();
			}
		}
		else
		{
			cache.SetCacheability(HttpCacheability.Private);
			cache.SetExpires(DateTime.Now.AddYears(1));
		}
	}

	public static string UrlEncodeFilenameForHttpHeader(string fileName, string agent)
	{
		if (agent != null && (agent.IndexOf("Firefox", StringComparison.Ordinal) >= 0 || agent.IndexOf("Safari", StringComparison.Ordinal) >= 0))
		{
			return StripLinebreaksForHttpHeader(fileName);
		}
		return UrlEncodeFilenameForHttpHeader(fileName);
	}

	public static string UrlSafeBase64Encode(string value)
	{
		return ConvertBase64ToUrlSafeBase64(Convert.ToBase64String(Encoding.UTF8.GetBytes(value)));
	}

	public static string UrlSafeBase64Decode(string value)
	{
		byte[] bytes = Convert.FromBase64String(ConvertUrlSafeBase64ToStandardBase64(value));
		return Encoding.UTF8.GetString(bytes);
	}

	public static bool TryUrlSafeBase64Decode(string value, out string decodedString)
	{
		decodedString = null;
		try
		{
			decodedString = UrlSafeBase64Decode(value);
		}
		catch
		{
			return false;
		}
		return true;
	}

	private static string ConvertBase64ToUrlSafeBase64(string base64String)
	{
		if (!string.IsNullOrWhiteSpace(base64String))
		{
			return base64String.Replace("+", "-").Replace("/", "_");
		}
		return base64String;
	}

	private static string ConvertUrlSafeBase64ToStandardBase64(string base64String)
	{
		if (!string.IsNullOrWhiteSpace(base64String))
		{
			return base64String.Replace("-", "+").Replace("_", "/");
		}
		return base64String;
	}

	public static string StripLinebreaksForHttpHeader(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		if (input.IndexOf('\n') != -1)
		{
			Log.TraceTag(37876293u, (LogCategory)385, Log.Level.Info, "Got multiline header (LF):{0}. Stripping line breaks.", input);
			input = input.Replace("\n", string.Empty);
		}
		if (input.IndexOf('\r') != -1)
		{
			Log.TraceTag(37876294u, (LogCategory)385, Log.Level.Info, "Got multiline header (CR):{0}. Stripping line breaks.", input);
			input = input.Replace("\r", string.Empty);
		}
		return input;
	}

	public static string GetDocumentSignatureFromRequest(HttpRequest request)
	{
		return GetDocumentSignatureFromRequest(new HttpRequestWrapper(request));
	}

	public static string GetDocumentSignatureFromRequest(HttpRequestBase request)
	{
		string text = GetUrlQueryString(request);
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (string.IsNullOrEmpty(request.QueryString["access_token"]) && string.IsNullOrEmpty(request.QueryString["ak"]))
		{
			string text2 = "access_token";
			string text3 = WopiOM.GetAccessTokenFromRequest(request, notCheckWshiAuthKey: true);
			if (string.IsNullOrEmpty(text3))
			{
				text2 = "ak";
				text3 = GetParamFromRequest(request, string.Empty, string.Empty, text2, searchRtcQuerySignature: true);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}", new object[3]
				{
					text,
					text2,
					UrlKeyValueEncode(text3)
				});
			}
		}
		if (string.IsNullOrEmpty(request.QueryString["access_token_ttl"]))
		{
			long accessTokenTtlFromRequest = WopiOM.GetAccessTokenTtlFromRequest(request);
			if (accessTokenTtlFromRequest > 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}", new object[3] { text, "access_token_ttl", accessTokenTtlFromRequest });
			}
		}
		if (string.IsNullOrEmpty(request.QueryString["user_id"]))
		{
			string userIdFromRequest = WopiOM.GetUserIdFromRequest(request);
			if (!string.IsNullOrEmpty(userIdFromRequest))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}", new object[3] { text, "user_id", userIdFromRequest });
			}
		}
		if (string.IsNullOrEmpty(request.QueryString["owner_id"]))
		{
			string ownerIdFromRequest = WopiOM.GetOwnerIdFromRequest(request);
			if (!string.IsNullOrEmpty(ownerIdFromRequest))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}", new object[3] { text, "owner_id", ownerIdFromRequest });
			}
		}
		if (string.IsNullOrEmpty(request.QueryString["wdFR"]))
		{
			string text4 = (WopiOM.GetAllowEarlyFeaturesFromRequest(request) ? "1" : "0");
			text = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}", new object[3] { text, "wdFR", text4 });
		}
		return text;
	}

	public static string GetParamFromRequest(HttpRequest request, string headerName, string queryName, string postName, bool searchRtcQuerySignature)
	{
		return GetParamFromRequest(new HttpRequestWrapper(request), headerName, queryName, postName, searchRtcQuerySignature);
	}

	public static string GetParamFromRequest(HttpRequestBase request, string headerName, string queryName, string postName, bool searchRtcQuerySignature)
	{
		if (request == null)
		{
			return string.Empty;
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		int num = 0;
		checked
		{
			if (!string.IsNullOrEmpty(headerName) && request.Headers.AllKeys.Contains(headerName, StringComparer.OrdinalIgnoreCase))
			{
				text = request.Headers[headerName];
				num++;
			}
			if (!string.IsNullOrEmpty(queryName))
			{
				if (request.QueryString.AllKeys.Contains(queryName, StringComparer.OrdinalIgnoreCase))
				{
					text3 = request.QueryString[queryName];
					num++;
				}
				if (searchRtcQuerySignature)
				{
					string text6 = request.QueryString["qs"];
					if (!string.IsNullOrEmpty(text6))
					{
						NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(text6);
						if (nameValueCollection.AllKeys.Contains(queryName, StringComparer.OrdinalIgnoreCase))
						{
							text2 = nameValueCollection[queryName];
							num++;
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(postName))
			{
				if (request.Form != null && request.Form.AllKeys.Contains(postName, StringComparer.OrdinalIgnoreCase))
				{
					text4 = request.Form[postName];
					num++;
				}
				NameValueCollection nameValueCollection2 = TryGetPostBodyFromCookie(request);
				if (nameValueCollection2 != null && nameValueCollection2.AllKeys.Contains(postName, StringComparer.OrdinalIgnoreCase))
				{
					text5 = nameValueCollection2[postName];
					num++;
				}
			}
			if (num > 1)
			{
				Log.TraceTag(6107541u, (LogCategory)385, Log.Level.Info, "Got multiple results from param searching. Unexpected. [Header:{0}, RtcQuery:{1}, Query:{2}, Form:{3}: PostDataCookie:{4}]", (text == null) ? "NULL" : text, (text2 == null) ? "NULL" : text2, (text3 == null) ? "NULL" : text3, (text4 == null) ? "NULL" : text4, (text5 == null) ? "NULL" : text5);
			}
			if (text != null)
			{
				return text;
			}
			if (text2 != null)
			{
				return text2;
			}
			if (text3 != null)
			{
				return text3;
			}
			if (text4 != null)
			{
				return text4;
			}
			if (text5 != null)
			{
				return text5;
			}
			return string.Empty;
		}
	}

	public static string GetAccessTokenFromContext(HttpContext context)
	{
		if (context == null)
		{
			return string.Empty;
		}
		return WopiOM.GetAccessTokenFromRequest(context.Request);
	}

	public static string GetAccessTokenFromContext(HttpContextBase context)
	{
		if (context == null)
		{
			return string.Empty;
		}
		return WopiOM.GetAccessTokenFromRequest(context.Request);
	}

	public static long GetAccessTokenTtlFromContext(HttpContext context)
	{
		if (context == null)
		{
			return 0L;
		}
		return WopiOM.GetAccessTokenTtlFromRequest(context.Request);
	}

	public static string GetUnparsedAccessTokenTtlFromContext(HttpContextBase context)
	{
		if (context == null)
		{
			return null;
		}
		return WopiOM.GetUnparsedAccessTokenTtlFromRequest(context.Request);
	}

	public static long GetAccessTokenRemainingMs(long accessTokenTtl)
	{
		checked
		{
			if (accessTokenTtl > 0)
			{
				long num = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
				return accessTokenTtl - num;
			}
			return 0L;
		}
	}

	public static string GetUserIdFromContext(HttpContext context)
	{
		if (context == null)
		{
			return string.Empty;
		}
		return WopiOM.GetUserIdFromRequest(context.Request);
	}

	public static string GetUserType(HttpRequest request)
	{
		return GetUserType(new HttpRequestWrapper(request));
	}

	public static string GetUserType(HttpRequestBase request)
	{
		if (!string.IsNullOrEmpty(request.Headers["X-UserType"]))
		{
			return request.Headers["X-UserType"];
		}
		if (!string.IsNullOrEmpty(request.QueryString["WacUserType"]))
		{
			return request.QueryString["WacUserType"];
		}
		if (!string.IsNullOrEmpty(request.QueryString["WOPIsrc"]))
		{
			return UserTypeWopi;
		}
		if (!string.IsNullOrEmpty(request.QueryString["Fi"]))
		{
			return UserTypeWshi;
		}
		string userType = null;
		if (TryDetermineUserTypeFromParam(request.QueryString["doc"], out userType))
		{
			return userType;
		}
		NameValueCollection postForm = GetPostForm(request);
		if (TryDetermineUserTypeFromParam(postForm["PresentationID"], out userType))
		{
			return userType;
		}
		if (TryDetermineUserTypeFromParam(postForm["FileID"], out userType))
		{
			return userType;
		}
		if (request.Url != null && !string.IsNullOrEmpty(request.Url.AbsolutePath) && request.Url.AbsolutePath.IndexOf("/p/ppt/staticview.svc/jsonAnonymous/GetPresentation", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrEmpty(request.ContentType) && request.ContentType.IndexOf("json", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrEmpty(request.HttpMethod) && request.HttpMethod == "POST" && request.InputStream != null)
		{
			Log.TraceTag(9040152u, (LogCategory)385, Log.Level.Info, "GetUserType called for POST PPT request ");
			string presentationId = string.Empty;
			if (TryGetPresIdFromJsonBody(request.InputStream, out presentationId, "GetUserType") && TryDetermineUserTypeFromParam(presentationId, out userType))
			{
				Log.TraceTag(9040153u, (LogCategory)385, Log.Level.Info, "GetUserType called for POST PPT request. userTypeFromParam: {0};", userType);
				return userType;
			}
		}
		if (request.QueryString["instantedit"] == "1")
		{
			return UserTypeWopi;
		}
		return UserTypeUnknown;
	}

	private static bool TryDetermineUserTypeFromParam(string param, out string userType)
	{
		userType = UserTypeUnknown;
		if (string.IsNullOrEmpty(param))
		{
			return false;
		}
		if (-1 != param.IndexOf("WOPIsrc=", StringComparison.OrdinalIgnoreCase))
		{
			userType = UserTypeWopi;
			return true;
		}
		if (-1 != param.IndexOf("Fi=", StringComparison.OrdinalIgnoreCase))
		{
			userType = UserTypeWshi;
			return true;
		}
		return false;
	}

	public static NameValueCollection GetPostForm(HttpRequest request)
	{
		return GetPostForm(new HttpRequestWrapper(request));
	}

	public static NameValueCollection GetPostForm(HttpRequestBase request)
	{
		NameValueCollection nameValueCollection = TryGetPostBodyFromCookie(request);
		if (nameValueCollection == null || nameValueCollection.Count == 0)
		{
			nameValueCollection = request.Form;
		}
		return nameValueCollection;
	}

	private static NameValueCollection TryGetPostBodyFromCookie(HttpRequestBase request)
	{
		NameValueCollection nameValueCollection = TryGetPostBodyFromCookie(request, "pdcn");
		if (nameValueCollection != null && nameValueCollection.Count > 0)
		{
			return nameValueCollection;
		}
		return TryGetPostBodyFromCookie(request, "sapcname");
	}

	private static NameValueCollection TryGetPostBodyFromCookie(HttpRequestBase request, string cookieNameParam)
	{
		string text = request.QueryString[cookieNameParam];
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		HttpCookie httpCookie = request.Cookies[text];
		if (httpCookie == null || string.IsNullOrEmpty(httpCookie.Value))
		{
			Log.TraceTag(4837411u, (LogCategory)385, Log.Level.Verbose, "POST data cookie should not be empty");
			return null;
		}
		Log.TraceTag(4837440u, (LogCategory)385, Log.Level.Verbose, "Got POST data from cookie: {0}={1}", text, Pii.Scrub(httpCookie.Value));
		string[] array = httpCookie.Value.Split('&', '=');
		if (array.Length % 2 != 0)
		{
			Log.TraceTag(4837441u, (LogCategory)385, Log.Level.Warning, "Softauth cookie did not split into correct fields [Field Count:{0}]", array.Length);
			return null;
		}
		NameValueCollection nameValueCollection = null;
		checked
		{
			for (int i = 0; i < array.Length; i += 2)
			{
				string text2 = HttpUtility.UrlDecode(array[i]);
				string text3 = HttpUtility.UrlDecode(array[i + 1]);
				if (nameValueCollection == null)
				{
					nameValueCollection = new NameValueCollection();
				}
				nameValueCollection[text2] = text3;
				if (text2.Equals("ak") || text2.Equals("access_token"))
				{
					Log.TraceTag(4837442u, (LogCategory)385, Log.Level.Verbose, "POST data from cookie:{0}={1}", text2, Pii.Scrub(text3));
				}
				else
				{
					Log.TraceTag(7972931u, (LogCategory)385, Log.Level.Verbose, "POST data from cookie:{0}={1}", text2, (text2 == "loggable_owner_id" || text2 == "loggable_user_id") ? "IREDACTED" : text3);
				}
			}
			return nameValueCollection;
		}
	}

	private static bool TryGetPresIdFromJsonBody(Stream inputStream, out string presentationId, string rootOperation = null)
	{
		using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)192, isSuccessfulDefault: false, rootOperation);
		presentationId = string.Empty;
		try
		{
			string text;
			using (StreamReader streamReader = new StreamReader(inputStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, checked((int)inputStream.Length), leaveOpen: true))
			{
				text = streamReader.ReadToEnd();
				inputStream.Position = 0L;
				streamReader.Close();
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(text), StringComparer.OrdinalIgnoreCase);
			bool flag = false;
			if (dictionary.ContainsKey("presentationId"))
			{
				flag = dictionary.TryGetValue("presentationId", out presentationId);
			}
			perfMeasurementScoper.SetLogInfo(flag, string.Format(CultureInfo.InvariantCulture, "JsonLength: {0}; PresentationId: {1}", new object[2] { text.Length, presentationId }));
			return flag;
		}
		catch (Exception ex)
		{
			Log.TraceTag(9040154u, (LogCategory)385, Log.Level.Error, "Error in GetUserType called for POST PPT request. Exception {0};", ex);
			return false;
		}
	}

	public static bool TryValidateCanary(HttpContext context, IBaseUser user)
	{
		try
		{
			Canary.ValidateAndRenew(context, user);
		}
		catch (InvalidCanaryException)
		{
			try
			{
				context.Response.Headers[Canary.NewValueHeaderName] = Canary.Generate();
			}
			catch (BadCanaryConfigurationException)
			{
			}
			return false;
		}
		return true;
	}

	public static string GetOrigin(Uri uri)
	{
		if (!(uri == null))
		{
			return uri.GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
		}
		return string.Empty;
	}

	internal static HttpCookie GetPostDataCookieIfExists(HttpRequest request)
	{
		string text;
		if (string.IsNullOrEmpty(text = request.QueryString["pdcn"]))
		{
			return null;
		}
		if (!text.StartsWith("pdc", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		Log.TraceTag(6093011u, (LogCategory)385, Log.Level.Info, "Client passed up a PostDataCookie parameter {0}.", text);
		HttpCookie httpCookie = request.Cookies[text];
		if (httpCookie == null || string.IsNullOrEmpty(httpCookie.Value))
		{
			Log.TraceTag(5566799u, (LogCategory)385, Log.Level.Info, "Client didn't send up cookie {0}.", text);
			return null;
		}
		return httpCookie;
	}

	internal static string GetPostDataCookieNameIfExists(HttpRequestBase request)
	{
		string text;
		if (string.IsNullOrEmpty(text = request.QueryString["pdcn"]))
		{
			return null;
		}
		if (!text.StartsWith("pdc", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return text;
	}

	public static string AppendAllQueryParamsFromRequest(HttpRequestBase request, string url)
	{
		if (request.QueryString.Count > 0)
		{
			Array.ForEach(request.QueryString.AllKeys, delegate(string key)
			{
				url = OsiHttpUtility.AppendOrReplaceQueryParameter(url, key, request.QueryString[key]);
			});
		}
		return url;
	}

	public static string SetPostDataCookie(HttpRequest request, HttpResponse response, NameValueCollection postData, string domain)
	{
		return SetPostDataCookie(new HttpRequestWrapper(request), new HttpResponseWrapper(response), postData, domain);
	}

	public static string SetPostDataCookie(HttpRequestBase request, HttpResponseBase response, NameValueCollection postData, string domain)
	{
		return SetPostDataCookie(request, response, postData, domain, HttpHelper.IsRequestSsl(request));
	}

	internal static string SetPostDataCookie(HttpRequestBase request, HttpResponseBase response, NameValueCollection postData, string domain, bool isSsl)
	{
		if (postData == null || postData.Count == 0)
		{
			return null;
		}
		if (domain != null && !domain.Contains("."))
		{
			domain = null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] allKeys = postData.AllKeys;
		foreach (string text in allKeys)
		{
			string str = postData[text];
			stringBuilder.Append(HttpUtility.UrlEncode(text));
			stringBuilder.Append('=');
			stringBuilder.Append(HttpUtility.UrlEncode(str));
			stringBuilder.Append('&');
		}
		stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
		string value = stringBuilder.ToString();
		string text2;
		if (string.IsNullOrEmpty(text2 = GetPostDataCookieNameIfExists(request)))
		{
			text2 = "pdc" + GetRandomNumber(0, int.MaxValue).ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			string text3 = ((request.RawUrl.Length > 80) ? request.RawUrl.Substring(0, 80) : request.RawUrl);
			Log.TraceTag(7649423u, (LogCategory)385, Log.Level.Info, "Existing post data cookie name is used from query string. [CookieName: {0}, RequestUrl: {1}]", text2, text3);
		}
		HttpCookie httpCookie = new HttpCookie(text2);
		httpCookie.Value = value;
		httpCookie.Domain = domain;
		httpCookie.Expires = DateTime.UtcNow.AddSeconds(600.0);
		httpCookie.Secure = isSsl;
		response.Cookies.Set(httpCookie);
		return text2;
	}

	public static void SetPostDataCookieAndRedirect(HttpRequest request, HttpResponse response, string redirectUri, bool endResponse = true)
	{
		NameValueCollection postForm = GetPostForm(request);
		if (postForm == null || postForm.Count == 0)
		{
			response.Redirect(redirectUri, endResponse);
			return;
		}
		string sharedDomain = GetSharedDomain(request.Url, new Uri(redirectUri));
		string str = SetPostDataCookie(request, response, postForm, sharedDomain);
		string[] allKeys = postForm.AllKeys;
		foreach (string parameterName in allKeys)
		{
			redirectUri = OsiHttpUtility.RemoveQueryParameter(redirectUri, parameterName);
		}
		redirectUri += ((redirectUri.IndexOf('?') == -1) ? '?' : '&');
		redirectUri = redirectUri + "pdcn=" + HttpUtility.UrlEncode(str) + "&";
		redirectUri = redirectUri + "pdcd=" + HttpUtility.UrlEncode(sharedDomain);
		response.Redirect(redirectUri, endResponse);
	}

	public static void RemovePostDataCookieIfExists(HttpRequest request, HttpResponse response)
	{
		HttpCookie postDataCookieIfExists = GetPostDataCookieIfExists(request);
		if (postDataCookieIfExists == null)
		{
			return;
		}
		HttpCookie httpCookie = new HttpCookie(postDataCookieIfExists.Name, "");
		httpCookie.Expires = DateTime.Now.AddDays(-1.0);
		try
		{
			string text = (string.IsNullOrEmpty(request.QueryString["pdcd"]) ? GetSharedDomain(request.UrlReferrer, request.Url) : request.QueryString["pdcd"]);
			if (!string.IsNullOrEmpty(text))
			{
				httpCookie.Domain = text;
			}
		}
		catch (UriFormatException)
		{
		}
		response.SetCookie(httpCookie);
	}

	internal static string GetSharedDomain(Uri referringUrl, Uri currentUrl)
	{
		if (referringUrl == null || currentUrl == null || !referringUrl.IsAbsoluteUri || !currentUrl.IsAbsoluteUri)
		{
			return "";
		}
		if (string.Equals(referringUrl.Host, currentUrl.Host, StringComparison.OrdinalIgnoreCase))
		{
			return "";
		}
		string[] array = referringUrl.Host.Split('.');
		string[] array2 = currentUrl.Host.Split('.');
		string text = "";
		checked
		{
			int num = array.Length - 1;
			int num2 = array2.Length - 1;
			while (num >= 0 && num2 >= 0)
			{
				string text2 = array[num];
				string text3 = array2[num2];
				if (text2 != text3)
				{
					break;
				}
				text = "." + text2 + text;
				num--;
				num2--;
			}
			return text;
		}
	}

	public static void LogRequestHeadersWhenAllowed(NameValueCollection headers)
	{
		LogHeadersWhenAllowed(headers, isRequest: true, Log.Level.Verbose);
	}

	public static void LogRequestHeadersWhenAllowed(NameValueCollection headers, Log.Level logLevel)
	{
		LogHeadersWhenAllowed(headers, isRequest: true, logLevel);
	}

	public static void LogResponseHeadersWhenAllowed(NameValueCollection headers, Log.Level logLevel)
	{
		LogHeadersWhenAllowed(headers, isRequest: false, logLevel);
	}

	public static void LogResponseHeadersWhenAllowed(NameValueCollection headers)
	{
		LogHeadersWhenAllowed(headers, isRequest: false, Log.Level.Verbose);
	}

	private static void LogHeadersWhenAllowed(NameValueCollection headers, bool isRequest, Log.Level loglevel)
	{
		if (!Log.ShouldTrace((LogCategory)385, Log.Level.Verbose) || Config.IsProductionEnvironment())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(isRequest ? "Request received" : "Response sent");
		stringBuilder.Append(" with Headers: ");
		string[] allKeys = headers.AllKeys;
		foreach (string text in allKeys)
		{
			if (!HeaderKeysValueToSkip.Contains(text))
			{
				string text2 = headers[text];
				text2 = ((text2 == null) ? string.Empty : text2.Substring(0, Math.Min(text2.Length, 256)));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[{0}='{1}'] ", new object[2] { text, text2 }));
			}
		}
		Log.TraceTag(5280906u, (LogCategory)385, loglevel, stringBuilder.ToString());
	}

	public static void RemoveSoftAuthPostDataCookieIfExists(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		Log.ShipAssertTag(5566800u, (LogCategory)385, HttpContext.Current.Items["RedirectForSoftAuth"] == null || !(bool)HttpContext.Current.Items["RedirectForSoftAuth"]);
		string text = context.Request.QueryString["sapcname"];
		if (!string.IsNullOrEmpty(text) && text.StartsWith("sapc", StringComparison.OrdinalIgnoreCase))
		{
			HttpCookie httpCookie = context.Request.Cookies[text];
			if (httpCookie == null || string.IsNullOrEmpty(httpCookie.Value))
			{
				Log.TraceTag(5566801u, (LogCategory)385, Log.Level.Info, "Client passed up a SoftAuthPostDataCookie parameter {0} but didn't send up that cookie.", text);
				return;
			}
			Log.TraceTag(5566802u, (LogCategory)385, Log.Level.Verbose, "Delete soft auth post data cookie {0}", text);
			HttpCookie httpCookie2 = new HttpCookie(text);
			httpCookie2.Expires = DateTime.Now.AddDays(-1.0);
			context.Response.Cookies.Add(httpCookie2);
		}
	}

	public static string ConvertUrlToPunycode(string url)
	{
		try
		{
			UriBuilder uriBuilder = new UriBuilder(url);
			IdnMapping idnMapping = new IdnMapping();
			uriBuilder.Host = idnMapping.GetAscii(uriBuilder.Host);
			url = uriBuilder.ToString();
		}
		catch (Exception ex)
		{
			Log.TraceTag(5580827u, (LogCategory)385, Log.Level.Warning, "Couldn't convert the hostname to punycode: {0}", ex);
		}
		return url;
	}

	public static Guid GetCorrelationIdFromRequest(HttpRequest request)
	{
		return GetCorrelationIdFromRequest(new HttpRequestWrapper(request));
	}

	public static string GetPageFromUrl(Uri uri)
	{
		string text = uri.Segments.Last();
		if (!string.IsNullOrEmpty(text))
		{
			return text.Trim();
		}
		return string.Empty;
	}

	public static Guid GetCorrelationIdFromRequest(HttpRequestBase request)
	{
		Guid result = Guid.Empty;
		string text = request.Headers["X-CorrelationId"] ?? string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			NameValueCollection contentForPostFormUrlEncodedOnly = GetContentForPostFormUrlEncodedOnly(request);
			if (contentForPostFormUrlEncodedOnly != null && contentForPostFormUrlEncodedOnly.Count > 0)
			{
				text = contentForPostFormUrlEncodedOnly["wdCorrelationId"];
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Substring(0, Math.Min(text.Length, 100));
			Log.TraceTag(6070737u, (LogCategory)385, Log.Level.Verbose, "Get correlation id [{0}] from request", text);
			if (!Guid.TryParse(text, out result))
			{
				result = Guid.Empty;
				Log.TraceTag(6070738u, (LogCategory)686, Log.Level.Warning, "Failed to parse correlation id [{0}] from request.", text);
			}
		}
		return result;
	}

	public static NameValueCollection GetContentForPostFormUrlEncodedOnly(HttpRequestBase request)
	{
		if (string.Equals(request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(request.ContentType) && request.ContentType.IndexOf("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase) != -1)
		{
			return request.Form;
		}
		return new NameValueCollection();
	}

	public static void SetConnectionSettings(Uri uri)
	{
		SetConnectionSettings(uri, null, null);
	}

	public static void SetConnectionSettings(Uri uri, int? leaseTimeout, int? maxIdleTime)
	{
		ServicePoint servicePoint = ServicePointManager.FindServicePoint(uri);
		servicePoint.ConnectionLeaseTimeout = (leaseTimeout.HasValue ? leaseTimeout.Value : Config.GetClusterSpecificValueWithFallback("ServicePointConnectionLeaseTimeout", 30000));
		servicePoint.MaxIdleTime = (maxIdleTime.HasValue ? maxIdleTime.Value : Config.GetClusterSpecificValueWithFallback("ServicePointMaxIdleTime", 30000));
		servicePoint.ConnectionLimit = Config.GetClusterSpecificValueWithFallback("ServicePointConnectionLimit", int.MaxValue);
		servicePoint.UseNagleAlgorithm = Config.GetClusterSpecificValueWithFallback("ServicePointUseNagleAlgorithm", defaultValue: true);
		servicePoint.Expect100Continue = Config.GetClusterSpecificValueWithFallback("ServicePointExpect100Continue", defaultValue: true);
	}

	public static int GetRandomNumber(int min, int max)
	{
		lock (Rnd)
		{
			return Rnd.Next(min, max);
		}
	}

	internal static void SetOrRemoveTestCookie(HttpContextBase context, string queryName, string cookieName, string valueToRemoveCookie, bool isSecure = true)
	{
		if (!context.Request.QueryString.AllKeys.Contains(queryName, StringComparer.OrdinalIgnoreCase))
		{
			return;
		}
		string text = context.Request.QueryString[queryName];
		HttpCookie httpCookie = context.Request.Cookies[cookieName];
		if (string.Equals(text, valueToRemoveCookie, StringComparison.OrdinalIgnoreCase))
		{
			if (httpCookie != null)
			{
				httpCookie.Expires = DateTime.Now.AddDays(-1.0);
				context.Response.Cookies.Add(httpCookie);
			}
			return;
		}
		if (httpCookie == null)
		{
			httpCookie = new HttpCookie(cookieName);
		}
		httpCookie.Value = text;
		httpCookie.Secure = isSecure;
		context.Response.Cookies.Add(httpCookie);
	}

	public static string GetTestQueryOrCookieValue(HttpRequestBase request, string queryName, string cookieName)
	{
		if (request.QueryString.AllKeys.Contains(queryName, StringComparer.OrdinalIgnoreCase))
		{
			if (request.QueryString[queryName] != null)
			{
				return request.QueryString[queryName];
			}
			return string.Empty;
		}
		HttpCookie httpCookie = request.Cookies[cookieName];
		if (httpCookie != null)
		{
			if (httpCookie.Value != null)
			{
				return httpCookie.Value;
			}
			return string.Empty;
		}
		return null;
	}

	public static bool OrgIdAuthForWebAppsPortalIsEnabled(HttpContextBase context)
	{
		bool flag = false;
		Log.ShipAssertTag(6607043u, (LogCategory)686, context.Request != null && context.Request.Url != null, "HttpRequest and Uri should not be null");
		string testQueryOrCookieValue = GetTestQueryOrCookieValue(context.Request, "enableorgid", "OrgIdNoSurpriseIsEnabled");
		if (testQueryOrCookieValue != null)
		{
			flag = string.Equals(testQueryOrCookieValue, "1");
			Log.TraceTag(6607044u, (LogCategory)686, Log.Level.Info, "OrgIdAuthForWebAppsPortalIsEnabled: from query or cookie [{0}]", flag);
			return flag;
		}
		flag = Config.GetValue("OrgIdNoSurpriseIsEnabled", defaultValue: false);
		Log.TraceTag(6607045u, (LogCategory)686, Log.Level.Verbose, "OrgIdAuthForWebAppsPortalIsEnabled: from config [{0}]", flag);
		return flag;
	}

	public static bool IsHostOnNotebooksButtonAllowList(string host)
	{
		if (!Config.TryGetValue<List<string>>("NotebooksButtonHostAllowList", out var value) || value.Count < 1)
		{
			return false;
		}
		foreach (string item in value)
		{
			if (item.Equals(host, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNotebookSearchAllowList(string host)
	{
		if (!Config.TryGetValue<List<string>>("NotebookSearchAllowList", out var value) || value.Count < 1)
		{
			return false;
		}
		foreach (string item in value)
		{
			if (item.Equals(host, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static string OneNoteGetAuthParamForHost(string host)
	{
		if (!Config.TryGetValue<Dictionary<string, string>>("OneNoteAuthParamForHostList", out var value) || value.Count < 1)
		{
			return string.Empty;
		}
		if (!value.TryGetValue(host, out var value2))
		{
			return string.Empty;
		}
		return value2;
	}

	public static bool IsValidCluster(string cluster)
	{
		return Config.GetValue("WacDatacenterUrlPrefixes", new List<string>()).Contains(cluster);
	}

	public static bool IsAppFrameRequest(HttpRequestBase request)
	{
		string pageFromUrl = GetPageFromUrl(request.Url);
		if (!string.IsNullOrEmpty(pageFromUrl))
		{
			return pageFromUrl.ToUpperInvariant().EndsWith(".ASPX");
		}
		return false;
	}

	public static bool IsValidAbsoluteUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		if (Uri.TryCreate(url, UriKind.Absolute, out var result) && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps))
		{
			return true;
		}
		Log.TraceTag(8942657u, (LogCategory)385, Log.Level.Verbose, "Url {0} is not valid full url", url);
		return false;
	}

	public static void AddDomainToCollectionIfPossible(string url, ICollection<string> collection)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return;
		}
		if (url.StartsWith("*."))
		{
			collection.Add(url);
			return;
		}
		if (!url.Contains("://"))
		{
			url = "https://" + url;
		}
		if (Uri.TryCreate(url, UriKind.Absolute, out var result))
		{
			collection.Add(result.DnsSafeHost);
		}
	}

	public static void AddDomainsToCollection(ICollection<string> urls, ICollection<string> collection)
	{
		if (urls == null)
		{
			return;
		}
		foreach (string url in urls)
		{
			AddDomainToCollectionIfPossible(url, collection);
		}
	}

	public static void AddDomainToCollectionIfPossible(ICollection<string> urls, ICollection<string> collection)
	{
		if (urls == null)
		{
			return;
		}
		foreach (string url in urls)
		{
			AddDomainToCollectionIfPossible(url, collection);
		}
	}

	public static string GetRequestDetailsLog(HttpRequest request, bool logUrl)
	{
		string urlDetailsLog = GetUrlDetailsLog(request?.Url, logUrl);
		string contentLengthLog = GetContentLengthLog(request?.Headers);
		string headersDetailsLog = GetHeadersDetailsLog(request?.Headers);
		string cookiesDetailsLog = GetCookiesDetailsLog(request);
		return $"Request: {{{urlDetailsLog} {contentLengthLog} {headersDetailsLog} {cookiesDetailsLog}}}";
	}

	public static string GetResponseDetailsLog(HttpResponse response)
	{
		string contentLengthLog = GetContentLengthLog(response?.Headers);
		string headersDetailsLog = GetHeadersDetailsLog(response?.Headers);
		return $"Response: {{{contentLengthLog} {headersDetailsLog}}}";
	}

	internal static string GetContentLengthLog(NameValueCollection headers)
	{
		int result = -2;
		result = (int.TryParse(headers?["Content-Length"], out result) ? result : (-1));
		return $"ContentLength [{result}]";
	}

	public static string GetHeadersDetailsLog(NameValueCollection headers)
	{
		string headerLengthLog = GetHeaderLengthLog(headers);
		string largeHeadersLog = GetLargeHeadersLog(headers);
		return $"{headerLengthLog} {largeHeadersLog}";
	}

	public static string GetHeaderLengthLog(NameValueCollection headers)
	{
		int num = headers?.ToString()?.Length ?? (-1);
		int num2 = 0;
		checked
		{
			if (headers != null)
			{
				for (int i = 0; i < headers.Count; i++)
				{
					string key = headers.GetKey(i);
					string[] values = headers.GetValues(i);
					if (key != null && values != null)
					{
						num2 += key.Length + 1;
						string[] array = values;
						foreach (string text in array)
						{
							num2 += text.Length;
						}
					}
				}
			}
			return $"HeadersLength [bySum:{num2} byToString:{num}]";
		}
	}

	public static string GetLargeHeadersLog(NameValueCollection headers)
	{
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			if (headers != null)
			{
				for (int i = 0; i < headers.Count; i++)
				{
					string key = headers.GetKey(i);
					string[] values = headers.GetValues(i);
					int num = 0;
					if (key == null || values == null)
					{
						continue;
					}
					num += key.Length;
					string[] array = values;
					foreach (string text in array)
					{
						if (text != null)
						{
							num += text.Length;
						}
					}
					if (num > 200)
					{
						stringBuilder.Append(key + ":" + num + " ");
					}
				}
			}
			string arg = ((!string.IsNullOrWhiteSpace(stringBuilder.ToString())) ? stringBuilder.ToString() : ((headers == null) ? "null" : "none"));
			return $"LargeHeaders [{arg}]";
		}
	}

	public static string GetCookiesDetailsLog(HttpRequest request)
	{
		string result = null;
		string text = request?.Headers["Cookie"];
		if (text != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			HttpCookieCollection cookies = request.Cookies;
			for (int i = 0; i < cookies.Count; i = checked(i + 1))
			{
				if (cookies[i] != null && cookies[i].Value != null && cookies[i].Value.Length > 200)
				{
					stringBuilder.Append(cookies[i].Name);
					stringBuilder.Append(":" + cookies[i].Value.Length + " ");
				}
			}
			string arg = (string.IsNullOrWhiteSpace(stringBuilder.ToString()) ? "none" : stringBuilder.ToString());
			result = $"CookiesSize [{text.Length}] LargeCookies [{arg}]";
		}
		return result;
	}

	public static string GetUrlDetailsLog(Uri uri, bool logUrl)
	{
		string obj = uri?.AbsoluteUri;
		string text = uri?.ToString();
		bool flag = Uri.IsWellFormedUriString(obj, UriKind.Absolute);
		int num = obj?.Length ?? (-1);
		string text2 = (logUrl ? ("Url [" + text + "] ") : "");
		if (Config.GetValue("RedactionOfTargetUrlAndClientIpOnArrEnabled", defaultValue: false))
		{
			Tuple<string, string> filePathAndDomainForLogging = GetFilePathAndDomainForLogging(uri);
			string item = filePathAndDomainForLogging.Item1;
			string item2 = filePathAndDomainForLogging.Item2;
			return $"{text2}UriValid [{flag}] UriLen [{num}] FilePath [{item}] Domain [{item2}]";
		}
		return $"{text2}UriValid [{flag}] UriLen [{num}] FilePath [{uri?.AbsolutePath}]";
	}

	public static Tuple<string, string> GetFilePathAndDomainForLogging(Uri uri)
	{
		if (uri == null)
		{
			return new Tuple<string, string>(string.Empty, string.Empty);
		}
		string item = uri.AbsolutePath;
		string[] segments = uri.Segments;
		if (segments.Length >= 2)
		{
			string item2 = segments[1].ToUpperInvariant().Replace("/", "");
			if (!ArrServerFarmAliasList.Contains(item2))
			{
				item = "UWITHDRAWN";
			}
		}
		string item3 = ((uri == null) ? "" : uri.Host);
		return Tuple.Create(item, item3);
	}

	public static bool GetConsentCookieStatusFromHttpContext(HttpContext context)
	{
		bool.TryParse(Convert.ToString(context.Items["CookieConsentRequired"]), out var result);
		return result;
	}

	public static IReadOnlyList<string> GetCookieConsentStylesheetsFromHttpContext(HttpContext context)
	{
		return context.Items["CookieConsentStylesheet"] as IReadOnlyList<string>;
	}

	public static string GetCookieConsentMarkupFromHttpContext(HttpContext context)
	{
		return context.Items["CookieConsentMarkup"] as string;
	}

	public static IReadOnlyList<string> GetCookieConsentJavascriptsFromHttpContext(HttpContext context)
	{
		return context.Items["CookieConsentJavascript"] as IReadOnlyList<string>;
	}

	private static IList<string> GetDomainsFromUrlList(IReadOnlyList<string> urls)
	{
		IList<string> list = new List<string>();
		try
		{
			if (urls != null)
			{
				foreach (string url in urls)
				{
					list.Add(new Uri(url).GetLeftPart(UriPartial.Authority));
				}
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(25204611u, (LogCategory)901, Log.Level.Error, "Failed to extract domain from Url: {0}", ex.Message);
			if (list.Count == 0)
			{
				list.Add("https://uhf.microsoft.com");
			}
		}
		return list;
	}

	public static IList<string> GetCookieConsentStylesheetsDomainsFromHttpContext(HttpContext context)
	{
		return GetDomainsFromUrlList(context.Items["CookieConsentStylesheet"] as IReadOnlyList<string>);
	}

	public static IList<string> GetCookieConsentJavascriptsDomainsFromHttpContext(HttpContext context)
	{
		return GetDomainsFromUrlList(context.Items["CookieConsentJavascript"] as IReadOnlyList<string>);
	}

	public static void WriteCookieToValidateCookieCompliance(string cookieName)
	{
		if (CookieComplianceBrsSettings.Instance.VerificationCookiesIsEnabled || CookieComplianceBrsSettings.Instance.VerificationCookiesWithLongExpirationIsEnabled)
		{
			string value = Guid.NewGuid().ToString().Replace("-", string.Empty)
				.Substring(0, 8);
			HttpCookie httpCookie = new HttpCookie(cookieName, value);
			if (CookieComplianceBrsSettings.Instance.VerificationCookiesWithLongExpirationIsEnabled)
			{
				httpCookie.Expires = DateTime.UtcNow.AddDays(391.0);
			}
			HttpContext.Current.Response.AppendCookie(httpCookie);
		}
	}

	public static string PersistQueryStringParams(string url, HttpRequest request)
	{
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		string[] array = new string[2] { "wdLOR", "hh" };
		foreach (string text in array)
		{
			string text2 = request.QueryString[text];
			if (!string.IsNullOrEmpty(text2))
			{
				if (string.Equals(text, "wdLOR", StringComparison.InvariantCultureIgnoreCase))
				{
					text2 = ValidateAndLogRichClientCorrelationId(text2);
				}
				url = OsiHttpUtility.AppendOrReplaceQueryParameter(url, text, text2);
			}
		}
		return url;
	}

	public static string ValidateAndLogRichClientCorrelationId(string richClientCorrelationId)
	{
		if (ValidateRichClientCorrelationId(richClientCorrelationId))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["LorValue"] = richClientCorrelationId;
			Log.TraceTag(37029636u, (LogCategory)385, Log.Level.Info, DataMiningLoggingUtils.FormatValuesWithoutFriendlyText(dictionary));
			return richClientCorrelationId;
		}
		return "";
	}

	private static bool ValidateRichClientCorrelationId(string wdLORValue)
	{
		bool num = wdLORValue.Length == 37;
		bool flag = false;
		bool flag2 = false;
		if (num)
		{
			string text = wdLORValue.Substring(0, 1);
			flag = text.Equals("c") || text.Equals("t");
			flag2 = Guid.TryParse(wdLORValue.Substring(1, checked(wdLORValue.Length - 1)), out var _);
		}
		if (!num || !flag || !flag2)
		{
			string text2 = "checkLength: " + wdLORValue.Length + "; checkPrefix: " + flag.ToString() + "; checkGuid:" + flag2.ToString();
			Log.TraceTag(37029637u, (LogCategory)385, Log.Level.Warning, "wdLOR value is not valid. {0}", text2);
			return false;
		}
		return true;
	}
}
