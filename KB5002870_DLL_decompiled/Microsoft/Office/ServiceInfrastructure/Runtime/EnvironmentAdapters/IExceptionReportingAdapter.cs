using System;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IExceptionReportingAdapter
{
	void ReportOnExceptionTag(uint tag, LogCategory category, string message, bool rethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock);

	void ReportExceptionTag(uint tag, LogCategory category, Exception exception, string message);

	void ReportExceptionTag(uint tag, LogCategory category, Exception exception, string message, params object[] data);
}
