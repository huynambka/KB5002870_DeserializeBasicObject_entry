using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingMachineHealthAggregator : QueryThrottlingAggregator<QueryThrottlingInputMachineStateKey>
{
	private HashSet<string> m_counterPaths = new HashSet<string>();

	internal List<QPPerformanceCounterDefinition> Counters { get; private set; }

	public QueryThrottlingMachineHealthAggregator(IQueryThrottlingGate gate, List<QPPerformanceCounterDefinition> counters)
		: base(gate)
	{
		Counters = counters;
		Update();
	}

	internal override QueryThrottlingMonitor CreateNewMonitor()
	{
		return new QueryThrottlingMonitor(ReadQueryThrottlingHistoryInterval(), QueryThrottlingMonitor.MonitorMode.Average);
	}

	public override void Update()
	{
		new HashSet<string>();
		foreach (QPPerformanceCounterDefinition counter in Counters)
		{
			m_counterPaths.Add(counter.FullPath);
		}
	}

	protected override void RegisterParserEventHandler(TraceEventParser eventParser)
	{
		MicrosoftSharePointProductsSharePointServerSearchTraceEventParser val = (MicrosoftSharePointProductsSharePointServerSearchTraceEventParser)(object)((eventParser is MicrosoftSharePointProductsSharePointServerSearchTraceEventParser) ? eventParser : null);
		if (eventParser != null)
		{
			val.QPPerformanceCounter += OnPerformanceCounterValue;
			return;
		}
		ULS.SendTraceTag(1439377u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "QueryThrottlingMachineHealthAggregator, not setting event parser. Received type {0}, expected {1}", ((object)eventParser).GetType().ToString(), typeof(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser).ToString());
	}

	private void OnPerformanceCounterValue(QPPerformanceCounterTraceEvent e)
	{
		try
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439378u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingMachineHealthAggregator: Received event: {0}", ((object)e).ToString());
			}
			if (ShouldProcessEvent(e.ApplicationId, e.NodeName))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "\\{0}\\{1}\\{2}\\{3}", e.MachineName, e.CategoryName, e.InstanceName, e.CounterName);
				if (!m_counterPaths.Contains(text))
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
					{
						ULS.SendTraceTag(1439379u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingMachineHealthAggregator: Ignoring counter value {0}", text);
					}
				}
				else
				{
					AddPerformanceCounterValue(e.MachineName, e.CounterValue);
				}
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439380u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingMachineHealthAggregator: Not processing event");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1439381u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception when processing OnPerformanceCounterValue {0}", Logs.ExceptionInfo(ex));
		}
	}

	private void AddPerformanceCounterValue(string machineName, float value)
	{
		QueryThrottlingInputMachineStateKey key = new QueryThrottlingInputMachineStateKey(machineName);
		GetOrAddMonitor(key, out var monitor);
		monitor.AddValue(DateTime.Now, value);
	}
}
