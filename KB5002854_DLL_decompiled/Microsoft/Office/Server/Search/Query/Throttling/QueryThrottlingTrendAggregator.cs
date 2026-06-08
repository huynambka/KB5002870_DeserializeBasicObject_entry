using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal abstract class QueryThrottlingTrendAggregator : QueryThrottlingAggregator<QueryThrottlingInputTrendKey>
{
	internal HashSet<string> ExcludeClientTypes { get; private set; }

	public QueryThrottlingTrendAggregator(IQueryThrottlingGate gate)
		: base(gate)
	{
		ExcludeClientTypes = new HashSet<string>();
		string[] array = ReadExcludeClientTypes();
		if (array == null)
		{
			return;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text))
			{
				ExcludeClientTypes.Add(text);
			}
		}
	}

	internal override QueryThrottlingMonitor CreateNewMonitor()
	{
		return new QueryThrottlingMonitor(ReadQueryThrottlingHistoryInterval(), ReadMonitorMode());
	}

	protected QueryThrottlingMonitor.MonitorMode ReadMonitorMode()
	{
		if ((bool)base.Gate.ThrottlingComponent.SearchApplication.GetSetting("Config:UseAverageQueryThrottlingTrendType"))
		{
			return QueryThrottlingMonitor.MonitorMode.Average;
		}
		return QueryThrottlingMonitor.MonitorMode.Sum;
	}

	protected int ReadNumQueriesThreshold()
	{
		return (int)base.Gate.ThrottlingComponent.SearchApplication.GetSetting("Config:QueryThrottlingTrendMinNumQueries");
	}

	protected string[] ReadExcludeClientTypes()
	{
		string text = (string)base.Gate.ThrottlingComponent.SearchApplication.GetSetting("Config:QueryThrottlingTrendExcludeClientTypes");
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return text.Split(';');
	}

	protected bool ShouldExcludeClientType(string clientType)
	{
		return ExcludeClientTypes.Contains(clientType);
	}
}
