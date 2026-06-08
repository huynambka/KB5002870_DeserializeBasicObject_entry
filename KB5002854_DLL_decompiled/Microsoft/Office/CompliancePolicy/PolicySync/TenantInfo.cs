using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class TenantInfo
{
	internal const int MaxTrackedWorkloadCount = 100;

	internal const int MaxTrackedSyncNotificationCount = 10;

	internal const int MaxTrackedSyncedObjectCount = 20;

	public Guid TenantId { get; set; }

	public string SyncSvcUrl { get; set; }

	public DateTime? LastStartedSyncUTC { get; set; }

	public DateTime? LastAttemptedSyncUTC { get; set; }

	public DateTime? LastSuccessfulSyncUTC { get; set; }

	public DateTime? LastErrorTimeUTC { get; set; }

	public string[] LastErrors { get; set; }

	public Dictionary<ConfigurationObjectType, SyncInfo> SyncInfoTable { get; set; }

	public Queue<SyncNotificationInfo> LastSyncNotifications { get; set; }

	public Queue<ObjectSyncDiagnosticsInfo> LastSyncedObjects { get; set; }

	public string LastMasterCorrelationId { get; set; }

	public string LastWorkloadCorrelationId { get; set; }

	public Queue<Dictionary<string, string>> LastWorkloadInfos { get; set; }

	public TenantInfo(Guid tenantId, string syncSvcUrl, Dictionary<ConfigurationObjectType, SyncInfo> syncInfoTable)
	{
		ArgumentValidator.ThrowIfNull("syncSvcUrl", syncSvcUrl);
		TenantId = tenantId;
		SyncSvcUrl = syncSvcUrl;
		SyncInfoTable = syncInfoTable;
	}

	internal TenantInfo()
	{
	}

	public void RecordWorkloadInformation()
	{
		if (LastWorkloadInfos == null)
		{
			LastWorkloadInfos = new Queue<Dictionary<string, string>>(100);
		}
		bool flag = LastSuccessfulSyncUTC >= LastAttemptedSyncUTC;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("LastWorkloadCorrelationId", LastWorkloadCorrelationId);
		dictionary.Add("LastStartedSyncUTC", LastStartedSyncUTC.ToString());
		dictionary.Add("LastAttemptedSyncUTC", LastAttemptedSyncUTC.ToString());
		dictionary.Add("isSucessful", flag.ToString());
		Dictionary<string, string> item = dictionary;
		Utility.AddItemToFixedSizeQueue(LastWorkloadInfos, 100, item);
	}

	public void RecordSyncNotification(SyncNotificationInfo notificationInfo)
	{
		if (LastSyncNotifications == null)
		{
			LastSyncNotifications = new Queue<SyncNotificationInfo>(10);
		}
		Utility.AddItemToFixedSizeQueue(LastSyncNotifications, 10, notificationInfo);
	}

	internal void MarkObjectSyncStart(PolicyConfigurationBase syncedObject)
	{
		if (syncedObject != null)
		{
			if (LastSyncedObjects == null)
			{
				LastSyncedObjects = new Queue<ObjectSyncDiagnosticsInfo>(20);
			}
			Utility.AddItemToFixedSizeQueue(LastSyncedObjects, 20, new ObjectSyncDiagnosticsInfo(syncedObject.ObjectId, syncedObject.ObjectType, syncedObject.Version));
		}
	}

	internal void MarkObjectSyncSuccess(Guid objectId, PolicyVersion objectVersion)
	{
		ObjectSyncDiagnosticsInfo objectSyncDiagnosticsInfo = LastSyncedObjects.FirstOrDefault((ObjectSyncDiagnosticsInfo p) => p.ObjectId == objectId && p.ObjectVersion == objectVersion.ToString());
		if (objectSyncDiagnosticsInfo != null)
		{
			objectSyncDiagnosticsInfo.Saved = true;
		}
	}
}
