using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ComplianceTagWorkloadInfoLog : SPSimpleUsageEvent
{
	internal Guid TenantId;

	internal Guid TagId;

	internal string TagName;

	internal string Workload;

	internal long Count;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("TagId", TagId);
			dictionary.Add("TagName", TagName);
			dictionary.Add("Workload", Workload);
			dictionary.Add("Count", Count);
			return dictionary;
		}
	}

	public ComplianceTagWorkloadInfoLog(Guid pTenantId, Guid pTagId, string pTagName, string pWorkload, long pCount)
	{
		TenantId = pTenantId;
		TagId = pTagId;
		TagName = pTagName;
		Workload = pWorkload;
		Count = pCount;
	}

	internal ComplianceTagWorkloadInfoLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ComplianceTagWorkloadInfoLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantId, Guid pTagId, string pTagName, string pWorkload, long pCount)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("TagId", pTagId);
		dictionary.Add("TagName", pTagName);
		dictionary.Add("Workload", pWorkload);
		dictionary.Add("Count", pCount);
		SPSimpleUsageEventLog.WriteLog("ComplianceTagWorkloadInfoLog", dictionary);
	}
}
