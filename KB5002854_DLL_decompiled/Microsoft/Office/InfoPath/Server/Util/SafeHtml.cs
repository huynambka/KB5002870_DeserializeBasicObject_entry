using System;
using System.IO;
using Microsoft.Office.Server.Infrastructure;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class SafeHtml
{
	private const int oshgrfDefault = 0;

	private const int oshfHighSecurity = 1;

	private const int oshfPlainTextSecurity = 2;

	private const int oshfNoSecurity = 4;

	private const int oshfNoHtmlEscaping = 8;

	private const int oshfAllowIframe = 16;

	private const int oshfNoAllowPosition = 32;

	private const int oshfFragment = 64;

	private const int oshfMsallowcapture = 128;

	private const int oshfMarkChangedTags = 256;

	private const int oshfNoWriteBOM = 512;

	private const int oshfWriteDoctype = 1024;

	private const int oshfTerminateWithZero = 2048;

	private const int oshfIndicateIfUnsafe = 4096;

	private const int oshfDebugNoPopup = 8192;

	private const int oshfDebugNoAssert = 16384;

	private const int oshfDebugNoReport = 32768;

	private const int oshfDebugOutputHigh = 65536;

	private const int oshfDebugOutputMedium = 131072;

	private const int oshfDebugOutputLow = 262144;

	private const int oshfNoPrettyPrint = 8388608;

	private const int oshfAllowTargetBlank = 16777216;

	private const int oshfExternalScopeCSS = 33554432;

	private const int oshfNoNormalizDLL = 67108864;

	private const int oshfCustomStringCSS = 134217728;

	private const int oshfOutputIsXHTML = 268435456;

	private const int oshcpJapan = 932;

	private const int oshcpChina = 936;

	private const int oshcpKorea = 949;

	private const int oshcpTaiwan = 950;

	private const int oshcpUnicodeLittle = 1200;

	private const int oshcpUnicodeBig = 1201;

	private const int oshcpEastEurope = 1250;

	private const int oshcpRussian = 1251;

	private const int oshcpWestEurope = 1252;

	private const int oshcpGreek = 1253;

	private const int oshcpTurkish = 1254;

	private const int oshcpHebrew = 1255;

	private const int oshcpArabic = 1256;

	private const int oshcpBaltic = 1257;

	private const int oshcpVietnamese = 1258;

	private const int oshcpASCII = 20127;

	private const int oshcpRussianKOI8R = 20866;

	private const int oshcpISOLatin1 = 28591;

	private const int oshcpISOEastEurope = 28592;

	private const int oshcpISOTurkish = 28593;

	private const int oshcpISOBaltic = 28594;

	private const int oshcpISORussian = 28595;

	private const int oshcpISOArabic = 28596;

	private const int oshcpISOGreek = 28597;

	private const int oshcpISOHebrew = 28598;

	private const int oshcpISOTurkish2 = 28599;

	private const int oshcpISOLatin9 = 28605;

	private const int oshcpHebrewLog = 38598;

	private const int oshcpUser = 50000;

	private const int oshcpAutoALL = 50001;

	private const int oshcpJapanNHK = 50220;

	private const int oshcpJapanESC = 50221;

	private const int oshcpJapanSIO = 50222;

	private const int oshcpKoreaISO = 50225;

	private const int oshcpTaiwanISO = 50227;

	private const int oshcpChinaISO = 50229;

	private const int oshcpAutoJapan = 50932;

	private const int oshcpAutoChina = 50936;

	private const int oshcpAutoKorea = 50949;

	private const int oshcpAutoTaiwan = 50950;

	private const int oshcpAutoRussian = 51251;

	private const int oshcpAutoGreek = 51253;

	private const int oshcpAutoArabic = 51256;

	private const int oshcpJapanEUC = 51932;

	private const int oshcpChinaEUC = 51936;

	private const int oshcpKoreaEUC = 51949;

	private const int oshcpTaiwanEUC = 51950;

	private const int oshcpChinaHZ = 52936;

	private const int oshcpUTF7 = 65000;

	private const int oshcpUTF8 = 65001;

	private const int oshcpUnicode = 1200;

	private const int oshcpACP = 0;

	private const int oshcpUnknown = -1;

	private static int ItagUnknown = -1;

	private static int ItagStyle = -1;

	private static int IargStyle = -1;

	private static int ItagSvgStyle = -1;

	private static int IargSvgStyle = -1;

	internal static string GetSafeHtmlStandardSecurity(string strHtml)
	{
		return SafeHtmlWrapper.GetSafeHtml(strHtml, 1200, 1200, 285213248, AllowFileUrlCallback);
	}

	internal static bool AllowFileUrlCallback(IntPtr unusedPointer, int tag, int arg, ref bool drop, ref bool free, string urlIn, int urlInLength, ref IntPtr urlOut, ref int urlOutLength)
	{
		bool flag = false;
		string text = urlIn.Substring(0, urlInLength);
		if (drop && !string.IsNullOrEmpty(urlIn) && urlInLength > 0 && Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out var result))
		{
			flag = result.IsUnc || result.Scheme == Uri.UriSchemeFile;
		}
		if (flag && tag != ItagUnknown)
		{
			EnsureTagsAndArgsInitialized();
			if (tag != ItagStyle && tag != ItagSvgStyle && arg != IargStyle && arg != IargSvgStyle)
			{
				char[] anyOf = new char[2] { '*', '?' };
				if (text.IndexOfAny(anyOf) == -1 && text.IndexOfAny(Path.GetInvalidPathChars()) == -1)
				{
					drop = false;
				}
			}
		}
		return true;
	}

	private static void EnsureTagsAndArgsInitialized()
	{
		if (ItagStyle == -1)
		{
			ItagStyle = SafeHtmlWrapper.NativeMethods.OshGetHtmlElementIndex("style");
		}
		if (IargStyle == -1)
		{
			IargStyle = SafeHtmlWrapper.NativeMethods.OshGetHtmlAttributeIndex("style");
		}
		if (ItagSvgStyle == -1)
		{
			ItagSvgStyle = SafeHtmlWrapper.NativeMethods.OshGetSvgElementIndex("style");
		}
		if (IargSvgStyle == -1)
		{
			IargSvgStyle = SafeHtmlWrapper.NativeMethods.OshGetSvgAttributeIndex("style");
		}
	}
}
