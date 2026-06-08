using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class TenantModernSearchSwitch : SPSimpleUsageEvent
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

	public TenantModernSearchSwitch(Guid pTenantId, bool pEnabled)
	{
		TenantId = pTenantId;
		Enabled = pEnabled;
	}

	internal TenantModernSearchSwitch()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TenantModernSearchSwitch", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantId, bool pEnabled)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("Enabled", pEnabled);
		SPSimpleUsageEventLog.WriteLog("TenantModernSearchSwitch", dictionary);
	}
}
