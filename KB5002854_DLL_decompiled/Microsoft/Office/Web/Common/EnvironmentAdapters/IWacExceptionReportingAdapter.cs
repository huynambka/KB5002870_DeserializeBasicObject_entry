using System.Collections.Generic;
using System.Diagnostics;
using Common;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IWacExceptionReportingAdapter : IExceptionReportingAdapter
{
	void ReportClientException(string productName, string message, string filename, int lineNumber, int columnNumber, string client, string stack, string clientAppVersion, OfficeAppType appType, OfficeAppMode appMode, bool deobfuscateWithSourceMaps, Dictionary<string, object> sessionData);

	void ReportUnhandledExceptionTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, ref WacBucketParameters bucketParameters);
}
