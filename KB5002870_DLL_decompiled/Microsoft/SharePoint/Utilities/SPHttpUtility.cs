using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPHttpUtility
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

	private const char Base64PadCharacter = '=';

	private const string DoubleBase64PadCharacter = "==";

	private const char Base64Character62 = '+';

	private const char Base64Character63 = '/';

	private const char Base64UrlCharacter62 = '-';

	private const char Base64UrlCharacter63 = '_';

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

	private static Guid s_guidSupportFileHash = new Guid("{1917A6FD-3172-4647-BA39-51A9E37B5076}");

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

	internal static readonly ushort[] XMLCharMap = new ushort[64]
	{
		3, 3, 3, 3, 3, 3, 3, 3, 3, 0,
		0, 3, 3, 0, 3, 3, 3, 3, 3, 3,
		3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
		3, 3, 0, 0, 1, 0, 0, 0, 2, 3,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		4, 0, 5, 0
	};

	internal static readonly ushort[] XML1_0ValidCharMap = new ushort[32]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 1,
		1, 0, 0, 1, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0
	};

	internal static readonly ushort[] XMLCharMapAttrValue = new ushort[64]
	{
		3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
		3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
		3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
		3, 3, 0, 0, 1, 0, 0, 0, 2, 3,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		4, 0, 5, 0
	};

	private static readonly string[] DoubleScriptEncodedChars = new string[14]
	{
		"", "\\\\n", "\\\\r", "\\\\u0022", "\\\\u0025", "\\\\u0026", "\\\\u0027", "\\\\u0028", "\\\\u0029", "\\\\u002b",
		"\\\\u002f", "\\\\u003c", "\\\\u003e", "\\\\\\\\"
	};

	protected SPHttpUtility()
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

	private static TextWriter GetPageWriter(Page page)
	{
		TextWriter textWriter = null;
		if (page is DeltaPage deltaPage)
		{
			if (deltaPage.RenderDelta)
			{
				return deltaPage.Output;
			}
			return page.Response.Output;
		}
		return page.Response.Output;
	}

	public static void WriteHtmlEncode(string valueToEncode, Page page)
	{
		HtmlEncode(valueToEncode, GetPageWriter(page));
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

	public static void WriteEcmaScriptStringLiteralEncode(string scriptLiteralToEncode, Page page)
	{
		EcmaScriptStringLiteralEncode(scriptLiteralToEncode, GetPageWriter(page));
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

	public static void WriteHtmlEncodeAllowSimpleTextFormatting(string valueToEncode, Page page)
	{
		HtmlEncodeAllowSimpleTextFormatting(valueToEncode, GetPageWriter(page));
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
		if (urlAttributeToEncode != null && urlAttributeToEncode.Length != 0 && output != null && SPUrlUtility.IsProtocolAllowed(urlAttributeToEncode))
		{
			HtmlEncode(urlAttributeToEncode, output);
		}
	}

	public static void WriteHtmlUrlAttributeEncode(string attributeToEncode, Page page)
	{
		HtmlUrlAttributeEncode(attributeToEncode, GetPageWriter(page));
	}

	public static string HtmlUrlAttributeEncode(string urlAttributeToEncode)
	{
		if (urlAttributeToEncode == null || urlAttributeToEncode.Length == 0)
		{
			return urlAttributeToEncode;
		}
		if (!SPUrlUtility.IsProtocolAllowed(urlAttributeToEncode))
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

	public static void WriteUrlKeyValueEncode(string keyToEncode, string valueToEncode, Page page)
	{
		UrlKeyValueEncode(keyToEncode, valueToEncode, GetPageWriter(page));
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

	public static void WriteUrlKeyValueEncode(string keyOrValueToEncode, Page page)
	{
		UrlKeyValueEncode(keyOrValueToEncode, GetPageWriter(page));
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

	public static void WriteUrlPathEncode(string argumentToEncode, bool allowHashParameter, Page page)
	{
		UrlPathEncode(argumentToEncode, allowHashParameter, GetPageWriter(page));
	}

	private static void CheckPoundchar(string urlToEncode)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)25070) && !string.IsNullOrEmpty(urlToEncode) && (urlToEncode.IndexOf('#') >= 0 || urlToEncode.IndexOf("%25") >= 0 || urlToEncode.IndexOf("%23") >= 0))
		{
			ULS.SendTraceTag(19989467u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Path contains inspectable characters [Path:{0}][CallStack:{1}]", urlToEncode, Environment.StackTrace);
		}
	}

	public static string UrlPathEncodeEx(SPResourcePath path)
	{
		return UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(path), allowHashParameter: false);
	}

	public static string UrlPathEncodeEx(string urlToEncode, bool allowHashParameter)
	{
		if (!SPKillSwitch.IsActivated(s_guidSupportFileHash, "08/15/2016", "Support filehas by turning off allow hash Parameters."))
		{
			CheckPoundchar(urlToEncode);
			return UrlPathEncode(urlToEncode, allowHashParameter: false);
		}
		return UrlPathEncode(urlToEncode, allowHashParameter);
	}

	public static string UrlPathEncodeEx(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters)
	{
		if (!SPKillSwitch.IsActivated(s_guidSupportFileHash, "08/15/2016", "Support filehas by turning off allow hash Parameters."))
		{
			CheckPoundchar(urlToEncode);
			return UrlPathEncode(urlToEncode, allowHashParameter: false, encodeUnicodeCharacters);
		}
		return UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters);
	}

	public static void UrlPathEncodeEx(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, TextWriter output)
	{
		if (!SPKillSwitch.IsActivated(s_guidSupportFileHash, "08/15/2016", "Support filehas by turning off allow hash Parameters."))
		{
			CheckPoundchar(urlToEncode);
			UrlPathEncode(urlToEncode, allowHashParameter: false, encodeUnicodeCharacters, output);
		}
		else
		{
			UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, output);
		}
	}

	public static void UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, TextWriter output)
	{
		bool invalidUnicode = false;
		UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, output, ref invalidUnicode, rfcCompliant: false);
	}

	public static void WriteUrlPathEncode(string argumentToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, Page page)
	{
		UrlPathEncode(argumentToEncode, allowHashParameter, encodeUnicodeCharacters, GetPageWriter(page));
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

	public static void WriteNoEncode(object valueToEncode, Page page)
	{
		NoEncode(valueToEncode, GetPageWriter(page));
	}

	public static string UrlEncodeFilenameForHttpHeader(string fileName)
	{
		string text = UrlEncodeForFilename(Path.GetExtension(fileName), 128, encodeForHttpHeader: true);
		string text2 = string.Empty;
		if (text.Length < 128)
		{
			text2 = UrlEncodeForFilename(Path.GetFileNameWithoutExtension(fileName), 128 - text.Length, encodeForHttpHeader: true);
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

	public static string HtmlEncode(int valueToEncode)
	{
		return valueToEncode.ToString(CultureInfo.InvariantCulture);
	}

	public static string HtmlEncode(Guid valueToEncode)
	{
		return valueToEncode.ToString("B").ToUpper(CultureInfo.InvariantCulture);
	}

	internal static void EcmaScriptStringLiteralDoubleEncode(string scriptLiteralToEncode, TextWriter output)
	{
		if (string.IsNullOrEmpty(scriptLiteralToEncode))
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
				output.Write("\\\\u");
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
				output.Write(DoubleScriptEncodedChars[num5]);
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

	public static string AddQuote(string value)
	{
		return '"' + value + '"';
	}

	public static void AddQuote(string value, TextWriter output)
	{
		if (output != null)
		{
			output.Write('"');
			output.Write(value);
			output.Write('"');
		}
	}

	public static void WriteAddQuote(string value, Page page)
	{
		AddQuote(value, GetPageWriter(page));
	}

	public static string AddQuote(string value, char quoteCharacter)
	{
		return quoteCharacter + value + quoteCharacter;
	}

	public static void AddQuote(string value, char quoteCharacter, TextWriter output)
	{
		if (output != null)
		{
			output.Write(quoteCharacter);
			output.Write(value);
			output.Write(quoteCharacter);
		}
	}

	public static void WriteAddQuote(string value, char quoteCharacter, Page page)
	{
		AddQuote(value, quoteCharacter, GetPageWriter(page));
	}

	internal static string AddQuoteAndEscape(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		value = value.Replace('"', '"');
		return AddQuote(value);
	}

	public static string ConvertSimpleHtmlToText(string html, int maxLength)
	{
		return HtmlDecodeCore(html, maxLength, null);
	}

	internal static string HtmlDecodeCore(string html, int maxLength, IList<string> tagsToRetain)
	{
		if (string.IsNullOrEmpty(html))
		{
			return html;
		}
		if (maxLength == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int currentPosition = 0;
		int num = 0;
		while (true)
		{
			if (currentPosition < html.Length && (maxLength < 0 || stringBuilder.Length < maxLength))
			{
				char c = html[currentPosition];
				if (c == '&' || c == '<')
				{
					int num2 = currentPosition - num;
					bool flag = false;
					if (maxLength > -1 && stringBuilder.Length + num2 >= maxLength)
					{
						flag = true;
						num2 = maxLength - stringBuilder.Length;
					}
					if (num2 > 0)
					{
						stringBuilder.Append(html.Substring(num, num2));
					}
					if (flag)
					{
						break;
					}
				}
				switch (c)
				{
				case '&':
					stringBuilder.Append(ProceedToEndOfHtmlString(html, ref currentPosition));
					num = currentPosition;
					break;
				case '<':
					stringBuilder.Append(ProceedToEndOfTag(html, tagsToRetain, ref currentPosition));
					num = currentPosition;
					break;
				default:
					currentPosition++;
					break;
				}
				continue;
			}
			if (maxLength < 0 || maxLength - stringBuilder.Length >= html.Length - num)
			{
				stringBuilder.Append(html.Substring(num));
				break;
			}
			int num3 = maxLength - stringBuilder.Length;
			if (num3 > 0)
			{
				stringBuilder.Append(html.Substring(num, num3));
			}
			break;
		}
		return stringBuilder.ToString();
	}

	internal static string ProceedToEndOfHtmlString(string html, ref int currentPosition)
	{
		char c = html[currentPosition];
		int num = currentPosition;
		while (c != ';' && num < html.Length - 1)
		{
			c = html[++num];
		}
		string text = string.Empty;
		string text2 = html.Substring(currentPosition, num - currentPosition + 1);
		if (text2.StartsWith("&#", StringComparison.Ordinal) && text2.EndsWith(";", StringComparison.Ordinal))
		{
			if (TryParseNumericEntity(text2, out var codePoint))
			{
				try
				{
					text = char.ConvertFromUtf32(codePoint);
				}
				catch (ArgumentOutOfRangeException)
				{
					text = string.Empty;
				}
				if (!string.IsNullOrEmpty(text))
				{
					UnicodeCategory unicodeCategory = UnicodeCategoryLookup.GetUnicodeCategory(codePoint);
					if (!UnicodeCategoryLookup.IsAllowedCategory(unicodeCategory))
					{
						text = string.Empty;
					}
				}
			}
		}
		else
		{
			text = DecodeNamedHtmlEntity(text2);
		}
		currentPosition = num + 1;
		return text;
	}

	private static string DecodeNamedHtmlEntity(string entityText)
	{
		return entityText switch
		{
			"&quot;" => "\"", 
			"&amp;" => "&", 
			"&#39;" => "'", 
			"&lt;" => "<", 
			"&gt;" => ">", 
			"&#160;" => " ", 
			_ => string.Empty, 
		};
	}

	private static bool TryParseNumericEntity(string entityText, out int codePoint)
	{
		codePoint = -1;
		if (string.IsNullOrEmpty(entityText))
		{
			return false;
		}
		string text = entityText.Substring(2, entityText.Length - 3);
		if (text.Length == 0)
		{
			return false;
		}
		if (text[0] == 'x' || text[0] == 'X')
		{
			return int.TryParse(text.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out codePoint);
		}
		return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out codePoint);
	}

	internal static string ProceedToEndOfTag(string html, IList<string> tagsToRetain, ref int currentPosition)
	{
		char c = html[currentPosition];
		int num = currentPosition;
		while (c != '>' && num < html.Length - 1)
		{
			c = html[++num];
		}
		string text = html.Substring(currentPosition, num - currentPosition + 1);
		bool flag = text.EndsWith("/>", StringComparison.Ordinal);
		int num2 = text.IndexOf(' ');
		if (num2 == -1)
		{
			num2 = text.IndexOf('>');
		}
		string text2 = text.Substring(1, num2 - 1);
		string targetCloseTag = "</" + text2 + ">";
		string text3 = string.Empty;
		if (text == HTMLData[7])
		{
			text3 = "\n";
		}
		if (string.IsNullOrEmpty(text3) && tagsToRetain != null && tagsToRetain.Contains(text2))
		{
			if (flag)
			{
				text3 = text;
				currentPosition = num + 1;
			}
			else
			{
				int num3 = num + 1;
				ProceedToEndOfCloseTag(targetCloseTag, html, ref currentPosition);
				text3 = text + html.Substring(num3, currentPosition - num3);
			}
		}
		else if (!flag && (text == "<style>" || text.Contains("display:none")))
		{
			ProceedToEndOfCloseTag(targetCloseTag, html, ref currentPosition);
		}
		else
		{
			currentPosition = num + 1;
		}
		return text3;
	}

	private static void ProceedToEndOfCloseTag(string targetCloseTag, string html, ref int currentPosition)
	{
		int length = targetCloseTag.Length;
		while (currentPosition < html.Length - 1)
		{
			if (html[++currentPosition] == '<' && currentPosition + length < html.Length && targetCloseTag.Equals(html.Substring(currentPosition, length)))
			{
				currentPosition += targetCloseTag.Length;
				break;
			}
		}
	}

	internal static string XmlNameEncode(string valueToEncode)
	{
		if (valueToEncode == null || valueToEncode.Length == 0)
		{
			return valueToEncode;
		}
		int length = valueToEncode.Length;
		StringBuilder stringBuilder = new StringBuilder(length);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < length; i++)
		{
			char c = valueToEncode[i];
			if (!char.IsLetter(c) && c != '-' && c != '_' && !char.IsDigit(c) && c != '.')
			{
				if (num2 > 0)
				{
					stringBuilder.Append(valueToEncode.Substring(num, num2));
					num2 = 0;
				}
				num = i + 1;
				stringBuilder.AppendFormat("_x{0:X4}_", (int)c);
			}
			else
			{
				num2++;
			}
		}
		if (num < length)
		{
			stringBuilder.Append(valueToEncode.Substring(num));
		}
		return stringBuilder.ToString();
	}

	internal static string XmlValueEncode(string valueToEncode)
	{
		if (valueToEncode == null || valueToEncode.Length == 0)
		{
			return valueToEncode;
		}
		int length = valueToEncode.Length;
		StringBuilder stringBuilder = new StringBuilder(length);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < length; i++)
		{
			int num3 = valueToEncode[i];
			short num4 = (short)((num3 < 63) ? ((short)XMLCharMap[num3]) : (((num3 < 32 || num3 >= 55295) && (num3 < 57344 || num3 >= 65533) && (num3 < 65536 || num3 >= 1114111)) ? ((num3 < 55296 || num3 > 56319) ? 3 : (-1)) : 0));
			if (num4 != 0)
			{
				if (num2 > 0)
				{
					stringBuilder.Append(valueToEncode.Substring(num, num2));
					num2 = 0;
				}
				switch (num4)
				{
				case -1:
					if (length > i)
					{
						int num5 = valueToEncode[i + 1];
						if (num5 >= 56320 && num5 <= 57343)
						{
							num3 = (num3 - 55296) * 1024 + (num5 - 56320) + 65536;
							i++;
						}
					}
					stringBuilder.Append("&#");
					stringBuilder.Append(num3.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(";");
					break;
				case 3:
					stringBuilder.Append("&#");
					stringBuilder.Append(num3.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(";");
					break;
				default:
					stringBuilder.Append(HTMLData[num4]);
					break;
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
			stringBuilder.Append(valueToEncode.Substring(num));
		}
		return stringBuilder.ToString();
	}

	internal static string XhtmlScriptBlock(string script)
	{
		return "<script type=\"text/javascript\">\n// <![CDATA[\n" + script + "\n// ]]>\n</script>";
	}

	internal static string XhtmlScriptBlock(string beginScriptTag, string script, string endScriptTag)
	{
		return beginScriptTag + "\n// <![CDATA[\n" + script + "\n// ]]>\n" + endScriptTag;
	}

	internal static string Base64UrlEncode(string value)
	{
		return Base64UrlEncode(Encoding.UTF8.GetBytes(value));
	}

	internal static string Base64UrlEncode(byte[] value)
	{
		string text = Convert.ToBase64String(value);
		text = text.Split('=')[0];
		text = text.Replace('+', '-');
		return text.Replace('/', '_');
	}

	internal static byte[] FromBase64UrlEncodeString(string value)
	{
		string text = value;
		text = text.Replace('-', '+');
		text = text.Replace('_', '/');
		switch (text.Length % 4)
		{
		case 2:
			text += "==";
			break;
		case 3:
			text += '=';
			break;
		default:
			throw SPUtility.GetStandardArgumentException("value");
		case 0:
			break;
		}
		return Convert.FromBase64String(text);
	}

	internal static string Base64UrlDecode(string value)
	{
		return Encoding.UTF8.GetString(FromBase64UrlEncodeString(value));
	}
}
