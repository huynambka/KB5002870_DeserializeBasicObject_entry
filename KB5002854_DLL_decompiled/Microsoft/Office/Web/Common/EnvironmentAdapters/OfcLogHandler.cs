using Microsoft.Office.Ofc.Diagnostics;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

internal class OfcLogHandler : ITraceHandler
{
	public void TraceVerboseTag(uint tag, string message)
	{
		Log.TraceTag(tag, (LogCategory)782, Log.Level.Verbose, message);
	}

	public void TraceInfoTag(uint tag, string message)
	{
		Log.TraceTag(tag, (LogCategory)782, Log.Level.Info, message);
	}

	public void TraceWarningTag(uint tag, string message)
	{
		Log.TraceTag(tag, (LogCategory)782, Log.Level.Warning, message);
	}

	public void TraceErrorTag(uint tag, string message)
	{
		Log.TraceTag(tag, (LogCategory)782, Log.Level.Error, message);
	}

	public void AssertTag(uint tag, bool condition, string message)
	{
		Log.ShipAssertTag(tag, (LogCategory)782, condition, message);
	}
}
