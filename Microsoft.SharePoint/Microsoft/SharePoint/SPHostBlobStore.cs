using System;
using System.Collections.Generic;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200145A RID: 5210
	internal abstract class SPHostBlobStore : HostBlobStore, IHostBlobStoreUpdateCallback
	{
		// Token: 0x17003FD5 RID: 16341
		// (get) Token: 0x0600D1C6 RID: 53702
		public abstract bool NewFile { get; }

		// Token: 0x17003FD6 RID: 16342
		// (get) Token: 0x0600D1C7 RID: 53703
		public abstract CobaltFilePartition.Schema SourceFileSchema { get; }

		// Token: 0x17003FD7 RID: 16343
		// (get) Token: 0x0600D1C8 RID: 53704
		public abstract HostBlobStoreSchema SourceHostBlobStoreSchema { get; }

		// Token: 0x17003FD8 RID: 16344
		// (get) Token: 0x0600D1C9 RID: 53705
		public abstract bool SourceCellSchemaIsGenericFda { get; }

		// Token: 0x17003FD9 RID: 16345
		// (get) Token: 0x0600D1CA RID: 53706
		public abstract SPFileStreamSchema SourceCellSchema { get; }

		// Token: 0x17003FDA RID: 16346
		// (get) Token: 0x0600D1CB RID: 53707
		public abstract int HistoricalVersion { get; }

		// Token: 0x17003FDB RID: 16347
		// (get) Token: 0x0600D1CC RID: 53708
		public abstract SPFileLevel Level { get; }

		// Token: 0x17003FDC RID: 16348
		// (get) Token: 0x0600D1CD RID: 53709
		public abstract Guid DocumentId { get; }

		// Token: 0x17003FDD RID: 16349
		// (get) Token: 0x0600D1CE RID: 53710
		public abstract Guid SiteId { get; }

		// Token: 0x17003FDE RID: 16350
		// (get) Token: 0x0600D1CF RID: 53711
		public abstract ulong CurrentStreamLength { get; }

		// Token: 0x17003FDF RID: 16351
		// (get) Token: 0x0600D1D0 RID: 53712
		public abstract SqlSession SqlSession { get; }

		// Token: 0x17003FE0 RID: 16352
		// (get) Token: 0x0600D1D1 RID: 53713
		public abstract bool InitedFromNativeCode { get; }

		// Token: 0x17003FE1 RID: 16353
		// (get) Token: 0x0600D1D2 RID: 53714
		public abstract bool SiteHasSiteKeyEnabled { get; }

		// Token: 0x0600D1D3 RID: 53715
		public abstract void ConfigureDisposal(DisposalEscrow disposalEscrow);

		// Token: 0x17003FE2 RID: 16354
		// (get) Token: 0x0600D1D4 RID: 53716
		public abstract ConciseFileStateInfo ConciseFileStateInfo { get; }

		// Token: 0x0600D1D5 RID: 53717 RVA: 0x005364A9 File Offset: 0x005346A9
		internal virtual SPFileStreamType ConvertBlobTagToSPFileStreamType(BlobTag blobTag)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D1D6 RID: 53718 RVA: 0x005364B0 File Offset: 0x005346B0
		internal virtual BlobTag ConvertSPFileStreamTypeToBlobTag(SPFileStreamType byteTag)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D1D7 RID: 53719 RVA: 0x005364B7 File Offset: 0x005346B7
		public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D1D8 RID: 53720 RVA: 0x005364BE File Offset: 0x005346BE
		public override void RefreshCoherentView()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D1D9 RID: 53721 RVA: 0x005364C5 File Offset: 0x005346C5
		public override HostBlobStoreMetrics GetMetrics()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17003FE3 RID: 16355
		// (get) Token: 0x0600D1DA RID: 53722 RVA: 0x005364CC File Offset: 0x005346CC
		public override bool MultiSessionUpdatesSupported
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600D1DB RID: 53723 RVA: 0x005364CF File Offset: 0x005346CF
		public virtual ulong GetTargetBlobSize(BlobChangeFrequency freq)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D1DC RID: 53724 RVA: 0x005364D6 File Offset: 0x005346D6
		public virtual ulong AllocateBsn(TransactionContext transactionContext)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D1DD RID: 53725 RVA: 0x005364DD File Offset: 0x005346DD
		public virtual ulong GetStartBsn(TransactionContext transactionContext)
		{
			throw new NotImplementedException();
		}
	}
}
