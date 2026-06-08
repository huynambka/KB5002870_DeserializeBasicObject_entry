using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPLockWaitCounter : SPCallCounter
{
	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPServiceCallCounterName");

	public override string Name => s_Name;

	public string ValueFieldName => "LockWaitCount";

	public override string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPLockWaitCounterDescription");

	public override string Namespace => "LockWait";

	public override IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.LockWaitTotalDuration, base.TotalDuration));
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.LockWaitCount, base.Calls.Count));
			return list;
		}
	}

	public SPLockWaitCounter(int maxValue)
		: base(maxValue)
	{
	}

	public SPLockWaitCounter()
	{
	}

	public static void IncrementValue(double duration, string lockName)
	{
		SPCallInfo sPCallInfo = new SPCallInfo();
		sPCallInfo.Duration = duration;
		sPCallInfo.Name = lockName;
		SPCallCounter.IncrementValue<SPLockWaitCounter>(sPCallInfo, "LockWait");
	}
}
