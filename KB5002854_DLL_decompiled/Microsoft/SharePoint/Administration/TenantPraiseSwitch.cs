using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class TenantPraiseSwitch : SPSimpleUsageEvent
{
	internal Guid TenantId;

	internal bool Enabled;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("Enabled", Enabled);
			return dictionary;
		}
	}

	public TenantPraiseSwitch(Guid pTenantId, bool pEnabled)
	{
		TenantId = pTenantId;
		Enabled = pEnabled;
	}

	internal TenantPraiseSwitch()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TenantPraiseSwitch", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantId, bool pEnabled)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("Enabled", pEnabled);
		SPSimpleUsageEventLog.WriteLog("TenantPraiseSwitch", dictionary);
	}
}
