using System;
using Cobalt;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x020010C7 RID: 4295
	internal class ConciseFileStateInfo
	{
		// Token: 0x0600ACD6 RID: 44246 RVA: 0x00458984 File Offset: 0x00456B84
		public ConciseFileStateInfo(ConciseFileInfo conciseFileInfo, Guid parentId, SPFileLevel level, int historicalVersion, PartitionDefinition partition, string leafName, SPResourcePath fullPath, SPResourcePath webRelativePath, string serverRelativePath, bool isNewFile, HostBlobStoreIds hostBlobStoreIds, SPFileStreamSchema streamSchema, long contentLength, bool isSiteKeyEnabled, int userId, SPBasePermissions? effectivePermMask, int contentVersion)
		{
			this.ConciseFileInfo = conciseFileInfo;
			this.ParentId = parentId;
			this.Partition = partition;
			this.Level = level;
			this.HistoricalVersion = historicalVersion;
			this.LeafName = leafName;
			this.FullPath = fullPath;
			this.WebRelativePath = webRelativePath;
			this.ServerRelativePath = serverRelativePath;
			this.IsNewFile = isNewFile;
			this.HostBlobStoreIds = hostBlobStoreIds;
			this.StreamSchema = streamSchema;
			this.ContentLength = contentLength;
			this.IsSiteKeyEnabled = isSiteKeyEnabled;
			this.UserId = userId;
			this.EffectivePermMask = effectivePermMask;
			this.ContentVersion = contentVersion;
			if (this.FullPath != null)
			{
				this.DiagnosticPath = this.FullPath;
				return;
			}
			if (!string.IsNullOrEmpty(serverRelativePath))
			{
				this.DiagnosticPath = SPResourcePath.FromDecodedUrl(serverRelativePath);
				return;
			}
			this.DiagnosticPath = webRelativePath;
		}

		// Token: 0x0600ACD7 RID: 44247 RVA: 0x00458A58 File Offset: 0x00456C58
		public ConciseFileStateInfo GetUpdated(HostBlobStoreIds newHostBlobStoreIds, long? newLength, TransactionContext transactionContext)
		{
			if (this.Partition == PartitionDefinition.Content && transactionContext != TransactionContext.MultiSession && newLength == null)
			{
				throw new ArgumentException("Updated length must be supplied for content update");
			}
			return new ConciseFileStateInfo(this.ConciseFileInfo, this.ParentId, this.Level, this.HistoricalVersion, this.Partition, this.LeafName, this.FullPath, this.WebRelativePath, this.ServerRelativePath, this.IsNewFile, newHostBlobStoreIds, this.StreamSchema, newLength ?? this.ContentLength, this.IsSiteKeyEnabled, this.UserId, this.EffectivePermMask, this.ContentVersion);
		}

		// Token: 0x17003438 RID: 13368
		// (get) Token: 0x0600ACD8 RID: 44248 RVA: 0x00458B04 File Offset: 0x00456D04
		// (set) Token: 0x0600ACD9 RID: 44249 RVA: 0x00458B0C File Offset: 0x00456D0C
		public ConciseFileInfo ConciseFileInfo { get; private set; }

		// Token: 0x17003439 RID: 13369
		// (get) Token: 0x0600ACDA RID: 44250 RVA: 0x00458B15 File Offset: 0x00456D15
		// (set) Token: 0x0600ACDB RID: 44251 RVA: 0x00458B1D File Offset: 0x00456D1D
		public Guid ParentId { get; private set; }

		// Token: 0x1700343A RID: 13370
		// (get) Token: 0x0600ACDC RID: 44252 RVA: 0x00458B26 File Offset: 0x00456D26
		// (set) Token: 0x0600ACDD RID: 44253 RVA: 0x00458B2E File Offset: 0x00456D2E
		public SPFileLevel Level { get; private set; }

		// Token: 0x1700343B RID: 13371
		// (get) Token: 0x0600ACDE RID: 44254 RVA: 0x00458B37 File Offset: 0x00456D37
		// (set) Token: 0x0600ACDF RID: 44255 RVA: 0x00458B3F File Offset: 0x00456D3F
		public int HistoricalVersion { get; private set; }

		// Token: 0x1700343C RID: 13372
		// (get) Token: 0x0600ACE0 RID: 44256 RVA: 0x00458B48 File Offset: 0x00456D48
		// (set) Token: 0x0600ACE1 RID: 44257 RVA: 0x00458B50 File Offset: 0x00456D50
		public PartitionDefinition Partition { get; private set; }

		// Token: 0x1700343D RID: 13373
		// (get) Token: 0x0600ACE2 RID: 44258 RVA: 0x00458B59 File Offset: 0x00456D59
		// (set) Token: 0x0600ACE3 RID: 44259 RVA: 0x00458B61 File Offset: 0x00456D61
		public string LeafName { get; private set; }

		// Token: 0x1700343E RID: 13374
		// (get) Token: 0x0600ACE4 RID: 44260 RVA: 0x00458B6A File Offset: 0x00456D6A
		// (set) Token: 0x0600ACE5 RID: 44261 RVA: 0x00458B72 File Offset: 0x00456D72
		public SPResourcePath DiagnosticPath { get; private set; }

		// Token: 0x1700343F RID: 13375
		// (get) Token: 0x0600ACE6 RID: 44262 RVA: 0x00458B7B File Offset: 0x00456D7B
		// (set) Token: 0x0600ACE7 RID: 44263 RVA: 0x00458B83 File Offset: 0x00456D83
		public SPResourcePath FullPath { get; private set; }

		// Token: 0x17003440 RID: 13376
		// (get) Token: 0x0600ACE8 RID: 44264 RVA: 0x00458B8C File Offset: 0x00456D8C
		// (set) Token: 0x0600ACE9 RID: 44265 RVA: 0x00458B94 File Offset: 0x00456D94
		public SPResourcePath WebRelativePath { get; private set; }

		// Token: 0x17003441 RID: 13377
		// (get) Token: 0x0600ACEA RID: 44266 RVA: 0x00458B9D File Offset: 0x00456D9D
		// (set) Token: 0x0600ACEB RID: 44267 RVA: 0x00458BA5 File Offset: 0x00456DA5
		public string ServerRelativePath { get; private set; }

		// Token: 0x17003442 RID: 13378
		// (get) Token: 0x0600ACEC RID: 44268 RVA: 0x00458BAE File Offset: 0x00456DAE
		public FileType FileType
		{
			get
			{
				return FileType.GetFromFilename(this.LeafName);
			}
		}

		// Token: 0x17003443 RID: 13379
		// (get) Token: 0x0600ACED RID: 44269 RVA: 0x00458BBB File Offset: 0x00456DBB
		// (set) Token: 0x0600ACEE RID: 44270 RVA: 0x00458BC3 File Offset: 0x00456DC3
		public bool IsNewFile { get; private set; }

		// Token: 0x17003444 RID: 13380
		// (get) Token: 0x0600ACEF RID: 44271 RVA: 0x00458BCC File Offset: 0x00456DCC
		public bool Exists
		{
			get
			{
				return !this.IsNewFile;
			}
		}

		// Token: 0x17003445 RID: 13381
		// (get) Token: 0x0600ACF0 RID: 44272 RVA: 0x00458BD7 File Offset: 0x00456DD7
		// (set) Token: 0x0600ACF1 RID: 44273 RVA: 0x00458BDF File Offset: 0x00456DDF
		public HostBlobStoreIds HostBlobStoreIds { get; private set; }

		// Token: 0x17003446 RID: 13382
		// (get) Token: 0x0600ACF2 RID: 44274 RVA: 0x00458BE8 File Offset: 0x00456DE8
		// (set) Token: 0x0600ACF3 RID: 44275 RVA: 0x00458BF0 File Offset: 0x00456DF0
		public SPFileStreamSchema StreamSchema { get; private set; }

		// Token: 0x17003447 RID: 13383
		// (get) Token: 0x0600ACF4 RID: 44276 RVA: 0x00458BF9 File Offset: 0x00456DF9
		public HostBlobStoreSchema StoreSchema
		{
			get
			{
				return this.StreamSchema.GetHostBlobStoreSchema();
			}
		}

		// Token: 0x17003448 RID: 13384
		// (get) Token: 0x0600ACF5 RID: 44277 RVA: 0x00458C06 File Offset: 0x00456E06
		// (set) Token: 0x0600ACF6 RID: 44278 RVA: 0x00458C0E File Offset: 0x00456E0E
		public long ContentLength { get; private set; }

		// Token: 0x17003449 RID: 13385
		// (get) Token: 0x0600ACF7 RID: 44279 RVA: 0x00458C17 File Offset: 0x00456E17
		// (set) Token: 0x0600ACF8 RID: 44280 RVA: 0x00458C1F File Offset: 0x00456E1F
		public bool IsSiteKeyEnabled { get; private set; }

		// Token: 0x1700344A RID: 13386
		// (get) Token: 0x0600ACF9 RID: 44281 RVA: 0x00458C28 File Offset: 0x00456E28
		// (set) Token: 0x0600ACFA RID: 44282 RVA: 0x00458C30 File Offset: 0x00456E30
		public int UserId { get; private set; }

		// Token: 0x1700344B RID: 13387
		// (get) Token: 0x0600ACFB RID: 44283 RVA: 0x00458C39 File Offset: 0x00456E39
		// (set) Token: 0x0600ACFC RID: 44284 RVA: 0x00458C41 File Offset: 0x00456E41
		public SPBasePermissions? EffectivePermMask { get; private set; }

		// Token: 0x1700344C RID: 13388
		// (get) Token: 0x0600ACFD RID: 44285 RVA: 0x00458C4A File Offset: 0x00456E4A
		// (set) Token: 0x0600ACFE RID: 44286 RVA: 0x00458C52 File Offset: 0x00456E52
		public int ContentVersion { get; private set; }
	}
}
