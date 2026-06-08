using System;

namespace Microsoft.Office.Web.Common.Util;

public interface ILogSanitizationExceptionRecorder
{
	void ReportException(Exception ex, uint traceTag, string traceMessage);
}
