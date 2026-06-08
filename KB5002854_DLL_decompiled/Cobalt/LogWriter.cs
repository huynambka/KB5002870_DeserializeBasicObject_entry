using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Cobalt.Base;
using Cobalt.Base.Diagnostics;

namespace Cobalt;

public abstract class LogWriter
{
	private static readonly Guid StackExceptionLoggingKillSwitch = new Guid("{6419EE7C-E24E-4B59-8377-4A358E3CE661}");

	private static readonly ObjectTextFormatter.Settings FormatterSettings = new ObjectTextFormatter.Settings();

	public abstract bool IsEnabled(ComponentId tag, Log.Level level);

	public void BeginScope(LogParams logParams, string label, bool? enabled = null)
	{
		if ((enabled.HasValue && !enabled.Value) || (!enabled.HasValue && !IsEnabled(logParams.Tag, logParams.Level)))
		{
			return;
		}
		try
		{
			OnBeginScope(logParams, label);
		}
		catch (Exception ex)
		{
			if (HostServices.Current.IsInternalHostException(ex))
			{
				throw;
			}
			HostServices.Current.WriteLoggingFailure(string.Format(CultureInfo.InvariantCulture, "BeginScope: Attempted log statement generation threw exception '{0}', stack: {1}", new object[2] { ex.Message, ex.StackTrace }));
		}
	}

	public void EndScope(LogParams logParams, ImmutableDictionary<string, PropertyValue> properties, bool? enabled = null)
	{
		if ((enabled.HasValue && !enabled.Value) || (!enabled.HasValue && !IsEnabled(logParams.Tag, logParams.Level)))
		{
			return;
		}
		try
		{
			OnEndScope(logParams, properties);
		}
		catch (Exception ex)
		{
			if (HostServices.Current.IsInternalHostException(ex))
			{
				throw;
			}
			HostServices.Current.WriteLoggingFailure(string.Format(CultureInfo.InvariantCulture, "EndScope: Attempted log statement generation threw exception '{0}', stack: {1}", new object[2] { ex.Message, ex.StackTrace }));
		}
	}

	public void WriteMessage(LogParams logParams, string message, bool? enabled = null)
	{
		if ((enabled.HasValue && !enabled.Value) || (!enabled.HasValue && !IsEnabled(logParams.Tag, logParams.Level)))
		{
			return;
		}
		try
		{
			OnWriteMessage(logParams, message);
		}
		catch (Exception ex)
		{
			if (HostServices.Current.IsInternalHostException(ex))
			{
				throw;
			}
			HostServices.Current.WriteLoggingFailure(string.Format(CultureInfo.InvariantCulture, "Message: Attempted log statement generation threw exception '{0}', stack: {1}", new object[2] { ex.Message, ex.StackTrace }));
		}
	}

	public void WriteMessage(ComponentId tag, Log.Level level, string message)
	{
		if (IsEnabled(tag, level))
		{
			WriteMessage(new LogParams(tag, level), message);
		}
	}

	public void WriteMessage(ComponentId tag, Log.Level level, string message, params object[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteMessage(new LogParams(tag, level), string.Format(CultureInfo.InvariantCulture, message, args));
		}
	}

	public void WriteException(LogParams logParams, Exception exception, bool logStackTrace, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		exception = exception ?? new Exception("Unknown exception");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} in {1}({2}:{3}). {4}", exception.GetType().Name, memberName, sourceFilePath, sourceLineNumber, exception.Message);
		if (logStackTrace && !KillSwitch.IsActive(StackExceptionLoggingKillSwitch, "11/6/2017", "StackExceptionLoggingKillSwitch"))
		{
			stringBuilder.Append(". Stack=");
			stringBuilder.Append(exception.StackTrace);
		}
		WriteMessage(logParams, stringBuilder.ToString());
	}

	public void WriteCollection<T>(LogParams logParams, string summaryMessage, IEnumerable<T> collection, Func<T, string> selector = null)
	{
		using (new LogScope(this, logParams, summaryMessage))
		{
			foreach (T item in collection)
			{
				WriteMessage(logParams, (selector != null) ? selector(item) : item.ToString());
			}
		}
	}

	public void WriteObject(LogParams logParams, string summaryMessage, object obj)
	{
		LogScope logScope = null;
		try
		{
			ObjectTextFormatter objectTextFormatter = ObjectTextFormatter.Get(obj, FormatterSettings);
			int i = 0;
			string text = null;
			using (IEnumerator<string> enumerator = objectTextFormatter.GetEnumerator())
			{
				for (; enumerator.MoveNext(); i = checked(i + 1))
				{
					string current = enumerator.Current;
					switch (i)
					{
					case 0:
						text = current;
						continue;
					case 1:
						logScope = new LogScope(this, logParams, summaryMessage);
						WriteMessage(logParams, text);
						text = null;
						break;
					}
					WriteMessage(logParams, current);
				}
			}
			switch (i)
			{
			case 0:
				WriteMessage(logParams, $"{summaryMessage} : Empty");
				break;
			case 1:
				WriteMessage(logParams, $"{summaryMessage} : {text}");
				break;
			}
		}
		finally
		{
			logScope?.Dispose();
		}
	}

	public void WriteCollection<T>(ComponentId tag, Log.Level level, string summaryMessage, IEnumerable<T> collection, Func<T, string> selector = null)
	{
		WriteCollection(new LogParams(tag, level), summaryMessage, collection, selector);
	}

	public void WriteEntry(LogRecord entry)
	{
		if (entry is LogMessageRecord)
		{
			LogMessageRecord logMessageRecord = (LogMessageRecord)entry;
			WriteMessage(logMessageRecord.LogParams, logMessageRecord.Message);
			return;
		}
		if (entry is LogScopeBeginRecord)
		{
			LogScopeBeginRecord logScopeBeginRecord = (LogScopeBeginRecord)entry;
			BeginScope(logScopeBeginRecord.LogParams, logScopeBeginRecord.Label);
			return;
		}
		if (entry is LogScopeEndRecord)
		{
			LogScopeEndRecord logScopeEndRecord = (LogScopeEndRecord)entry;
			EndScope(logScopeEndRecord.LogParams, logScopeEndRecord.Properties);
			return;
		}
		throw new ArgumentException();
	}

	public void WriteEntries(IEnumerable<LogRecord> entries)
	{
		foreach (LogRecord entry in entries)
		{
			WriteEntry(entry);
		}
	}

	protected abstract void OnBeginScope(LogParams logParams, string label);

	protected abstract void OnEndScope(LogParams logParams, ImmutableDictionary<string, PropertyValue> properties);

	protected abstract void OnWriteMessage(LogParams logParams, string message);
}
