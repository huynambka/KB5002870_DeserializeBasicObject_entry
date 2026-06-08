using System;
using System.Security.Cryptography;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class FileSyncWorkItem : WorkItemBase
{
	public ConfigurationObjectType SyncType { get; private set; }

	public Workload Workload { get; private set; }

	public Guid SyncId { get; private set; }

	public string SyncSvcUrl { get; internal set; }

	public FileSyncWorkItem(string externalIdentity, TenantContext tenantContext, ConfigurationObjectType syncType, Workload workload, Guid syncId, string syncSvcUrl)
		: base(externalIdentity, processNow: true, tenantContext, hasPersistentBackup: false)
	{
		if (syncType != ConfigurationObjectType.CustomClassification && syncType != ConfigurationObjectType.TenantPolicyConfig)
		{
			throw new NotSupportedException($"FileSyncWorkItem supports only custom classification and tenant policy config. Sync type specified was {syncType}");
		}
		SyncType = syncType;
		SyncId = syncId;
		Workload = workload;
		SyncSvcUrl = syncSvcUrl;
	}

	public override bool Merge(WorkItemBase newWorkItem)
	{
		ArgumentValidator.ThrowIfNull("newWorkItem", newWorkItem);
		ArgumentValidator.ThrowIfWrongType("newWorkItem", newWorkItem, typeof(FileSyncWorkItem));
		ConfigurationObjectType syncType = ((FileSyncWorkItem)newWorkItem).SyncType;
		if (syncType != SyncType)
		{
			throw new NotSupportedException($"Merging across sync types is not supported. Supplied sync type is {syncType} while original sync type is {SyncType}");
		}
		FileSyncWorkItem fileSyncWorkItem = (FileSyncWorkItem)newWorkItem;
		SyncSvcUrl = fileSyncWorkItem.SyncSvcUrl;
		base.TenantContext = fileSyncWorkItem.TenantContext;
		base.TryCount = ((base.TryCount < fileSyncWorkItem.TryCount) ? base.TryCount : fileSyncWorkItem.TryCount);
		base.ProcessNow |= fileSyncWorkItem.ProcessNow;
		SyncId = fileSyncWorkItem.SyncId;
		return true;
	}

	public override bool IsEqual(WorkItemBase newWorkItem)
	{
		return this == newWorkItem;
	}

	public override Guid GetPrimaryKey()
	{
		return CreateCorrelationGuid(base.TenantContext.TenantId, Convert.ToByte(SyncType));
	}

	internal static Guid CreateCorrelationGuid(Guid tenantId, byte kindByte)
	{
		byte[] array = new MD5CryptoServiceProvider().ComputeHash(tenantId.ToByteArray());
		Array.Clear(array, 0, 5);
		array[5] = kindByte;
		return new Guid(array);
	}

	internal override bool RoughCompare(object other)
	{
		if (!(other is FileSyncWorkItem fileSyncWorkItem))
		{
			return false;
		}
		if (SyncType == fileSyncWorkItem.SyncType)
		{
			return base.RoughCompare(fileSyncWorkItem);
		}
		return false;
	}
}
