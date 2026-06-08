using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRequestUsageCounter : SPCallCounter
{
	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPRequestUsageCounterName");

	public override string Name => s_Name;

	internal string ValueFieldName => "SPRequestCount";

	public override string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPRequestUsageCounterDescription");

	public override string Namespace => "SPRequest";

	public override IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPRequestCount, base.Calls.Count));
			return list;
		}
	}

	public SPRequestUsageCounter(int maxValue)
		: base(maxValue)
	{
	}

	public SPRequestUsageCounter()
	{
	}

	internal static void IncrementValue(SPRequest request)
	{
		if (request != null)
		{
			SPCallInfo sPCallInfo = new SPCallInfo();
			if (!string.IsNullOrEmpty(request.m_Name))
			{
				sPCallInfo.Name = request.m_Name;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Name: {0}", request.m_Name);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("AllocationId: {0}", request.m_AllocationId);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("AllowCleanupWhenThreadEnds: {0}", request.m_AllowCleanupWhenThreadEnds);
			stringBuilder.AppendLine();
			sPCallInfo.Details = stringBuilder.ToString();
			sPCallInfo.Value = string.Empty;
			SPCallCounter.IncrementValue<SPRequestUsageCounter>(sPCallInfo, "SPRequest");
		}
	}
}
