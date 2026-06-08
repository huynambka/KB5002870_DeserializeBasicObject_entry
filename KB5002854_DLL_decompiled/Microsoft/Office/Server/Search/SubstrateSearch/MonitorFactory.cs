using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class MonitorFactory
{
	internal static AbstractReliabilityMonitor GetMonitor(ScenarioType type, ScenarioContext context)
	{
		if (KillSwitchControl.SubstrateSearchReliabilityMonitorKillSwitch)
		{
			return new NullMonitor(context);
		}
		return type switch
		{
			ScenarioType.MultiGeoScenarioMonitor => new MultiGeoSearchMonitor(context), 
			ScenarioType.HttpWebRequestMonitor => new HttpRequestMonitor(context), 
			ScenarioType.TenantInstanceInfoMonitor => new TenantInstanceInfoMonitor(context), 
			ScenarioType.SubstrateSearchScenarioMonitor => new SubstrateSearchMonitor(context), 
			ScenarioType.TenantShardSearchScenarioMonitor => new TenantShardSearchMonitor(context), 
			ScenarioType.EstsAuthenticationMonitor => new EstsAuthenticationMonitor(context), 
			ScenarioType.SpHomeSearchScenarioMonitor => new SpHomeSearchMonitor(context), 
			ScenarioType.PersonalRelevanceContextScenarioMonitor => new PersonalRelevanceContextMonitor(context), 
			_ => throw new NotSupportedException(type.ToString()), 
		};
	}
}
