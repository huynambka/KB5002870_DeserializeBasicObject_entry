using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Internal.Diagnostics;

namespace Microsoft.Office.Web.Common.Util;

public class LogSanitizationExceptionRecorder : IDisposable, ILogSanitizationExceptionRecorder
{
	private class LogSanitizationException
	{
		public Exception Exception { get; set; }

		public string TraceMessage { get; set; }

		public uint TraceTag { get; set; }
	}

	private bool _disposed;

	private const int MaxNumExceptionsToRecordPerTimerRun = 5;

	private const int ExceptionReportingTimerRunFrequency = 2000;

	private Timer _logReportedExceptionsTimer;

	private List<LogSanitizationException> _exceptions = new List<LogSanitizationException>();

	private readonly object _lock = new object();

	private static readonly Lazy<ILogSanitizationExceptionRecorder> _instance;

	public static ILogSanitizationExceptionRecorder Instance => _instance.Value;

	static LogSanitizationExceptionRecorder()
	{
		_instance = new Lazy<ILogSanitizationExceptionRecorder>(() => new LogSanitizationExceptionRecorder());
	}

	internal LogSanitizationExceptionRecorder()
	{
	}

	public void ReportException(Exception ex, uint traceTag, string traceMessage)
	{
		lock (_lock)
		{
			if (_exceptions.Count < 5)
			{
				LogSanitizationException item = new LogSanitizationException
				{
					Exception = ex,
					TraceMessage = traceMessage,
					TraceTag = traceTag
				};
				_exceptions.Add(item);
				EnsureBackgroundTimerTaskIsScheduled();
			}
		}
	}

	private void EnsureBackgroundTimerTaskIsScheduled()
	{
		if (_logReportedExceptionsTimer == null)
		{
			_logReportedExceptionsTimer = new Timer(LogReportedExceptions, null, 0, 2000);
		}
	}

	private void LogReportedExceptions(object state)
	{
		List<LogSanitizationException> exceptions;
		lock (_lock)
		{
			if (_exceptions.Count == 0)
			{
				return;
			}
			exceptions = _exceptions;
			_exceptions = new List<LogSanitizationException>();
		}
		foreach (LogSanitizationException item in exceptions)
		{
			Log.TraceTag(20988617u, (LogCategory)386, Log.Level.Error, $"Encountered a problem while sanitizing ULS message : Tag=[{Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag(item.TraceTag)}], Message=[{item.TraceMessage}], Exception=[{item.Exception}]");
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _logReportedExceptionsTimer != null)
			{
				_logReportedExceptionsTimer.Dispose();
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
