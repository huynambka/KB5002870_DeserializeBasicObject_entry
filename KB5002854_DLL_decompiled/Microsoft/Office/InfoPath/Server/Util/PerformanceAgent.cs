using System;
using System.Diagnostics;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class PerformanceAgent : IDisposable
{
	internal enum AgentType
	{
		Job,
		Session,
		DataAdapterSubmit,
		DataAdapterQuery
	}

	private struct PerfCounterSet
	{
		internal PCID averageDurationPcid;

		internal PCID averageDurationBasePcid;

		internal PCID startedPerSecondPcid;

		internal PCID completedPerSecondPcid;

		internal PCID failuresPerSecondPcid;

		internal PerfCounterSet(PCID averageDuration, PCID averageDurationBase, PCID startedPerSecond, PCID completedPerSecond, PCID failuresPerSecond)
		{
			averageDurationPcid = averageDuration;
			averageDurationBasePcid = averageDurationBase;
			startedPerSecondPcid = startedPerSecond;
			completedPerSecondPcid = completedPerSecond;
			failuresPerSecondPcid = failuresPerSecond;
		}
	}

	private static PerfCounterSet[] CounterSets = CreateCounterSets();

	private AgentType _agentType;

	private Stopwatch _stopWatch;

	private bool _disposed;

	private string _instanceName;

	private bool _completedSuccesfully;

	private static readonly double ticksConversionFactor = (double)Stopwatch.Frequency / 10000000.0;

	internal bool CompletedSuccesfully
	{
		get
		{
			return _completedSuccesfully;
		}
		set
		{
			_completedSuccesfully = value;
		}
	}

	private static PerfCounterSet[] CreateCounterSets()
	{
		return new PerfCounterSet[4]
		{
			new PerfCounterSet(PCID.IpfsInstanceJobAverageDuration, PCID.IpfsInstanceJobAverageDurationBase, PCID.IpfsInstanceJobStartedRate, PCID.IpfsInstanceJobFinishedRate, PCID.IpfsInstanceJobFinishedRate),
			new PerfCounterSet(PCID.IpfsInstanceSessionAverageDuration, PCID.IpfsInstanceSessionAverageDurationBase, PCID.IpfsInstanceSessionStartedRate, PCID.IpfsInstanceSessionFinishedRate, PCID.IpfsInstanceSessionFinishedRate),
			new PerfCounterSet(PCID.IpfsInstanceSubmitAverageDuration, PCID.IpfsInstanceSubmitAverageDurationBase, PCID.IpfsInstanceSubmitStartedRate, PCID.IpfsInstanceSubmitFinishedRate, PCID.IpfsInstanceSubmitFailureRate),
			new PerfCounterSet(PCID.IpfsInstanceQueryAverageDuration, PCID.IpfsInstanceQueryAverageDurationBase, PCID.IpfsInstanceQueryStartedRate, PCID.IpfsInstanceQueryFinishedRate, PCID.IpfsInstanceQueryFailureRate)
		};
	}

	private static PerfCounterSet GetCounterSet(AgentType agentType)
	{
		return CounterSets[(int)agentType];
	}

	internal PerformanceAgent(AgentType agentType, Solution solution)
	{
		_agentType = agentType;
		_instanceName = ComputeInstanceName(solution);
		RecordStart(agentType, _instanceName);
		_stopWatch = new Stopwatch();
		_stopWatch.Start();
	}

	~PerformanceAgent()
	{
		Dispose();
	}

	internal static void RecordStart(AgentType agentType, string instanceName)
	{
		PerfCounterSet counterSet = GetCounterSet(agentType);
		int totalsHandle = FormServer.PerfmonManager.TotalsHandle;
		int instanceHandle = FormServer.PerfmonManager[instanceName];
		ULS.PerfmonInstanceIncrement(totalsHandle, counterSet.startedPerSecondPcid, 1L);
		ULS.PerfmonInstanceIncrement(instanceHandle, counterSet.startedPerSecondPcid, 1L);
	}

	internal static void RecordEnd(AgentType agentType, TimeSpan deltaTime, string instanceName, bool success)
	{
		PerfCounterSet counterSet = GetCounterSet(agentType);
		int totalsHandle = FormServer.PerfmonManager.TotalsHandle;
		int instanceHandle = FormServer.PerfmonManager[instanceName];
		long num = (long)((double)deltaTime.Ticks * ticksConversionFactor);
		if (num >= 0)
		{
			ULS.PerfmonInstanceIncrement(totalsHandle, counterSet.averageDurationPcid, num);
			ULS.PerfmonInstanceIncrement(instanceHandle, counterSet.averageDurationPcid, num);
			ULS.PerfmonInstanceIncrement(totalsHandle, counterSet.averageDurationBasePcid, 1L);
			ULS.PerfmonInstanceIncrement(instanceHandle, counterSet.averageDurationBasePcid, 1L);
		}
		ULS.PerfmonInstanceIncrement(totalsHandle, success ? counterSet.completedPerSecondPcid : counterSet.failuresPerSecondPcid, 1L);
		ULS.PerfmonInstanceIncrement(instanceHandle, success ? counterSet.completedPerSecondPcid : counterSet.failuresPerSecondPcid, 1L);
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			TimeSpan deltaTime = new TimeSpan(-1L);
			if (_stopWatch != null)
			{
				deltaTime = _stopWatch.Elapsed;
				_stopWatch = null;
			}
			RecordEnd(_agentType, deltaTime, _instanceName, _completedSuccesfully);
		}
		_disposed = true;
		GC.SuppressFinalize(this);
	}

	internal static string ComputeInstanceName(Solution solution)
	{
		int num = ULS.PerfmonInstanceGetMaxNameLength();
		string caption = solution.Information.Caption;
		int length = caption.Length;
		if (length >= num)
		{
			return caption.Substring(0, num);
		}
		if (length + 15 >= num)
		{
			return caption;
		}
		string displayValue = solution.Information.SolutionId.DisplayValue;
		return caption + " (" + displayValue.Substring(0, Math.Min(displayValue.Length, num - length - 4)) + ")";
	}
}
