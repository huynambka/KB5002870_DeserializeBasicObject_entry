using System;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IExceptionReportingAdapter2 : IExceptionReportingAdapter
{
	void ReportOnExceptionTag(uint tag, OsiUlsCategory category, string message, bool rethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock);

	void ReportExceptionTag(uint tag, OsiUlsCategory category, Exception exception, string message);

	void ReportExceptionTag(uint tag, OsiUlsCategory category, Exception exception, string message, params object[] data);
}
