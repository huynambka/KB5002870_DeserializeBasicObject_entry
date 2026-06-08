using System;
using System.Collections.Generic;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.PerformanceTracing;

public sealed class ThreadTracer : PushToCallContext<ThreadTracer>
{
	public class Config
	{
		private readonly bool _isTracingEnabled;

		private readonly PerformanceTraceType _performanceTraceType;

		private readonly ulong _eventThresholdMsec;

		public bool IsTracingEnabled => _isTracingEnabled;

		public PerformanceTraceType PerformanceTraceType => _performanceTraceType;

		public ulong EventThresholdMsec => _eventThresholdMsec;

		public Config(bool isTracingEnabled, PerformanceTraceType performanceTraceType, ulong eventThresholdMsec)
		{
			_isTracingEnabled = isTracingEnabled;
			_performanceTraceType = performanceTraceType;
			_eventThresholdMsec = eventThresholdMsec;
		}

		public PerformanceTrace.BuilderBase CreateBuilder()
		{
			return PerformanceTraceType switch
			{
				PerformanceTraceType.Aggregated => new AggregatedPerformanceTrace.Builder(), 
				PerformanceTraceType.Timeline => new TimelinePerformanceTrace.Builder(EventThresholdMsec), 
				PerformanceTraceType.None => null, 
				_ => throw new ArgumentOutOfRangeException("performanceTraceType"), 
			};
		}
	}

	private static readonly Guid PerformanceTraceKillSwitchId = new Guid("9A6B1CAA-99FA-441D-A005-41AC8D5CB009");

	private static readonly LazyEvaluatedProperty<bool> _performanceTraceKillSwitchActivated = new LazyEvaluatedProperty<bool>(() => KillSwitch.IsActive(PerformanceTraceKillSwitchId, "7/18/2017", "Cobalt_PerformanceTracing"), TimeSpan.FromSeconds(30.0));

	private ComponentTracer _untrackedComponentTracer;

	private readonly PerformanceTrace.BuilderBase _performanceTraceBuilder;

	private readonly ResourceConsumptionMetrics _resourceConsumptionAtStart;

	private readonly bool _disposeResourceMonitor;

	internal static bool IsPerformanceTraceKillSwitchActivated
	{
		get
		{
			if (Context.Current == null || HostServices.Current == null)
			{
				return false;
			}
			return _performanceTraceKillSwitchActivated.Value;
		}
	}

	public static ThreadTracer Current => PushToCallContext<ThreadTracer>.CurrentInstance;

	public static ThreadTracer First
	{
		get
		{
			ThreadTracer threadTracer = Current;
			while (threadTracer != null && threadTracer.Previous != null)
			{
				threadTracer = threadTracer.Previous;
			}
			return threadTracer;
		}
	}

	public bool IsTracingEnabled { get; set; }

	public ResourceMonitor ResourceMonitor { get; private set; }

	public PerformanceTraceType TraceType => _performanceTraceBuilder.TraceType;

	public static ThreadTracer Create(Config config)
	{
		if (IsPerformanceTraceKillSwitchActivated)
		{
			return null;
		}
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		return new ThreadTracer(config.IsTracingEnabled, config.CreateBuilder());
	}

	public static ThreadTracer CreateIfNotExists(Config config)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (Current != null && Current.TraceType == config.PerformanceTraceType && Current.IsTracingEnabled == config.IsTracingEnabled)
		{
			return null;
		}
		return Create(config);
	}

	public ThreadTracer(bool enableTracing, PerformanceTrace.BuilderBase performanceTraceBuilder)
	{
		IsTracingEnabled = enableTracing;
		_performanceTraceBuilder = performanceTraceBuilder;
		ThreadTracer first = First;
		if (first != null && !object.ReferenceEquals(this, first))
		{
			ResourceMonitor = first.ResourceMonitor;
		}
		else
		{
			ResourceMonitor = ResourceMonitor.Create(uncontrolledThreadSwitchesPossible: true);
			_disposeResourceMonitor = true;
		}
		_resourceConsumptionAtStart = ResourceMonitor.GetAsMetrics();
		_untrackedComponentTracer = ComponentTracer.CreateThreadSwitchesPossible(ComponentId.Untracked, null, "ThreadTracer Scope");
	}

	public static bool IsTracingEnabledForComponent(ComponentId componentId)
	{
		if (componentId == ComponentId.SharePointMonitoredScopes)
		{
			return false;
		}
		for (ThreadTracer threadTracer = Current; threadTracer != null; threadTracer = threadTracer.Previous)
		{
			if (threadTracer.IsTracingEnabled)
			{
				return true;
			}
		}
		return false;
	}

	public static void RecordEvent(PerformanceTraceEvent traceEvent)
	{
		for (ThreadTracer threadTracer = Current; threadTracer != null; threadTracer = threadTracer.Previous)
		{
			if (threadTracer._performanceTraceBuilder != null)
			{
				threadTracer._performanceTraceBuilder.LogEvent(traceEvent);
			}
		}
	}

	public ulong AllocateSequenceNumber()
	{
		return _performanceTraceBuilder.AllocateSequenceNumber();
	}

	public PerformanceTrace GetCurrentTrace()
	{
		if (_performanceTraceBuilder == null)
		{
			return null;
		}
		IList<PerformanceTraceEvent> outstandingEvents = ComponentTracer.GetOutstandingEvents();
		ResourceConsumptionMetrics asMetrics = ResourceMonitor.GetAsMetrics();
		asMetrics.SubtractWithOverflowProtection(_resourceConsumptionAtStart);
		return _performanceTraceBuilder.ToPerformanceTrace(asMetrics, outstandingEvents);
	}

	public override StackItem<ThreadTracer> Clone(ItemManagedStack<ThreadTracer> stack)
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		if (_untrackedComponentTracer != null)
		{
			_untrackedComponentTracer.Dispose();
			_untrackedComponentTracer = null;
		}
		base.Dispose(disposing);
		if (disposing)
		{
			if (ResourceMonitor != null && _disposeResourceMonitor)
			{
				ResourceMonitor.Dispose();
			}
			ResourceMonitor = null;
		}
	}
}
