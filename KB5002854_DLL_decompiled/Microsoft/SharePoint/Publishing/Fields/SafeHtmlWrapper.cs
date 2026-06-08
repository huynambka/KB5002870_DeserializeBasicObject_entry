using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Fields;

[SuppressUnmanagedCodeSecurity]
internal class SafeHtmlWrapper
{
	internal class OSafeHtmFlags
	{
		public const int OshgrfDefault = 0;

		public const int OshgrfDropTag = 2;

		public const int OshgrfDropUrlAttribute = 1;

		public const int OshgrfSilentDrop = 512;

		public const int OshgrfAllowTargetBlank = 16777216;

		public const int OshfAllowIframe = 16;
	}

	private class OSafeHtm
	{
		internal class Flag
		{
			public const int OshfDefault = 0;

			public const int OshfHighSecurity = 1;

			public const int OshfPlainTextSecurity = 2;

			public const int OshfNoSecurity = 4;

			public const int OshfNoHtmlEscaping = 8;

			public const int OshfAllowIframe = 16;

			public const int OshfNoAllowPosition = 32;

			public const int OshfFragment = 64;

			public const int OshfMsallowclip = 128;

			public const int OshfMarkChangedTags = 256;

			public const int OshfNoWriteBOM = 512;

			public const int OshfWriteDoctype = 1024;

			public const int OshfTerminateWithZero = 2048;

			public const int OshfDebugNoPopup = 8192;

			public const int OshfDebugNoAssert = 16384;

			public const int OshfDebugNoReport = 32768;

			public const int OshfDebugOutputHigh = 65536;

			public const int OshfDebugOutputMedium = 131072;

			public const int OshfDebugOutputLow = 262144;

			public const int OshfInputIsCSS = 524288;

			public const int OshfInputIsURL = 1048576;

			public const int OshfNoPunycodeURL = 2097152;

			public const int OshfAllowURLInCSS = 4194304;

			public const int OshfNoPrettyPrint = 8388608;

			public const int OshfAllowTargetBlank = 16777216;

			public const int OshfExternalScopeCSS = 33554432;

			public const int OshfNoNormalizDLL = 67108864;

			public const int OshfCustomStringCSS = 134217728;

			public const int OshfOutputIsXHTML = 268435456;

			public const int OshfExtraHtmlNCR = int.MinValue;
		}

		internal class CodePage
		{
			public const int OshcpJapan = 932;

			public const int OshcpChina = 936;

			public const int OshcpKorea = 949;

			public const int OshcpTaiwan = 950;

			public const int OshcpUnicodeLittle = 1200;

			public const int OshcpUnicodeBig = 1201;

			public const int OshcpEastEurope = 1250;

			public const int OshcpRussian = 1251;

			public const int OshcpWestEurope = 1252;

			public const int OshcpGreek = 1253;

			public const int OshcpTurkish = 1254;

			public const int OshcpHebrew = 1255;

			public const int OshcpArabic = 1256;

			public const int OshcpBaltic = 1257;

			public const int OshcpVietnamese = 1258;

			public const int OshcpASCII = 20127;

			public const int OshcpRussianKOI8R = 20866;

			public const int OshcpISOLatin1 = 28591;

			public const int OshcpISOEastEurope = 28592;

			public const int OshcpISOTurkish = 28593;

			public const int OshcpISOBaltic = 28594;

			public const int OshcpISORussian = 28595;

			public const int OshcpISOArabic = 28596;

			public const int OshcpISOGreek = 28597;

			public const int OshcpISOHebrew = 28598;

			public const int OshcpISOTurkish2 = 28599;

			public const int OshcpISOLatin9 = 28605;

			public const int OshcpHebrewLog = 38598;

			public const int OshcpUser = 50000;

			public const int OshcpAutoALL = 50001;

			public const int OshcpJapanNHK = 50220;

			public const int OshcpJapanESC = 50221;

			public const int OshcpJapanSIO = 50222;

			public const int OshcpKoreaISO = 50225;

			public const int OshcpTaiwanISO = 50227;

			public const int OshcpChinaISO = 50229;

			public const int OshcpAutoJapan = 50932;

			public const int OshcpAutoChina = 50936;

			public const int OshcpAutoKorea = 50949;

			public const int OshcpAutoTaiwan = 50950;

			public const int OshcpAutoRussian = 51251;

			public const int OshcpAutoGreek = 51253;

			public const int OshcpAutoArabic = 51256;

			public const int OshcpJapanEUC = 51932;

			public const int OshcpChinaEUC = 51936;

			public const int OshcpKoreaEUC = 51949;

			public const int OshcpTaiwanEUC = 51950;

			public const int OshcpChinaHZ = 52936;

			public const int OshcpUTF7 = 65000;

			public const int OshcpUTF8 = 65001;

			public const int OshcpUnicode = 1200;

			public const int OshcpACP = 0;

			public const int OshcpUnknown = -1;
		}
	}

	internal class NativeMethods
	{
		[DllImport("osafehtm.dll")]
		internal unsafe static extern bool OshFGetSafeHTMLAllocForManaged3(byte[] htmlSourceBytes, int htmlSourceBytesSize, int htmlSourceCodePage, byte** htmlReturnedBytes, out int htmlReturnedBytesSize, int convertToDestinationCodePage, int safeHtmlBehaviorFlags, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] tagsToHandle, int[] tagHandlingFlags, int tagHandlingCount, out int tagHandlingResultFlags, [MarshalAs(UnmanagedType.FunctionPtr)] EditOrDropUrlsDelegate urlHandlingCallback, out bool isSafeHtml);

		[DllImport("osafehtm.dll")]
		internal unsafe static extern void OshFreePv(void* pv);

		[DllImport("osafehtm.dll")]
		internal static extern int OshGetHtmlElementIndex([MarshalAs(UnmanagedType.LPWStr)] string tagName);

		[DllImport("osafehtm.dll")]
		internal static extern int OshGetHtmlAttributeIndex([MarshalAs(UnmanagedType.LPWStr)] string attributeName);

		[DllImport("osafehtm.dll")]
		internal static extern int OshGetSvgElementIndex([MarshalAs(UnmanagedType.LPWStr)] string tagName);

		[DllImport("osafehtm.dll")]
		internal static extern int OshGetSvgAttributeIndex([MarshalAs(UnmanagedType.LPWStr)] string attributeName);

		private NativeMethods()
		{
		}
	}

	internal class UrlHandler
	{
		private const int ItagUnknown = -1;

		private static readonly int ItagIframe;

		private static readonly int IargSrc;

		private static readonly int ItagStyle;

		private static readonly int IargStyle;

		private static readonly int ItagSvgStyle;

		private static readonly int IargSvgStyle;

		private bool onlyUrlsInThisSite;

		private Guid guidOfThisSite;

		private bool urlsWereDropped;

		private static readonly IntPtr quote;

		internal bool UrlsWereDropped => urlsWereDropped;

		static UrlHandler()
		{
			quote = Marshal.StringToCoTaskMemAnsi("\"");
			EnsureOSafeHtmlDllHasBeenLoaded();
			ItagIframe = NativeMethods.OshGetHtmlElementIndex("iframe");
			IargSrc = NativeMethods.OshGetHtmlAttributeIndex("src");
			ItagStyle = NativeMethods.OshGetHtmlElementIndex("style");
			IargStyle = NativeMethods.OshGetHtmlAttributeIndex("style");
			ItagSvgStyle = NativeMethods.OshGetSvgElementIndex("style");
			IargSvgStyle = NativeMethods.OshGetSvgAttributeIndex("style");
		}

		internal UrlHandler(bool onlyUrlsInThisSite, Guid guid)
		{
			this.onlyUrlsInThisSite = onlyUrlsInThisSite;
			guidOfThisSite = guid;
		}

		internal bool EditOrDropUrls(IntPtr unusedPointer, int tag, int arg, ref bool drop, ref bool free, IntPtr urlIn, int urlInLength, ref IntPtr urlOut, ref int urlOutLength)
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Expected O, but got Unknown
			string input = Marshal.PtrToStringUni(urlIn, urlInLength);
			input = new Regex("^\\s+").Replace(input, "");
			if (input.Length == 0)
			{
				return true;
			}
			if (tag != ItagIframe || arg != IargSrc)
			{
				if (drop)
				{
					if (tag != -1 && tag != ItagStyle && tag != ItagSvgStyle && arg != IargStyle && arg != IargSvgStyle && IsRemoteFileUrl(input))
					{
						drop = false;
					}
					else
					{
						SetUrlOut(ref urlOut, ref urlOutLength, ref drop, ref free);
					}
				}
				else if (input.IndexOf("mailto:", StringComparison.OrdinalIgnoreCase) != 0 && input.IndexOf("news:", StringComparison.OrdinalIgnoreCase) != 0)
				{
					if (input.IndexOf("://", StringComparison.Ordinal) == -1)
					{
						if (input[0] != '/' && input[0] != '#')
						{
							SetUrlOut(ref urlOut, ref urlOutLength, ref drop, ref free);
							urlsWereDropped = true;
						}
					}
					else if (onlyUrlsInThisSite)
					{
						Guid guid;
						try
						{
							SPSite val = new SPSite(input);
							try
							{
								guid = val.ID;
							}
							finally
							{
								((IDisposable)val)?.Dispose();
							}
						}
						catch (FileNotFoundException)
						{
							guid = Guid.Empty;
						}
						if (guidOfThisSite != guid)
						{
							SetUrlOut(ref urlOut, ref urlOutLength, ref drop, ref free);
							urlsWereDropped = true;
						}
					}
				}
			}
			return true;
		}

		private static void SetUrlOut(ref IntPtr urlOut, ref int urlOutLength, ref bool drop, ref bool free)
		{
			urlOut = quote;
			urlOutLength = 1;
			drop = false;
			free = false;
		}

		private static bool IsRemoteFileUrl(string url)
		{
			Regex regex = new Regex("^file://[a-zA-Z]:\\\\");
			if (url.IndexOf("file://", StringComparison.OrdinalIgnoreCase) == 0 && url.IndexOf("file:///", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return !regex.IsMatch(url);
			}
			return false;
		}
	}

	private static IntPtr safeHtmDllHandle = (IntPtr)0;

	private static void EnsureOSafeHtmlDllHasBeenLoaded()
	{
		if (safeHtmDllHandle == (IntPtr)0)
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("\\bin\\oSafeHtm.dll");
			safeHtmDllHandle = SecureLibrary.Load(currentGenericSetupPath);
			if (safeHtmDllHandle == IntPtr.Zero)
			{
				Win32Exception ex = new Win32Exception();
				ULS.SendTraceTag(913323127u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "LoadLibrary on DLL '{0}' failed, GetLastError == {1}", currentGenericSetupPath, ex.ErrorCode);
				ULSEvent.eventCmsHtmlEditorCouldNotLoadOsafe_sss.Send(ex.ErrorCode.ToString(CultureInfo.InvariantCulture), currentGenericSetupPath, ex.Message);
				throw ex;
			}
		}
	}

	public static string MakeSafe(string stylecopStringUnsafeHtml, Hashtable tagsAndFlags, out int tagHandlingResultFlags, bool onlyUrlsInThisSite, Guid guidOfThisSite, out bool urlsWereDropped, int safeHtmlBehaviorFlags)
	{
		bool isSafeHtml;
		return GetSafeHtml(stylecopStringUnsafeHtml, -2147483072 | safeHtmlBehaviorFlags, tagsAndFlags, out tagHandlingResultFlags, handleUrls: true, onlyUrlsInThisSite, guidOfThisSite, out urlsWereDropped, out isSafeHtml);
	}

	private unsafe static string GetSafeHtml(string stylecopStringUnsafeHtml, int safeHtmlBehaviorFlags, Hashtable tagsAndFlags, out int tagHandlingResultFlags, bool handleUrls, bool onlyUrlsInThisSite, Guid guidOfThisSite, out bool urlsWereDropped, out bool isSafeHtml)
	{
		tagHandlingResultFlags = 0;
		urlsWereDropped = false;
		isSafeHtml = true;
		if (stylecopStringUnsafeHtml == null || stylecopStringUnsafeHtml.Length <= 0)
		{
			return string.Empty;
		}
		EnsureOSafeHtmlDllHasBeenLoaded();
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		byte[] bytes = unicodeEncoding.GetBytes(stylecopStringUnsafeHtml);
		string[] array = null;
		int[] array2 = null;
		int num = 0;
		checked
		{
			if (tagsAndFlags != null && tagsAndFlags.Count > 0)
			{
				num = tagsAndFlags.Count;
				array = new string[num];
				array2 = new int[num];
				IDictionaryEnumerator enumerator = tagsAndFlags.GetEnumerator();
				int num2 = 0;
				while (enumerator.MoveNext())
				{
					array[num2] = (string)enumerator.Key;
					array2[num2] = (int)enumerator.Value;
					num2++;
				}
			}
			byte* ptr = null;
			int htmlReturnedBytesSize = 0;
			EditOrDropUrlsDelegate urlHandlingCallback = null;
			UrlHandler urlHandler = null;
			if (handleUrls)
			{
				urlHandler = new UrlHandler(onlyUrlsInThisSite, guidOfThisSite);
				urlHandlingCallback = urlHandler.EditOrDropUrls;
			}
			if (!NativeMethods.OshFGetSafeHTMLAllocForManaged3(bytes, bytes.Length, 1200, &ptr, out htmlReturnedBytesSize, 1200, safeHtmlBehaviorFlags | 0x4000000, array, array2, num, out tagHandlingResultFlags, urlHandlingCallback, out isSafeHtml))
			{
				ULS.SendTraceTag(926443118u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "An error occured in SafeHtml while processing this html: '{0}'", stylecopStringUnsafeHtml);
				ULSEvent.eventCmsHtmlEditorCouldNotProcessHtml_s.Send(stylecopStringUnsafeHtml);
				throw new SafeHtmlWrapperException(Resources.GetString("SafeHtmlWrapperExceptionMessage"));
			}
			if (urlHandler != null)
			{
				urlsWereDropped = urlHandler.UrlsWereDropped;
			}
			else
			{
				urlsWereDropped = (tagHandlingResultFlags & 1) != 0;
			}
			byte[] array3 = null;
			if (htmlReturnedBytesSize > 0)
			{
				array3 = new byte[htmlReturnedBytesSize];
				for (int i = 0; i < htmlReturnedBytesSize; i++)
				{
					array3[i] = ptr[i];
				}
				NativeMethods.OshFreePv(ptr);
				string text = new string(unicodeEncoding.GetChars(array3));
				return text.Replace("\u00a0", "&nbsp;");
			}
			return string.Empty;
		}
	}
}
