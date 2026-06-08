using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002040 RID: 8256
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPEncode
	{
		// Token: 0x06014519 RID: 83225 RVA: 0x007DD4F3 File Offset: 0x007DB6F3
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteNoEncode(HttpResponse response, string str)
		{
			response.Write(SPEncode.NoEncode(str));
		}

		// Token: 0x0601451A RID: 83226 RVA: 0x007DD501 File Offset: 0x007DB701
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteNoEncode(HttpResponse response, int number)
		{
			response.Write(number);
		}

		// Token: 0x0601451B RID: 83227 RVA: 0x007DD50F File Offset: 0x007DB70F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteNoEncode(HttpResponse response, decimal number)
		{
			response.Write(number);
		}

		// Token: 0x0601451C RID: 83228 RVA: 0x007DD51D File Offset: 0x007DB71D
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteHtmlEncode(HttpResponse response, string str)
		{
			response.Write(SPEncode.HtmlEncode(str));
		}

		// Token: 0x0601451D RID: 83229 RVA: 0x007DD52B File Offset: 0x007DB72B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteHtmlEncodePreserveSpaces(HttpResponse response, string str)
		{
			response.Write(SPEncode.HtmlEncodePreserveSpaces(str));
		}

		// Token: 0x0601451E RID: 83230 RVA: 0x007DD539 File Offset: 0x007DB739
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteUrlEncode(HttpResponse response, string str)
		{
			response.Write(SPEncode.UrlEncode(str));
		}

		// Token: 0x0601451F RID: 83231 RVA: 0x007DD547 File Offset: 0x007DB747
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteUrlEncodeAsUrl(HttpResponse response, string str)
		{
			response.Write(SPEncode.UrlEncodeAsUrl(str));
		}

		// Token: 0x06014520 RID: 83232 RVA: 0x007DD555 File Offset: 0x007DB755
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteScriptEncode(HttpResponse response, string str)
		{
			response.Write(SPEncode.ScriptEncode(str));
		}

		// Token: 0x06014521 RID: 83233 RVA: 0x007DD563 File Offset: 0x007DB763
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteNoEncodeWithQuote(HttpResponse response, string str, char quoteChar)
		{
			response.Write(quoteChar);
			response.Write(SPEncode.NoEncode(str));
			response.Write(quoteChar);
		}

		// Token: 0x06014522 RID: 83234 RVA: 0x007DD57F File Offset: 0x007DB77F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteNoEncodeWithQuote(HttpResponse response, int number, char quoteChar)
		{
			response.Write(quoteChar + number.ToString(CultureInfo.InvariantCulture) + quoteChar);
		}

		// Token: 0x06014523 RID: 83235 RVA: 0x007DD5A4 File Offset: 0x007DB7A4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteNoEncodeWithQuote(HttpResponse response, decimal number, char quoteChar)
		{
			response.Write(quoteChar);
			response.Write(number.ToString(CultureInfo.InvariantCulture));
			response.Write(quoteChar);
		}

		// Token: 0x06014524 RID: 83236 RVA: 0x007DD5C6 File Offset: 0x007DB7C6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteHtmlEncodePreserveSpacesWithQuote(HttpResponse response, string str, char quoteChar)
		{
			response.Write(quoteChar);
			response.Write(SPEncode.HtmlEncodePreserveSpaces(str));
			response.Write(quoteChar);
		}

		// Token: 0x06014525 RID: 83237 RVA: 0x007DD5E2 File Offset: 0x007DB7E2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteHtmlEncodeWithQuote(HttpResponse response, string str, char quoteChar)
		{
			response.Write(quoteChar);
			response.Write(SPEncode.HtmlEncode(str));
			response.Write(quoteChar);
		}

		// Token: 0x06014526 RID: 83238 RVA: 0x007DD5FE File Offset: 0x007DB7FE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteUrlEncodeWithQuote(HttpResponse response, string str, char quoteChar)
		{
			response.Write(quoteChar);
			response.Write(SPEncode.UrlEncode(str));
			response.Write(quoteChar);
		}

		// Token: 0x06014527 RID: 83239 RVA: 0x007DD61A File Offset: 0x007DB81A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteUrlEncodeAsUrlWithQuote(HttpResponse response, string str, char quoteChar)
		{
			response.Write(quoteChar);
			response.Write(SPEncode.UrlEncodeAsUrl(str));
			response.Write(quoteChar);
		}

		// Token: 0x06014528 RID: 83240 RVA: 0x007DD636 File Offset: 0x007DB836
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void WriteScriptEncodeWithQuote(HttpResponse response, string str, char quoteChar)
		{
			response.Write(quoteChar);
			response.Write(SPEncode.ScriptEncode(str));
			response.Write(quoteChar);
		}

		// Token: 0x06014529 RID: 83241 RVA: 0x007DD652 File Offset: 0x007DB852
		public static string NoEncode(string str)
		{
			return str;
		}

		// Token: 0x0601452A RID: 83242 RVA: 0x007DD655 File Offset: 0x007DB855
		public static string HtmlEncode(string str)
		{
			return SPHttpUtility.HtmlEncode(str);
		}

		// Token: 0x0601452B RID: 83243 RVA: 0x007DD65D File Offset: 0x007DB85D
		public static string HtmlDecode(string str)
		{
			return SPHttpUtility.HtmlDecode(str);
		}

		// Token: 0x0601452C RID: 83244 RVA: 0x007DD665 File Offset: 0x007DB865
		public static string HtmlEncodePreserveSpaces(string str)
		{
			return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(str);
		}

		// Token: 0x0601452D RID: 83245 RVA: 0x007DD66D File Offset: 0x007DB86D
		public static string UrlEncode(string str)
		{
			return SPHttpUtility.UrlKeyValueEncode(str);
		}

		// Token: 0x0601452E RID: 83246 RVA: 0x007DD675 File Offset: 0x007DB875
		public static string UrlEncodeAsUrl(string str)
		{
			return SPEncode.UrlEncodeAsUrl(str, false);
		}

		// Token: 0x0601452F RID: 83247 RVA: 0x007DD67E File Offset: 0x007DB87E
		public static string UrlEncodeAsUrl(string str, bool encodeUnicodeCharacters)
		{
			return SPHttpUtility.UrlPathEncode(str, true, encodeUnicodeCharacters);
		}

		// Token: 0x06014530 RID: 83248 RVA: 0x007DD688 File Offset: 0x007DB888
		public static string UrlEncodeAsUrl(string str, bool encodeUnicodeCharacters, bool rfcCompliant)
		{
			return SPHttpUtility.UrlPathEncode(str, true, encodeUnicodeCharacters, rfcCompliant);
		}

		// Token: 0x06014531 RID: 83249 RVA: 0x007DD693 File Offset: 0x007DB893
		public static string ScriptEncode(string str)
		{
			return SPHttpUtility.EcmaScriptStringLiteralEncode(str);
		}

		// Token: 0x06014532 RID: 83250 RVA: 0x007DD69B File Offset: 0x007DB89B
		public static string XmlRemoveControlChars(string str)
		{
			return SPStringUtility.RemoveControlChars(str);
		}

		// Token: 0x06014533 RID: 83251 RVA: 0x007DD6A3 File Offset: 0x007DB8A3
		public static bool IsLegalCharInUrl(char ch)
		{
			return SPUrlUtility.IsLegalCharInUrl(ch);
		}

		// Token: 0x06014534 RID: 83252 RVA: 0x007DD6AB File Offset: 0x007DB8AB
		public static string UrlDecodeAsUrl(string strEncodedUrl)
		{
			return SPHttpUtility.UrlPathDecode(strEncodedUrl, true);
		}
	}
}
