using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace Microsoft.Owin.Host.SystemWeb.Infrastructure;

internal class DefaultTraceFactory : ITraceFactory
{
	private const string RootTraceName = "Microsoft.Owin.Host.SystemWeb";

	private readonly SourceSwitch _switch = new SourceSwitch("Microsoft.Owin.Host.SystemWeb");

	private readonly ConcurrentDictionary<string, TraceSource> _sources = new ConcurrentDictionary<string, TraceSource>(StringComparer.OrdinalIgnoreCase);

	public ITrace Create(string name)
	{
		return new DefaultTrace(GetOrAddTraceSource(name));
	}

	private TraceSource GetOrAddTraceSource(string name)
	{
		return _sources.GetOrAdd(name, InitializeTraceSource);
	}

	private TraceSource InitializeTraceSource(string key)
	{
		TraceSource traceSource = new TraceSource(key);
		if (key == "Microsoft.Owin.Host.SystemWeb")
		{
			if (HasDefaultSwitch(traceSource))
			{
				traceSource.Switch = _switch;
			}
		}
		else
		{
			if (HasDefaultListeners(traceSource))
			{
				TraceSource orAddTraceSource = GetOrAddTraceSource("Microsoft.Owin.Host.SystemWeb");
				traceSource.Listeners.Clear();
				traceSource.Listeners.AddRange(orAddTraceSource.Listeners);
			}
			if (HasDefaultSwitch(traceSource))
			{
				TraceSource orAddTraceSource2 = GetOrAddTraceSource("Microsoft.Owin.Host.SystemWeb");
				traceSource.Switch = orAddTraceSource2.Switch;
			}
		}
		return traceSource;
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
