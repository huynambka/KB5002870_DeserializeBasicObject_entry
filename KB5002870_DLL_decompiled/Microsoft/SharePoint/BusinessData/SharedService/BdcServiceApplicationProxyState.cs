using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class BdcServiceApplicationProxyState
{
	private const int EstimatedTenantCount = 100;

	private BdcServiceApplicationProxy bdcServiceApplicationProxy;

	internal CacheInvalidationStateTracker cacheInvalidationStateTracker;

	private ReaderWriterLock rwLock = new ReaderWriterLock();

	private int LockTimeout = 100000;

	private IDictionary<Guid, Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>> catalogsByPartitionId = new Dictionary<Guid, Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>>(100);

	public BdcServiceApplicationProxyState(BdcServiceApplicationProxy app)
	{
		bdcServiceApplicationProxy = app;
	}

	public void RemoveCatalogPair(Guid partitionId)
	{
		rwLock.AcquireWriterLock(LockTimeout);
		try
		{
			if (catalogsByPartitionId.ContainsKey(partitionId))
			{
				catalogsByPartitionId.Remove(partitionId);
			}
		}
		finally
		{
			rwLock.ReleaseWriterLock();
		}
	}

	public bool DoesCatalogPairExist(Guid partitionId)
	{
		rwLock.AcquireReaderLock(LockTimeout);
		try
		{
			return catalogsByPartitionId.ContainsKey(partitionId);
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
	}

	public Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> GetCatalogPair(Guid partitionId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		rwLock.AcquireReaderLock(LockTimeout);
		try
		{
			Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> value = default(Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>);
			catalogsByPartitionId.TryGetValue(partitionId, out value);
			if (value == default(Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>))
			{
				AdministrationMetadataCatalog administrationMetadataCatalog = bdcServiceApplicationProxy.CreateAdminCatalogWithoutCanary(partitionId);
				DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = new DatabaseBackedMetadataCatalog(partitionId, bdcServiceApplicationProxy);
				value = new Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>(databaseBackedMetadataCatalog, administrationMetadataCatalog);
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(LockTimeout);
				try
				{
					catalogsByPartitionId[partitionId] = value;
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
				if (cacheInvalidationStateTracker == null)
				{
					cacheInvalidationStateTracker = new CacheInvalidationStateTracker(bdcServiceApplicationProxy);
				}
			}
			return value;
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
	}
}
