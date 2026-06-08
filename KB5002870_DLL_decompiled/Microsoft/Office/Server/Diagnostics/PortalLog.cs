using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PortalLog
{
	private PortalLog()
	{
	}

	[Conditional("DEBUG")]
	public static void LaunchWatson(Exception ex)
	{
		ULS.SendExceptionTag(942765680u, ULSCat.msoulscat_OSRV_General, ex);
	}

	[Conditional("DEBUG")]
	internal static void LaunchWatsonTag(uint tagID, ULSCat categoryID, Exception ex)
	{
		ULS.SendExceptionTag(tagID, categoryID, ex);
	}

	public static void ShipLaunchWatson(Exception ex)
	{
		ULS.SendExceptionTag(942765681u, ULSCat.msoulscat_OSRV_General, ex);
	}

	internal static void ShipLaunchWatsonTag(uint tagID, ULSCat categoryID, Exception ex)
	{
		ULS.SendExceptionTag(tagID, categoryID, ex);
	}

	public static void ShipLaunchWatson(Exception ex, string strExceptionContextInformationToLog)
	{
		ULS.SendExceptionTag(942765682u, ULSCat.msoulscat_OSRV_General, ex, "{0}", strExceptionContextInformationToLog);
	}

	internal static void ShipLaunchWatsonTag(uint tagID, ULSCat categoryID, Exception ex, string strExceptionContextInformationToLog)
	{
		ULS.SendExceptionTag(tagID, categoryID, ex, "{0}", strExceptionContextInformationToLog);
	}

	[Conditional("DEBUG")]
	public static void DebugLogString(PortalLogLevel Level, string format, params object[] Data)
	{
		if (ShouldLog(Level) && format != null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, format, Data);
			ULS.SendTraceTag(942765683u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "{0}", text);
		}
	}

	[Conditional("DEBUG")]
	internal static void DebugLogStringTag(uint tagID, ULSCat categoryID, PortalLogLevel level, string format, params object[] args)
	{
		if (ShouldLog(level) && format != null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, format, args);
			ULS.SendTraceTag(tagID, categoryID, ULSTraceLevel.Verbose, "{0}", text);
		}
	}

	public static bool ShouldLog(PortalLogLevel Level)
	{
		return ULS.ShouldTrace(ULSCat.msoulscat_Unknown, (ULSTraceLevel)Level);
	}

	internal static bool ShouldLog(PortalLogLevel level, ULSCat categoryID)
	{
		return ULS.ShouldTrace(categoryID, (ULSTraceLevel)level);
	}

	public static void LogString(string format, params object[] args)
	{
		try
		{
			if (format != null)
			{
				string text = ((args == null) ? format : string.Format(CultureInfo.InvariantCulture, format, args));
				ULS.SendTraceTag(942765684u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "{0}", text);
			}
		}
		catch
		{
		}
	}

	internal static void LogStringTag(uint tagID, ULSCat categoryID, string format, params object[] args)
	{
		try
		{
			if (format != null)
			{
				string text = ((args == null) ? format : string.Format(CultureInfo.InvariantCulture, format, args));
				ULS.SendTraceTag(tagID, categoryID, ULSTraceLevel.High, "{0}", text);
			}
		}
		catch
		{
		}
	}

	public static void EnterFunction(string s)
	{
		string text = "Entering: ";
		ULS.SendTraceTag(942765685u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "{0}", text + s);
	}

	internal static void EnterFunctionTag(uint tagID, ULSCat categoryID, string s)
	{
		string text = "Entering: ";
		ULS.SendTraceTag(tagID, categoryID, ULSTraceLevel.Verbose, "{0}", text + s);
	}

	public static void LeaveFunction(string s)
	{
		string text = "Leaving: ";
		ULS.SendTraceTag(942765686u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "{0}", text + s);
	}

	internal static void LeaveFunctionTag(uint tagID, ULSCat categoryID, string s)
	{
		string text = "Leaving: ";
		ULS.SendTraceTag(tagID, categoryID, ULSTraceLevel.Verbose, "{0}", text + s);
	}
}
