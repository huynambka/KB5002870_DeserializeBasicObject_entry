using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPOutboundCallCounter : SPCallCounter
{
	private const int MaxCallsThreshold = 15;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPOutboundCallCounterName");

	public override string Name => s_Name;

	public string ValueFieldName => "OutboundCallCount";

	public override string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPOutboundCallCounterDescription");

	internal bool Enabled => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableOutboundCallCounter);

	public override string Namespace => "OutboundCall";

	public override IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.OutboundCallTotalCount, base.TotalDuration));
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.OutboundCallTotalDuration, base.Calls.Count));
			return list;
		}
	}

	public SPOutboundCallCounter(int maxValue)
		: base(maxValue)
	{
	}

	public SPOutboundCallCounter()
		: base(15)
	{
	}

	public static void IncrementValue(string name, long duration, bool excludeFromTotal)
	{
		SPCallInfo sPCallInfo = new SPCallInfo();
		sPCallInfo.Name = name;
		sPCallInfo.Duration = duration;
		sPCallInfo.ExcludeFromTotal = excludeFromTotal;
		SPCallInfo info = sPCallInfo;
		SPCallCounter.IncrementValue<SPOutboundCallCounter>(info, "OutboundCall");
	}
}
