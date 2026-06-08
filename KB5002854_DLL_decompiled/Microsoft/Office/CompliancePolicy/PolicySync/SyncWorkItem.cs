using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class SyncWorkItem : WorkItemBase
{
	private static readonly TimeSpan DefaultMaxExecuteDelayTime = TimeSpan.FromSeconds(30.0);

	private readonly TimeSpan maxExecuteDelayTime;

	private string syncSvcUrl;

	public Dictionary<ConfigurationObjectType, List<SyncChangeInfo>> WorkItemInfo { get; set; }

	public string SyncSvcUrl
	{
		get
		{
			return syncSvcUrl;
		}
		set
		{
			ArgumentValidator.ThrowIfNullOrEmpty("SyncSvcUrl", value);
			syncSvcUrl = value;
		}
	}

	public bool FullSyncForTenant { get; set; }

	public Workload Workload { get; set; }

	public DateTime FirstChangeArriveUTC { get; set; }

	public DateTime LastChangeArriveUTC { get; set; }

	public SyncWorkItem(string externalIdentity, bool processNow, TenantContext tenantContext, SyncChangeInfo[] changeInfoList, string syncSvcUrl, bool fullSyncForTenant, Workload workload)
		: this(externalIdentity, default(DateTime), processNow, tenantContext, changeInfoList, syncSvcUrl, DefaultMaxExecuteDelayTime, fullSyncForTenant, workload, hasPersistentBackup: false)
	{
	}

	public SyncWorkItem(string externalIdentity, bool processNow, TenantContext tenantContext, SyncChangeInfo[] changeInfoList, string syncSvcUrl, bool fullSyncForTenant, Workload workload, bool hasPersistentBackup)
		: this(externalIdentity, default(DateTime), processNow, tenantContext, changeInfoList, syncSvcUrl, DefaultMaxExecuteDelayTime, fullSyncForTenant, workload, hasPersistentBackup)
	{
	}

	internal SyncWorkItem(string externalIdentity, DateTime executeTimeUTC, bool processNow, TenantContext tenantContext, SyncChangeInfo[] changeInfoList, string syncSvcUrl, TimeSpan maxExecuteDelayTime, bool fullSyncForTenant, Workload workload, bool hasPersistentBackup)
		: base(externalIdentity, executeTimeUTC, processNow, tenantContext, hasPersistentBackup)
	{
		ArgumentValidator.ThrowIfNullOrEmpty("externalIdentity", externalIdentity);
		ArgumentValidator.ThrowIfNullOrEmpty("syncSvcUrl", syncSvcUrl);
		ArgumentValidator.ThrowIfNegativeTimeSpan("maxExecuteDelayTime", maxExecuteDelayTime);
		base.ExternalIdentity = externalIdentity;
		this.syncSvcUrl = syncSvcUrl;
		this.maxExecuteDelayTime = maxExecuteDelayTime;
		FirstChangeArriveUTC = DateTime.UtcNow;
		LastChangeArriveUTC = FirstChangeArriveUTC;
		FullSyncForTenant = fullSyncForTenant;
		Workload = workload;
		Dictionary<ConfigurationObjectType, List<SyncChangeInfo>> dictionary = null;
		if (changeInfoList != null && changeInfoList.Any())
		{
			if (changeInfoList.Any((SyncChangeInfo p) => p.ObjectId.HasValue) && fullSyncForTenant)
			{
				throw new ArgumentException("The changeInfoList contains object-level sync. But the sync type is tenant-level or type-level full sync.");
			}
			dictionary = new Dictionary<ConfigurationObjectType, List<SyncChangeInfo>>();
			foreach (SyncChangeInfo syncChangeInfo in changeInfoList)
			{
				if (syncChangeInfo.ObjectType == ConfigurationObjectType.Scope && !syncChangeInfo.ObjectId.HasValue)
				{
					throw new NotSupportedException("For scope change, only object-level sync is supported");
				}
				if (dictionary.ContainsKey(syncChangeInfo.ObjectType))
				{
					dictionary[syncChangeInfo.ObjectType].Add(syncChangeInfo);
					continue;
				}
				dictionary.Add(syncChangeInfo.ObjectType, new List<SyncChangeInfo>(1) { syncChangeInfo });
			}
		}
		if (dictionary == null || !dictionary.Any())
		{
			WorkItemInfo = new Dictionary<ConfigurationObjectType, List<SyncChangeInfo>>
			{
				{
					ConfigurationObjectType.Policy,
					new List<SyncChangeInfo>(1)
					{
						new SyncChangeInfo(ConfigurationObjectType.Policy)
					}
				},
				{
					ConfigurationObjectType.Rule,
					new List<SyncChangeInfo>(1)
					{
						new SyncChangeInfo(ConfigurationObjectType.Rule)
					}
				},
				{
					ConfigurationObjectType.Binding,
					new List<SyncChangeInfo>(1)
					{
						new SyncChangeInfo(ConfigurationObjectType.Binding)
					}
				},
				{
					ConfigurationObjectType.Association,
					new List<SyncChangeInfo>(1)
					{
						new SyncChangeInfo(ConfigurationObjectType.Association)
					}
				}
			};
		}
		else
		{
			WorkItemInfo = dictionary;
		}
	}

	public override bool Merge(WorkItemBase newWorkItem)
	{
		ArgumentValidator.ThrowIfNull("newWorkItem", newWorkItem);
		ArgumentValidator.ThrowIfWrongType("newWorkItem", newWorkItem, typeof(SyncWorkItem));
		SyncWorkItem syncWorkItem = (SyncWorkItem)newWorkItem;
		if (FullSyncForTenant)
		{
			return syncWorkItem.FullSyncForTenant;
		}
		if (syncWorkItem.FullSyncForTenant)
		{
			WorkItemInfo = syncWorkItem.WorkItemInfo;
			FullSyncForTenant = true;
			return true;
		}
		foreach (KeyValuePair<ConfigurationObjectType, List<SyncChangeInfo>> item in syncWorkItem.WorkItemInfo)
		{
			ConfigurationObjectType key = item.Key;
			List<SyncChangeInfo> value = item.Value;
			if (WorkItemInfo.ContainsKey(key))
			{
				List<SyncChangeInfo> source = WorkItemInfo[key];
				if (value.First().ObjectId.HasValue != source.First().ObjectId.HasValue)
				{
					return false;
				}
			}
		}
		foreach (KeyValuePair<ConfigurationObjectType, List<SyncChangeInfo>> item2 in syncWorkItem.WorkItemInfo)
		{
			ConfigurationObjectType key2 = item2.Key;
			List<SyncChangeInfo> value2 = item2.Value;
			if (!WorkItemInfo.ContainsKey(key2))
			{
				WorkItemInfo.Add(key2, value2);
				continue;
			}
			List<SyncChangeInfo> list = WorkItemInfo[key2];
			foreach (SyncChangeInfo newChangeInfo in value2)
			{
				Func<SyncChangeInfo, bool> predicate = delegate(SyncChangeInfo p)
				{
					Guid? objectId = p.ObjectId;
					Guid? objectId2 = newChangeInfo.ObjectId;
					return objectId == objectId2;
				};
				SyncChangeInfo syncChangeInfo = list.FirstOrDefault(predicate);
				if (syncChangeInfo != null)
				{
					if ((null != syncChangeInfo.Version && null != newChangeInfo.Version && syncChangeInfo.Version.CompareTo(newChangeInfo.Version) < 0) || (newChangeInfo.ObjectId.HasValue && ChangeType.Delete == newChangeInfo.ChangeType))
					{
						syncChangeInfo.Version = newChangeInfo.Version;
						syncChangeInfo.ChangeType = newChangeInfo.ChangeType;
					}
				}
				else
				{
					list.Add(newChangeInfo);
				}
			}
		}
		base.TryCount = ((base.TryCount < syncWorkItem.TryCount) ? base.TryCount : syncWorkItem.TryCount);
		base.ProcessNow |= syncWorkItem.ProcessNow;
		if (LastChangeArriveUTC < syncWorkItem.LastChangeArriveUTC)
		{
			LastChangeArriveUTC = syncWorkItem.LastChangeArriveUTC;
			base.TenantContext = syncWorkItem.TenantContext;
			SyncSvcUrl = syncWorkItem.SyncSvcUrl;
		}
		if (FirstChangeArriveUTC > syncWorkItem.FirstChangeArriveUTC)
		{
			FirstChangeArriveUTC = syncWorkItem.FirstChangeArriveUTC;
		}
		if (LastChangeArriveUTC - FirstChangeArriveUTC < maxExecuteDelayTime && base.ExecuteTimeUTC < syncWorkItem.ExecuteTimeUTC)
		{
			base.ExecuteTimeUTC = syncWorkItem.ExecuteTimeUTC;
		}
		return true;
	}

	public override bool IsEqual(WorkItemBase newWorkItem)
	{
		return this == newWorkItem;
	}

	public override Guid GetPrimaryKey()
	{
		return base.TenantContext.TenantId;
	}

	internal override bool RoughCompare(object other)
	{
		if (!(other is SyncWorkItem syncWorkItem))
		{
			return false;
		}
		if (FullSyncForTenant == syncWorkItem.FullSyncForTenant && SyncSvcUrl.Equals(syncWorkItem.SyncSvcUrl, StringComparison.OrdinalIgnoreCase))
		{
			return base.RoughCompare(syncWorkItem);
		}
		return false;
	}
}
