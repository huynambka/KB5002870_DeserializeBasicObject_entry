using System;
using System.Linq;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200146D RID: 5229
	internal class SPFileStreamStoreDataSource : ISPFileStreamStoreDataSource
	{
		// Token: 0x0600D357 RID: 54103 RVA: 0x0053DFF0 File Offset: 0x0053C1F0
		internal SPFileStreamStoreDataSource(Guid databaseId)
		{
			this.m_dbId = databaseId;
			this.m_acceptablePartitions = new byte[0];
		}

		// Token: 0x0600D358 RID: 54104 RVA: 0x0053E0B0 File Offset: 0x0053C2B0
		internal SPFileStreamStoreDataSource(Guid databaseId, Guid siteId, Guid parentId, Guid docId, string servRelUrl, string fileExtension, long oldStreamLen, int histVersion, SPFileLevel level, int? contentVersion, bool fileExists, long nextBSNContent, long nextBSNContentAlloc, long nextMetadataBSN, long nextPreviewBSN, long nextDocVizBSN, long nextDurableStreamMetadataBSN, long nextCoauthMetadataBSN, SPFileStreamSchema sourceSchema, SPRbsCollectionId rbsCollId, int? userId, SPBasePermissions perms, SqlSession session, byte[] acceptablePartitions, bool siteHasSiteKeyEnabled)
		{
			if (acceptablePartitions == null)
			{
				throw new ArgumentNullException("acceptablePartitions");
			}
			this.m_dbId = databaseId;
			this.m_siteId = siteId;
			this.m_docId = docId;
			this.m_parentId = parentId;
			this.m_histVer = histVersion;
			this.m_lvl = level;
			this.m_contVer = contentVersion;
			this.m_fileExists = fileExists;
			this.m_nextBSNContent = nextBSNContent;
			this.m_nextBSNContentAlloc = nextBSNContentAlloc;
			this.m_nextMetadataBSN = nextMetadataBSN;
			this.m_nextPreviewBSN = nextPreviewBSN;
			this.m_nextDocVizBSN = nextDocVizBSN;
			this.m_nextDurableStreamMetadataBSN = nextDurableStreamMetadataBSN;
			this.m_nextCoauthMetadataBSN = nextCoauthMetadataBSN;
			this.m_sourceSchm = sourceSchema;
			this.m_rbsId = rbsCollId;
			this.m_userId = userId;
			this.m_perms = perms;
			this.m_sess = session;
			this.m_servRelUrl = servRelUrl;
			this.m_fileExtension = fileExtension;
			this.m_oldstreamLen = oldStreamLen;
			this.m_acceptablePartitions = acceptablePartitions;
			this.m_siteHasSiteKeyEnabled = siteHasSiteKeyEnabled;
		}

		// Token: 0x0600D359 RID: 54105 RVA: 0x0053E230 File Offset: 0x0053C430
		public bool DoesSupportPartition(byte partition)
		{
			return this.m_acceptablePartitions != null && this.m_acceptablePartitions.Contains(partition);
		}

		// Token: 0x0600D35A RID: 54106 RVA: 0x0053E248 File Offset: 0x0053C448
		public SPFileStreamStore CreateFileStreamStoreForContentAlloc(bool initedFromNativeCode)
		{
			return new SPFileStreamStore(PartitionDefinition.ContentAlloc.SqlId, this, initedFromNativeCode);
		}

		// Token: 0x0600D35B RID: 54107 RVA: 0x0053E25B File Offset: 0x0053C45B
		public SPFileStreamStore CreateFileStreamStoreForPreviewAlloc(bool initedFromNativeCode)
		{
			throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
		}

		// Token: 0x0600D35C RID: 54108 RVA: 0x0053E267 File Offset: 0x0053C467
		public ExpectedStoreAccess GetExpectedAccess()
		{
			return ExpectedStoreAccess.FullAccess;
		}

		// Token: 0x17004078 RID: 16504
		// (get) Token: 0x0600D35D RID: 54109 RVA: 0x0053E26E File Offset: 0x0053C46E
		public long ContentAllocBsn
		{
			get
			{
				return this.m_nextBSNContentAlloc;
			}
		}

		// Token: 0x17004079 RID: 16505
		// (get) Token: 0x0600D35E RID: 54110 RVA: 0x0053E276 File Offset: 0x0053C476
		public long PreviewAllocBsn
		{
			get
			{
				throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
			}
		}

		// Token: 0x1700407A RID: 16506
		// (get) Token: 0x0600D35F RID: 54111 RVA: 0x0053E282 File Offset: 0x0053C482
		public long OldStreamLength
		{
			get
			{
				return this.m_oldstreamLen;
			}
		}

		// Token: 0x1700407B RID: 16507
		// (get) Token: 0x0600D360 RID: 54112 RVA: 0x0053E28A File Offset: 0x0053C48A
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_servRelUrl;
			}
		}

		// Token: 0x1700407C RID: 16508
		// (get) Token: 0x0600D361 RID: 54113 RVA: 0x0053E292 File Offset: 0x0053C492
		public string FileExtension
		{
			get
			{
				return this.m_fileExtension;
			}
		}

		// Token: 0x1700407D RID: 16509
		// (get) Token: 0x0600D362 RID: 54114 RVA: 0x0053E29A File Offset: 0x0053C49A
		public SPBasePermissions EffectivePermMask
		{
			get
			{
				return this.m_perms;
			}
		}

		// Token: 0x1700407E RID: 16510
		// (get) Token: 0x0600D363 RID: 54115 RVA: 0x0053E2A2 File Offset: 0x0053C4A2
		public int? UserId
		{
			get
			{
				return this.m_userId;
			}
		}

		// Token: 0x1700407F RID: 16511
		// (get) Token: 0x0600D364 RID: 54116 RVA: 0x0053E2AA File Offset: 0x0053C4AA
		public string UserName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17004080 RID: 16512
		// (get) Token: 0x0600D365 RID: 54117 RVA: 0x0053E2AD File Offset: 0x0053C4AD
		public SPRbsCollectionId RbsCollectionId
		{
			get
			{
				return this.m_rbsId;
			}
		}

		// Token: 0x17004081 RID: 16513
		// (get) Token: 0x0600D366 RID: 54118 RVA: 0x0053E2B5 File Offset: 0x0053C4B5
		public Guid DatabaseId
		{
			get
			{
				return this.m_dbId;
			}
		}

		// Token: 0x17004082 RID: 16514
		// (get) Token: 0x0600D367 RID: 54119 RVA: 0x0053E2BD File Offset: 0x0053C4BD
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
		}

		// Token: 0x17004083 RID: 16515
		// (get) Token: 0x0600D368 RID: 54120 RVA: 0x0053E2C5 File Offset: 0x0053C4C5
		public Guid DocId
		{
			get
			{
				return this.m_docId;
			}
		}

		// Token: 0x17004084 RID: 16516
		// (get) Token: 0x0600D369 RID: 54121 RVA: 0x0053E2CD File Offset: 0x0053C4CD
		public Guid ParentId
		{
			get
			{
				return this.m_parentId;
			}
		}

		// Token: 0x17004085 RID: 16517
		// (get) Token: 0x0600D36A RID: 54122 RVA: 0x0053E2D5 File Offset: 0x0053C4D5
		public int HistVersion
		{
			get
			{
				return this.m_histVer;
			}
		}

		// Token: 0x17004086 RID: 16518
		// (get) Token: 0x0600D36B RID: 54123 RVA: 0x0053E2DD File Offset: 0x0053C4DD
		public SPFileLevel Level
		{
			get
			{
				return this.m_lvl;
			}
		}

		// Token: 0x17004087 RID: 16519
		// (get) Token: 0x0600D36C RID: 54124 RVA: 0x0053E2E5 File Offset: 0x0053C4E5
		public int? ContentVersion
		{
			get
			{
				return this.m_contVer;
			}
		}

		// Token: 0x17004088 RID: 16520
		// (get) Token: 0x0600D36D RID: 54125 RVA: 0x0053E2ED File Offset: 0x0053C4ED
		public bool FileExists
		{
			get
			{
				return this.m_fileExists;
			}
		}

		// Token: 0x0600D36E RID: 54126 RVA: 0x0053E2F8 File Offset: 0x0053C4F8
		public long GetCurrentStoreBSN(byte partition)
		{
			if (partition == PartitionDefinition.Content.SqlId)
			{
				return this.m_nextBSNContent;
			}
			if (partition == PartitionDefinition.ContentAlloc.SqlId)
			{
				return this.m_nextBSNContentAlloc;
			}
			if (partition == PartitionDefinition.Preview.SqlId)
			{
				return this.m_nextPreviewBSN;
			}
			if (partition == PartitionDefinition.DocVizPreview.SqlId)
			{
				return this.m_nextDocVizBSN;
			}
			if (partition == PartitionDefinition.DurableStreamMetadata.SqlId)
			{
				return this.m_nextDurableStreamMetadataBSN;
			}
			if (partition == PartitionDefinition.CoauthSignallingData.SqlId)
			{
				return this.m_nextCoauthMetadataBSN;
			}
			if (partition == PartitionDefinition.DeprecatedPreview.SqlId)
			{
				return this.m_nextMetadataBSN;
			}
			throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
		}

		// Token: 0x17004089 RID: 16521
		// (get) Token: 0x0600D36F RID: 54127 RVA: 0x0053E39B File Offset: 0x0053C59B
		public SPFileStreamSchema StreamSchema
		{
			get
			{
				return this.m_sourceSchm;
			}
		}

		// Token: 0x1700408A RID: 16522
		// (get) Token: 0x0600D370 RID: 54128 RVA: 0x0053E3A3 File Offset: 0x0053C5A3
		public SqlSession SqlSession
		{
			get
			{
				return this.m_sess;
			}
		}

		// Token: 0x1700408B RID: 16523
		// (get) Token: 0x0600D371 RID: 54129 RVA: 0x0053E3AB File Offset: 0x0053C5AB
		public bool SiteHasSiteKeyEnabled
		{
			get
			{
				return this.m_siteHasSiteKeyEnabled;
			}
		}

		// Token: 0x0600D372 RID: 54130 RVA: 0x0053E3B4 File Offset: 0x0053C5B4
		public void UpdateBSN(long newCurrentStoreBSN, byte partition)
		{
			if (!this.m_acceptablePartitions.Contains(partition))
			{
				throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
			}
			if (partition == PartitionDefinition.Content.SqlId)
			{
				this.m_nextBSNContent = newCurrentStoreBSN;
				this.m_nextBSNContentAlloc = newCurrentStoreBSN;
				return;
			}
			if (partition == PartitionDefinition.ContentAlloc.SqlId)
			{
				this.m_nextBSNContentAlloc = newCurrentStoreBSN;
				return;
			}
			if (partition == PartitionDefinition.Preview.SqlId)
			{
				this.m_nextPreviewBSN = newCurrentStoreBSN;
				return;
			}
			if (partition == PartitionDefinition.DocVizPreview.SqlId)
			{
				this.m_nextDocVizBSN = newCurrentStoreBSN;
				return;
			}
			if (partition == PartitionDefinition.DurableStreamMetadata.SqlId)
			{
				this.m_nextDurableStreamMetadataBSN = newCurrentStoreBSN;
				return;
			}
			if (partition == PartitionDefinition.CoauthSignallingData.SqlId)
			{
				this.m_nextCoauthMetadataBSN = newCurrentStoreBSN;
				return;
			}
			if (partition == PartitionDefinition.DeprecatedPreview.SqlId)
			{
				this.m_nextMetadataBSN = newCurrentStoreBSN;
				return;
			}
			throw new InvalidOperationException("Unsupported partition by SPFileStreamStoreDataSource");
		}

		// Token: 0x0400860E RID: 34318
		private SPBasePermissions m_perms;

		// Token: 0x0400860F RID: 34319
		private int? m_userId = null;

		// Token: 0x04008610 RID: 34320
		private SPRbsCollectionId m_rbsId = SPRbsCollectionId.Invalid;

		// Token: 0x04008611 RID: 34321
		private Guid m_dbId = Guid.Empty;

		// Token: 0x04008612 RID: 34322
		private Guid m_siteId = Guid.Empty;

		// Token: 0x04008613 RID: 34323
		private Guid m_docId = Guid.Empty;

		// Token: 0x04008614 RID: 34324
		private Guid m_parentId = Guid.Empty;

		// Token: 0x04008615 RID: 34325
		private int m_histVer = -1;

		// Token: 0x04008616 RID: 34326
		private SPFileLevel m_lvl;

		// Token: 0x04008617 RID: 34327
		private int? m_contVer = null;

		// Token: 0x04008618 RID: 34328
		private bool m_fileExists;

		// Token: 0x04008619 RID: 34329
		private long m_nextBSNContent = 1L;

		// Token: 0x0400861A RID: 34330
		private long m_nextBSNContentAlloc = 1L;

		// Token: 0x0400861B RID: 34331
		private long m_nextMetadataBSN = 1L;

		// Token: 0x0400861C RID: 34332
		private long m_nextPreviewBSN = 1L;

		// Token: 0x0400861D RID: 34333
		private long m_nextDocVizBSN = 1L;

		// Token: 0x0400861E RID: 34334
		private long m_nextDurableStreamMetadataBSN = 1L;

		// Token: 0x0400861F RID: 34335
		private long m_nextCoauthMetadataBSN = 1L;

		// Token: 0x04008620 RID: 34336
		private SPFileStreamSchema m_sourceSchm = SPFileStreamSchema.Unknown;

		// Token: 0x04008621 RID: 34337
		private SqlSession m_sess;

		// Token: 0x04008622 RID: 34338
		private string m_servRelUrl;

		// Token: 0x04008623 RID: 34339
		private string m_fileExtension;

		// Token: 0x04008624 RID: 34340
		private long m_oldstreamLen;

		// Token: 0x04008625 RID: 34341
		private byte[] m_acceptablePartitions;

		// Token: 0x04008626 RID: 34342
		private bool m_siteHasSiteKeyEnabled;
	}
}
