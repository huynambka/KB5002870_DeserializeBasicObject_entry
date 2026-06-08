using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace Microsoft.Owin.Logging;

public class DiagnosticsLoggerFactory : ILoggerFactory
{
	private const string RootTraceName = "Microsoft.Owin";

	private readonly SourceSwitch _rootSourceSwitch;

	private readonly TraceListener _rootTraceListener;

	private readonly ConcurrentDictionary<string, TraceSource> _sources = new ConcurrentDictionary<string, TraceSource>(StringComparer.OrdinalIgnoreCase);

	public DiagnosticsLoggerFactory()
	{
		_rootSourceSwitch = new SourceSwitch("Microsoft.Owin");
		_rootTraceListener = null;
	}

	public DiagnosticsLoggerFactory(SourceSwitch rootSourceSwitch, TraceListener rootTraceListener)
	{
		_rootSourceSwitch = rootSourceSwitch ?? new SourceSwitch("Microsoft.Owin");
		_rootTraceListener = rootTraceListener;
	}

	public ILogger Create(string name)
	{
		return new DiagnosticsLogger(GetOrAddTraceSource(name));
	}

	private TraceSource GetOrAddTraceSource(string name)
	{
		return _sources.GetOrAdd(name, InitializeTraceSource);
	}

	private TraceSource InitializeTraceSource(string traceSourceName)
	{
		TraceSource traceSource = new TraceSource(traceSourceName);
		if (traceSourceName == "Microsoft.Owin")
		{
			if (HasDefaultSwitch(traceSource))
			{
				traceSource.Switch = _rootSourceSwitch;
			}
			if (_rootTraceListener != null)
			{
				traceSource.Listeners.Add(_rootTraceListener);
			}
		}
		else
		{
			string name = ParentSourceName(traceSourceName);
			if (HasDefaultListeners(traceSource))
			{
				TraceSource orAddTraceSource = GetOrAddTraceSource(name);
				traceSource.Listeners.Clear();
				traceSource.Listeners.AddRange(orAddTraceSource.Listeners);
			}
			if (HasDefaultSwitch(traceSource))
			{
				TraceSource orAddTraceSource2 = GetOrAddTraceSource(name);
				traceSource.Switch = orAddTraceSource2.Switch;
			}
		}
		return traceSource;
	}

	private static string ParentSourceName(string traceSourceName)
	{
		int num = traceSourceName.LastIndexOf('.');
		if (num != -1)
		{
			return traceSourceName.Substring(0, num);
		}
		return "Microsoft.Owin";
	}

	private static bool HasDefaultListeners(TraceSource traceSource)
	{
		if (traceSource.Listeners.Count == 1)
		{
			return traceSource.Listeners[0] is DefaultTraceListener;
		}
		return false;
	}

	private static bool HasDefaultSwitch(TraceSource traceSource)
	{
		if (string.IsNullOrEmpty(traceSource.Switch.DisplayName) == string.IsNullOrEmpty(traceSource.Name))
		{
			return traceSource.Switch.Level == SourceLevels.Off;
		}
		return false;
	}
}
