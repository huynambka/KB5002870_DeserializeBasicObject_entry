using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing;

public static class ITraceWriterExtensions
{
	public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Debug, messageFormat, messageArguments);
	}

	public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
	{
		traceWriter.Trace(request, category, TraceLevel.Debug, exception);
	}

	public static void Debug(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Debug, exception, messageFormat, messageArguments);
	}

	public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Error, messageFormat, messageArguments);
	}

	public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
	{
		traceWriter.Trace(request, category, TraceLevel.Error, exception);
	}

	public static void Error(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Error, exception, messageFormat, messageArguments);
	}

	public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Fatal, messageFormat, messageArguments);
	}

	public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
	{
		traceWriter.Trace(request, category, TraceLevel.Fatal, exception);
	}

	public static void Fatal(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Fatal, exception, messageFormat, messageArguments);
	}

	public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Info, messageFormat, messageArguments);
	}

	public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
	{
		traceWriter.Trace(request, category, TraceLevel.Info, exception);
	}

	public static void Info(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Info, exception, messageFormat, messageArguments);
	}

	public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, Exception exception)
	{
		if (traceWriter == null)
		{
			throw System.Web.Http.Error.ArgumentNull("traceWriter");
		}
		if (exception == null)
		{
			throw System.Web.Http.Error.ArgumentNull("exception");
		}
		traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
		{
			traceRecord.Exception = exception;
		});
	}

	public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, Exception exception, string messageFormat, params object[] messageArguments)
	{
		if (traceWriter == null)
		{
			throw System.Web.Http.Error.ArgumentNull("traceWriter");
		}
		if (exception == null)
		{
			throw System.Web.Http.Error.ArgumentNull("exception");
		}
		if (messageFormat == null)
		{
			throw System.Web.Http.Error.ArgumentNull("messageFormat");
		}
		traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
		{
			traceRecord.Exception = exception;
			traceRecord.Message = System.Web.Http.Error.Format(messageFormat, messageArguments);
		});
	}

	public static void Trace(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string messageFormat, params object[] messageArguments)
	{
		if (traceWriter == null)
		{
			throw System.Web.Http.Error.ArgumentNull("traceWriter");
		}
		if (messageFormat == null)
		{
			throw System.Web.Http.Error.ArgumentNull("messageFormat");
		}
		traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
		{
			traceRecord.Message = System.Web.Http.Error.Format(messageFormat, messageArguments);
		});
	}

	public static void TraceBeginEnd(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Action execute, Action<TraceRecord> endTrace, Action<TraceRecord> errorTrace)
	{
		if (traceWriter == null)
		{
			throw System.Web.Http.Error.ArgumentNull("traceWriter");
		}
		if (execute == null)
		{
			throw System.Web.Http.Error.ArgumentNull("execute");
		}
		traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
		{
			traceRecord.Kind = TraceKind.Begin;
			traceRecord.Operator = operatorName;
			traceRecord.Operation = operationName;
			if (beginTrace != null)
			{
				beginTrace(traceRecord);
			}
		});
		try
		{
			execute();
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.End;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (endTrace != null)
				{
					endTrace(traceRecord);
				}
			});
		}
		catch (Exception exception)
		{
			traceWriter.TraceError(exception, request, category, operatorName, operationName, errorTrace);
			throw;
		}
	}

	public static Task<TResult> TraceBeginEndAsync<TResult>(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Func<Task<TResult>> execute, Action<TraceRecord, TResult> endTrace, Action<TraceRecord> errorTrace)
	{
		if (traceWriter == null)
		{
			throw System.Web.Http.Error.ArgumentNull("traceWriter");
		}
		if (execute == null)
		{
			throw System.Web.Http.Error.ArgumentNull("execute");
		}
		traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
		{
			traceRecord.Kind = TraceKind.Begin;
			traceRecord.Operator = operatorName;
			traceRecord.Operation = operationName;
			if (beginTrace != null)
			{
				beginTrace(traceRecord);
			}
		});
		try
		{
			Task<TResult> task = execute();
			if (task == null)
			{
				return task;
			}
			return traceWriter.TraceBeginEndAsyncCore(request, category, level, operatorName, operationName, endTrace, errorTrace, task);
		}
		catch (Exception exception)
		{
			traceWriter.TraceError(exception, request, category, operatorName, operationName, errorTrace);
			throw;
		}
	}

	private static async Task<TResult> TraceBeginEndAsyncCore<TResult>(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord, TResult> endTrace, Action<TraceRecord> errorTrace, Task<TResult> task)
	{
		try
		{
			TResult result = await task;
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.End;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (endTrace != null)
				{
					endTrace(traceRecord, result);
				}
			});
			return result;
		}
		catch (OperationCanceledException)
		{
			traceWriter.Trace(request, category, TraceLevel.Warn, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.End;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				traceRecord.Message = SRResources.TraceCancelledMessage;
				if (errorTrace != null)
				{
					errorTrace(traceRecord);
				}
			});
			throw;
		}
		catch (Exception exception)
		{
			traceWriter.TraceError(exception, request, category, operatorName, operationName, errorTrace);
			throw;
		}
	}

	public static Task TraceBeginEndAsync(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> beginTrace, Func<Task> execute, Action<TraceRecord> endTrace, Action<TraceRecord> errorTrace)
	{
		if (traceWriter == null)
		{
			throw System.Web.Http.Error.ArgumentNull("traceWriter");
		}
		if (execute == null)
		{
			throw System.Web.Http.Error.ArgumentNull("execute");
		}
		traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
		{
			traceRecord.Kind = TraceKind.Begin;
			traceRecord.Operator = operatorName;
			traceRecord.Operation = operationName;
			if (beginTrace != null)
			{
				beginTrace(traceRecord);
			}
		});
		try
		{
			Task task = execute();
			if (task == null)
			{
				return task;
			}
			return traceWriter.TraceBeginEndAsyncCore(request, category, level, operatorName, operationName, endTrace, errorTrace, task);
		}
		catch (Exception exception)
		{
			traceWriter.TraceError(exception, request, category, operatorName, operationName, errorTrace);
			throw;
		}
	}

	private static async Task TraceBeginEndAsyncCore(this ITraceWriter traceWriter, HttpRequestMessage request, string category, TraceLevel level, string operatorName, string operationName, Action<TraceRecord> endTrace, Action<TraceRecord> errorTrace, Task task)
	{
		try
		{
			await task;
			traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.End;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				if (endTrace != null)
				{
					endTrace(traceRecord);
				}
			});
		}
		catch (OperationCanceledException)
		{
			traceWriter.Trace(request, category, TraceLevel.Warn, delegate(TraceRecord traceRecord)
			{
				traceRecord.Kind = TraceKind.End;
				traceRecord.Operator = operatorName;
				traceRecord.Operation = operationName;
				traceRecord.Message = SRResources.TraceCancelledMessage;
				if (errorTrace != null)
				{
					errorTrace(traceRecord);
				}
			});
			throw;
		}
		catch (Exception exception)
		{
			traceWriter.TraceError(exception, request, category, operatorName, operationName, errorTrace);
			throw;
		}
	}

	public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Warn, messageFormat, messageArguments);
	}

	public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception)
	{
		traceWriter.Trace(request, category, TraceLevel.Warn, exception);
	}

	public static void Warn(this ITraceWriter traceWriter, HttpRequestMessage request, string category, Exception exception, string messageFormat, params object[] messageArguments)
	{
		traceWriter.Trace(request, category, TraceLevel.Warn, exception, messageFormat, messageArguments);
	}

	private static void TraceError(this ITraceWriter traceWriter, Exception exception, HttpRequestMessage request, string category, string operatorName, string operationName, Action<TraceRecord> errorTrace)
	{
		TraceLevel level = TraceWriterExceptionMapper.GetMappedTraceLevel(exception) ?? TraceLevel.Error;
		traceWriter.Trace(request, category, level, delegate(TraceRecord traceRecord)
		{
			traceRecord.Kind = TraceKind.End;
			traceRecord.Operator = operatorName;
			traceRecord.Operation = operationName;
			traceRecord.Exception = exception;
			TraceWriterExceptionMapper.TranslateHttpResponseException(traceRecord);
			if (errorTrace != null)
			{
				errorTrace(traceRecord);
			}
		});
	}
}
