using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceCallCounter : SPCallCounter
{
	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPServiceCallCounterName");

	public override string Name => s_Name;

	public string ValueFieldName => "ServiceCallCount";

	public override string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPServiceCallCounterDescription");

	public override string Namespace => "ServiceCall";

	public override IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.ServiceCallTotalDuration, base.TotalDuration));
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.ServiceCallCount, base.Calls.Count));
			return list;
		}
	}

	public SPServiceCallCounter(int maxValue)
		: base(maxValue)
	{
	}

	public SPServiceCallCounter()
	{
	}

	public static void IncrementValue(SPMonitoredScope scope)
	{
		if (scope != null)
		{
			SPCallInfo sPCallInfo = new SPCallInfo();
			if (!string.IsNullOrEmpty(scope.Name))
			{
				sPCallInfo.Name = scope.Name;
			}
			sPCallInfo.Duration = (double)scope.m_ExecutionTime.Value;
			sPCallInfo.Value = scope.m_ExecutionTime.RenderValueForWeb();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Name: {0}", scope.Name);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("Duration: {0}", sPCallInfo.Value);
			stringBuilder.AppendLine();
			sPCallInfo.Details = stringBuilder.ToString();
			SPCallCounter.IncrementValue<SPServiceCallCounter>(sPCallInfo, "ServiceCall");
		}
	}
}
