using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingMachineHealthGate : QueryThrottlingGate<QueryThrottlingInputMachineStateKey>
{
	private object m_counterLock = new object();

	internal string CategoryName { get; private set; }

	internal string CounterName { get; private set; }

	internal List<QPPerformanceCounterDefinition> Counters { get; private set; }

	internal ThrottlingMachineHealthComponentRole ComponentRole { get; private set; }

	internal ThrottlingMachineHealthType CounterType { get; private set; }

	internal IEnumerable<List<string>> ServerGroups { get; private set; }

	internal Guid CurrentTopologyId { get; private set; }

	public QueryThrottlingMachineHealthGate(QueryThrottlingComponent throttlingComponent, ThrottlingGateType gateType, ThrottlingMachineHealthComponentRole componentRole, ThrottlingMachineHealthType counterType)
		: base(throttlingComponent, gateType)
	{
		CategoryName = QueryThrottlingConstants.MachineHealthCounterMap[counterType].CategoryName;
		CounterName = QueryThrottlingConstants.MachineHealthCounterMap[counterType].CounterName;
		Counters = new List<QPPerformanceCounterDefinition>();
		ComponentRole = componentRole;
		CounterType = counterType;
	}

	public override void Initialize()
	{
		base.Initialize();
		RefreshPerformanceCounters();
	}

	protected override void CreateAggregator()
	{
		m_aggregator = new QueryThrottlingMachineHealthAggregator(this, Counters);
	}

	protected override Dictionary<QueryThrottlingInputMachineStateKey, double> GetValues()
	{
		Dictionary<QueryThrottlingInputMachineStateKey, double> dictionary = new Dictionary<QueryThrottlingInputMachineStateKey, double>();
		Dictionary<QueryThrottlingInputMachineStateKey, double> values = base.GetValues();
		foreach (List<string> serverGroup in ServerGroups)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				StringBuilder sbNames = new StringBuilder();
				serverGroup.ForEach(delegate(string server)
				{
					sbNames.Append(server);
				});
				ULS.SendTraceTag(1439382u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "{0}.{1}: Retrieving value for server group {2}", GetType().ToString(), ComponentRole, sbNames.ToString());
			}
			double num = -1.0;
			string text = string.Empty;
			foreach (string item in serverGroup)
			{
				QueryThrottlingInputMachineStateKey key = new QueryThrottlingInputMachineStateKey(item);
				if (values.TryGetValue(key, out var value) && value > num)
				{
					num = value;
				}
				text += item;
			}
			if (num >= 0.0)
			{
				QueryThrottlingInputMachineStateKey key2 = new QueryThrottlingInputMachineStateKey(text);
				dictionary[key2] = num;
			}
		}
		return dictionary;
	}

	public override void UpdateConfiguration()
	{
		RefreshPerformanceCounters();
	}

	protected override void Dispose(bool userRequested)
	{
		base.Dispose(userRequested);
		lock (m_counterLock)
		{
			if (Counters == null)
			{
				return;
			}
			foreach (QPPerformanceCounterDefinition counter in Counters)
			{
				base.ThrottlingComponent.PerformanceCounters.RemoveCounter(counter);
			}
			Counters = null;
		}
	}

	private void RefreshPerformanceCounters()
	{
		SearchServiceApplication searchApplication = base.ThrottlingComponent.SearchApplication;
		if (!(searchApplication.ActiveTopology.TopologyId == CurrentTopologyId))
		{
			RemovePerformanceCounters();
			ServerGroups = ReadTopology(searchApplication.ActiveTopology, ComponentRole);
			HashSet<string> uniqueServers = GetUniqueServers();
			AddPerformanceCounters(uniqueServers);
			if (m_aggregator != null)
			{
				m_aggregator.Update();
			}
			CurrentTopologyId = searchApplication.ActiveTopology.TopologyId;
		}
	}

	private IEnumerable<List<string>> ReadTopology(ISearchTopology topology, ThrottlingMachineHealthComponentRole componentRole)
	{
		IEnumerable<List<string>> enumerable = null;
		IEnumerable<ISearchComponent> enumerable2 = null;
		switch (componentRole)
		{
		case ThrottlingMachineHealthComponentRole.QueryProcessing:
			enumerable2 = (IEnumerable<ISearchComponent>)topology.GetComponents().OfType<QueryProcessingComponent>();
			enumerable = from c in enumerable2
				group c.ServerName by c.ServerName into @group
				select @group.ToList();
			break;
		case ThrottlingMachineHealthComponentRole.Index:
		{
			IEnumerable<IndexComponent> enumerable3 = topology.GetComponents().OfType<IndexComponent>();
			enumerable2 = (IEnumerable<ISearchComponent>)enumerable3;
			enumerable = from c in enumerable3
				group ((Component)c).ServerName by c.IndexPartitionOrdinal into @group
				select @group.ToList();
			break;
		}
		default:
			ULS.SendTraceTag(1439383u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "QueryThrottlingMachineHealthGate: Invalid component role while initializing topology {0}", ComponentRole);
			break;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (List<string> item in enumerable)
		{
			stringBuilder.Append("[");
			foreach (string item2 in item)
			{
				stringBuilder.AppendFormat("{0};", item2);
			}
			stringBuilder.Append("]   ");
		}
		ULS.SendTraceTag(1439384u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "QueryThrottlingMachineHealthGate: {0} role server groups {1}", ComponentRole.ToString(), stringBuilder.ToString());
		return enumerable;
	}

	private void RemovePerformanceCounters()
	{
		lock (m_counterLock)
		{
			foreach (QPPerformanceCounterDefinition counter in Counters)
			{
				base.ThrottlingComponent.PerformanceCounters.RemoveCounter(counter);
			}
			Counters.Clear();
		}
	}

	private void AddPerformanceCounters(HashSet<string> serverNames)
	{
		lock (m_counterLock)
		{
			foreach (string serverName in serverNames)
			{
				QPPerformanceCounterDefinition qPPerformanceCounterDefinition = new QPPerformanceCounterDefinition(serverName, CategoryName, CounterName, "_Total");
				base.ThrottlingComponent.PerformanceCounters.AddCounter(qPPerformanceCounterDefinition);
				Counters.Add(qPPerformanceCounterDefinition);
			}
		}
	}

	private HashSet<string> GetUniqueServers()
	{
		HashSet<string> serverNames = new HashSet<string>();
		foreach (List<string> serverGroup in ServerGroups)
		{
			serverGroup.ForEach(delegate(string serverName)
			{
				serverNames.Add(serverName);
			});
		}
		return serverNames;
	}
}
