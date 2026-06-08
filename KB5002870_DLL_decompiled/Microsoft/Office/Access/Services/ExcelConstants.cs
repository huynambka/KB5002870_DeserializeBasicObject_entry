using System;
using System.Collections.Generic;
using System.Security.Principal;

namespace Microsoft.Office.Access.Services;

internal static class ExcelConstants
{
	internal const int MaxRow = 1048575;

	internal const int MaxColumn = 16383;

	internal const int MaxNumOfRows = 1048576;

	internal const int MaxNumOfColumns = 16384;

	internal const int MaxSharePointUserTokenLength = 131072;

	internal const int StringArgumentMaxLength = 32768;

	internal const int InvalidRowColumn = int.MinValue;

	internal const int MaxBorderWidthPixels = 3;

	internal const int MinImageWidth = 4;

	internal const int MaxImageWidth = 4096;

	internal const int MinImageHeight = 4;

	internal const int MaxImageHeight = 4096;

	internal const int MaxNumberImageDims = 5;

	internal const int MinThrottlingLogInterval = 60;

	internal const int LoadedRowColumn = -1;

	internal const int RowColumnNada = -1;

	internal const int SearchFilterStringMaxLength = 255;

	internal const int SheetNameStringMaxLength = 31;

	internal const int NamedRangeStringMaxLength = 255;

	internal const int NamedRangeArgumentStringMaxLength = 287;

	internal const string TracedTimeFormat = "HH:mm:ss.ffffff";

	internal const string TracedDateTimeFormat = "MM/dd/yyyy HH:mm:ss.ffffff";

	internal const int AutoFilterItemMax = 1000;

	internal const int AutoFilterTop10MaxItems = 500;

	internal const int MaxCopyPasteLength = 102400;

	internal const string PngImageType = "png";

	internal const string JpgImageType = "jpg";

	internal const string PngImageExt = ".png";

	internal const string GifImageExt = ".gif";

	internal const string JpgImageExt = ".jpg";

	internal const string TifImageExt = ".tif";

	internal const string EmfImageExt = ".emf";

	internal const string WmfImageExt = ".wmf";

	internal const string BmpImageExt = ".bmp";

	internal const string UnknownImageExt = ".dat";

	internal const string PngMimeType = "x-png";

	internal const string JpgMimeType = "jpeg";

	internal const string Image = "image";

	internal const string Chart = "chart";

	internal const string ConditionalFormatingImage = "cf";

	internal const string WorkbookXlsxExtension = ".xlsx";

	internal const string WorkbookXlsbExtension = ".xlsb";

	internal const string WorkbookXlsmExtension = ".xlsm";

	internal const string WorkbookXlsExtension = ".xls";

	internal const string WorkbookCacheFileExtension = ".xlserver";

	internal const string ChartCacheFileExtension = ".png";

	internal const string SavedWorkbookCacheFileExtension = ".xlsrvsav";

	internal const string RangeCacheFileExtension = ".xlsrvrng";

	internal const byte OutlineLevelMin = 1;

	internal const byte OutlineLevelMax = 8;

	internal const string Slash = "/";

	internal const string Dot = ".";

	internal const int LcidTha = 1054;

	internal const int LcidHongKong = 3076;

	internal const int LcidTaiwan = 1028;

	internal const int LcidKorea = 1042;

	internal const int LcidJapan = 1041;

	internal const int LcidChina = 2052;

	internal const int LcidUSA = 1033;

	internal const int FourYears = 1461;

	internal const int Offset1904 = 1462;

	internal const string FindFilterWildcard = "*";

	internal const string FindFilterEscapedWildcard = "~*";

	internal const int DeadlockTimeoutInMillisec = 540000;

	internal const int OperationQueueLimitCheckLength = 60;

	internal const int LoadBalancerMonitorHealthScoreIntervalInSeconds = 15;

	internal const int LoadBalancerServerListUpdateIntervalInSeconds = 30;

	internal const int LoadBalancerMaxServerRetries = 3;

	internal const int ExcelServiceProxyCloseTimeout = 10000;

	internal const int LoadBalancerMaxFallbackServers = 3;

	internal static readonly string[] ImageCacheFilePatterns = new string[8] { ".png", ".gif", ".jpg", ".tif", ".emf", ".wmf", ".bmp", ".dat" };

	internal static readonly KeyValuePair<string, string>[] MapImageTypeToMimeType = new KeyValuePair<string, string>[2]
	{
		new KeyValuePair<string, string>("png", "x-png"),
		new KeyValuePair<string, string>("jpg", "jpeg")
	};

	internal static readonly string[] UnsupportedImageExtensions = new string[4] { ".emf", ".wmf", ".tif", ".dat" };

	internal static readonly string[] SupportedWorkbookExtensions = new string[3] { ".xlsx", ".xlsb", ".xlsm" };

	internal static readonly DateTime MinExcelDate = new DateTime(1900, 1, 1, 0, 0, 0);

	internal static readonly DateTime MaxExcelDate = new DateTime(9999, 12, 31, 23, 59, 59);

	internal static readonly string SpecialHttp = Uri.UriSchemeHttp + "://";

	internal static readonly string SpecialHttps = Uri.UriSchemeHttps + "://";

	internal static readonly SecurityIdentifier AnonymousUserSecurityIdentifier = new SecurityIdentifier(WellKnownSidType.AnonymousSid, null);

	internal static readonly SecurityIdentifier FormsAuthSecurityIdentifier = new SecurityIdentifier(WellKnownSidType.NullSid, null);
}
