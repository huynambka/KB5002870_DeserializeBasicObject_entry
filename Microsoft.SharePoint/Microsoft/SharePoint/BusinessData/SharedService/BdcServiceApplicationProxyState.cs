using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003872 RID: 14450
	internal class BdcServiceApplicationProxyState
	{
		// Token: 0x060216C8 RID: 136904 RVA: 0x00BA1283 File Offset: 0x00B9F483
		public BdcServiceApplicationProxyState(BdcServiceApplicationProxy app)
		{
			this.bdcServiceApplicationProxy = app;
		}

		// Token: 0x060216C9 RID: 136905 RVA: 0x00BA12B8 File Offset: 0x00B9F4B8
		public void RemoveCatalogPair(Guid partitionId)
		{
			this.rwLock.AcquireWriterLock(this.LockTimeout);
			try
			{
				if (this.catalogsByPartitionId.ContainsKey(partitionId))
				{
					this.catalogsByPartitionId.Remove(partitionId);
				}
			}
			finally
			{
				this.rwLock.ReleaseWriterLock();
			}
		}

		// Token: 0x060216CA RID: 136906 RVA: 0x00BA1310 File Offset: 0x00B9F510
		public bool DoesCatalogPairExist(Guid partitionId)
		{
			this.rwLock.AcquireReaderLock(this.LockTimeout);
			bool flag;
			try
			{
				flag = this.catalogsByPartitionId.ContainsKey(partitionId);
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return flag;
		}

		// Token: 0x060216CB RID: 136907 RVA: 0x00BA135C File Offset: 0x00B9F55C
		public Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> GetCatalogPair(Guid partitionId)
		{
			this.rwLock.AcquireReaderLock(this.LockTimeout);
			Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> pair2;
			try
			{
				Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog> pair = default(Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>);
				this.catalogsByPartitionId.TryGetValue(partitionId, out pair);
				if (pair == default(Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>))
				{
					AdministrationMetadataCatalog administrationMetadataCatalog = this.bdcServiceApplicationProxy.CreateAdminCatalogWithoutCanary(partitionId);
					DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = new DatabaseBackedMetadataCatalog(partitionId, this.bdcServiceApplicationProxy);
					pair = new Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>(databaseBackedMetadataCatalog, administrationMetadataCatalog);
					LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(this.LockTimeout);
					try
					{
						this.catalogsByPartitionId[partitionId] = pair;
					}
					finally
					{
						this.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
					if (this.cacheInvalidationStateTracker == null)
					{
						this.cacheInvalidationStateTracker = new CacheInvalidationStateTracker(this.bdcServiceApplicationProxy);
					}
				}
				pair2 = pair;
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return pair2;
		}

		// Token: 0x0401AFF2 RID: 110578
		private const int EstimatedTenantCount = 100;

		// Token: 0x0401AFF3 RID: 110579
		private BdcServiceApplicationProxy bdcServiceApplicationProxy;

		// Token: 0x0401AFF4 RID: 110580
		internal CacheInvalidationStateTracker cacheInvalidationStateTracker;

		// Token: 0x0401AFF5 RID: 110581
		private ReaderWriterLock rwLock = new ReaderWriterLock();

		// Token: 0x0401AFF6 RID: 110582
		private int LockTimeout = 100000;

		// Token: 0x0401AFF7 RID: 110583
		private IDictionary<Guid, Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>> catalogsByPartitionId = new Dictionary<Guid, Pair<DatabaseBackedMetadataCatalog, AdministrationMetadataCatalog>>(100);
	}
}
