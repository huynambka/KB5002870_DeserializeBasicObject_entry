using System;
using System.Diagnostics;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class PortalLog
{
	private PortalLog()
	{
	}

	[Conditional("DEBUG")]
	public static void LaunchWatson(Exception ex)
	{
	}

	[Conditional("DEBUG")]
	public static void LaunchWatsonTag(int tagID, ULSCat categoryID, Exception ex)
	{
	}

	public static void ShipLaunchWatson(Exception ex)
	{
	}

	public static void ShipLaunchWatsonTag(int tagID, ULSCat categoryID, Exception ex)
	{
	}

	public static void ShipLaunchWatson(Exception ex, string strExceptionContextInformationToLog)
	{
	}

	public static void ShipLaunchWatsonTag(int tagID, ULSCat categoryID, Exception ex, string strExceptionContextInformationToLog)
	{
	}

	[Conditional("DEBUG")]
	public static void DebugLogString(PortalLogLevel Level, string format, params object[] Data)
	{
	}

	[Conditional("DEBUG")]
	public static void DebugLogStringTag(int tagID, ULSCat categoryID, PortalLogLevel level, string format, params object[] args)
	{
	}

	public static bool ShouldLog(PortalLogLevel Level)
	{
		return false;
	}

	public static bool ShouldLog(PortalLogLevel level, ULSCat categoryID)
	{
		return false;
	}

	public static void LogString(string format, params object[] args)
	{
	}

	public static void LogStringTag(int tag, ULSCat categoryID, string format, params object[] args)
	{
	}

	public static void EnterFunction(string s)
	{
	}

	public static void EnterFunctionTag(int tag, ULSCat categoryID, string s)
	{
	}

	public static void LeaveFunction(string s)
	{
	}

	public static void LeaveFunctionTag(int tag, ULSCat categoryID, string s)
	{
	}
}
