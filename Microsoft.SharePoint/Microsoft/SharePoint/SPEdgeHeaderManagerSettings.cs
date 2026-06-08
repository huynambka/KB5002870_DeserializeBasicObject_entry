using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001A62 RID: 6754
	internal class SPEdgeHeaderManagerSettings
	{
		// Token: 0x06010EE0 RID: 69344 RVA: 0x0068E44D File Offset: 0x0068C64D
		internal static bool IsValidExpirationSeconds(int seconds)
		{
			return 1 <= seconds && seconds <= 86400;
		}

		// Token: 0x06010EE1 RID: 69345 RVA: 0x0068E45E File Offset: 0x0068C65E
		internal static bool IsValidHttpStatusLogLevel(int httpStatusLoglevel)
		{
			return 0 <= httpStatusLoglevel && httpStatusLoglevel <= 800;
		}

		// Token: 0x06010EE2 RID: 69346 RVA: 0x0068E46F File Offset: 0x0068C66F
		internal static bool IsValidDurationMSLogLevel(int DurationMSLogLevel)
		{
			return 0 <= DurationMSLogLevel && DurationMSLogLevel <= 900000;
		}

		// Token: 0x17005388 RID: 21384
		// (get) Token: 0x06010EE3 RID: 69347 RVA: 0x0068E480 File Offset: 0x0068C680
		internal static int ExpirationSeconds
		{
			get
			{
				try
				{
					if (!SPEdgeHeaderManagerSettings.initializedExpirationSeconds)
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
							if (flag && SPEdgeHeaderManagerSettings.IsValidExpirationSeconds(num))
							{
								SPEdgeHeaderManagerSettings._expiratinSeconds = num;
							}
							else
							{
								ULS.SendTraceTag(20256096U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "_expiratinSeconds from SPFarm.Properties loaded with key {0} is not in valid range. Loading default {1} and continue", new object[] { "SPEdgeHeaderManagerExpirationSecondsOverrideKey", 120 });
							}
						}
						SPEdgeHeaderManagerSettings.initializedExpirationSeconds = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20256097U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Does not load _expiratinSeconds from SPFarm.Properties in SPEdgeHeaderManagerSettings. Loading default and continue", new object[] { ex });
				}
				return SPEdgeHeaderManagerSettings._expiratinSeconds;
			}
		}

		// Token: 0x17005389 RID: 21385
		// (get) Token: 0x06010EE4 RID: 69348 RVA: 0x0068E58C File Offset: 0x0068C78C
		internal static int HttpStatusLogLevel
		{
			get
			{
				try
				{
					if (!SPEdgeHeaderManagerSettings.initializedHttpStatusLogLevel)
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
							if (flag && SPEdgeHeaderManagerSettings.IsValidHttpStatusLogLevel(num))
							{
								SPEdgeHeaderManagerSettings._httpStatusLogLevel = num;
							}
							else
							{
								ULS.SendTraceTag(20324736U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "_httpStatusLogLevel from SPFarm.Properties loaded with key {0} is not in valid range. Loading default {1} and continue", new object[] { "SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey", 400 });
							}
						}
						SPEdgeHeaderManagerSettings.initializedHttpStatusLogLevel = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20324737U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Does not load _httpStatusLogLevel from SPFarm.Properties in SPEdgeHeaderManagerSettings. Loading default and continue", new object[] { ex });
				}
				return SPEdgeHeaderManagerSettings._httpStatusLogLevel;
			}
		}

		// Token: 0x1700538A RID: 21386
		// (get) Token: 0x06010EE5 RID: 69349 RVA: 0x0068E6A4 File Offset: 0x0068C8A4
		internal static long DurationMSLogLevel
		{
			get
			{
				try
				{
					if (!SPEdgeHeaderManagerSettings.initializedDurationMSLogLevel)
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
							if (flag && SPEdgeHeaderManagerSettings.IsValidDurationMSLogLevel(num))
							{
								SPEdgeHeaderManagerSettings._DurationMSLogLevel = (long)num;
							}
							else
							{
								ULS.SendTraceTag(20324738U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "_DurationMSLogLevel from SPFarm.Properties loaded with key {0} is not in valid range. Loading default {1} and continue", new object[] { "SPEdgeHeaderManagerDurationMSLogLevelOverrideKey", 16000L });
							}
						}
						SPEdgeHeaderManagerSettings.initializedExpirationSeconds = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20324739U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Does not load _DurationMSLogLevel from SPFarm.Properties in SPEdgeHeaderManagerSettings. Loading default and continue", new object[] { ex });
				}
				return SPEdgeHeaderManagerSettings._DurationMSLogLevel;
			}
		}

		// Token: 0x0400AD7D RID: 44413
		internal const int DefaultExpirationSeconds = 120;

		// Token: 0x0400AD7E RID: 44414
		internal const int DefaultHttpStatusLogLevel = 400;

		// Token: 0x0400AD7F RID: 44415
		internal const long DefaultDurationMSLogLevel = 16000L;

		// Token: 0x0400AD80 RID: 44416
		internal const string SPEdgeHeaderManagerExpirationSecondsOverrideKey = "SPEdgeHeaderManagerExpirationSecondsOverrideKey";

		// Token: 0x0400AD81 RID: 44417
		internal const string SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey = "SPEdgeHeaderManagerHttpStatusLogLevelOverrideKey";

		// Token: 0x0400AD82 RID: 44418
		internal const string SPEdgeHeaderManagerDurationMSLogLevelOverrideKey = "SPEdgeHeaderManagerDurationMSLogLevelOverrideKey";

		// Token: 0x0400AD83 RID: 44419
		private static int _expiratinSeconds = 120;

		// Token: 0x0400AD84 RID: 44420
		private static int _httpStatusLogLevel = 400;

		// Token: 0x0400AD85 RID: 44421
		private static long _DurationMSLogLevel = 16000L;

		// Token: 0x0400AD86 RID: 44422
		private static bool initializedExpirationSeconds = false;

		// Token: 0x0400AD87 RID: 44423
		private static bool initializedHttpStatusLogLevel = false;

		// Token: 0x0400AD88 RID: 44424
		private static bool initializedDurationMSLogLevel = false;
	}
}
