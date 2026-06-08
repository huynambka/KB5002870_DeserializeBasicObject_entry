using System;
using System.Collections.Generic;
using System.Diagnostics;
using Common;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class WacExceptionReporting
{
	private static IWacExceptionReportingAdapter _exceptionReportingAdapter;

	public static void ReportClientException(string productName, string message, string filename, int lineNumber, int columnNumber, string client, string stack, string clientAppVersion, OfficeAppType appType, OfficeAppMode appMode, bool deobfuscateWithSourceMaps, Dictionary<string, object> sessionData)
	{
		GetAdapter().ReportClientException(productName, message, filename, lineNumber, columnNumber, client, stack, clientAppVersion, appType, appMode, deobfuscateWithSourceMaps, sessionData);
	}

	public static void ReportUnhandledExceptionTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, ref WacBucketParameters bucketParameters)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		GetAdapter().ReportUnhandledExceptionTagRemoteProcess(process, nativeThreadId, tag, category, ref bucketParameters);
	}

	private static IWacExceptionReportingAdapter GetAdapter()
	{
		if (_exceptionReportingAdapter == null)
		{
			_exceptionReportingAdapter = Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters.HostEnvironment.ExceptionReportingAdapter as IWacExceptionReportingAdapter;
			if (_exceptionReportingAdapter == null)
			{
				throw new InvalidOperationException("ExceptionReportingAdapter is not an IWacExceptionReportingAdapter");
			}
		}
		return _exceptionReportingAdapter;
	}
}
