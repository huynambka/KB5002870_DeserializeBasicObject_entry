using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Cobalt.AllMetrics;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public class InstrumentationScope
{
	public abstract class OperationResult
	{
		private readonly List<object> _supplementalInstrumentationObjects = new List<object>();

		public Error TheResult { get; set; }

		public IList<object> SupplementalInstrumentation => _supplementalInstrumentationObjects.AsReadOnly();

		public void AddSupplementalInstrumentation(object obj)
		{
			_supplementalInstrumentationObjects.Add(obj);
		}
	}

	public class Result
	{
		public bool WasNoOp { get; private set; }

		public PerformanceTrace PerformanceTrace { get; private set; }

		public Result(bool wasNoOp, PerformanceTrace performanceTrace)
		{
			WasNoOp = wasNoOp;
			PerformanceTrace = performanceTrace;
		}
	}

	private bool _finished;

	private bool _logResults;

	private readonly List<OperationResult> _operationResults;

	private readonly ResourceConsumptionMetrics _resourceConsumptionMetrics;

	private readonly Stopwatch _stopwatch;

	public static InstrumentationScope Current => PushInstrumentationScope.Current;

	public ThreadTracer.Config ThreadTraceConfig { get; private set; }

	public PerformanceTrace.BuilderBase PerformanceTraceBuilder { get; private set; }

	public PropertyBag Metrics { get; private set; }

	public IEnumerable<OperationResult> OperationResults => _operationResults;

	public InstrumentationScope()
		: this(null)
	{
	}

	public InstrumentationScope(ThreadTracer.Config threadTraceConfig, bool logResults = true)
	{
		_operationResults = new List<OperationResult>();
		_logResults = logResults;
		ThreadTraceConfig = threadTraceConfig ?? new ThreadTracer.Config(isTracingEnabled: true, PerformanceTraceType.Aggregated, 0uL);
		PerformanceTraceBuilder = ThreadTraceConfig.CreateBuilder();
		_resourceConsumptionMetrics = new ResourceConsumptionMetrics();
		_stopwatch = Stopwatch.StartNew();
		Metrics = new PropertyBag();
	}

	public ResourceConsumptionMetrics GetCurrentResourceConsumptionMetrics()
	{
		if (PushInstrumentationScope.Current == null)
		{
			_resourceConsumptionMetrics.WallClockTimeInNanosec = _stopwatch.ElapsedNsec();
			return _resourceConsumptionMetrics;
		}
		ResourceConsumptionMetrics asMetrics = PushToCallContext<PushInstrumentationScope>.CurrentInstance.ResourceMonitor.GetAsMetrics();
		asMetrics.AddFrom(_resourceConsumptionMetrics);
		asMetrics.WallClockTimeInNanosec = _stopwatch.ElapsedNsec();
		return asMetrics;
	}

	public Result FinishScope()
	{
		try
		{
			if (_finished)
			{
				throw new InvalidOperationException();
			}
			_finished = true;
			PerformanceTrace performanceTrace = null;
			bool flag = !OperationResults.Any();
			if (!flag && _logResults)
			{
				performanceTrace = ((PerformanceTraceBuilder != null) ? PerformanceTraceBuilder.ToPerformanceTrace(GetCurrentResourceConsumptionMetrics()) : null);
				OnScopeFinished(performanceTrace);
				ConciseValueCollection conciseValueCollection = new ConciseValueCollection();
				if (performanceTrace != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Performance Data: ");
					foreach (Tuple<ComponentId, ResourceConsumptionMetrics> totalResourceUsageForComponent in performanceTrace.GetTotalResourceUsageForComponents())
					{
						ComponentId item = totalResourceUsageForComponent.Item1;
						ResourceConsumptionMetrics item2 = totalResourceUsageForComponent.Item2;
						stringBuilder.AppendFormat("[{0}: ", item);
						stringBuilder.AppendFormat("Wall-{0}", item2.WallClockTimeInMsec());
						if (item2.CpuTimeInMsec() != 0)
						{
							stringBuilder.AppendFormat(",Cpu-{0}", item2.CpuTimeInMsec());
						}
						if (item2.ManagedBytes != 0)
						{
							stringBuilder.AppendFormat("Soh-{0}", new ByteSize(item2.ManagedBytes));
						}
						if (item2.ManagedLohBytes != 0)
						{
							stringBuilder.AppendFormat(",Loh-{0}", new ByteSize(item2.ManagedLohBytes));
						}
						stringBuilder.Append("]");
					}
					Log.WriteTag(23621657u, ComponentId.SharePoint, Log.Level.Info, stringBuilder.ToString());
					if (performanceTrace.TotalResourceUsage != null)
					{
						conciseValueCollection.Add(new ConciseValue("TotalResources", performanceTrace.TotalResourceUsage));
					}
				}
			}
			return new Result(flag, performanceTrace);
		}
		catch (Exception exception)
		{
			Log.WriteTag(24512418u, ComponentId.Instrumentation, exception, Log.Level.Critical, logStackTrace: false, "FinishScope", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\Diagnostics\\InstrumentationScope.cs", 198);
			return new Result(wasNoOp: true, null);
		}
	}

	protected virtual void OnScopeFinished(PerformanceTrace performanceTrace)
	{
	}

	public void AddOperationResult(OperationResult operationResult)
	{
		_operationResults.Add(operationResult);
	}
}
