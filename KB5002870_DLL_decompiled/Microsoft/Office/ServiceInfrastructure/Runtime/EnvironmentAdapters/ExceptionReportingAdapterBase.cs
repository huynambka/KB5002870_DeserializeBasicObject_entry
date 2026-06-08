using System;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class ExceptionReportingAdapterBase : IExceptionReportingAdapter2, IExceptionReportingAdapter
{
	public virtual void ReportOnExceptionTag(uint tag, LogCategory category, string message, bool rethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock)
	{
		throw new NotImplementedException();
	}

	public virtual void ReportOnExceptionTag(uint tag, OsiUlsCategory category, string message, bool rethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock)
	{
		throw new NotImplementedException();
	}

	public virtual void ReportExceptionTag(uint tag, LogCategory category, Exception exception, string message)
	{
		throw new NotImplementedException();
	}

	public virtual void ReportExceptionTag(uint tag, OsiUlsCategory category, Exception exception, string message)
	{
		throw new NotImplementedException();
	}

	public virtual void ReportExceptionTag(uint tag, LogCategory category, Exception exception, string message, params object[] data)
	{
		throw new NotImplementedException();
	}

	public virtual void ReportExceptionTag(uint tag, OsiUlsCategory category, Exception exception, string message, params object[] data)
	{
		throw new NotImplementedException();
	}
}
