using System;
using System.Globalization;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class ExceptionReporting
{
	public static void ReportOnException(LogCategory category, string message, bool rethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HostEnvironment.ExceptionReportingAdapter.ReportOnExceptionTag(0u, category, message, rethrowException, tryBlock, catchBlock, finallyBlock);
	}

	public static void ReportOnExceptionTag(uint tag, LogCategory category, string message, bool rethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HostEnvironment.ExceptionReportingAdapter.ReportOnExceptionTag(tag, category, message, rethrowException, tryBlock, catchBlock, finallyBlock);
	}

	public static void ReportOnException(LogCategory category, bool rethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock, string format, params object[] data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ReportOnExceptionTag(0u, category, rethrowException, tryBlock, catchBlock, finallyBlock, format, data);
	}

	public static void ReportOnExceptionTag(uint tag, LogCategory category, bool rethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock, string format, params object[] data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HostEnvironment.ExceptionReportingAdapter.ReportOnExceptionTag(tag, category, string.Format(CultureInfo.InvariantCulture, format, data), rethrowException, tryBlock, catchBlock, finallyBlock);
	}

	public static void ReportException(LogCategory category, Exception exception, string traceMessage)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HostEnvironment.ExceptionReportingAdapter.ReportExceptionTag(0u, category, exception, traceMessage);
	}

	public static void ReportExceptionTag(uint tag, LogCategory category, Exception exception, string traceMessage)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HostEnvironment.ExceptionReportingAdapter.ReportExceptionTag(tag, category, exception, traceMessage);
	}

	public static void ReportException(LogCategory category, Exception exception, string traceMessage, params object[] data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HostEnvironment.ExceptionReportingAdapter.ReportExceptionTag(0u, category, exception, traceMessage, data);
	}

	public static void ReportExceptionTag(uint tag, LogCategory category, Exception exception, string traceMessage, params object[] data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HostEnvironment.ExceptionReportingAdapter.ReportExceptionTag(tag, category, exception, traceMessage, data);
	}
}
