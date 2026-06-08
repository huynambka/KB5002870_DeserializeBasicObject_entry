using System;
using System.Runtime.CompilerServices;
using Cil;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

internal static class SPLogger
{
	private static ILogger instance;

	private static readonly Guid SPLoggerKillSwitch;

	private static readonly Guid SPLoggerUsingSiphonKillSwitch;

	private static readonly Guid SPLoggerInternalMetricsKillSwitch;

	static SPLogger()
	{
		instance = null;
		SPLoggerKillSwitch = new Guid("494559c2-6713-4bdd-9149-6bafa1ea88b3");
		SPLoggerUsingSiphonKillSwitch = new Guid("73a0beaf-6585-4efd-baed-f1983bd7044c");
		SPLoggerInternalMetricsKillSwitch = new Guid("e65013de-9704-41a1-bead-35744eb2c8a6");
		try
		{
			Initialize();
		}
		catch (Exception ex)
		{
			SendHighTraceTag(TaggingUtilities.ReserveTag(36989090u), "Exception thrown in SPLogger::Initialize() {0}", ex);
		}
	}

	private static void Initialize()
	{
	}

	public static void LogEvent(object e, SPLogLevel level = SPLogLevel.Information, [CallerMemberName] string memberName = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int lineNumber = 0)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!ShouldLog())
		{
			return;
		}
		SendVerboseExTraceTag(TaggingUtilities.ReserveTag(20998356u), "Attempting to log event in SPLogger");
		try
		{
			LogSiteInfo val = LogSiteInfo.Get(memberName, filePath, lineNumber);
			instance.LogEvent(e, val, (Level)level);
			SendVerboseExTraceTag(TaggingUtilities.ReserveTag(20998358u), "Logged event in SPLogger");
		}
		catch (Exception ex)
		{
			SendHighTraceTag(TaggingUtilities.ReserveTag(20998359u), "Exception thrown during SPLogger LogEvent: {0}", ex);
		}
	}

	public static void Trace(Enum component, SPLogLevel level, string message, params object[] args)
	{
		if (ShouldLog())
		{
			instance.Trace(component, (Level)level, message, args);
		}
	}

	private static bool ShouldLog()
	{
		if (!SPKillSwitch.IsActivated(SPLoggerKillSwitch, "11/7/2017", "MI6 SPLogger"))
		{
			return instance != null;
		}
		return false;
	}

	internal static void SendVerboseExTraceTag(uint tag, string message, params object[] arguments)
	{
		ULS.SendTraceTag(tag, GetULSCat(), ULSTraceLevel.VerboseEx, message, arguments);
	}

	internal static void SendHighTraceTag(uint tag, string message, params object[] arguments)
	{
		ULS.SendTraceTag(tag, GetULSCat(), ULSTraceLevel.High, message, arguments);
	}

	private static ULSCat GetULSCat()
	{
		return ULSCat.msoulscat_DLC_Reporting;
	}
}
