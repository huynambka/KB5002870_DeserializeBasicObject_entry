using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.ServiceInfrastructure.PortableLogging;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class Log
{
	public enum Level
	{
		Spam,
		Verbose,
		Info,
		Warning,
		Error
	}

	[CompilerGenerated]
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static NumericallyTaggedLogHandler _003C_003E9__9_1;

		public static Action _003C_003E9__9_0;

		public static Func<object, string> _003C_003E9__57_0;

		internal void _003CRegisterPortableLoggingCallback_003Eb__9_0()
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			object obj = _003C_003E9__9_1;
			if (obj == null)
			{
				NumericallyTaggedLogHandler val = delegate(uint tag, LogCategory category, Level portableLevel, string message)
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_000a: Expected I4, but got Unknown
					TraceTag(tag, category, (Level)portableLevel, message);
				};
				_003C_003E9__9_1 = val;
				obj = (object)val;
			}
			Log.RegisterCallback((NumericallyTaggedLogHandler)obj, (Level)0);
		}

		internal void _003CRegisterPortableLoggingCallback_003Eb__9_1(uint tag, LogCategory category, Level portableLevel, string message)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Expected I4, but got Unknown
			TraceTag(tag, category, (Level)portableLevel, message);
		}

		internal string _003CWriteEventTag_003Eb__57_0(object x)
		{
			return x.ToString();
		}
	}

	private static ILogAdapter LogAdapter => HostEnvironment.LogAdapter;

	private static ILogAdapter2 LogAdapter2 => HostEnvironment.LogAdapter as ILogAdapter2;

	public static event EventHandler Disposing
	{
		add
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.Disposing += value;
			}
		}
		remove
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.Disposing -= value;
			}
		}
	}

	static Log()
	{
		TraceTag(4458337u, (LogCategory)385, Level.Verbose, "Build number: {0}", Version.FullBuildVersion);
		RegisterPortableLoggingCallback();
	}

	private static void RegisterPortableLoggingCallback()
	{
		try
		{
			((Action)delegate
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Expected O, but got Unknown
				object obj = _003C_003Ec._003C_003E9__9_1;
				if (obj == null)
				{
					NumericallyTaggedLogHandler val = delegate(uint tag, LogCategory category, Level portableLevel, string message)
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_000a: Expected I4, but got Unknown
						TraceTag(tag, category, (Level)portableLevel, message);
					};
					_003C_003Ec._003C_003E9__9_1 = val;
					obj = (object)val;
				}
				Log.RegisterCallback((NumericallyTaggedLogHandler)obj, (Level)0);
			})();
		}
		catch (FileNotFoundException)
		{
		}
		catch (TypeLoadException)
		{
		}
	}

	private static void TraceWithoutRetraceOnException(string verb, Exception originalException, params Tuple<string, object>[] extraInfo)
	{
		TraceWithoutRetraceOnExceptionTag(1970041648u, verb, originalException, extraInfo);
	}

	private static void TraceWithoutRetraceOnExceptionTag(uint tag, string verb, Exception originalException, params Tuple<string, object>[] extraInfo)
	{
		try
		{
			LogAdapter.TraceTag(tag, (LogCategory)385, Level.Error, GetMessageForExceptionLogging(verb, originalException, extraInfo));
		}
		catch (Exception e)
		{
			if (e.IsFatal())
			{
				throw;
			}
		}
	}

	public static void Trace(LogCategory category, Level level, string traceMessage)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter != null)
			{
				LogAdapter.TraceTag(0u, category, level, traceMessage);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(0u, "logging", ex, Tuple.Create("message", (object)traceMessage));
		}
	}

	public static void Trace(OsiUlsCategory category, Level level, string traceMessage)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.TraceTag(0u, category, level, traceMessage);
			}
			else if (LogAdapter != null)
			{
				LogAdapter.TraceTag(0u, category.LogCategory, level, traceMessage);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(0u, "logging", ex, Tuple.Create("message", (object)traceMessage));
		}
	}

	public static void TraceTag(uint tag, LogCategory category, Level level, string traceMessage)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter != null)
			{
				LogAdapter.TraceTag(tag, category, level, traceMessage);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "logging", ex, Tuple.Create("message", (object)traceMessage));
		}
	}

	public static void TraceTag(uint tag, OsiUlsCategory category, Level level, string traceMessage)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.TraceTag(tag, category, level, traceMessage);
			}
			else if (LogAdapter != null)
			{
				LogAdapter.TraceTag(tag, category.LogCategory, level, traceMessage);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "logging", ex, Tuple.Create("message", (object)traceMessage));
		}
	}

	public static void Trace(LogCategory category, Level level, string formatString, params object[] data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter != null)
			{
				LogAdapter.TraceTag(0u, category, level, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(0u, "logging", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void Trace(OsiUlsCategory category, Level level, string formatString, params object[] data)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.TraceTag(0u, category, level, formatString, data);
			}
			else if (LogAdapter != null)
			{
				LogAdapter.TraceTag(0u, category.LogCategory, level, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(0u, "logging", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void TraceTag(uint tag, LogCategory category, Level level, string formatString, params object[] data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter != null)
			{
				LogAdapter.TraceTag(tag, category, level, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "logging", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void TraceTag(uint tag, OsiUlsCategory category, Level level, string formatString, params object[] data)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.TraceTag(tag, category, level, formatString, data);
			}
			else if (LogAdapter != null)
			{
				LogAdapter.TraceTag(tag, category.LogCategory, level, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "logging", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Level level, string traceMessage)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter != null)
			{
				LogAdapter.ProxyTraceTag(tag, exeName, timestamp, category, level, traceMessage, null);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "proxy logging", ex, Tuple.Create("message", (object)traceMessage));
		}
	}

	public static void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, OsiUlsCategory category, Level level, string traceMessage)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.ProxyTraceTag(tag, exeName, timestamp, category, level, traceMessage);
			}
			else if (LogAdapter != null)
			{
				LogAdapter.ProxyTraceTag(tag, exeName, timestamp, category.LogCategory, level, traceMessage, null);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "proxy logging", ex, Tuple.Create("message", (object)traceMessage));
		}
	}

	public static void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Level level, string formatString, params object[] data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter != null)
			{
				LogAdapter.ProxyTraceTag(tag, exeName, timestamp, category, level, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "proxy logging", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, OsiUlsCategory category, Level level, string formatString, params object[] data)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.ProxyTraceTag(tag, exeName, timestamp, category, level, formatString, data);
			}
			else if (LogAdapter != null)
			{
				LogAdapter.ProxyTraceTag(tag, exeName, timestamp, category.LogCategory, level, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "proxy logging", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void ProxyTraceTag(uint tag, string correlationId, string exeName, DateTime timestamp, OsiUlsCategory category, Level level, string formatString, params object[] data)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.ProxyTraceTag(tag, correlationId, exeName, timestamp, category, level, formatString, data);
			}
			else if (LogAdapter != null)
			{
				LogAdapter.ProxyTraceTag(tag, exeName, timestamp, category.LogCategory, level, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "proxy logging", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void ProxyTraceTag(uint tag, string correlationId, string exeName, DateTime timestamp, LogCategory category, Level level, string formatString, params object[] data)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.ProxyTraceTag(tag, correlationId, exeName, timestamp, category, level, formatString, data);
			}
			else if (LogAdapter != null)
			{
				LogAdapter.ProxyTraceTag(tag, exeName, timestamp, category, level, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "proxy logging", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void ProxyTraceTag(string timestampUtc, string eventID, string level, string process, string thread, string area, string category, string message, string correlation)
	{
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.ProxyTraceTag(timestampUtc, eventID, level, process, thread, area, category, message, correlation);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("proxy logging", ex, Tuple.Create("message", (object)message));
		}
	}

	public static bool ShouldTrace(LogCategory category, Level level)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter != null)
			{
				return LogAdapter.ShouldTrace(category, level);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("checking ShouldTrace", ex);
			return false;
		}
		return true;
	}

	public static bool ShouldTrace(LogCategory category, Level level, uint tag)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				return LogAdapter2.ShouldTrace(category, level, tag);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("checking ShouldTrace", ex);
			return false;
		}
		return ShouldTrace(category, level);
	}

	public static bool ShouldTrace(OsiUlsCategory category, Level level)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LogAdapter2 != null)
			{
				return LogAdapter2.ShouldTrace(category, level);
			}
			if (LogAdapter != null)
			{
				return LogAdapter.ShouldTrace(category.LogCategory, level);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("checking ShouldTrace", ex);
			return false;
		}
		return true;
	}

	public static bool ShouldTrace(OsiUlsCategory category, Level level, uint tag)
	{
		try
		{
			if (LogAdapter2 != null)
			{
				return LogAdapter2.ShouldTrace(category, level, tag);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("checking ShouldTrace", ex);
			return false;
		}
		return ShouldTrace(category, level);
	}

	public static Guid CorrelationStart()
	{
		Guid guid = Guid.NewGuid();
		CorrelationStart(guid);
		return guid;
	}

	public static void CorrelationStart(Guid guid)
	{
		try
		{
			if (guid == Guid.Empty)
			{
				guid = Guid.NewGuid();
			}
			LogAdapter.CorrelationStart(guid);
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("starting correlation", ex);
		}
	}

	public static void CorrelationAdd(string key, string value)
	{
		try
		{
			LogAdapter.CorrelationAdd(key, value);
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("adding to correlation", ex);
		}
	}

	public static void CorrelationEnd()
	{
		try
		{
			LogAdapter.CorrelationEnd();
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("ending correlation", ex);
		}
	}

	public static Guid CorrelationGet()
	{
		try
		{
			return LogAdapter.CorrelationGet();
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("getting correlation", ex);
			return Guid.Empty;
		}
	}

	public static void ResetRequestCorrelationStack(Guid initialCorrelationId)
	{
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.ResetRequestCorrelationStack(initialCorrelationId);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("Resetting Request Correlation Stack", ex);
		}
	}

	public static void EnsureValidRequestCorrelationStack()
	{
		try
		{
			if (LogAdapter2 != null)
			{
				LogAdapter2.EnsureValidRequestCorrelationStack();
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("Ensuring Valid Request Correlation Stack", ex);
		}
	}

	public static void Flush()
	{
		try
		{
			LogAdapter.Flush();
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("flushing", ex);
		}
	}

	public static MonitoredScope CreateMonitoredScope(string scopeName)
	{
		return LogAdapter.CreateMonitoredScope(scopeName);
	}

	public static string GetTraceLogLocation()
	{
		return LogAdapter.GetTraceLogLocation();
	}

	public static string GetCategoryName(LogCategory category)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (LogAdapter2 != null)
		{
			return LogAdapter2.GetCategoryName(category);
		}
		return null;
	}

	[Conditional("DEBUG")]
	public static void DebugAssert(bool condition, string assertMessage)
	{
	}

	[Conditional("DEBUG")]
	public static void DebugAssert(LogCategory category, bool condition, string assertMessage)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.DebugAssertTag(0u, category, condition, assertMessage);
			}
			else if (!condition)
			{
				TraceTag(0u, (LogCategory)385, Level.Error, "Assert Adapter Not Available: Untagged DebugAssert failed: {0}", assertMessage);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(0u, "asserting", ex, Tuple.Create("message", (object)assertMessage));
		}
	}

	[Conditional("DEBUG")]
	public static void DebugAssertTag(uint tag, bool condition, string assertMessage)
	{
	}

	[Conditional("DEBUG")]
	public static void DebugAssertTag(uint tag, LogCategory category, bool condition, string assertMessage)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.DebugAssertTag(tag, category, condition, assertMessage);
			}
			else if (!condition)
			{
				TraceTag(tag, (LogCategory)385, Level.Error, "Assert Adapter Not Available: DebugAssert failed: {0}", assertMessage);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "asserting", ex, Tuple.Create("message", (object)assertMessage));
		}
	}

	[Conditional("DEBUG")]
	public static void DebugAssert(bool condition, string formatString, params object[] data)
	{
	}

	[Conditional("DEBUG")]
	public static void DebugAssert(LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.DebugAssertTag(0u, category, condition, formatString, data);
			}
			else if (!condition)
			{
				TraceTag(0u, (LogCategory)385, Level.Error, string.Format(CultureInfo.InvariantCulture, "Assert Adapter Not Available: Untagged DebugAssert failed: {0}", new object[1] { formatString }), data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(0u, "asserting", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	[Conditional("DEBUG")]
	public static void DebugAssertTag(uint tag, bool condition, string formatString, params object[] data)
	{
	}

	[Conditional("DEBUG")]
	public static void DebugAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.DebugAssertTag(tag, category, condition, formatString, data);
			}
			else if (!condition)
			{
				TraceTag(tag, (LogCategory)385, Level.Error, string.Format(CultureInfo.InvariantCulture, "Assert Adapter Not Available: DebugAssert failed: {0}", new object[1] { formatString }), data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "asserting", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void ShipAssert(LogCategory category, bool condition, string assertMessage)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.ShipAssertTag(0u, category, condition, assertMessage);
			}
			else if (!condition)
			{
				TraceTag(0u, (LogCategory)385, Level.Error, "Assert Adapter Not Available: Untagged ShipAssert failed: {0}", assertMessage);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(0u, "asserting", ex, Tuple.Create("message", (object)assertMessage));
		}
	}

	public static void ShipAssertTag(uint tag, LogCategory category, bool condition, string assertMessage)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.ShipAssertTag(tag, category, condition, assertMessage);
			}
			else if (!condition)
			{
				TraceTag(tag, (LogCategory)385, Level.Error, "Assert Adapter Not Available: ShipAssert failed: {0}", assertMessage);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "asserting", ex, Tuple.Create("message", (object)assertMessage));
		}
	}

	public static void ShipAssert(LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.ShipAssertTag(0u, category, condition, formatString, data);
			}
			else if (!condition)
			{
				TraceTag(0u, (LogCategory)385, Level.Error, string.Format(CultureInfo.InvariantCulture, "Assert Adapter Not Available: Untagged ShipAssert failed: {0}", new object[1] { formatString }), data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(0u, "asserting", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void ShipAssertTag(uint tag, LogCategory category, bool condition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ShipAssertTag(tag, category, condition, string.Empty);
	}

	public static void ShipAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.ShipAssertTag(tag, category, condition, formatString, data);
			}
			else if (!condition)
			{
				TraceTag(tag, (LogCategory)385, Level.Error, string.Format(CultureInfo.InvariantCulture, "Assert Adapter Not Available: ShipAssert failed: {0}", new object[1] { formatString }), data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "asserting", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, string formatString, params object[] data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (HostEnvironment.AssertAdapter != null)
			{
				HostEnvironment.AssertAdapter.ShipAssertTagRemoteProcess(process, nativeThreadId, tag, category, formatString, data);
			}
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnException("asserting remotely", ex, Tuple.Create("formatString", (object)formatString), Tuple.Create("data", (object)data));
		}
	}

	public static void WriteEvent(EventId id, params object[] insertionData)
	{
		WriteEventTag(0u, id, insertionData);
	}

	public static void WriteEventTag(uint tag, EventId id, params object[] insertionData)
	{
		try
		{
			if (HostEnvironment.EventLogAdapter != null)
			{
				HostEnvironment.EventLogAdapter.WriteEventTag(tag, id, insertionData);
				return;
			}
			TraceTag(tag, (LogCategory)385, Level.Info, "EventLog Adapter Not Availble: WriteEvent {0} [{1}]", id, string.Join(", ", insertionData.Select((object x) => x.ToString())));
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			TraceWithoutRetraceOnExceptionTag(tag, "writing event", ex, Tuple.Create("insertionData", (object)insertionData));
		}
	}

	public static void LogMachineTransfer(string machineId, string buildVersion, string methodName)
	{
		TraceTag(4458378u, (LogCategory)385, Level.Info, "MachineTransfer [SourceMachine:{0}, SourceMachineVersion:{1}, TargetMachine:{2}, TargetMachineVersion:{3}, Method:{4}]", machineId, buildVersion, ServiceInstanceFinder.MachineLogId, Config.BuildVersion, methodName);
	}

	private static string GetMessageForExceptionLogging(string verb, Exception originalException, params Tuple<string, object>[] info)
	{
		info = info ?? new Tuple<string, object>[0];
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("An exception was thrown while ").Append(verb).Append(". { originalException = ")
				.Append(GetQuotedEscapedStringOrNull(originalException));
			Tuple<string, object>[] array = info;
			foreach (Tuple<string, object> tuple in array)
			{
				if (tuple == null)
				{
					continue;
				}
				stringBuilder.Append(", ").Append(tuple.Item1).Append(" : ");
				if (tuple.Item2 is IEnumerable && !(tuple.Item2 is string))
				{
					bool flag = true;
					stringBuilder.Append("[");
					foreach (object item in (IEnumerable)tuple.Item2)
					{
						if (flag)
						{
							flag = false;
						}
						else
						{
							stringBuilder.Append(", ");
						}
						stringBuilder.Append(GetQuotedEscapedStringOrNull(item));
					}
					stringBuilder.Append("]");
				}
				else
				{
					stringBuilder.Append(GetQuotedEscapedStringOrNull(tuple.Item2));
				}
			}
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
		catch (Exception e)
		{
			if (e.IsFatal())
			{
				throw;
			}
			return "An exception was thrown while " + verb + ".";
		}
	}

	private static string GetQuotedEscapedStringOrNull(object input)
	{
		if (input == null)
		{
			return "null";
		}
		string text;
		try
		{
			text = input.ToString();
		}
		catch (Exception e)
		{
			if (e.IsFatal())
			{
				throw;
			}
			text = "\ufffdexception\ufffd";
		}
		return "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
	}
}
