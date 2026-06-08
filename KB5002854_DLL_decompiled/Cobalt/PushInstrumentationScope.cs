using System;
using Cobalt.Base.Collections;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public class PushInstrumentationScope : PushToCallContext<PushInstrumentationScope>
{
	private bool _finishScopeOnPop;

	private ComponentTracer _componentTracer;

	private MetricCollector _metricCollector;

	private bool _disposed;

	public InstrumentationScope InstrumentationScope { get; private set; }

	public static InstrumentationScope Current
	{
		get
		{
			if (PushToCallContext<PushInstrumentationScope>.CurrentInstance == null)
			{
				return null;
			}
			return PushToCallContext<PushInstrumentationScope>.CurrentInstance.InstrumentationScope;
		}
	}

	public ResourceMonitor ResourceMonitor { get; private set; }

	public ThreadTracer ThreadTracer { get; private set; }

	public static PushInstrumentationScope CreateIfNotPushed()
	{
		return CreateIfNotPushed<InstrumentationScope>();
	}

	public static PushInstrumentationScope CreateIfNotPushed<TInstrumentationScope>() where TInstrumentationScope : InstrumentationScope, new()
	{
		IDisposable disposable = null;
		try
		{
			disposable = CallContext.Ensure();
			if (Current != null)
			{
				return null;
			}
			IDisposable ensureCallContextForCurrentThread = disposable;
			disposable = null;
			return new PushInstrumentationScope(ensureCallContextForCurrentThread, new TInstrumentationScope(), finishScopeOnPop: true);
		}
		finally
		{
			disposable?.Dispose();
		}
	}

	public static PushInstrumentationScope CreateIfNotPushed<TInstrumentationScope>(Func<TInstrumentationScope> createNewFunc) where TInstrumentationScope : InstrumentationScope, new()
	{
		IDisposable disposable = null;
		try
		{
			disposable = CallContext.Ensure();
			if (Current != null)
			{
				return null;
			}
			IDisposable ensureCallContextForCurrentThread = disposable;
			disposable = null;
			return new PushInstrumentationScope(ensureCallContextForCurrentThread, createNewFunc(), finishScopeOnPop: true);
		}
		finally
		{
			disposable?.Dispose();
		}
	}

	public static PushInstrumentationScope PushIfNotPushed(InstrumentationScope instrumentationScope)
	{
		if (instrumentationScope == null)
		{
			return null;
		}
		IDisposable disposable = null;
		try
		{
			disposable = CallContext.Ensure();
			if (Current != null)
			{
				return null;
			}
			IDisposable ensureCallContextForCurrentThread = disposable;
			disposable = null;
			return new PushInstrumentationScope(ensureCallContextForCurrentThread, instrumentationScope);
		}
		finally
		{
			disposable?.Dispose();
		}
	}

	public static PushInstrumentationScope Push(InstrumentationScope instrumentationScope)
	{
		if (instrumentationScope == null)
		{
			return null;
		}
		IDisposable disposable = null;
		try
		{
			disposable = CallContext.Ensure();
			IDisposable ensureCallContextForCurrentThread = disposable;
			disposable = null;
			return new PushInstrumentationScope(ensureCallContextForCurrentThread, instrumentationScope);
		}
		finally
		{
			disposable?.Dispose();
		}
	}

	public PushInstrumentationScope(ItemManagedStack<PushInstrumentationScope> stack, InstrumentationScope instrumentationScope, bool finishScopeOnPop = false)
		: base(stack)
	{
		Init(instrumentationScope, finishScopeOnPop);
	}

	public PushInstrumentationScope(IDisposable ensureCallContextForCurrentThread, InstrumentationScope instrumentationScope, bool finishScopeOnPop = false)
		: base(ensureCallContextForCurrentThread)
	{
		Init(instrumentationScope, finishScopeOnPop);
	}

	private void Init(InstrumentationScope instrumentationScope, bool finishScopeOnPop = false)
	{
		InstrumentationScope = instrumentationScope;
		_finishScopeOnPop = finishScopeOnPop;
		ResourceMonitor = ResourceMonitor.Create();
		ThreadTracer = new ThreadTracer(instrumentationScope.ThreadTraceConfig.IsTracingEnabled, instrumentationScope.PerformanceTraceBuilder);
		_componentTracer = ComponentTracer.CreateThreadSwitchesPossible(ComponentId.Cobalt, Log.Level.Info, "Cobalt operation");
		_metricCollector = new MetricCollector();
	}

	public override StackItem<PushInstrumentationScope> Clone(ItemManagedStack<PushInstrumentationScope> stack)
	{
		throw new NotImplementedException();
	}

	protected override void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (InstrumentationScope != null)
			{
				InstrumentationScope.Metrics.NumericAdd(_metricCollector.PropertyBag);
				if (_finishScopeOnPop)
				{
					InstrumentationScope.FinishScope();
				}
			}
			InstrumentationScope = null;
			if (_metricCollector != null)
			{
				_metricCollector.Dispose();
			}
			if (_componentTracer != null)
			{
				_componentTracer.Dispose();
			}
			if (ThreadTracer != null)
			{
				ThreadTracer.Dispose();
			}
			if (ResourceMonitor != null)
			{
				ResourceMonitor.Dispose();
			}
		}
		_metricCollector = null;
		_componentTracer = null;
		ThreadTracer = null;
		ResourceMonitor = null;
		base.Dispose(disposing);
		_disposed = true;
	}
}
