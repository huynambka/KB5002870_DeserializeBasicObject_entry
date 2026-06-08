namespace Microsoft.Office.Access.Services.MossHost;

internal class SafeHtmlFlags
{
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

	private SafeHtmlFlags()
	{
	}
}
