using System;
using System.Collections.Generic;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200145F RID: 5215
	internal class SPReadOnlyHostBlobStore : SPHostBlobStore
	{
		// Token: 0x0600D224 RID: 53796 RVA: 0x00537B44 File Offset: 0x00535D44
		public SPReadOnlyHostBlobStore(HostBlobStore hostBlobStore, SPFileInfo fileInfo, bool initedFromNativeCode)
		{
			this.m_hostBlobStore = hostBlobStore;
			this.m_fileInfo = fileInfo;
			this.m_initedFromNativeCode = initedFromNativeCode;
		}

		// Token: 0x17004000 RID: 16384
		// (get) Token: 0x0600D225 RID: 53797 RVA: 0x00537B61 File Offset: 0x00535D61
		public override bool NewFile
		{
			get
			{
				return this.m_fileInfo.fileExists == 0;
			}
		}

		// Token: 0x17004001 RID: 16385
		// (get) Token: 0x0600D226 RID: 53798 RVA: 0x00537B71 File Offset: 0x00535D71
		public override CobaltFilePartition.Schema SourceFileSchema
		{
			get
			{
				return ((SPFileStreamSchema)this.m_fileInfo.streamSchema).GetCobaltFileSchema();
			}
		}

		// Token: 0x17004002 RID: 16386
		// (get) Token: 0x0600D227 RID: 53799 RVA: 0x00537B83 File Offset: 0x00535D83
		public override HostBlobStoreSchema SourceHostBlobStoreSchema
		{
			get
			{
				return ((SPFileStreamSchema)this.m_fileInfo.streamSchema).GetHostBlobStoreSchema();
			}
		}

		// Token: 0x17004003 RID: 16387
		// (get) Token: 0x0600D228 RID: 53800 RVA: 0x00537B95 File Offset: 0x00535D95
		public override bool SourceCellSchemaIsGenericFda
		{
			get
			{
				return ((SPFileStreamSchema)this.m_fileInfo.streamSchema).GetCellSchemaIsGenericFda();
			}
		}

		// Token: 0x17004004 RID: 16388
		// (get) Token: 0x0600D229 RID: 53801 RVA: 0x00537BA7 File Offset: 0x00535DA7
		public override SPFileStreamSchema SourceCellSchema
		{
			get
			{
				return ((SPFileStreamSchema)this.m_fileInfo.streamSchema).GetCellSchema();
			}
		}

		// Token: 0x17004005 RID: 16389
		// (get) Token: 0x0600D22A RID: 53802 RVA: 0x00537BB9 File Offset: 0x00535DB9
		public override int HistoricalVersion
		{
			get
			{
				return this.m_fileInfo.histVersion;
			}
		}

		// Token: 0x17004006 RID: 16390
		// (get) Token: 0x0600D22B RID: 53803 RVA: 0x00537BC6 File Offset: 0x00535DC6
		public override SPFileLevel Level
		{
			get
			{
				return (SPFileLevel)this.m_fileInfo.level;
			}
		}

		// Token: 0x17004007 RID: 16391
		// (get) Token: 0x0600D22C RID: 53804 RVA: 0x00537BD3 File Offset: 0x00535DD3
		public override Guid DocumentId
		{
			get
			{
				return this.m_fileInfo.docId;
			}
		}

		// Token: 0x17004008 RID: 16392
		// (get) Token: 0x0600D22D RID: 53805 RVA: 0x00537BE0 File Offset: 0x00535DE0
		public override Guid SiteId
		{
			get
			{
				return this.m_fileInfo.siteId;
			}
		}

		// Token: 0x17004009 RID: 16393
		// (get) Token: 0x0600D22E RID: 53806 RVA: 0x00537BED File Offset: 0x00535DED
		public override ulong CurrentStreamLength
		{
			get
			{
				return (ulong)this.m_fileInfo.oldStreamLen;
			}
		}

		// Token: 0x1700400A RID: 16394
		// (get) Token: 0x0600D22F RID: 53807 RVA: 0x00537BFA File Offset: 0x00535DFA
		public override SqlSession SqlSession
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700400B RID: 16395
		// (get) Token: 0x0600D230 RID: 53808 RVA: 0x00537BFD File Offset: 0x00535DFD
		public override bool InitedFromNativeCode
		{
			get
			{
				return this.m_initedFromNativeCode;
			}
		}

		// Token: 0x1700400C RID: 16396
		// (get) Token: 0x0600D231 RID: 53809 RVA: 0x00537C05 File Offset: 0x00535E05
		public override bool SiteHasSiteKeyEnabled
		{
			get
			{
				return SPUtility.GetBoolFromVariantBool(this.m_fileInfo.siteHasSiteKeyEnabled);
			}
		}

		// Token: 0x0600D232 RID: 53810 RVA: 0x00537C17 File Offset: 0x00535E17
		public override void ConfigureDisposal(DisposalEscrow disposalEscrow)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700400D RID: 16397
		// (get) Token: 0x0600D233 RID: 53811 RVA: 0x00537C1E File Offset: 0x00535E1E
		public override ConciseFileStateInfo ConciseFileStateInfo
		{
			get
			{
				return ConciseFileInfo.Get(this.SqlSession, ref this.m_fileInfo).GetConciseFileStateInfo(PartitionDefinition.Content);
			}
		}

		// Token: 0x1700400E RID: 16398
		// (get) Token: 0x0600D234 RID: 53812 RVA: 0x00537C3B File Offset: 0x00535E3B
		public override ArrayGuid UniqueId
		{
			get
			{
				return this.m_fileInfo.docId;
			}
		}

		// Token: 0x1700400F RID: 16399
		// (get) Token: 0x0600D235 RID: 53813 RVA: 0x00537C4D File Offset: 0x00535E4D
		public override HostBlobStore.SupportedQueriesFlags SupportedQueries
		{
			get
			{
				return this.m_hostBlobStore.SupportedQueries;
			}
		}

		// Token: 0x0600D236 RID: 53814 RVA: 0x00537C5A File Offset: 0x00535E5A
		public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
		{
			this.m_hostBlobStore.ExecuteQuery(queries);
		}

		// Token: 0x0600D237 RID: 53815 RVA: 0x00537C68 File Offset: 0x00535E68
		public override HostBlobStore.Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D238 RID: 53816 RVA: 0x00537C6F File Offset: 0x00535E6F
		public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D239 RID: 53817 RVA: 0x00537C76 File Offset: 0x00535E76
		public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D23A RID: 53818 RVA: 0x00537C7D File Offset: 0x00535E7D
		public override void RefreshCoherentView()
		{
			this.m_hostBlobStore.RefreshCoherentView();
		}

		// Token: 0x0600D23B RID: 53819 RVA: 0x00537C8A File Offset: 0x00535E8A
		public override HostBlobStoreMetrics GetMetrics()
		{
			return this.m_hostBlobStore.GetMetrics();
		}

		// Token: 0x17004010 RID: 16400
		// (get) Token: 0x0600D23C RID: 53820 RVA: 0x00537C97 File Offset: 0x00535E97
		public override bool MultiSessionUpdatesSupported
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17004011 RID: 16401
		// (get) Token: 0x0600D23D RID: 53821 RVA: 0x00537C9C File Offset: 0x00535E9C
		public override HostBlobStoreIds HostBlobStoreIds
		{
			get
			{
				ulong currentStoreBsn = this.GetCurrentStoreBsn(TransactionContext.Normal);
				ulong currentStoreBsn2 = this.GetCurrentStoreBsn(TransactionContext.MultiSession);
				return new HostBlobStoreIds(currentStoreBsn, currentStoreBsn2);
			}
		}

		// Token: 0x0600D23E RID: 53822 RVA: 0x00537CC0 File Offset: 0x00535EC0
		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext = TransactionContext.Normal)
		{
			if (transactionContext != TransactionContext.Normal)
			{
				throw new NotSupportedException("SPReadOnlyHostBlobStore does not support updates persisting across runtime sessions.");
			}
			return this.m_hostBlobStore.CurrentStoreBsn;
		}

		// Token: 0x040085AA RID: 34218
		private HostBlobStore m_hostBlobStore;

		// Token: 0x040085AB RID: 34219
		private SPFileInfo m_fileInfo;

		// Token: 0x040085AC RID: 34220
		private bool m_initedFromNativeCode;
	}
}
