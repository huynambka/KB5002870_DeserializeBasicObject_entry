using System;
using System.Runtime.CompilerServices;
using Cil;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020B0 RID: 8368
	internal static class SPLogger
	{
		// Token: 0x060148B8 RID: 84152 RVA: 0x007F4480 File Offset: 0x007F2680
		static SPLogger()
		{
			try
			{
				SPLogger.Initialize();
			}
			catch (Exception ex)
			{
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36989090U), "Exception thrown in SPLogger::Initialize() {0}", new object[] { ex });
			}
		}

		// Token: 0x060148B9 RID: 84153 RVA: 0x007F44FC File Offset: 0x007F26FC
		private static void Initialize()
		{
		}

		// Token: 0x060148BA RID: 84154 RVA: 0x007F4500 File Offset: 0x007F2700
		public static void LogEvent(object e, SPLogLevel level = SPLogLevel.Information, [CallerMemberName] string memberName = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int lineNumber = 0)
		{
			if (!SPLogger.ShouldLog())
			{
				return;
			}
			SPLogger.SendVerboseExTraceTag(TaggingUtilities.ReserveTag(20998356U), "Attempting to log event in SPLogger", new object[0]);
			try
			{
				LogSiteInfo logSiteInfo = ((SPMonitoredScope.Current == null) ? LogSiteInfo.Get(memberName, filePath, lineNumber) : LogSiteInfo.Get(memberName, filePath, lineNumber, SPMonitoredScope.Current.Vector));
				SPLogger.instance.LogEvent(e, logSiteInfo, (Level)level);
				SPLogger.SendVerboseExTraceTag(TaggingUtilities.ReserveTag(20998358U), "Logged event in SPLogger", new object[0]);
			}
			catch (Exception ex)
			{
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(20998359U), "Exception thrown during SPLogger LogEvent: {0}", new object[] { ex });
			}
		}

		// Token: 0x060148BB RID: 84155 RVA: 0x007F45B4 File Offset: 0x007F27B4
		public static void Trace(Enum component, SPLogLevel level, string message, params object[] args)
		{
			if (SPLogger.ShouldLog())
			{
				SPLogger.instance.Trace(component, (Level)level, message, args);
			}
		}

		// Token: 0x060148BC RID: 84156 RVA: 0x007F45CB File Offset: 0x007F27CB
		private static bool ShouldLog()
		{
			return !SPKillSwitch.IsActivated(SPLogger.SPLoggerKillSwitch, "11/7/2017", "MI6 SPLogger") && SPLogger.instance != null;
		}

		// Token: 0x060148BD RID: 84157 RVA: 0x007F45F0 File Offset: 0x007F27F0
		internal static void SendVerboseExTraceTag(uint tag, string message, params object[] arguments)
		{
			ULS.SendTraceTag(tag, SPLogger.GetULSCat(), ULSTraceLevel.VerboseEx, message, arguments);
		}

		// Token: 0x060148BE RID: 84158 RVA: 0x007F4604 File Offset: 0x007F2804
		internal static void SendHighTraceTag(uint tag, string message, params object[] arguments)
		{
			ULS.SendTraceTag(tag, SPLogger.GetULSCat(), ULSTraceLevel.High, message, arguments);
		}

		// Token: 0x060148BF RID: 84159 RVA: 0x007F4615 File Offset: 0x007F2815
		private static ULSCat GetULSCat()
		{
			return ULSCat.msoulscat_WSS_General;
		}

		// Token: 0x0400D6BB RID: 54971
		private static ILogger instance = null;

		// Token: 0x0400D6BC RID: 54972
		private static readonly Guid SPLoggerKillSwitch = new Guid("494559c2-6713-4bdd-9149-6bafa1ea88b3");

		// Token: 0x0400D6BD RID: 54973
		private static readonly Guid SPLoggerUsingSiphonKillSwitch = new Guid("73a0beaf-6585-4efd-baed-f1983bd7044c");

		// Token: 0x0400D6BE RID: 54974
		private static readonly Guid SPLoggerInternalMetricsKillSwitch = new Guid("e65013de-9704-41a1-bead-35744eb2c8a6");
	}
}
