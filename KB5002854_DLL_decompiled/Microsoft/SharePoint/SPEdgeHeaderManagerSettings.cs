using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPEdgeHeaderManagerSettings
{
	internal const int DefaultExpirationSeconds = 120;

	internal const int DefaultHttpStatusLogLevel = 400;

	internal const long DefaultDurationMSLogLevel = 16000L;

	internal const string SPEdgeHeaderManagerExpirationSecondsOverrideKey = "SPEdgeHeaderManagerExpirationSecondsOverrideKey";

	internal const string SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey = "SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey";

	internal const string SPEdgeHeaderManagerDurationMSLogLevelOverrideKey = "SPEdgeHeaderManagerDurationMSLogLevelOverrideKey";

	private static int _expiratinSeconds = 120;

	private static int _httpStatusLogLevel = 400;

	private static long _DurationMSLogLevel = 16000L;

	private static bool initializedExpirationSeconds = false;

	private static bool initializedHttpStatusLogLevel = false;

	private static bool initializedDurationMSLogLevel = false;

	internal static int ExpirationSeconds
	{
		get
		{
			try
			{
				if (!initializedExpirationSeconds)
				{
					SPFarm local = SPFarm.Local;
					if (local != null && local.Properties != null && local.Properties.ContainsKey("SPEdgeHeaderManagerExpirationSecondsOverrideKey"))
					{
						int num = 120;
						bool flag = false;
						if (local.Properties["SPEdgeHeaderManagerExpirationSecondsOverrideKey"] is int)
						{
							num = (int)local.Properties["SPEdgeHeaderManagerExpirationSecondsOverrideKey"];
							flag = true;
						}
						if (flag && IsValidExpirationSeconds(num))
						{
							_expiratinSeconds = num;
						}
						else
						{
							ULS.SendTraceTag(20256096u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "_expiratinSeconds from SPFarm.Properties loaded with key {0} is not in valid range. Loading default {1} and continue", "SPEdgeHeaderManagerExpirationSecondsOverrideKey", 120);
						}
					}
					initializedExpirationSeconds = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256097u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Does not load _expiratinSeconds from SPFarm.Properties in SPEdgeHeaderManagerSettings. Loading default and continue", ex);
			}
			return _expiratinSeconds;
		}
	}

	internal static int HttpStatusLogLevel
	{
		get
		{
			try
			{
				if (!initializedHttpStatusLogLevel)
				{
					SPFarm local = SPFarm.Local;
					if (local != null && local.Properties != null && local.Properties.ContainsKey("SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey"))
					{
						int num = 400;
						bool flag = false;
						if (local.Properties["SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey"] is int)
						{
							num = (int)local.Properties["SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey"];
							flag = true;
						}
						if (flag && IsValidHttpStatusLogLevel(num))
						{
							_httpStatusLogLevel = num;
						}
						else
						{
							ULS.SendTraceTag(20324736u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "_httpStatusLogLevel from SPFarm.Properties loaded with key {0} is not in valid range. Loading default {1} and continue", "SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey", 400);
						}
					}
					initializedHttpStatusLogLevel = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20324737u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Does not load _httpStatusLogLevel from SPFarm.Properties in SPEdgeHeaderManagerSettings. Loading default and continue", ex);
			}
			return _httpStatusLogLevel;
		}
	}

	internal static long DurationMSLogLevel
	{
		get
		{
			try
			{
				if (!initializedDurationMSLogLevel)
				{
					SPFarm local = SPFarm.Local;
					if (local != null && local.Properties != null && local.Properties.ContainsKey("SPEdgeHeaderManagerDurationMSLogLevelOverrideKey"))
					{
						int num = 16000;
						bool flag = false;
						if (local.Properties["SPEdgeHeaderManagerDurationMSLogLevelOverrideKey"] is int)
						{
							num = (int)local.Properties["SPEdgeHeaderManagerDurationMSLogLevelOverrideKey"];
							flag = true;
						}
						if (flag && IsValidDurationMSLogLevel(num))
						{
							_DurationMSLogLevel = num;
						}
						else
						{
							ULS.SendTraceTag(20324738u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "_DurationMSLogLevel from SPFarm.Properties loaded with key {0} is not in valid range. Loading default {1} and continue", "SPEdgeHeaderManagerDurationMSLogLevelOverrideKey", 16000L);
						}
					}
					initializedExpirationSeconds = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20324739u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Does not load _DurationMSLogLevel from SPFarm.Properties in SPEdgeHeaderManagerSettings. Loading default and continue", ex);
			}
			return _DurationMSLogLevel;
		}
	}

	internal static bool IsValidExpirationSeconds(int seconds)
	{
		if (1 <= seconds && seconds <= 86400)
		{
			return true;
		}
		return false;
	}

	internal static bool IsValidHttpStatusLogLevel(int httpStatusLoglevel)
	{
		if (0 <= httpStatusLoglevel && httpStatusLoglevel <= 800)
		{
			return true;
		}
		return false;
	}

	internal static bool IsValidDurationMSLogLevel(int DurationMSLogLevel)
	{
		if (0 <= DurationMSLogLevel && DurationMSLogLevel <= 900000)
		{
			return true;
		}
		return false;
	}
}
