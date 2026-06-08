using System;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Monitoring;

public static class SearchCilLogger
{
	internal static void LogEvent(object e)
	{
		SPLogger.LogEvent(e, SPLogLevel.Information, "LogEvent", "d:\\dbs\\el\\zlt\\dev\\search\\managed\\lib\\OM\\Monitoring\\Passive\\SearchCilLogger.cs", 22);
	}

	internal static void LogEvent(object e, SPLogLevel level = SPLogLevel.Information, [CallerMemberName] string memberName = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int lineNumber = 0)
	{
		SPLogger.LogEvent(e, level, memberName, filePath, lineNumber);
	}

	internal static void Trace(Enum component, SPLogLevel level, string message, params object[] args)
	{
		SPLogger.Trace(component, level, message, args);
	}
}
