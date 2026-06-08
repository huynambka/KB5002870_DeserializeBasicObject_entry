using System;
using System.Configuration;
using System.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class AppServerHostLogAdapter : ILogAdapter, IAssertAdapter
{
	private IServerLog _serverLogProxy;

	private FileLogger _fileLogger;

	public IServerLog ServerLogProxy
	{
		get
		{
			return _serverLogProxy;
		}
		set
		{
			_serverLogProxy = value;
		}
	}

	public AppServerHostLogAdapter()
	{
		string text = ConfigurationManager.AppSettings["AppServerHostLogFile"];
		if (bool.TryParse(ConfigurationManager.AppSettings["DebugAppServerHost"], out var result) && result && !string.IsNullOrEmpty(text))
		{
			_fileLogger = new FileLogger(text);
		}
	}

	public void TraceTag(uint tag, LogCategory category, Log.Level level, string message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TraceTag(tag, category, level, message, null);
	}

	public void TraceTag(uint tag, LogCategory category, Log.Level level, string formatString, params object[] data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (ServerLogProxy != null)
		{
			ServerLogProxy.TraceTag(tag, (LogCategory)category, (Level)level, formatString, data);
		}
		else if (_fileLogger != null)
		{
			_fileLogger.TraceTag(tag, category, level, formatString, data);
		}
	}

	public void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Log.Level level, string format, params object[] data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TraceTag(tag, category, level, format, data);
	}

	public void CorrelationStart(Guid guid)
	{
	}

	public void CorrelationAdd(string key, string value)
	{
	}

	public void CorrelationEnd()
	{
	}

	public Guid CorrelationGet()
	{
		return Guid.Empty;
	}

	public bool ShouldTrace(LogCategory category, Log.Level level)
	{
		return true;
	}

	public void Flush()
	{
	}

	public MonitoredScope CreateMonitoredScope(string scopeName)
	{
		return new MonitoredScope(null);
	}

	public void DebugAssertTag(uint tag, LogCategory category, bool condition, string message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DebugAssertTag(tag, category, condition, message, null);
	}

	public void DebugAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (ServerLogProxy != null)
		{
			ServerLogProxy.DebugAssertTag(tag, condition, formatString, data);
		}
		else if (_fileLogger != null)
		{
			_fileLogger.DebugAssertTag(tag, category, condition, formatString, data);
		}
	}

	public void ShipAssertTag(uint tag, LogCategory category, bool condition, string message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ShipAssertTag(tag, category, condition, message, null);
	}

	public void ShipAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (ServerLogProxy != null)
		{
			ServerLogProxy.ShipAssertTag(tag, (LogCategory)category, condition, uint.MaxValue, formatString, data);
		}
		else if (_fileLogger != null)
		{
			_fileLogger.ShipAssertTag(tag, category, condition, formatString, data);
		}
	}

	public void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, string formatString, params object[] data)
	{
		Log.Trace((LogCategory)684, Log.Level.Error, "ShipAssertTagRemoteProcess api should not be called from appserverhost process");
	}

	public string GetTraceLogLocation()
	{
		throw new NotSupportedException("Trace log location is not supported.");
	}
}
