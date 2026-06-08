using System;
using System.Diagnostics;
using System.Globalization;

namespace Microsoft.AnalysisServices.Common.Diagnostics;

internal abstract class IPowerPivotComponentTrace
{
	public static bool SuppressAssertions;

	public abstract void Trace(TraceLevel traceLevel, string format, params object[] arg);

	public abstract bool IsTraceLevelEnabled(TraceLevel traceLevel);

	public void TraceAssert(bool condition, string message, params object[] args)
	{
		if (!condition)
		{
			TraceAssert(string.Format(CultureInfo.InvariantCulture, message, args));
		}
	}

	private void TraceAssert(string message)
	{
		Trace(TraceLevel.Error, "Assertion failure! {0}", message);
		_ = SuppressAssertions;
	}

	public void TraceAssert(bool condition)
	{
		if (!condition)
		{
			TraceAssert();
		}
	}

	private void TraceAssert()
	{
		Trace(TraceLevel.Error, "Assertion failure!");
		_ = SuppressAssertions;
	}

	public void TraceException(TraceLevel traceLevel, Exception exception)
	{
		TraceException(traceLevel, exception.ToString());
	}

	public void TraceException(TraceLevel traceLevel, string format, params object[] args)
	{
		if (IsTraceLevelEnabled(traceLevel))
		{
			string text = string.Format(CultureInfo.InvariantCulture, format, args);
			Trace(traceLevel, "Exception: {0}", text);
		}
	}
}
