using System;
using System.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime;

namespace Microsoft.Office.Web.Common;

public sealed class TimerThresholdLogger : IDisposable
{
	private readonly Stopwatch stopwatch;

	private readonly string logMessage;

	private readonly TimeSpan threshold;

	public TimerThresholdLogger(string message)
	{
		stopwatch = Stopwatch.StartNew();
		logMessage = message;
		threshold = RuntimeSettings.Instance.TimerThresholdLoggerThreshold.CurrentValue;
	}

	~TimerThresholdLogger()
	{
		Dispose(isDisposing: false);
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool isDisposing)
	{
		if (isDisposing)
		{
			stopwatch.Stop();
			if (stopwatch.Elapsed > threshold)
			{
				Log.TraceTag(17359237u, (LogCategory)385, Log.Level.Info, "{0} ms surpassed threshold {1} ms. {2}", stopwatch.Elapsed.TotalMilliseconds, threshold.TotalMilliseconds, logMessage);
			}
			else
			{
				Log.TraceTag(17359238u, (LogCategory)385, Log.Level.Spam, "{0} ms. {1}", stopwatch.Elapsed.TotalMilliseconds, logMessage);
			}
		}
	}
}
