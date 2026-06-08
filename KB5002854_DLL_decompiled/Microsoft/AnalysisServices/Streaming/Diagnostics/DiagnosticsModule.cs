using System;
using Microsoft.AnalysisServices.Streaming.Callbacks;

namespace Microsoft.AnalysisServices.Streaming.Diagnostics;

public sealed class DiagnosticsModule
{
	private enum LoggerTag
	{
		tagWithPII = 306230939,
		tagWithoutPII
	}

	private volatile LogMessageDelegate messageLogger;

	public LogMessageDelegate MessageLogger
	{
		get
		{
			return messageLogger;
		}
		set
		{
			messageLogger = value;
		}
	}

	internal DiagnosticsModule()
	{
		messageLogger = delegate
		{
		};
	}

	private void LogMessageInternal(LoggerTag loggerTag, TraceLevel traceLevel, string messageFormat, params object[] formatParameters)
	{
		messageLogger?.Invoke((uint)loggerTag, traceLevel, messageFormat, formatParameters);
	}

	internal void LogMessage(TraceLevel traceLevel, string messageFormat, params object[] formatParameters)
	{
		LogMessageInternal(LoggerTag.tagWithPII, traceLevel, messageFormat, formatParameters);
	}

	internal void LogMessageWithoutPII(TraceLevel traceLevel, string messageFormat, params object[] formatParameters)
	{
		LogMessageInternal(LoggerTag.tagWithoutPII, traceLevel, messageFormat, formatParameters);
	}

	internal void LogInteropError(Exception e)
	{
		LogMessage(TraceLevel.Monitorable, "Uncaught CLR exception crossing the Interop boundary: {0}, {1}", e.GetType().Name, e.StackTrace);
	}

	internal void LogInteropErrorWithoutPII(Exception e)
	{
		LogMessageWithoutPII(TraceLevel.Monitorable, "Uncaught CLR exception crossing the Interop boundary: {0}, {1}", e.GetType().Name, e.StackTrace);
	}

	internal void LogVerbose(string messageFormat, params object[] formatParameters)
	{
		LogMessage(TraceLevel.Verbose, messageFormat, formatParameters);
	}

	internal void LogVerboseWithoutPII(string messageFormat, params object[] formatParameters)
	{
		LogMessageWithoutPII(TraceLevel.Verbose, messageFormat, formatParameters);
	}

	internal void LogInformation(string messageFormat, params object[] formatParameters)
	{
		LogMessage(TraceLevel.Medium, messageFormat, formatParameters);
	}

	internal void LogInformationWithoutPII(string messageFormat, params object[] formatParameters)
	{
		LogMessageWithoutPII(TraceLevel.Medium, messageFormat, formatParameters);
	}

	internal void LogWarning(string messageFormat, params object[] formatParameters)
	{
		LogMessage(TraceLevel.Monitorable, messageFormat, formatParameters);
	}

	internal void LogWarningWithoutPII(string messageFormat, params object[] formatParameters)
	{
		LogMessageWithoutPII(TraceLevel.Monitorable, messageFormat, formatParameters);
	}

	internal void LogError(string messageFormat, params object[] formatParameters)
	{
		LogMessage(TraceLevel.Unexpected, messageFormat, formatParameters);
	}

	internal void LogErrorWithoutPII(string messageFormat, params object[] formatParameters)
	{
		LogMessageWithoutPII(TraceLevel.Unexpected, messageFormat, formatParameters);
	}
}
