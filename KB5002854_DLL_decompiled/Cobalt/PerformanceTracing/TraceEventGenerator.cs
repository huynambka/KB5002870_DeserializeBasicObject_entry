using System;
using Cobalt.AllMetrics;

namespace Cobalt.PerformanceTracing;

public sealed class TraceEventGenerator : IDisposable
{
	private readonly ulong _sequenceNumber;

	private readonly ResourceMonitor _monitor;

	private readonly bool _disposeMonitor;

	private readonly ResourceConsumptionMetrics _resourcesAtStart;

	private readonly ResourceConsumptionMetrics _switchedOutResources = new ResourceConsumptionMetrics();

	public ComponentId ComponentId { get; private set; }

	public string ComponentMethodName { get; private set; }

	public TraceEventGenerator(ComponentId componentId, string methodName, bool uncontrolledThreadSwitchesPossible = false)
	{
		ComponentId = componentId;
		ComponentMethodName = methodName;
		ThreadTracer first = ThreadTracer.First;
		_sequenceNumber = first?.AllocateSequenceNumber() ?? 0;
		if (first != null)
		{
			if (uncontrolledThreadSwitchesPossible)
			{
				_monitor = first.ResourceMonitor;
			}
			else
			{
				_monitor = ResourceMonitor.GetFirstBasedOn(first.ResourceMonitor);
				if (_monitor == null)
				{
					_monitor = ResourceMonitor.CreateBasedOn(first.ResourceMonitor);
					_disposeMonitor = true;
				}
			}
		}
		else
		{
			_monitor = ResourceMonitor.Create(uncontrolledThreadSwitchesPossible);
			_disposeMonitor = true;
		}
		_resourcesAtStart = _monitor.GetAsMetrics();
	}

	public PerformanceTraceEvent CreateEvent(ResourceConsumptionMetrics additionalSwitchedOut = null)
	{
		ResourceConsumptionMetrics asMetrics = _monitor.GetAsMetrics();
		ResourceConsumptionMetrics resourceConsumptionMetrics = asMetrics.CloneMetrics();
		resourceConsumptionMetrics.SubtractWithOverflowProtection(_resourcesAtStart);
		ResourceConsumptionMetrics resourceConsumptionMetrics2 = asMetrics.CloneMetrics();
		resourceConsumptionMetrics2.SubtractWithOverflowProtection(_resourcesAtStart);
		resourceConsumptionMetrics2.SubtractWithOverflowProtection(_switchedOutResources);
		if (additionalSwitchedOut != null)
		{
			resourceConsumptionMetrics2.SubtractWithOverflowProtection(additionalSwitchedOut);
		}
		return new PerformanceTraceEvent(ComponentId, ComponentMethodName, _sequenceNumber, _resourcesAtStart, resourceConsumptionMetrics, resourceConsumptionMetrics2);
	}

	public void Dispose()
	{
		if (_monitor != null && _disposeMonitor)
		{
			_monitor.Dispose();
		}
	}

	public void AddSwitchedOut(ResourceConsumptionMetrics resources)
	{
		_switchedOutResources.AddFrom(resources);
	}
}
