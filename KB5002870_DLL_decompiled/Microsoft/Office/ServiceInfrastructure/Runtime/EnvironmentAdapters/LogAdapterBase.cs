using System;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class LogAdapterBase : ILogAdapter, ILogAdapter2
{
	protected bool ThrowNotImplementedException { get; set; }

	public virtual event EventHandler Disposing
	{
		add
		{
		}
		remove
		{
		}
	}

	public LogAdapterBase()
	{
		ThrowNotImplementedException = true;
	}

	public virtual void TraceTag(uint tag, LogCategory category, Log.Level level, string message)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void TraceTag(uint tag, OsiUlsCategory category, Log.Level level, string message)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void TraceTag(uint tag, LogCategory category, Log.Level level, string format, params object[] data)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void TraceTag(uint tag, OsiUlsCategory category, Log.Level level, string format, params object[] data)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Log.Level level, string format, params object[] data)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, OsiUlsCategory category, Log.Level level, string message)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, OsiUlsCategory category, Log.Level level, string format, params object[] data)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void ProxyTraceTag(uint tag, string correlationId, string exeName, DateTime timestamp, OsiUlsCategory category, Log.Level level, string format, params object[] data)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void ProxyTraceTag(uint tag, string correlationId, string exeName, DateTime timestamp, LogCategory category, Log.Level level, string format, params object[] data)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void ProxyTraceTag(string timestampUtc, string eventID, string level, string process, string thread, string area, string category, string message, string correlation)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual bool ShouldTrace(LogCategory category, Log.Level level)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual bool ShouldTrace(LogCategory category, Log.Level level, uint tag)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual bool ShouldTrace(OsiUlsCategory category, Log.Level level)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual bool ShouldTrace(OsiUlsCategory category, Log.Level level, uint tag)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual void CorrelationStart(Guid guid)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void CorrelationAdd(string key, string value)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void CorrelationEnd()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual Guid CorrelationGet()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return Guid.Empty;
	}

	public virtual void Flush()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual string GetCategoryName(LogCategory category)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return null;
	}

	public virtual MonitoredScope CreateMonitoredScope(string scopeName)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return new MonitoredScope(null);
	}

	public virtual string GetTraceLogLocation()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return null;
	}

	public virtual void ResetRequestCorrelationStack(Guid correleation)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void EnsureValidRequestCorrelationStack()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void RegisterSanitizeTraceHandler(SanitizeTraceDelegate handler)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}
}
