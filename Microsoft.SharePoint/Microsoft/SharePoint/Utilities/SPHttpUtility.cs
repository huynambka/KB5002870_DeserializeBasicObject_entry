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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FA9 RID: 8105
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPHttpUtility
	{
		// Token: 0x06013FBD RID: 81853 RVA: 0x007BB641 File Offset: 0x007B9841
		protected SPHttpUtility()
		{
		}

		// Token: 0x06013FBE RID: 81854 RVA: 0x007BB64C File Offset: 0x007B984C
		public static string HtmlEncode(string valueToEncode)
		{
			if (valueToEncode == null || valueToEncode.Length == 0)
			{
				return valueToEncode;
			}
			StringBuilder stringBuilder = new StringBuilder(255);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			SPHttpUtility.HtmlEncode(valueToEncode, htmlTextWriter);
			return stringBuilder.ToString();
		}

		// Token: 0x06013FBF RID: 81855 RVA: 0x007BB690 File Offset: 0x007B9890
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
				int num3 = (int)valueToEncode[i];
				int num4;
				if (num3 < 63)
				{
					num4 = (int)SPHttpUtility.HTMLCharMap1[num3];
				}
				else
				{
					num4 = 0;
				}
				if (num4 != 0)
				{
					if (num2 > 0)
					{
						output.Write(valueToEncode.Substring(num, num2));
						num2 = 0;
					}
					num = i + 1;
					output.Write(SPHttpUtility.HTMLData[num4]);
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

		// Token: 0x06013FC0 RID: 81856 RVA: 0x007BB724 File Offset: 0x007B9924
		private static TextWriter GetPageWriter(Page page)
		{
			DeltaPage deltaPage = page as DeltaPage;
			TextWriter textWriter;
			if (deltaPage != null)
			{
				if (deltaPage.RenderDelta)
				{
					textWriter = deltaPage.Output;
				}
				else
				{
					textWriter = page.Response.Output;
				}
			}
			else
			{
				textWriter = page.Response.Output;
			}
			return textWriter;
		}

		// Token: 0x06013FC1 RID: 81857 RVA: 0x007BB769 File Offset: 0x007B9969
		public static void WriteHtmlEncode(string valueToEncode, Page page)
		{
			SPHttpUtility.HtmlEncode(valueToEncode, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FC2 RID: 81858 RVA: 0x007BB778 File Offset: 0x007B9978
		public static string EcmaScriptStringLiteralEncode(string scriptLiteralToEncode)
		{
			if (scriptLiteralToEncode == null || scriptLiteralToEncode.Length == 0)
			{
				return scriptLiteralToEncode;
			}
			StringBuilder stringBuilder = new StringBuilder(255);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode, htmlTextWriter);
			return stringBuilder.ToString();
		}

		// Token: 0x06013FC3 RID: 81859 RVA: 0x007BB7BC File Offset: 0x007B99BC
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
				int num3 = (int)scriptLiteralToEncode[i];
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
					num4 = num3 & 255;
					if (num4 < 16)
					{
						output.Write('0');
						output.Write(num4.ToString("X", CultureInfo.InvariantCulture));
					}
					else
					{
						output.Write(num4.ToString("X", CultureInfo.InvariantCulture));
					}
				}
				else
				{
					ushort num5;
					if (num3 < 95)
					{
						num5 = SPHttpUtility.ScriptCharMap[num3];
					}
					else
					{
						num5 = 0;
					}
					if (num5 > 0)
					{
						if (num2 > 0)
						{
							output.Write(scriptLiteralToEncode.Substring(num, num2));
							num2 = 0;
						}
						num = i + 1;
						output.Write(SPHttpUtility.ScriptEncodedChars[(int)num5]);
					}
					else
					{
						num2++;
					}
				}
			}
			if (num < length)
			{
				output.Write(scriptLiteralToEncode.Substring(num));
			}
		}

		// Token: 0x06013FC4 RID: 81860 RVA: 0x007BB920 File Offset: 0x007B9B20
		public static void WriteEcmaScriptStringLiteralEncode(string scriptLiteralToEncode, Page page)
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FC5 RID: 81861 RVA: 0x007BB92E File Offset: 0x007B9B2E
		public static string HtmlDecode(string valueToDecode)
		{
			return SPHttpUtility.HtmlDecode(valueToDecode, false);
		}

		// Token: 0x06013FC6 RID: 81862 RVA: 0x007BB937 File Offset: 0x007B9B37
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

		// Token: 0x06013FC7 RID: 81863 RVA: 0x007BB970 File Offset: 0x007B9B70
		public static string HtmlEncodeAllowSimpleTextFormatting(string valueToEncode)
		{
			return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(valueToEncode, true);
		}

		// Token: 0x06013FC8 RID: 81864 RVA: 0x007BB97C File Offset: 0x007B9B7C
		internal static string HtmlEncodeAllowSimpleTextFormatting(string valueToEncode, bool allowHtmlTags)
		{
			if (valueToEncode == null || valueToEncode.Length == 0)
			{
				return valueToEncode;
			}
			StringBuilder stringBuilder = new StringBuilder(255);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(valueToEncode, htmlTextWriter, allowHtmlTags);
			return stringBuilder.ToString();
		}

		// Token: 0x06013FC9 RID: 81865 RVA: 0x007BB9C0 File Offset: 0x007B9BC0
		public static void HtmlEncodeAllowSimpleTextFormatting(string valueToEncode, TextWriter output)
		{
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(valueToEncode, output, true);
		}

		// Token: 0x06013FCA RID: 81866 RVA: 0x007BB9CA File Offset: 0x007B9BCA
		public static void WriteHtmlEncodeAllowSimpleTextFormatting(string valueToEncode, Page page)
		{
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(valueToEncode, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FCB RID: 81867 RVA: 0x007BB9D8 File Offset: 0x007B9BD8
		internal static void HtmlEncodeAllowSimpleTextFormatting(string valueToEncode, TextWriter output, bool allowHtmlTags)
		{
			if (valueToEncode == null || valueToEncode.Length == 0 || output == null)
			{
				return;
			}
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int i = 0;
			int length = valueToEncode.Length;
			while (i < length)
			{
				int num3 = (int)valueToEncode[i];
				int num4;
				if (num3 < 63)
				{
					num4 = (int)SPHttpUtility.HTMLCharMap2[num3];
				}
				else
				{
					num4 = 0;
				}
				if (num4 != 0)
				{
					if (num2 > 0)
					{
						output.Write(valueToEncode.Substring(num, num2));
						num2 = 0;
					}
					num = i + 1;
					if (num4 == 8)
					{
						char charAt = SPHttpUtility.GetCharAt(ref valueToEncode, i + 1);
						if (charAt == ' ' || flag)
						{
							output.Write(SPHttpUtility.HTMLData[num4]);
						}
						else
						{
							output.Write(' ');
						}
					}
					else
					{
						if (num4 == 2 && allowHtmlTags)
						{
							if (i + 5 < length && valueToEncode[i + 1] == 'n' && valueToEncode[i + 2] == 'b' && valueToEncode[i + 3] == 's' && valueToEncode[i + 4] == 'p' && valueToEncode[i + 5] == ';')
							{
								output.Write(SPHttpUtility.HTMLData[8]);
								i += 6;
								num += 5;
								continue;
							}
							if (i + 5 < length && valueToEncode[i + 1] == '#' && valueToEncode[i + 2] == '1' && valueToEncode[i + 3] == '6' && valueToEncode[i + 4] == '0' && valueToEncode[i + 5] == ';')
							{
								output.Write(SPHttpUtility.HTMLData[8]);
								i += 6;
								num += 5;
								continue;
							}
						}
						else if (num4 == 4 && allowHtmlTags)
						{
							char charAt2 = SPHttpUtility.GetCharAt(ref valueToEncode, i + 1);
							if ('b' == charAt2 || 'B' == charAt2)
							{
								char c = SPHttpUtility.GetCharAt(ref valueToEncode, i + 2);
								if ('>' == c)
								{
									output.Write(SPHttpUtility.HTMLData[9]);
									i += 3;
									num += 2;
									continue;
								}
								if ('r' == c || 'R' == c)
								{
									char c2 = SPHttpUtility.GetCharAt(ref valueToEncode, i + 3);
									if ('>' == c2)
									{
										output.Write(SPHttpUtility.HTMLData[7]);
										i += 4;
										num += 3;
										continue;
									}
									if ('/' == c2)
									{
										char charAt3 = SPHttpUtility.GetCharAt(ref valueToEncode, i + 4);
										if (charAt3 == '>')
										{
											output.Write(SPHttpUtility.HTMLData[7]);
											i += 5;
											num += 4;
											continue;
										}
									}
									if (' ' == c2)
									{
										char charAt4 = SPHttpUtility.GetCharAt(ref valueToEncode, i + 4);
										char charAt5 = SPHttpUtility.GetCharAt(ref valueToEncode, i + 5);
										if (charAt4 == '/' && charAt5 == '>')
										{
											output.Write(SPHttpUtility.HTMLData[7]);
											i += 6;
											num += 5;
											continue;
										}
									}
								}
							}
							else if ('i' == charAt2 || 'I' == charAt2)
							{
								char c = SPHttpUtility.GetCharAt(ref valueToEncode, i + 2);
								if ('>' == c)
								{
									output.Write(SPHttpUtility.HTMLData[10]);
									i += 3;
									num += 2;
									continue;
								}
							}
							else if ('u' == charAt2 || 'U' == charAt2)
							{
								char c = SPHttpUtility.GetCharAt(ref valueToEncode, i + 2);
								if ('>' == c)
								{
									output.Write(SPHttpUtility.HTMLData[11]);
									i += 3;
									num += 2;
									continue;
								}
							}
							else if ('w' == charAt2 || 'W' == charAt2)
							{
								char c = SPHttpUtility.GetCharAt(ref valueToEncode, i + 4);
								if ('>' == c)
								{
									output.Write(SPHttpUtility.HTMLData[15]);
									i += 5;
									num += 4;
									continue;
								}
							}
							else if ('/' == charAt2)
							{
								char c2 = SPHttpUtility.GetCharAt(ref valueToEncode, i + 3);
								if ('>' == c2)
								{
									char c = SPHttpUtility.GetCharAt(ref valueToEncode, i + 2);
									if ('b' == c || 'B' == c)
									{
										output.Write(SPHttpUtility.HTMLData[12]);
										i += 4;
										num += 3;
										continue;
									}
									if ('i' == c || 'I' == c)
									{
										output.Write(SPHttpUtility.HTMLData[13]);
										i += 4;
										num += 3;
										continue;
									}
									if ('u' == c || 'U' == c)
									{
										output.Write(SPHttpUtility.HTMLData[14]);
										i += 4;
										num += 3;
										continue;
									}
								}
							}
						}
						else
						{
							flag = num4 == 7;
						}
						output.Write(SPHttpUtility.HTMLData[num4]);
					}
				}
				else
				{
					flag = false;
					num2++;
				}
				i++;
			}
			if (num < length)
			{
				output.Write(valueToEncode.Substring(num));
			}
		}

		// Token: 0x06013FCC RID: 81868 RVA: 0x007BBDFD File Offset: 0x007B9FFD
		public static void HtmlUrlAttributeEncode(string urlAttributeToEncode, TextWriter output)
		{
			if (urlAttributeToEncode == null || urlAttributeToEncode.Length == 0 || output == null)
			{
				return;
			}
			if (!SPUrlUtility.IsProtocolAllowed(urlAttributeToEncode))
			{
				return;
			}
			SPHttpUtility.HtmlEncode(urlAttributeToEncode, output);
		}

		// Token: 0x06013FCD RID: 81869 RVA: 0x007BBE1E File Offset: 0x007BA01E
		public static void WriteHtmlUrlAttributeEncode(string attributeToEncode, Page page)
		{
			SPHttpUtility.HtmlUrlAttributeEncode(attributeToEncode, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FCE RID: 81870 RVA: 0x007BBE2C File Offset: 0x007BA02C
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
			return SPHttpUtility.HtmlEncode(urlAttributeToEncode);
		}

		// Token: 0x06013FCF RID: 81871 RVA: 0x007BBE50 File Offset: 0x007BA050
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
			return SPHttpUtility.UrlDecodeHelper(urlToDecode, num, false);
		}

		// Token: 0x06013FD0 RID: 81872 RVA: 0x007BBE9B File Offset: 0x007BA09B
		public static string UrlKeyValueEncode(string keyToEncode, string valueToEncode)
		{
			return SPHttpUtility.UrlKeyValueEncode(keyToEncode) + "=" + SPHttpUtility.UrlKeyValueEncode(valueToEncode);
		}

		// Token: 0x06013FD1 RID: 81873 RVA: 0x007BBEB3 File Offset: 0x007BA0B3
		public static void UrlKeyValueEncode(string keyToEncode, string valueToEncode, TextWriter output)
		{
			SPHttpUtility.UrlKeyValueEncode(keyToEncode, output);
			output.Write("=");
			SPHttpUtility.UrlKeyValueEncode(valueToEncode, output);
		}

		// Token: 0x06013FD2 RID: 81874 RVA: 0x007BBECE File Offset: 0x007BA0CE
		public static void WriteUrlKeyValueEncode(string keyToEncode, string valueToEncode, Page page)
		{
			SPHttpUtility.UrlKeyValueEncode(keyToEncode, valueToEncode, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FD3 RID: 81875 RVA: 0x007BBEE0 File Offset: 0x007BA0E0
		public static string UrlKeyValueEncode(string keyOrValueToEncode)
		{
			if (keyOrValueToEncode == null || keyOrValueToEncode.Length == 0)
			{
				return keyOrValueToEncode;
			}
			StringBuilder stringBuilder = new StringBuilder(255);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode, htmlTextWriter);
			return stringBuilder.ToString();
		}

		// Token: 0x06013FD4 RID: 81876 RVA: 0x007BBF23 File Offset: 0x007BA123
		public static string UrlKeyValueEncode(Guid guidKeyOrValueToEncode)
		{
			return guidKeyOrValueToEncode.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x06013FD5 RID: 81877 RVA: 0x007BBF3B File Offset: 0x007BA13B
		public static string UrlKeyValueEncode(int keyOrValueToEncode)
		{
			return keyOrValueToEncode.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06013FD6 RID: 81878 RVA: 0x007BBF4C File Offset: 0x007BA14C
		public static void UrlKeyValueEncode(string keyOrValueToEncode, TextWriter output)
		{
			if (keyOrValueToEncode == null || keyOrValueToEncode.Length == 0 || output == null)
			{
				return;
			}
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int length = keyOrValueToEncode.Length;
			for (int i = 0; i < length; i++)
			{
				char c = keyOrValueToEncode[i];
				if (('0' <= c && c <= '9') || ('a' <= c && c <= 'z') || ('A' <= c && c <= 'Z'))
				{
					num2++;
				}
				else
				{
					if (num2 > 0)
					{
						output.Write(keyOrValueToEncode.Substring(num, num2));
						num2 = 0;
					}
					SPHttpUtility.UrlEncodeUnicodeChar(output, keyOrValueToEncode[i], (i < length - 1) ? keyOrValueToEncode[i + 1] : '\0', out flag);
					if (flag)
					{
						i++;
					}
					num = i + 1;
				}
			}
			if (num < length && output != null)
			{
				output.Write(keyOrValueToEncode.Substring(num));
			}
		}

		// Token: 0x06013FD7 RID: 81879 RVA: 0x007BC019 File Offset: 0x007BA219
		public static void WriteUrlKeyValueEncode(string keyOrValueToEncode, Page page)
		{
			SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FD8 RID: 81880 RVA: 0x007BC027 File Offset: 0x007BA227
		public static string UrlKeyValueDecode(string keyOrValueToDecode)
		{
			if (string.IsNullOrEmpty(keyOrValueToDecode))
			{
				return keyOrValueToDecode;
			}
			return SPHttpUtility.UrlDecodeHelper(keyOrValueToDecode, keyOrValueToDecode.Length, true);
		}

		// Token: 0x06013FD9 RID: 81881 RVA: 0x007BC040 File Offset: 0x007BA240
		public static string UrlPathEncode(string urlToEncode, bool allowHashParameter)
		{
			return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, false);
		}

		// Token: 0x06013FDA RID: 81882 RVA: 0x007BC04A File Offset: 0x007BA24A
		public static string UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters)
		{
			return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, false);
		}

		// Token: 0x06013FDB RID: 81883 RVA: 0x007BC058 File Offset: 0x007BA258
		public static string UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, bool rfcCompliant)
		{
			bool flag = false;
			return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, ref flag, rfcCompliant);
		}

		// Token: 0x06013FDC RID: 81884 RVA: 0x007BC072 File Offset: 0x007BA272
		internal static string UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, ref bool invalidUnicode)
		{
			return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, ref invalidUnicode, false);
		}

		// Token: 0x06013FDD RID: 81885 RVA: 0x007BC080 File Offset: 0x007BA280
		internal static string UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, ref bool invalidUnicode, bool rfcCompliant)
		{
			if (urlToEncode == null || urlToEncode.Length == 0)
			{
				return urlToEncode;
			}
			StringBuilder stringBuilder = new StringBuilder(255);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, htmlTextWriter, ref invalidUnicode, rfcCompliant);
			return stringBuilder.ToString();
		}

		// Token: 0x06013FDE RID: 81886 RVA: 0x007BC0C8 File Offset: 0x007BA2C8
		public static void UrlPathEncode(string urlToEncode, bool allowHashParameter, TextWriter output)
		{
			SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, false, output);
		}

		// Token: 0x06013FDF RID: 81887 RVA: 0x007BC0D3 File Offset: 0x007BA2D3
		public static void WriteUrlPathEncode(string argumentToEncode, bool allowHashParameter, Page page)
		{
			SPHttpUtility.UrlPathEncode(argumentToEncode, allowHashParameter, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FE0 RID: 81888 RVA: 0x007BC0E4 File Offset: 0x007BA2E4
		private static void CheckPoundchar(string urlToEncode)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.LogPoundPercentInPath) && !string.IsNullOrEmpty(urlToEncode) && (urlToEncode.IndexOf('#') >= 0 || urlToEncode.IndexOf("%25") >= 0 || urlToEncode.IndexOf("%23") >= 0))
			{
				ULS.SendTraceTag(19989467U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Path contains inspectable characters [Path:{0}][CallStack:{1}]", new object[]
				{
					urlToEncode,
					Environment.StackTrace
				});
			}
		}

		// Token: 0x06013FE1 RID: 81889 RVA: 0x007BC156 File Offset: 0x007BA356
		public static string UrlPathEncodeEx(SPResourcePath path)
		{
			return SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(path), false);
		}

		// Token: 0x06013FE2 RID: 81890 RVA: 0x007BC164 File Offset: 0x007BA364
		public static string UrlPathEncodeEx(string urlToEncode, bool allowHashParameter)
		{
			if (!SPKillSwitch.IsActivated(SPHttpUtility.s_guidSupportFileHash, "08/15/2016", "Support filehas by turning off allow hash Parameters."))
			{
				SPHttpUtility.CheckPoundchar(urlToEncode);
				return SPHttpUtility.UrlPathEncode(urlToEncode, false);
			}
			return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter);
		}

		// Token: 0x06013FE3 RID: 81891 RVA: 0x007BC191 File Offset: 0x007BA391
		public static string UrlPathEncodeEx(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters)
		{
			if (!SPKillSwitch.IsActivated(SPHttpUtility.s_guidSupportFileHash, "08/15/2016", "Support filehas by turning off allow hash Parameters."))
			{
				SPHttpUtility.CheckPoundchar(urlToEncode);
				return SPHttpUtility.UrlPathEncode(urlToEncode, false, encodeUnicodeCharacters);
			}
			return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters);
		}

		// Token: 0x06013FE4 RID: 81892 RVA: 0x007BC1C0 File Offset: 0x007BA3C0
		public static void UrlPathEncodeEx(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, TextWriter output)
		{
			if (!SPKillSwitch.IsActivated(SPHttpUtility.s_guidSupportFileHash, "08/15/2016", "Support filehas by turning off allow hash Parameters."))
			{
				SPHttpUtility.CheckPoundchar(urlToEncode);
				SPHttpUtility.UrlPathEncode(urlToEncode, false, encodeUnicodeCharacters, output);
				return;
			}
			SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, output);
		}

		// Token: 0x06013FE5 RID: 81893 RVA: 0x007BC1F4 File Offset: 0x007BA3F4
		public static void UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, TextWriter output)
		{
			bool flag = false;
			SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter, encodeUnicodeCharacters, output, ref flag, false);
		}

		// Token: 0x06013FE6 RID: 81894 RVA: 0x007BC20F File Offset: 0x007BA40F
		public static void WriteUrlPathEncode(string argumentToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, Page page)
		{
			SPHttpUtility.UrlPathEncode(argumentToEncode, allowHashParameter, encodeUnicodeCharacters, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FE7 RID: 81895 RVA: 0x007BC220 File Offset: 0x007BA420
		private static void UrlPathEncode(string urlToEncode, bool allowHashParameter, bool encodeUnicodeCharacters, TextWriter output, ref bool invalidUnicode, bool rfcCompliant)
		{
			if (urlToEncode == null || urlToEncode.Length == 0 || output == null)
			{
				return;
			}
			bool flag = false;
			int i = 0;
			int length = urlToEncode.Length;
			while (i < length && urlToEncode[i] == ' ')
			{
				i++;
			}
			int num = i;
			int num2 = 0;
			while (i < length)
			{
				char c = urlToEncode[i];
				if (c == '?' || (allowHashParameter && c == '#'))
				{
					break;
				}
				if ((c & '￠') == '\0' || c == ' ' || c == '"' || c == '#' || c == '%' || c == '<' || c == '>' || c == '\'' || c == '&' || (rfcCompliant && (c == '|' || c == '\\' || c == '`' || c == '[' || c == ']' || c == '^' || c == '{' || c == '}')))
				{
					if (num2 > 0)
					{
						output.Write(urlToEncode.Substring(num, num2));
						num2 = 0;
					}
					num = i + 1;
					int num3 = (int)(c & 'ÿ');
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
					SPHttpUtility.UrlEncodeUnicodeChar(output, urlToEncode[i], (i < length - 1) ? urlToEncode[i + 1] : '\0', ref invalidUnicode, out flag);
					if (flag)
					{
						i++;
					}
					num = i + 1;
				}
				else
				{
					num2++;
				}
				i++;
			}
			if (num < length)
			{
				output.Write(urlToEncode.Substring(num));
			}
		}

		// Token: 0x06013FE8 RID: 81896 RVA: 0x007BC3D7 File Offset: 0x007BA5D7
		public static string NoEncode(object valueToEncode)
		{
			if (valueToEncode == null)
			{
				return null;
			}
			return valueToEncode.ToString();
		}

		// Token: 0x06013FE9 RID: 81897 RVA: 0x007BC3E4 File Offset: 0x007BA5E4
		public static string NoEncode(string valueToEncode)
		{
			return valueToEncode;
		}

		// Token: 0x06013FEA RID: 81898 RVA: 0x007BC3E7 File Offset: 0x007BA5E7
		public static void NoEncode(object valueToEncode, TextWriter output)
		{
			if (valueToEncode != null && output != null)
			{
				output.Write(valueToEncode.ToString());
			}
		}

		// Token: 0x06013FEB RID: 81899 RVA: 0x007BC3FB File Offset: 0x007BA5FB
		public static void WriteNoEncode(object valueToEncode, Page page)
		{
			SPHttpUtility.NoEncode(valueToEncode, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FEC RID: 81900 RVA: 0x007BC40C File Offset: 0x007BA60C
		public static string UrlEncodeFilenameForHttpHeader(string fileName)
		{
			string text = SPHttpUtility.UrlEncodeForFilename(Path.GetExtension(fileName), 128, true);
			string text2 = string.Empty;
			if (text.Length < 128)
			{
				text2 = SPHttpUtility.UrlEncodeForFilename(Path.GetFileNameWithoutExtension(fileName), 128 - text.Length, true);
			}
			return text2 + text;
		}

		// Token: 0x06013FED RID: 81901 RVA: 0x007BC460 File Offset: 0x007BA660
		internal static string UrlEncodeForFilename(string str, int lengthLimit, bool encodeForHttpHeader)
		{
			if (str == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(lengthLimit);
			int num = 0;
			while (num < str.Length && stringBuilder.Length < lengthLimit)
			{
				char c = str[num];
				bool flag = false;
				if (c != '\n' && c != '\r')
				{
					if (encodeForHttpHeader && c == ';')
					{
						c = ' ';
					}
					if (c > '\u007f')
					{
						string text = SPHttpUtility.UrlEncodeUnicodeChar(str[num], (num < str.Length - 1) ? str[num + 1] : '\0', out flag);
						if (text.Length + stringBuilder.Length > lengthLimit)
						{
							break;
						}
						stringBuilder.Append(text);
						if (flag)
						{
							num++;
						}
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				num++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06013FEE RID: 81902 RVA: 0x007BC514 File Offset: 0x007BA714
		private static string UrlDecodeHelper(string stringToDecode, int length, bool decodePlus)
		{
			if (stringToDecode == null || stringToDecode.Length == 0)
			{
				return stringToDecode;
			}
			StringBuilder stringBuilder = new StringBuilder(length);
			byte[] array = null;
			int i = 0;
			while (i < length)
			{
				char c = stringToDecode[i];
				if (c < ' ')
				{
					i++;
				}
				else if (decodePlus && c == '+')
				{
					stringBuilder.Append(" ");
					i++;
				}
				else if (SPHttpUtility.IsHexEscapedChar(stringToDecode, i, length))
				{
					if (array == null)
					{
						array = new byte[(length - i) / 3];
					}
					int num = 0;
					do
					{
						int num2 = SPHttpUtility.FromHexNoCheck(stringToDecode[i + 1]) * 16 + SPHttpUtility.FromHexNoCheck(stringToDecode[i + 2]);
						array[num++] = (byte)num2;
						i += 3;
					}
					while (SPHttpUtility.IsHexEscapedChar(stringToDecode, i, length));
					stringBuilder.Append(Encoding.UTF8.GetChars(array, 0, num));
				}
				else
				{
					stringBuilder.Append(c);
					i++;
				}
			}
			if (length < stringToDecode.Length)
			{
				stringBuilder.Append(stringToDecode.Substring(length));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06013FEF RID: 81903 RVA: 0x007BC60C File Offset: 0x007BA80C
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
			if (ch <= '\u007f')
			{
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[(int)ch]);
			}
			else if (ch <= '߿')
			{
				int num8 = num | (int)(ch >> 6);
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | (int)(ch & '?');
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
			}
			else if (((int)ch & num6) != num5)
			{
				int num8 = num2 | (int)(ch >> 12);
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | (int)((ch & '࿀') >> 6);
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | (int)(ch & '?');
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
			}
			else if (chNext != '\0')
			{
				int num9 = (int)((int)(ch & 'Ͽ') << 10);
				fUsedNextChar = true;
				num9 |= (int)(chNext & 'Ͽ');
				num9 += num7;
				int num8 = num3 | (num9 >> 18);
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | ((num9 & 258048) >> 12);
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | ((num9 & 4032) >> 6);
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | (num9 & 63);
				stringBuilder.Append(SPHttpUtility.s_crgstrUrlHexValue[num8]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06013FF0 RID: 81904 RVA: 0x007BC7AC File Offset: 0x007BA9AC
		private static void UrlEncodeUnicodeChar(TextWriter output, char ch, char chNext, out bool fUsedNextChar)
		{
			bool flag = false;
			SPHttpUtility.UrlEncodeUnicodeChar(output, ch, chNext, ref flag, out fUsedNextChar);
		}

		// Token: 0x06013FF1 RID: 81905 RVA: 0x007BC7C8 File Offset: 0x007BA9C8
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
			if (ch <= '\u007f')
			{
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[(int)ch]);
				return;
			}
			if (ch <= '߿')
			{
				int num8 = num | (int)(ch >> 6);
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | (int)(ch & '?');
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				return;
			}
			if (((int)ch & num6) != num5)
			{
				int num8 = num2 | (int)(ch >> 12);
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | (int)((ch & '࿀') >> 6);
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | (int)(ch & '?');
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				return;
			}
			if (chNext != '\0')
			{
				int num9 = (int)((int)(ch & 'Ͽ') << 10);
				fUsedNextChar = true;
				num9 |= (int)(chNext & 'Ͽ');
				num9 += num7;
				int num8 = num3 | (num9 >> 18);
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | ((num9 & 258048) >> 12);
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | ((num9 & 4032) >> 6);
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				num8 = num4 | (num9 & 63);
				output.Write(SPHttpUtility.s_crgstrUrlHexValue[num8]);
				return;
			}
			fInvalidUnicode = true;
		}

		// Token: 0x06013FF2 RID: 81906 RVA: 0x007BC940 File Offset: 0x007BAB40
		private static bool IsHexEscapedChar(string str, int nIndex, int nPathLength)
		{
			return nIndex + 2 < nPathLength && str[nIndex] == '%' && SPHttpUtility.IsHexDigit(str[nIndex + 1]) && SPHttpUtility.IsHexDigit(str[nIndex + 2]) && (str[nIndex + 1] != '0' || str[nIndex + 2] != '0');
		}

		// Token: 0x06013FF3 RID: 81907 RVA: 0x007BC99F File Offset: 0x007BAB9F
		private static int FromHexNoCheck(char digit)
		{
			if (digit <= '9')
			{
				return (int)(digit - '0');
			}
			if (digit <= 'F')
			{
				return (int)(digit - 'A' + '\n');
			}
			return (int)(digit - 'a' + '\n');
		}

		// Token: 0x06013FF4 RID: 81908 RVA: 0x007BC9BF File Offset: 0x007BABBF
		private static bool IsHexDigit(char digit)
		{
			return ('0' <= digit && digit <= '9') || ('a' <= digit && digit <= 'f') || ('A' <= digit && digit <= 'F');
		}

		// Token: 0x06013FF5 RID: 81909 RVA: 0x007BC9E8 File Offset: 0x007BABE8
		private static char GetCharAt(ref string value, int index)
		{
			int length = value.Length;
			if (index < length)
			{
				return value[index];
			}
			return '\0';
		}

		// Token: 0x06013FF6 RID: 81910 RVA: 0x007BCA0B File Offset: 0x007BAC0B
		public static string HtmlEncode(int valueToEncode)
		{
			return valueToEncode.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06013FF7 RID: 81911 RVA: 0x007BCA19 File Offset: 0x007BAC19
		public static string HtmlEncode(Guid valueToEncode)
		{
			return valueToEncode.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x06013FF8 RID: 81912 RVA: 0x007BCA34 File Offset: 0x007BAC34
		internal static void EcmaScriptStringLiteralDoubleEncode(string scriptLiteralToEncode, TextWriter output)
		{
			if (!string.IsNullOrEmpty(scriptLiteralToEncode))
			{
				int num = 0;
				int num2 = 0;
				int length = scriptLiteralToEncode.Length;
				for (int i = 0; i < length; i++)
				{
					int num3 = (int)scriptLiteralToEncode[i];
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
						num4 = num3 & 255;
						if (num4 < 16)
						{
							output.Write('0');
							output.Write(num4.ToString("X", CultureInfo.InvariantCulture));
						}
						else
						{
							output.Write(num4.ToString("X", CultureInfo.InvariantCulture));
						}
					}
					else
					{
						ushort num5;
						if (num3 < 95)
						{
							num5 = SPHttpUtility.ScriptCharMap[num3];
						}
						else
						{
							num5 = 0;
						}
						if (num5 > 0)
						{
							if (num2 > 0)
							{
								output.Write(scriptLiteralToEncode.Substring(num, num2));
								num2 = 0;
							}
							num = i + 1;
							output.Write(SPHttpUtility.DoubleScriptEncodedChars[(int)num5]);
						}
						else
						{
							num2++;
						}
					}
				}
				if (num < length)
				{
					output.Write(scriptLiteralToEncode.Substring(num));
				}
			}
		}

		// Token: 0x06013FF9 RID: 81913 RVA: 0x007BCB94 File Offset: 0x007BAD94
		public static string AddQuote(string value)
		{
			return '"' + value + '"';
		}

		// Token: 0x06013FFA RID: 81914 RVA: 0x007BCBAA File Offset: 0x007BADAA
		public static void AddQuote(string value, TextWriter output)
		{
			if (output != null)
			{
				output.Write('"');
				output.Write(value);
				output.Write('"');
			}
		}

		// Token: 0x06013FFB RID: 81915 RVA: 0x007BCBC6 File Offset: 0x007BADC6
		public static void WriteAddQuote(string value, Page page)
		{
			SPHttpUtility.AddQuote(value, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FFC RID: 81916 RVA: 0x007BCBD4 File Offset: 0x007BADD4
		public static string AddQuote(string value, char quoteCharacter)
		{
			return quoteCharacter + value + quoteCharacter;
		}

		// Token: 0x06013FFD RID: 81917 RVA: 0x007BCBE8 File Offset: 0x007BADE8
		public static void AddQuote(string value, char quoteCharacter, TextWriter output)
		{
			if (output != null)
			{
				output.Write(quoteCharacter);
				output.Write(value);
				output.Write(quoteCharacter);
			}
		}

		// Token: 0x06013FFE RID: 81918 RVA: 0x007BCC02 File Offset: 0x007BAE02
		public static void WriteAddQuote(string value, char quoteCharacter, Page page)
		{
			SPHttpUtility.AddQuote(value, quoteCharacter, SPHttpUtility.GetPageWriter(page));
		}

		// Token: 0x06013FFF RID: 81919 RVA: 0x007BCC11 File Offset: 0x007BAE11
		internal static string AddQuoteAndEscape(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			value = value.Replace('"', '"');
			return SPHttpUtility.AddQuote(value);
		}

		// Token: 0x06014000 RID: 81920 RVA: 0x007BCC33 File Offset: 0x007BAE33
		public static string ConvertSimpleHtmlToText(string html, int maxLength)
		{
			return SPHttpUtility.HtmlDecodeCore(html, maxLength, null);
		}

		// Token: 0x06014001 RID: 81921 RVA: 0x007BCC40 File Offset: 0x007BAE40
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
			int num = 0;
			int num2 = 0;
			while (num < html.Length && (maxLength < 0 || stringBuilder.Length < maxLength))
			{
				char c = html[num];
				if (c == '&' || c == '<')
				{
					int num3 = num - num2;
					bool flag = false;
					if (maxLength > -1 && stringBuilder.Length + num3 >= maxLength)
					{
						flag = true;
						num3 = maxLength - stringBuilder.Length;
					}
					if (num3 > 0)
					{
						stringBuilder.Append(html.Substring(num2, num3));
					}
					if (flag)
					{
						IL_010B:
						return stringBuilder.ToString();
					}
				}
				if (c == '&')
				{
					stringBuilder.Append(SPHttpUtility.ProceedToEndOfHtmlString(html, ref num));
					num2 = num;
				}
				else if (c == '<')
				{
					stringBuilder.Append(SPHttpUtility.ProceedToEndOfTag(html, tagsToRetain, ref num));
					num2 = num;
				}
				else
				{
					num++;
				}
			}
			if (maxLength < 0 || maxLength - stringBuilder.Length >= html.Length - num2)
			{
				stringBuilder.Append(html.Substring(num2));
				goto IL_010B;
			}
			int num4 = maxLength - stringBuilder.Length;
			if (num4 > 0)
			{
				stringBuilder.Append(html.Substring(num2, num4));
				goto IL_010B;
			}
			goto IL_010B;
		}

		// Token: 0x06014002 RID: 81922 RVA: 0x007BCD60 File Offset: 0x007BAF60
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
				int num2;
				if (SPHttpUtility.TryParseNumericEntity(text2, out num2))
				{
					try
					{
						text = char.ConvertFromUtf32(num2);
					}
					catch (ArgumentOutOfRangeException)
					{
						text = string.Empty;
					}
					if (!string.IsNullOrEmpty(text))
					{
						UnicodeCategory unicodeCategory = UnicodeCategoryLookup.GetUnicodeCategory(num2);
						if (!UnicodeCategoryLookup.IsAllowedCategory(unicodeCategory))
						{
							text = string.Empty;
						}
					}
				}
			}
			else
			{
				text = SPHttpUtility.DecodeNamedHtmlEntity(text2);
			}
			currentPosition = num + 1;
			return text;
		}

		// Token: 0x06014003 RID: 81923 RVA: 0x007BCE24 File Offset: 0x007BB024
		private static string DecodeNamedHtmlEntity(string entityText)
		{
			switch (entityText)
			{
			case "&quot;":
				return "\"";
			case "&amp;":
				return "&";
			case "&#39;":
				return "'";
			case "&lt;":
				return "<";
			case "&gt;":
				return ">";
			case "&#160;":
				return " ";
			}
			return string.Empty;
		}

		// Token: 0x06014004 RID: 81924 RVA: 0x007BCEF4 File Offset: 0x007BB0F4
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

		// Token: 0x06014005 RID: 81925 RVA: 0x007BCF64 File Offset: 0x007BB164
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
			string text3 = "</" + text2 + ">";
			string text4 = string.Empty;
			if (text == SPHttpUtility.HTMLData[7])
			{
				text4 = "\n";
			}
			if (string.IsNullOrEmpty(text4) && tagsToRetain != null && tagsToRetain.Contains(text2))
			{
				if (flag)
				{
					text4 = text;
					currentPosition = num + 1;
				}
				else
				{
					int num3 = num + 1;
					SPHttpUtility.ProceedToEndOfCloseTag(text3, html, ref currentPosition);
					text4 = text + html.Substring(num3, currentPosition - num3);
				}
			}
			else if (!flag && (text == "<style>" || text.Contains("display:none")))
			{
				SPHttpUtility.ProceedToEndOfCloseTag(text3, html, ref currentPosition);
			}
			else
			{
				currentPosition = num + 1;
			}
			return text4;
		}

		// Token: 0x06014006 RID: 81926 RVA: 0x007BD084 File Offset: 0x007BB284
		private static void ProceedToEndOfCloseTag(string targetCloseTag, string html, ref int currentPosition)
		{
			int length = targetCloseTag.Length;
			while (currentPosition < html.Length - 1)
			{
				if (html[++currentPosition] == '<' && currentPosition + length < html.Length && targetCloseTag.Equals(html.Substring(currentPosition, length)))
				{
					currentPosition += targetCloseTag.Length;
					return;
				}
			}
		}

		// Token: 0x06014007 RID: 81927 RVA: 0x007BD0E4 File Offset: 0x007BB2E4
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

		// Token: 0x06014008 RID: 81928 RVA: 0x007BD19C File Offset: 0x007BB39C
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
				int num3 = (int)valueToEncode[i];
				short num4;
				if (num3 < 63)
				{
					num4 = (short)SPHttpUtility.XMLCharMap[num3];
				}
				else if ((num3 >= 32 && num3 < 55295) || (num3 >= 57344 && num3 < 65533) || (num3 >= 65536 && num3 < 1114111))
				{
					num4 = 0;
				}
				else if (num3 >= 55296 && num3 <= 56319)
				{
					num4 = -1;
				}
				else
				{
					num4 = 3;
				}
				if (num4 != 0)
				{
					if (num2 > 0)
					{
						stringBuilder.Append(valueToEncode.Substring(num, num2));
						num2 = 0;
					}
					if (num4 == -1)
					{
						if (length > i)
						{
							int num5 = (int)valueToEncode[i + 1];
							if (num5 >= 56320 && num5 <= 57343)
							{
								num3 = (num3 - 55296) * 1024 + (num5 - 56320) + 65536;
								i++;
							}
						}
						stringBuilder.Append("&#");
						stringBuilder.Append(num3.ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append(";");
					}
					else if (num4 == 3)
					{
						stringBuilder.Append("&#");
						stringBuilder.Append(num3.ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append(";");
					}
					else
					{
						stringBuilder.Append(SPHttpUtility.HTMLData[(int)num4]);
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

		// Token: 0x06014009 RID: 81929 RVA: 0x007BD347 File Offset: 0x007BB547
		internal static string XhtmlScriptBlock(string script)
		{
			return "<script type=\"text/javascript\">\n// <![CDATA[\n" + script + "\n// ]]>\n</script>";
		}

		// Token: 0x0601400A RID: 81930 RVA: 0x007BD35C File Offset: 0x007BB55C
		internal static string XhtmlScriptBlock(string beginScriptTag, string script, string endScriptTag)
		{
			return string.Concat(new string[] { beginScriptTag, "\n// <![CDATA[\n", script, "\n// ]]>\n", endScriptTag });
		}

		// Token: 0x0601400B RID: 81931 RVA: 0x007BD392 File Offset: 0x007BB592
		internal static string Base64UrlEncode(string value)
		{
			return SPHttpUtility.Base64UrlEncode(Encoding.UTF8.GetBytes(value));
		}

		// Token: 0x0601400C RID: 81932 RVA: 0x007BD3A4 File Offset: 0x007BB5A4
		internal static string Base64UrlEncode(byte[] value)
		{
			string text = Convert.ToBase64String(value);
			text = text.Split(new char[] { '=' })[0];
			text = text.Replace('+', '-');
			return text.Replace('/', '_');
		}

		// Token: 0x0601400D RID: 81933 RVA: 0x007BD3E8 File Offset: 0x007BB5E8
		internal static byte[] FromBase64UrlEncodeString(string value)
		{
			string text = value.Replace('-', '+');
			text = text.Replace('_', '/');
			switch (text.Length % 4)
			{
			case 0:
				goto IL_0062;
			case 2:
				text += "==";
				goto IL_0062;
			case 3:
				text += '=';
				goto IL_0062;
			}
			throw SPUtility.GetStandardArgumentException("value");
			IL_0062:
			return Convert.FromBase64String(text);
		}

		// Token: 0x0601400E RID: 81934 RVA: 0x007BD45D File Offset: 0x007BB65D
		internal static string Base64UrlDecode(string value)
		{
			return Encoding.UTF8.GetString(SPHttpUtility.FromBase64UrlEncodeString(value));
		}

		// Token: 0x0400D17A RID: 53626
		private const int bufferSize = 255;

		// Token: 0x0400D17B RID: 53627
		private const char Base64PadCharacter = '=';

		// Token: 0x0400D17C RID: 53628
		private const string DoubleBase64PadCharacter = "==";

		// Token: 0x0400D17D RID: 53629
		private const char Base64Character62 = '+';

		// Token: 0x0400D17E RID: 53630
		private const char Base64Character63 = '/';

		// Token: 0x0400D17F RID: 53631
		private const char Base64UrlCharacter62 = '-';

		// Token: 0x0400D180 RID: 53632
		private const char Base64UrlCharacter63 = '_';

		// Token: 0x0400D181 RID: 53633
		private static readonly ushort[] HTMLCharMap1 = new ushort[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 1, 0, 0, 0, 2, 3,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			4, 0, 5, 0
		};

		// Token: 0x0400D182 RID: 53634
		private static readonly ushort[] HTMLCharMap2 = new ushort[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			7, 0, 0, 6, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 8, 0, 1, 0, 0, 0, 2, 3,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			4, 0, 5, 0
		};

		// Token: 0x0400D183 RID: 53635
		internal static readonly string[] HTMLData = new string[]
		{
			"", "&quot;", "&amp;", "&#39;", "&lt;", "&gt;", " ", "<br />", "&#160;", "<b>",
			"<i>", "<u>", "</b>", "</i>", "</u>", "<wbr />"
		};

		// Token: 0x0400D184 RID: 53636
		private static readonly ushort[] ScriptCharMap = new ushort[]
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

		// Token: 0x0400D185 RID: 53637
		private static readonly string[] ScriptEncodedChars = new string[]
		{
			"", "\\n", "\\r", "\\u0022", "\\u0025", "\\u0026", "\\u0027", "\\u0028", "\\u0029", "\\u002b",
			"\\u002f", "\\u003c", "\\u003e", "\\\\"
		};

		// Token: 0x0400D186 RID: 53638
		private static Guid s_guidSupportFileHash = new Guid("{1917A6FD-3172-4647-BA39-51A9E37B5076}");

		// Token: 0x0400D187 RID: 53639
		private static readonly string[] s_crgstrUrlHexValue = new string[]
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

		// Token: 0x0400D188 RID: 53640
		internal static readonly ushort[] XMLCharMap = new ushort[]
		{
			3, 3, 3, 3, 3, 3, 3, 3, 3, 0,
			0, 3, 3, 0, 3, 3, 3, 3, 3, 3,
			3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
			3, 3, 0, 0, 1, 0, 0, 0, 2, 3,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			4, 0, 5, 0
		};

		// Token: 0x0400D189 RID: 53641
		internal static readonly ushort[] XML1_0ValidCharMap = new ushort[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 1,
			1, 0, 0, 1, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0
		};

		// Token: 0x0400D18A RID: 53642
		internal static readonly ushort[] XMLCharMapAttrValue = new ushort[]
		{
			3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
			3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
			3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
			3, 3, 0, 0, 1, 0, 0, 0, 2, 3,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			4, 0, 5, 0
		};

		// Token: 0x0400D18B RID: 53643
		private static readonly string[] DoubleScriptEncodedChars = new string[]
		{
			"", "\\\\n", "\\\\r", "\\\\u0022", "\\\\u0025", "\\\\u0026", "\\\\u0027", "\\\\u0028", "\\\\u0029", "\\\\u002b",
			"\\\\u002f", "\\\\u003c", "\\\\u003e", "\\\\\\\\"
		};

		// Token: 0x02001FAA RID: 8106
		internal static class HtmlStrings
		{
			// Token: 0x0400D18C RID: 53644
			public const string Empty = "";

			// Token: 0x0400D18D RID: 53645
			public const string Quot = "&quot;";

			// Token: 0x0400D18E RID: 53646
			public const string Amp = "&amp;";

			// Token: 0x0400D18F RID: 53647
			public const string Apostrophe = "&#39;";

			// Token: 0x0400D190 RID: 53648
			public const string Lt = "&lt;";

			// Token: 0x0400D191 RID: 53649
			public const string Gt = "&gt;";

			// Token: 0x0400D192 RID: 53650
			public const string Space = " ";

			// Token: 0x0400D193 RID: 53651
			public const string Br = "<br />";

			// Token: 0x0400D194 RID: 53652
			public const string Nbsp = "&#160;";

			// Token: 0x0400D195 RID: 53653
			public const string B = "<b>";

			// Token: 0x0400D196 RID: 53654
			public const string I = "<i>";

			// Token: 0x0400D197 RID: 53655
			public const string U = "<u>";

			// Token: 0x0400D198 RID: 53656
			public const string BClose = "</b>";

			// Token: 0x0400D199 RID: 53657
			public const string IClose = "</i>";

			// Token: 0x0400D19A RID: 53658
			public const string UClose = "</u>";

			// Token: 0x0400D19B RID: 53659
			public const string Wbr = "<wbr />";

			// Token: 0x0400D19C RID: 53660
			public const string Style = "<style>";

			// Token: 0x0400D19D RID: 53661
			public const string StyleClose = "</style>";

			// Token: 0x0400D19E RID: 53662
			public const string Cdata = "<![CDATA[";

			// Token: 0x0400D19F RID: 53663
			public const string CdataClose = "]]>";
		}
	}
}
