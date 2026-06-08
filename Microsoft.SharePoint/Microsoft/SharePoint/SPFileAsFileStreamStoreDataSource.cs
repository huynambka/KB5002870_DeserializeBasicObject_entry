using System;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200146C RID: 5228
	internal class SPFileAsFileStreamStoreDataSource : ISPFileStreamStoreDataSource
	{
		// Token: 0x0600D33C RID: 54076 RVA: 0x0053DCD1 File Offset: 0x0053BED1
		internal SPFileAsFileStreamStoreDataSource(SPFile file, SPFileLevel? levelOverride = null)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.m_file = file;
			this.m_levelOverride = levelOverride;
		}

		// Token: 0x0600D33D RID: 54077 RVA: 0x0053DCF5 File Offset: 0x0053BEF5
		public bool DoesSupportPartition(byte partition)
		{
			return partition != PartitionDefinition.Content.SqlId || SPBITSSession.IsAddFragmentDirectEnabled;
		}

		// Token: 0x0600D33E RID: 54078 RVA: 0x0053DD0C File Offset: 0x0053BF0C
		public SPFileStreamStore CreateFileStreamStoreForContentAlloc(bool initedFromNativeCode)
		{
			return new SPFileStreamStore(PartitionDefinition.ContentAlloc.SqlId, new SPFileAsFileStreamStoreDataSource(this.m_file, null), initedFromNativeCode);
		}

		// Token: 0x0600D33F RID: 54079 RVA: 0x0053DD40 File Offset: 0x0053BF40
		public SPFileStreamStore CreateFileStreamStoreForPreviewAlloc(bool initedFromNativeCode)
		{
			return new SPFileStreamStore(PartitionDefinition.PreviewAlloc.SqlId, new SPFileAsFileStreamStoreDataSource(this.m_file, null), initedFromNativeCode);
		}

		// Token: 0x0600D340 RID: 54080 RVA: 0x0053DD71 File Offset: 0x0053BF71
		public ExpectedStoreAccess GetExpectedAccess()
		{
			return CobaltUtils.GetExpectedAccess(this.m_file);
		}

		// Token: 0x17004064 RID: 16484
		// (get) Token: 0x0600D341 RID: 54081 RVA: 0x0053DD7E File Offset: 0x0053BF7E
		public long ContentAllocBsn
		{
			get
			{
				return this.GetCurrentStoreBSN(PartitionDefinition.ContentAlloc.SqlId);
			}
		}

		// Token: 0x17004065 RID: 16485
		// (get) Token: 0x0600D342 RID: 54082 RVA: 0x0053DD90 File Offset: 0x0053BF90
		public long PreviewAllocBsn
		{
			get
			{
				return this.GetCurrentStoreBSN(PartitionDefinition.PreviewAlloc.SqlId);
			}
		}

		// Token: 0x17004066 RID: 16486
		// (get) Token: 0x0600D343 RID: 54083 RVA: 0x0053DDA2 File Offset: 0x0053BFA2
		public long OldStreamLength
		{
			get
			{
				return this.m_file.Length;
			}
		}

		// Token: 0x17004067 RID: 16487
		// (get) Token: 0x0600D344 RID: 54084 RVA: 0x0053DDAF File Offset: 0x0053BFAF
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_file.ServerRelativeUrl;
			}
		}

		// Token: 0x17004068 RID: 16488
		// (get) Token: 0x0600D345 RID: 54085 RVA: 0x0053DDBC File Offset: 0x0053BFBC
		public string FileExtension
		{
			get
			{
				return SPUtility.GetUrlLeafExtension(this.m_file.ServerRelativeUrl);
			}
		}

		// Token: 0x17004069 RID: 16489
		// (get) Token: 0x0600D346 RID: 54086 RVA: 0x0053DDCE File Offset: 0x0053BFCE
		public SPBasePermissions EffectivePermMask
		{
			get
			{
				return this.m_file.EffectiveRawPermissions;
			}
		}

		// Token: 0x1700406A RID: 16490
		// (get) Token: 0x0600D347 RID: 54087 RVA: 0x0053DDDB File Offset: 0x0053BFDB
		public int? UserId
		{
			get
			{
				return new int?(this.m_file.Web.CurrentUser.ID);
			}
		}

		// Token: 0x1700406B RID: 16491
		// (get) Token: 0x0600D348 RID: 54088 RVA: 0x0053DDF7 File Offset: 0x0053BFF7
		public string UserName
		{
			get
			{
				return this.m_file.Web.CurrentUser.Name;
			}
		}

		// Token: 0x1700406C RID: 16492
		// (get) Token: 0x0600D349 RID: 54089 RVA: 0x0053DE0E File Offset: 0x0053C00E
		public SPRbsCollectionId RbsCollectionId
		{
			get
			{
				return this.m_file.Web.RbsCollectionId;
			}
		}

		// Token: 0x1700406D RID: 16493
		// (get) Token: 0x0600D34A RID: 54090 RVA: 0x0053DE20 File Offset: 0x0053C020
		public Guid DatabaseId
		{
			get
			{
				return this.m_file.Web.Site.ContentDatabase.Id;
			}
		}

		// Token: 0x1700406E RID: 16494
		// (get) Token: 0x0600D34B RID: 54091 RVA: 0x0053DE3C File Offset: 0x0053C03C
		public Guid SiteId
		{
			get
			{
				return this.m_file.Web.Site.ID;
			}
		}

		// Token: 0x1700406F RID: 16495
		// (get) Token: 0x0600D34C RID: 54092 RVA: 0x0053DE53 File Offset: 0x0053C053
		public Guid DocId
		{
			get
			{
				if (!this.m_file.Exists)
				{
					return this.m_file.NewDocId;
				}
				return this.m_file.UniqueId;
			}
		}

		// Token: 0x17004070 RID: 16496
		// (get) Token: 0x0600D34D RID: 54093 RVA: 0x0053DE79 File Offset: 0x0053C079
		public Guid ParentId
		{
			get
			{
				return this.m_file.ParentId;
			}
		}

		// Token: 0x17004071 RID: 16497
		// (get) Token: 0x0600D34E RID: 54094 RVA: 0x0053DE86 File Offset: 0x0053C086
		public int HistVersion
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17004072 RID: 16498
		// (get) Token: 0x0600D34F RID: 54095 RVA: 0x0053DE8C File Offset: 0x0053C08C
		public SPFileLevel Level
		{
			get
			{
				SPFileLevel? levelOverride = this.m_levelOverride;
				if (levelOverride == null)
				{
					return this.m_file.Level;
				}
				return levelOverride.GetValueOrDefault();
			}
		}

		// Token: 0x17004073 RID: 16499
		// (get) Token: 0x0600D350 RID: 54096 RVA: 0x0053DEBC File Offset: 0x0053C0BC
		public int? ContentVersion
		{
			get
			{
				return new int?(this.m_file.ContentVersion);
			}
		}

		// Token: 0x17004074 RID: 16500
		// (get) Token: 0x0600D351 RID: 54097 RVA: 0x0053DECE File Offset: 0x0053C0CE
		public bool FileExists
		{
			get
			{
				return this.m_file.Exists;
			}
		}

		// Token: 0x0600D352 RID: 54098 RVA: 0x0053DEDC File Offset: 0x0053C0DC
		public long GetCurrentStoreBSN(byte partition)
		{
			if (partition == PartitionDefinition.Content.SqlId)
			{
				return this.m_file.NextBSN;
			}
			if (partition == PartitionDefinition.ContentAlloc.SqlId)
			{
				return this.m_file.NextBSNAllocated;
			}
			if (partition == PartitionDefinition.Preview.SqlId)
			{
				return this.m_file.PreviewNextBSN;
			}
			if (partition == PartitionDefinition.PreviewAlloc.SqlId)
			{
				return this.m_file.PreviewNextBSNAlloc;
			}
			if (partition == PartitionDefinition.DocVizPreview.SqlId)
			{
				return this.m_file.DocVizNextBSN;
			}
			if (partition == PartitionDefinition.DurableStreamMetadata.SqlId)
			{
				return this.m_file.DurableStreamMetadataNextBSN;
			}
			if (partition == PartitionDefinition.CoauthSignallingData.SqlId)
			{
				return this.m_file.CoauthMetadataNextBSN;
			}
			return this.m_file.MetadataNextBSN;
		}

		// Token: 0x17004075 RID: 16501
		// (get) Token: 0x0600D353 RID: 54099 RVA: 0x0053DFA3 File Offset: 0x0053C1A3
		public SPFileStreamSchema StreamSchema
		{
			get
			{
				return this.m_file.StreamSchema;
			}
		}

		// Token: 0x17004076 RID: 16502
		// (get) Token: 0x0600D354 RID: 54100 RVA: 0x0053DFB0 File Offset: 0x0053C1B0
		public SqlSession SqlSession
		{
			get
			{
				return this.m_file.Web.Site.SqlSession;
			}
		}

		// Token: 0x17004077 RID: 16503
		// (get) Token: 0x0600D355 RID: 54101 RVA: 0x0053DFC7 File Offset: 0x0053C1C7
		public bool SiteHasSiteKeyEnabled
		{
			get
			{
				return this.m_file.Web.Site.IsSiteKeyEnabled;
			}
		}

		// Token: 0x0600D356 RID: 54102 RVA: 0x0053DFDE File Offset: 0x0053C1DE
		public void UpdateBSN(long newCurrentStoreBSN, byte partition)
		{
			this.m_file.UpdateStaticProps(newCurrentStoreBSN, partition);
		}

		// Token: 0x0400860C RID: 34316
		private SPFile m_file;

		// Token: 0x0400860D RID: 34317
		private SPFileLevel? m_levelOverride;
	}
}
