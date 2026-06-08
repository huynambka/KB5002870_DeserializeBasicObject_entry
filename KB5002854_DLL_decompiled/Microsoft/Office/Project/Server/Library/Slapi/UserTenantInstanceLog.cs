using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class UserTenantInstanceLog : SPSimpleUsageEvent
{
	internal Guid TenantId;

	internal Guid SubscriptionId;

	internal Guid TenantInstanceId;

	internal Guid ProvisionedTenantInstanceId;

	internal string LiveId;

	internal string PDL;

	internal bool HasODB;

	internal string ProvisionedGeoLocation;

	internal Guid DSGuid;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("SubscriptionId", SubscriptionId);
			dictionary.Add("TenantInstanceId", TenantInstanceId);
			dictionary.Add("ProvisionedTenantInstanceId", ProvisionedTenantInstanceId);
			dictionary.Add("LiveId", LiveId);
			dictionary.Add("PDL", PDL);
			dictionary.Add("HasODB", HasODB);
			dictionary.Add("ProvisionedGeoLocation", ProvisionedGeoLocation);
			dictionary.Add("DSGuid", DSGuid);
			return dictionary;
		}
	}

	public UserTenantInstanceLog(Guid pTenantId, Guid pSubscriptionId, Guid pTenantInstanceId, Guid pProvisionedTenantInstanceId, string pLiveId, string pPDL, bool pHasODB, string pProvisionedGeoLocation, Guid pDSGuid)
	{
		TenantId = pTenantId;
		SubscriptionId = pSubscriptionId;
		TenantInstanceId = pTenantInstanceId;
		ProvisionedTenantInstanceId = pProvisionedTenantInstanceId;
		LiveId = pLiveId;
		PDL = pPDL;
		HasODB = pHasODB;
		ProvisionedGeoLocation = pProvisionedGeoLocation;
		DSGuid = pDSGuid;
	}

	internal UserTenantInstanceLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("UserTenantInstanceLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantId, Guid pSubscriptionId, Guid pTenantInstanceId, Guid pProvisionedTenantInstanceId, string pLiveId, string pPDL, bool pHasODB, string pProvisionedGeoLocation, Guid pDSGuid)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("SubscriptionId", pSubscriptionId);
		dictionary.Add("TenantInstanceId", pTenantInstanceId);
		dictionary.Add("ProvisionedTenantInstanceId", pProvisionedTenantInstanceId);
		dictionary.Add("LiveId", pLiveId);
		dictionary.Add("PDL", pPDL);
		dictionary.Add("HasODB", pHasODB);
		dictionary.Add("ProvisionedGeoLocation", pProvisionedGeoLocation);
		dictionary.Add("DSGuid", pDSGuid);
		SPSimpleUsageEventLog.WriteLog("UserTenantInstanceLog", dictionary);
	}
}
