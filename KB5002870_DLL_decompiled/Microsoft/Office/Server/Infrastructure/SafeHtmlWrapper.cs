using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Infrastructure;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SuppressUnmanagedCodeSecurity]
public class SafeHtmlWrapper
{
	private class OSafeHtm
	{
		internal class HtmFlags
		{
			public const int OshgrfDropTag = 2;

			public const int OshgrfSilentDrop = 512;
		}

		internal class Flag
		{
			public const int oshgrfDefault = 0;

			public const int oshfHighSecurity = 1;

			public const int oshfPlainTextSecurity = 2;

			public const int oshfNoSecurity = 4;

			public const int oshfNoHtmlEscaping = 8;

			public const int oshfAllowIframe = 16;

			public const int oshfNoAllowPosition = 32;

			public const int oshfFragment = 64;

			public const int oshfMsallowclip = 128;

			public const int oshfMarkChangedTags = 256;

			public const int oshfNoWriteBOM = 512;

			public const int oshfWriteDoctype = 1024;

			public const int oshfTerminateWithZero = 2048;

			public const int oshfIndicateIfUnsafe = 4096;

			public const int oshfDebugNoPopup = 8192;

			public const int oshfDebugNoAssert = 16384;

			public const int oshfDebugNoReport = 32768;

			public const int oshfDebugOutputHigh = 65536;

			public const int oshfDebugOutputMedium = 131072;

			public const int oshfDebugOutputLow = 262144;

			public const int oshfNoHtmlNCR = 1073741824;
		}

		internal class CodePage
		{
			public const int oshcpJapan = 932;

			public const int oshcpChina = 936;

			public const int oshcpKorea = 949;

			public const int oshcpTaiwan = 950;

			public const int oshcpUnicodeLittle = 1200;

			public const int oshcpUnicodeBig = 1201;

			public const int oshcpEastEurope = 1250;

			public const int oshcpRussian = 1251;

			public const int oshcpWestEurope = 1252;

			public const int oshcpGreek = 1253;

			public const int oshcpTurkish = 1254;

			public const int oshcpHebrew = 1255;

			public const int oshcpArabic = 1256;

			public const int oshcpBaltic = 1257;

			public const int oshcpVietnamese = 1258;

			public const int oshcpASCII = 20127;

			public const int oshcpRussianKOI8R = 20866;

			public const int oshcpISOLatin1 = 28591;

			public const int oshcpISOEastEurope = 28592;

			public const int oshcpISOTurkish = 28593;

			public const int oshcpISOBaltic = 28594;

			public const int oshcpISORussian = 28595;

			public const int oshcpISOArabic = 28596;

			public const int oshcpISOGreek = 28597;

			public const int oshcpISOHebrew = 28598;

			public const int oshcpISOTurkish2 = 28599;

			public const int oshcpISOLatin9 = 28605;

			public const int oshcpHebrewLog = 38598;

			public const int oshcpUser = 50000;

			public const int oshcpAutoALL = 50001;

			public const int oshcpJapanNHK = 50220;

			public const int oshcpJapanESC = 50221;

			public const int oshcpJapanSIO = 50222;

			public const int oshcpKoreaISO = 50225;

			public const int oshcpTaiwanISO = 50227;

			public const int oshcpChinaISO = 50229;

			public const int oshcpAutoJapan = 50932;

			public const int oshcpAutoChina = 50936;

			public const int oshcpAutoKorea = 50949;

			public const int oshcpAutoTaiwan = 50950;

			public const int oshcpAutoRussian = 51251;

			public const int oshcpAutoGreek = 51253;

			public const int oshcpAutoArabic = 51256;

			public const int oshcpJapanEUC = 51932;

			public const int oshcpChinaEUC = 51936;

			public const int oshcpKoreaEUC = 51949;

			public const int oshcpTaiwanEUC = 51950;

			public const int oshcpChinaHZ = 52936;

			public const int oshcpUTF7 = 65000;

			public const int oshcpUTF8 = 65001;

			public const int oshcpUnicode = 1200;

			public const int oshcpACP = 0;

			public const int oshcpUnknown = -1;
		}
	}

	internal static class NativeMethods
	{
		[DllImport("osafehtm.dll")]
		public unsafe static extern bool OshFGetSafeHTMLAllocForManaged(byte[] rgbSrc, int cbSrc, int cpSrc, byte** rgbDst, out int cbDst, int cpDst);

		[DllImport("osafehtm.dll")]
		public unsafe static extern uint OshFGetSafeHTMLAllocForManaged2(byte[] rgbSrc, int cbSrc, int cpSrc, byte** rgbDst, out int cbDst, int cpDst, int grfosh);

		[DllImport("osafehtm.dll")]
		internal unsafe static extern bool OshFGetSafeHTMLAllocForManaged3(byte[] rgbSrc, int cbSrc, int cpSrc, byte** rgbDst, out int cbDst, int cpDst, int grfosh, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] tagsToHandle, int[] tagHandlingFlags, int tagHandlingCount, out int tagHandlingResultFlags, [MarshalAs(UnmanagedType.FunctionPtr)] EditOrDropUrls urlHandlingCallback, ref bool isSafeHtml);

		[DllImport("osafehtm.dll")]
		public unsafe static extern void* OshPvAlloc(int cb);

		[DllImport("osafehtm.dll")]
		public unsafe static extern void OshFreePv(void* pv);

		[DllImport("osafehtm.dll")]
		internal static extern int OshGetHtmlElementIndex([MarshalAs(UnmanagedType.LPWStr)] string tagName);

		[DllImport("osafehtm.dll")]
		internal static extern int OshGetHtmlAttributeIndex([MarshalAs(UnmanagedType.LPWStr)] string attributeName);

		[DllImport("osafehtm.dll")]
		internal static extern int OshGetSvgElementIndex([MarshalAs(UnmanagedType.LPWStr)] string tagName);

		[DllImport("osafehtm.dll")]
		internal static extern int OshGetSvgAttributeIndex([MarshalAs(UnmanagedType.LPWStr)] string attributeName);
	}

	public delegate bool EditOrDropUrls(IntPtr unusedPointer, int tag, int arg, ref bool drop, ref bool free, [MarshalAs(UnmanagedType.LPWStr)] string urlIn, int urlInLength, ref IntPtr urlOut, ref int urlOutLength);

	protected static IntPtr m_hOSafeHtmDll = (IntPtr)0;

	private SafeHtmlWrapper()
	{
	}

	protected static void EnsureOSafeHtmlDllHasBeenLoaded()
	{
		if (m_hOSafeHtmDll == (IntPtr)0)
		{
			string text = string.Empty;
			CASUtil.AllLocalFilesPathDiscoveryFileIOPermission.Assert();
			try
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			string text2 = "Microsoft Shared";
			string wzPath = text + "\\" + text2 + "\\Web Server Extensions\\16\\bin\\oSafeHtm.dll";
			m_hOSafeHtmDll = Kernel.LoadLibrary(wzPath);
		}
	}

	public static string StripHtmlToPlainText(string strHtml, bool includingNbsp, bool includingNCR)
	{
		int grfosh = 0x24A | (includingNCR ? 1073741824 : 0);
		string text = GetSafeHtml(strHtml, 1200, 1200, grfosh, null);
		if (includingNbsp && !string.IsNullOrEmpty(text))
		{
			text = text.Replace("&nbsp;", " ");
		}
		return text;
	}

	public static string StripHtmlToPlainText(string strHtml)
	{
		return StripHtmlToPlainText(strHtml, includingNbsp: false, includingNCR: false);
	}

	public static string MakeSafe(string strUnsafeHtml)
	{
		return GetSafeHtml(strUnsafeHtml, 1200, 1200, 576, null);
	}

	public unsafe static string GetSafeHtml(string strUnsafeHtml, int cpSrc, int cpDst, int grfosh, EditOrDropUrls urlHandlingCallback)
	{
		if (strUnsafeHtml == null || strUnsafeHtml.Length <= 0)
		{
			return string.Empty;
		}
		EnsureOSafeHtmlDllHasBeenLoaded();
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		byte[] bytes = unicodeEncoding.GetBytes(strUnsafeHtml);
		byte* ptr = null;
		int cbDst = 0;
		uint num = 0u;
		bool isSafeHtml = true;
		CASUtil.UnmanagedCodeSecurityPermission.Assert();
		try
		{
			string[] tagsToHandle = new string[1] { "LISTING" };
			int[] tagHandlingFlags = new int[1] { 514 };
			int tagHandlingCount = 1;
			int tagHandlingResultFlags = 0;
			num = ((!NativeMethods.OshFGetSafeHTMLAllocForManaged3(bytes, bytes.Length, cpSrc, &ptr, out cbDst, cpDst, grfosh, tagsToHandle, tagHandlingFlags, tagHandlingCount, out tagHandlingResultFlags, urlHandlingCallback, ref isSafeHtml)) ? 1u : 0u);
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
		if (num != 0)
		{
			if (ptr != null)
			{
				NativeMethods.OshFreePv(ptr);
			}
			throw new Exception(StringResourceManager.GetString("Exception_SafeHtmlWrapper_cs0"));
		}
		byte[] array = null;
		if (cbDst > 0)
		{
			array = new byte[cbDst];
			for (int i = 0; i < cbDst; i = checked(i + 1))
			{
				array[i] = ptr[i];
			}
			NativeMethods.OshFreePv(ptr);
			string text = new string(unicodeEncoding.GetChars(array));
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Replace("\u00a0", "&nbsp;");
				text = text.Replace("&#160;", "&nbsp;");
			}
			return text;
		}
		return string.Empty;
	}
}
