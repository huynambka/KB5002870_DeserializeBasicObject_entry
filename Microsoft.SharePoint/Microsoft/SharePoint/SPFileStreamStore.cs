using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using AbsBlobStore;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x02001469 RID: 5225
	internal class SPFileStreamStore
	{
		// Token: 0x1700403B RID: 16443
		// (get) Token: 0x0600D2B0 RID: 53936 RVA: 0x0053927D File Offset: 0x0053747D
		// (set) Token: 0x0600D2B1 RID: 53937 RVA: 0x00539285 File Offset: 0x00537485
		internal ConciseFileStateInfo ConciseFileStateInfo { get; private set; }

		// Token: 0x0600D2B2 RID: 53938 RVA: 0x0053928E File Offset: 0x0053748E
		internal SPFileStreamStore(bool initedFromNativeCode, Guid databaseId)
		{
			this.m_dataSource = new SPFileStreamStoreDataSource(databaseId);
			this.m_initedFromNativeCode = initedFromNativeCode;
		}

		// Token: 0x0600D2B3 RID: 53939 RVA: 0x005392AC File Offset: 0x005374AC
		internal SPFileStreamStore(ref SPFileInfo fileInfo, byte partition, SqlSession session, bool initedFromNativeCode)
			: this(fileInfo.databaseId, fileInfo.siteId, fileInfo.parentId, fileInfo.docId, fileInfo.serverRelUrl, SPUtility.GetUrlLeafExtension(fileInfo.serverRelUrl), fileInfo.oldStreamLen, partition, fileInfo.histVersion, (SPFileLevel)fileInfo.level, (fileInfo.contentVer == -1) ? null : new int?(fileInfo.contentVer), fileInfo.fileExists != 0, fileInfo.nextBSN, fileInfo.nextBSNAllocated, (SPFileStreamSchema)fileInfo.streamSchema, new SPRbsCollectionId(fileInfo.rbsCollectionId), (fileInfo.userId == -1) ? null : new int?(fileInfo.userId), SPBasePermissions.FullMask, session, initedFromNativeCode, SPUtility.GetBoolFromVariantBool(fileInfo.siteHasSiteKeyEnabled))
		{
			ConciseFileInfo conciseFileInfo = ConciseFileInfo.Get(session, ref fileInfo);
			this.ConciseFileStateInfo = conciseFileInfo.GetConciseFileStateInfo(PartitionDefinition.Get(partition));
		}

		// Token: 0x0600D2B4 RID: 53940 RVA: 0x00539394 File Offset: 0x00537594
		internal SPFileStreamStore(Guid databaseId, Guid siteId, Guid parentId, Guid docId, string servRelUrl, string fileExtension, long oldStreamLen, byte partition, int histVersion, SPFileLevel level, int? contentVersion, bool fileExists, long nextBSNContent, long nextBSNContentAlloc, SPFileStreamSchema sourceSchema, SPRbsCollectionId rbsCollId, int? userId, SPBasePermissions perms, SqlSession session, bool initedFromNativeCode, bool siteHasSiteKeyEnabled)
		{
			if (nextBSNContent < 100L)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Creating a SPFileStreamStore with a nextBsn of {0}", new object[] { nextBSNContent });
				throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, text);
			}
			byte[] array;
			if (partition == 0 || partition == PartitionDefinition.ContentAlloc.SqlId)
			{
				array = new byte[]
				{
					0,
					PartitionDefinition.ContentAlloc.SqlId
				};
			}
			else if (partition == PartitionDefinition.Preview.SqlId || partition == PartitionDefinition.PreviewAlloc.SqlId)
			{
				array = new byte[]
				{
					PartitionDefinition.Preview.SqlId,
					PartitionDefinition.PreviewAlloc.SqlId
				};
			}
			else
			{
				if (partition != PartitionDefinition.DurableStreamMetadata.SqlId)
				{
					throw new InvalidOperationException("SPFileStreamStore ctor() without SPFile should only be used for content, content alloc, preview or preview alloc");
				}
				array = new byte[] { PartitionDefinition.DurableStreamMetadata.SqlId };
			}
			this.m_dataSource = new SPFileStreamStoreDataSource(databaseId, siteId, parentId, docId, servRelUrl, fileExtension, oldStreamLen, histVersion, level, contentVersion, fileExists, nextBSNContent, nextBSNContentAlloc, -1L, -1L, -1L, -1L, -1L, sourceSchema, rbsCollId, userId, perms, session, array, siteHasSiteKeyEnabled);
			this.Partition = partition;
			this.m_initedFromNativeCode = initedFromNativeCode;
		}

		// Token: 0x0600D2B5 RID: 53941 RVA: 0x005394C8 File Offset: 0x005376C8
		internal SPFileStreamStore(ConciseFileStateInfo conciseFileStateInfo, SPBasePermissions perms, SqlSession sqlSession, TransactionContext transactionContext)
			: this(conciseFileStateInfo.ConciseFileInfo.ContentDatabaseId, conciseFileStateInfo.ConciseFileInfo.SiteId, conciseFileStateInfo.ParentId, conciseFileStateInfo.ConciseFileInfo.DocId, conciseFileStateInfo.ServerRelativePath, conciseFileStateInfo.FileType.Extension, conciseFileStateInfo.ContentLength, conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId, 0, SPFileLevel.Published, null, !conciseFileStateInfo.IsNewFile, (long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn, (long)conciseFileStateInfo.HostBlobStoreIds.MultiSessionStoreBsn, conciseFileStateInfo.StreamSchema, conciseFileStateInfo.ConciseFileInfo.RbsCollectionId, null, perms, sqlSession, false, conciseFileStateInfo.ConciseFileInfo.SiteHasSiteKeyEnabled)
		{
			this.ConciseFileStateInfo = conciseFileStateInfo;
		}

		// Token: 0x0600D2B6 RID: 53942 RVA: 0x00539584 File Offset: 0x00537784
		internal SPFileStreamStore(byte partition, ISPFileStreamStoreDataSource storeDataSource, bool initedFromNativeCode)
		{
			if (storeDataSource == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120216U, ULSCat.msoulscat_WSS_Files, "storeHost", typeof(ArgumentNullException));
			}
			if (!storeDataSource.DoesSupportPartition(partition))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120217U, ULSCat.msoulscat_WSS_Files, "storeHost", typeof(ArgumentNullException));
			}
			long currentStoreBSN = storeDataSource.GetCurrentStoreBSN(partition);
			if (currentStoreBSN < 100L)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Creating a SPFileStreamStore with a next store BSN of {0} for partitiion {1}", new object[] { currentStoreBSN, partition });
				throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, text);
			}
			this.m_dataSource = storeDataSource;
			this.m_initedFromNativeCode = initedFromNativeCode;
			this.Partition = partition;
		}

		// Token: 0x0600D2B7 RID: 53943 RVA: 0x00539635 File Offset: 0x00537835
		internal ExpectedStoreAccess GetExpectedAccess()
		{
			return this.m_dataSource.GetExpectedAccess();
		}

		// Token: 0x0600D2B8 RID: 53944 RVA: 0x00539644 File Offset: 0x00537844
		internal SPFileStreamStore CreateForAlloc()
		{
			if (this.Partition == PartitionDefinition.Content.SqlId)
			{
				return this.m_dataSource.CreateFileStreamStoreForContentAlloc(this.m_initedFromNativeCode);
			}
			if (this.Partition == PartitionDefinition.Preview.SqlId)
			{
				return this.m_dataSource.CreateFileStreamStoreForPreviewAlloc(this.m_initedFromNativeCode);
			}
			throw new InvalidOperationException("Cannot create Alloc store on non-MRT capable partition store");
		}

		// Token: 0x1700403C RID: 16444
		// (get) Token: 0x0600D2B9 RID: 53945 RVA: 0x005396A4 File Offset: 0x005378A4
		internal long AllocBsn
		{
			get
			{
				if (this.Partition == PartitionDefinition.Content.SqlId)
				{
					return this.m_dataSource.ContentAllocBsn;
				}
				if (this.Partition == PartitionDefinition.Preview.SqlId)
				{
					return this.m_dataSource.PreviewAllocBsn;
				}
				return this.CurrentStoreBSN;
			}
		}

		// Token: 0x0600D2BA RID: 53946 RVA: 0x005396F4 File Offset: 0x005378F4
		internal void Log(string caller)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1120223U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileStream at {9}: [Url={7}] [StreamSize={8}] [DocId={0}] [Partition={1}] [HistVer={2}] [Level={3}] [ContentVer={4}] [NextBSN={5}] [SourceSchema={6}]", new object[] { this.DocId, this.Partition, this.HistVersion, this.Level, this.ContentVersion, this.CurrentStoreBSN, this.SourceFileSchema, this.ServerRelativeUrl, this.OldStreamLength, caller });
			}
		}

		// Token: 0x1700403D RID: 16445
		// (get) Token: 0x0600D2BB RID: 53947 RVA: 0x005397AF File Offset: 0x005379AF
		public bool FilePropertiesAndSqlAvailable
		{
			get
			{
				return this.SqlSession != null && this.Level != (SPFileLevel)0;
			}
		}

		// Token: 0x1700403E RID: 16446
		// (get) Token: 0x0600D2BC RID: 53948 RVA: 0x005397C7 File Offset: 0x005379C7
		public long OldStreamLength
		{
			get
			{
				if (this.Partition != 0)
				{
					return 0L;
				}
				return this.m_dataSource.OldStreamLength;
			}
		}

		// Token: 0x1700403F RID: 16447
		// (get) Token: 0x0600D2BD RID: 53949 RVA: 0x005397DF File Offset: 0x005379DF
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_dataSource.ServerRelativeUrl;
			}
		}

		// Token: 0x17004040 RID: 16448
		// (get) Token: 0x0600D2BE RID: 53950 RVA: 0x005397EC File Offset: 0x005379EC
		public string FileExtension
		{
			get
			{
				return this.m_dataSource.FileExtension;
			}
		}

		// Token: 0x17004041 RID: 16449
		// (get) Token: 0x0600D2BF RID: 53951 RVA: 0x005397F9 File Offset: 0x005379F9
		public SPBasePermissions EffectivePermMask
		{
			get
			{
				return this.m_dataSource.EffectivePermMask;
			}
		}

		// Token: 0x17004042 RID: 16450
		// (get) Token: 0x0600D2C0 RID: 53952 RVA: 0x00539806 File Offset: 0x00537A06
		public int? UserId
		{
			get
			{
				return this.m_dataSource.UserId;
			}
		}

		// Token: 0x17004043 RID: 16451
		// (get) Token: 0x0600D2C1 RID: 53953 RVA: 0x00539813 File Offset: 0x00537A13
		public string UserName
		{
			get
			{
				return this.m_dataSource.UserName;
			}
		}

		// Token: 0x17004044 RID: 16452
		// (get) Token: 0x0600D2C2 RID: 53954 RVA: 0x00539820 File Offset: 0x00537A20
		internal SPRbsCollectionId RbsCollectionId
		{
			get
			{
				return this.m_dataSource.RbsCollectionId;
			}
		}

		// Token: 0x0600D2C3 RID: 53955 RVA: 0x0053982D File Offset: 0x00537A2D
		internal static bool ShouldUseNewMRTStore(SPFile file)
		{
			return file.Web.Site.ContentDatabase.SupportsNextBSNAllocated;
		}

		// Token: 0x17004045 RID: 16453
		// (get) Token: 0x0600D2C4 RID: 53956 RVA: 0x00539844 File Offset: 0x00537A44
		internal bool UseNewMRTStore
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (local != null)
				{
					SPContentDatabase spcontentDatabase = (SPContentDatabase)local.GetObject(this.DatabaseId);
					return spcontentDatabase != null && spcontentDatabase.SupportsNextBSNAllocated && this.SupportsMultiSessionUpdates;
				}
				return true;
			}
		}

		// Token: 0x17004046 RID: 16454
		// (get) Token: 0x0600D2C5 RID: 53957 RVA: 0x0053988D File Offset: 0x00537A8D
		public Guid DatabaseId
		{
			get
			{
				return this.m_dataSource.DatabaseId;
			}
		}

		// Token: 0x17004047 RID: 16455
		// (get) Token: 0x0600D2C6 RID: 53958 RVA: 0x0053989A File Offset: 0x00537A9A
		public Guid SiteId
		{
			get
			{
				return this.m_dataSource.SiteId;
			}
		}

		// Token: 0x17004048 RID: 16456
		// (get) Token: 0x0600D2C7 RID: 53959 RVA: 0x005398A7 File Offset: 0x00537AA7
		public Guid DocId
		{
			get
			{
				return this.m_dataSource.DocId;
			}
		}

		// Token: 0x17004049 RID: 16457
		// (get) Token: 0x0600D2C8 RID: 53960 RVA: 0x005398B4 File Offset: 0x00537AB4
		public Guid ParentId
		{
			get
			{
				return this.m_dataSource.ParentId;
			}
		}

		// Token: 0x1700404A RID: 16458
		// (get) Token: 0x0600D2C9 RID: 53961 RVA: 0x005398C1 File Offset: 0x00537AC1
		public bool IsAllocStore
		{
			get
			{
				return PartitionDefinition.Get(this.Partition).IsAllocPartition;
			}
		}

		// Token: 0x1700404B RID: 16459
		// (get) Token: 0x0600D2CA RID: 53962 RVA: 0x005398D3 File Offset: 0x00537AD3
		public bool SupportsMultiSessionUpdates
		{
			get
			{
				return PartitionDefinition.Get(this.Partition).SupportsMultiSessionUpdates;
			}
		}

		// Token: 0x1700404C RID: 16460
		// (get) Token: 0x0600D2CB RID: 53963 RVA: 0x005398E5 File Offset: 0x00537AE5
		// (set) Token: 0x0600D2CC RID: 53964 RVA: 0x005398ED File Offset: 0x00537AED
		public byte Partition { get; private set; }

		// Token: 0x1700404D RID: 16461
		// (get) Token: 0x0600D2CD RID: 53965 RVA: 0x005398F6 File Offset: 0x00537AF6
		public int HistVersion
		{
			get
			{
				return this.m_dataSource.HistVersion;
			}
		}

		// Token: 0x1700404E RID: 16462
		// (get) Token: 0x0600D2CE RID: 53966 RVA: 0x00539903 File Offset: 0x00537B03
		public SPFileLevel Level
		{
			get
			{
				return this.m_dataSource.Level;
			}
		}

		// Token: 0x1700404F RID: 16463
		// (get) Token: 0x0600D2CF RID: 53967 RVA: 0x00539910 File Offset: 0x00537B10
		public int? ContentVersion
		{
			get
			{
				return this.m_dataSource.ContentVersion;
			}
		}

		// Token: 0x17004050 RID: 16464
		// (get) Token: 0x0600D2D0 RID: 53968 RVA: 0x0053991D File Offset: 0x00537B1D
		public bool FileExists
		{
			get
			{
				return this.m_dataSource.FileExists;
			}
		}

		// Token: 0x17004051 RID: 16465
		// (get) Token: 0x0600D2D1 RID: 53969 RVA: 0x0053992A File Offset: 0x00537B2A
		public long CurrentStoreBSN
		{
			get
			{
				return this.m_dataSource.GetCurrentStoreBSN(this.Partition);
			}
		}

		// Token: 0x0600D2D2 RID: 53970 RVA: 0x00539940 File Offset: 0x00537B40
		internal long GetRestoredTimeTicks()
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				return DateTime.MinValue.Ticks;
			}
			return ((SPContentDatabase)local.GetObject(this.DatabaseId)).LastModifiedTimeForSync.Ticks;
		}

		// Token: 0x17004052 RID: 16466
		// (get) Token: 0x0600D2D3 RID: 53971 RVA: 0x00539988 File Offset: 0x00537B88
		public HostBlobStoreSchema SourceHostBlobStoreSchema
		{
			get
			{
				return this.m_dataSource.StreamSchema.GetHostBlobStoreSchema();
			}
		}

		// Token: 0x17004053 RID: 16467
		// (get) Token: 0x0600D2D4 RID: 53972 RVA: 0x0053999A File Offset: 0x00537B9A
		public CobaltFilePartition.Schema SourceFileSchema
		{
			get
			{
				return this.m_dataSource.StreamSchema.GetCobaltFileSchema();
			}
		}

		// Token: 0x17004054 RID: 16468
		// (get) Token: 0x0600D2D5 RID: 53973 RVA: 0x005399AC File Offset: 0x00537BAC
		public bool SourceCellSchemaIsGenericFda
		{
			get
			{
				if (this.SourceCellSchemaIsGenericFdaOverride != null)
				{
					return this.SourceCellSchemaIsGenericFdaOverride.Value;
				}
				return this.m_dataSource.StreamSchema.GetCellSchemaIsGenericFda();
			}
		}

		// Token: 0x17004055 RID: 16469
		// (get) Token: 0x0600D2D6 RID: 53974 RVA: 0x005399E8 File Offset: 0x00537BE8
		internal SPFileStreamSchema SourceCellSchema
		{
			get
			{
				return this.m_dataSource.StreamSchema.GetCellSchema();
			}
		}

		// Token: 0x17004056 RID: 16470
		// (get) Token: 0x0600D2D7 RID: 53975 RVA: 0x005399FA File Offset: 0x00537BFA
		// (set) Token: 0x0600D2D8 RID: 53976 RVA: 0x00539A02 File Offset: 0x00537C02
		internal bool? SourceCellSchemaIsGenericFdaOverride { get; set; }

		// Token: 0x17004057 RID: 16471
		// (get) Token: 0x0600D2D9 RID: 53977 RVA: 0x00539A0B File Offset: 0x00537C0B
		internal SqlSession SqlSession
		{
			get
			{
				return this.m_dataSource.SqlSession;
			}
		}

		// Token: 0x17004058 RID: 16472
		// (get) Token: 0x0600D2DA RID: 53978 RVA: 0x00539A18 File Offset: 0x00537C18
		public int TargetBlobSize
		{
			get
			{
				return IntegrationUtils.GetTargetBlobSize();
			}
		}

		// Token: 0x17004059 RID: 16473
		// (get) Token: 0x0600D2DB RID: 53979 RVA: 0x00539A1F File Offset: 0x00537C1F
		public int NewFileTargetBlobSize
		{
			get
			{
				return IntegrationUtils.GetNewFileTargetBlobSize();
			}
		}

		// Token: 0x1700405A RID: 16474
		// (get) Token: 0x0600D2DC RID: 53980 RVA: 0x00539A26 File Offset: 0x00537C26
		internal bool InitedFromNativeCode
		{
			get
			{
				return this.m_initedFromNativeCode;
			}
		}

		// Token: 0x1700405B RID: 16475
		// (get) Token: 0x0600D2DD RID: 53981 RVA: 0x00539A2E File Offset: 0x00537C2E
		internal bool SiteHasSiteKeyEnabled
		{
			get
			{
				return this.m_dataSource.SiteHasSiteKeyEnabled;
			}
		}

		// Token: 0x0600D2DE RID: 53982 RVA: 0x00539A3B File Offset: 0x00537C3B
		public void UpdateProperties(long newCurrentStoreBSN)
		{
			this.m_dataSource.UpdateBSN(newCurrentStoreBSN, this.Partition);
		}

		// Token: 0x0600D2DF RID: 53983 RVA: 0x00539A4F File Offset: 0x00537C4F
		internal SPFileStreamType ConvertBlobTagToSPFileStreamType(BlobTag blobTag)
		{
			return IntegrationUtils.ConvertBlobTagToSPFileStreamType(blobTag, this.SourceHostBlobStoreSchema);
		}

		// Token: 0x0600D2E0 RID: 53984 RVA: 0x00539A5D File Offset: 0x00537C5D
		internal BlobTag ConvertSPFileStreamTypeToBlobTag(SPFileStreamType byteTag)
		{
			return IntegrationUtils.ConvertSPFileStreamTypeToBlobTag(byteTag, this.SourceHostBlobStoreSchema);
		}

		// Token: 0x0600D2E1 RID: 53985 RVA: 0x00539A6C File Offset: 0x00537C6C
		internal static SPException GetSPExceptionFromSqlException(SqlSession session, SqlException se)
		{
			Exception ex;
			if (SqlSession.ShouldRetryForException(session != null && session.IsSqlAzure, se))
			{
				ex = new SPException(SPResource.GetString("SaveConflict", new object[0]), (int)SPWin32ErrorHelper.HresultFromWin32(1150U));
			}
			else
			{
				int number = se.Number;
				if (number == 1205 || number == 2601 || number == 2627)
				{
					ex = new SPException(SPResource.GetString("SaveConflict", new object[0]), (int)SPWin32ErrorHelper.HresultFromWin32(1150U));
				}
				else
				{
					ex = new SPException(SPResource.GetString("GenericUnexpectedError", new object[0]));
				}
			}
			ULS.SendTraceTag(4023749U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Translated SqlException [{0}] --> [{1}]", new object[] { se, ex });
			throw ex;
		}

		// Token: 0x0600D2E2 RID: 53986 RVA: 0x00539B50 File Offset: 0x00537D50
		private static int GetMaxMillisecondsDuration(IEnumerable<AbsBlobInfo> blobInfos)
		{
			long num = blobInfos.Sum<AbsBlobInfo>((AbsBlobInfo blobInfo) => Math.Max(blobInfo.Data.Length >> 20, 1L) * 600L);
			return Math.Max((int)num, 2500);
		}

		// Token: 0x0600D2E3 RID: 53987 RVA: 0x00539B8D File Offset: 0x00537D8D
		private static bool IsDirectWriteToAzureEnabledForPartition(byte partition)
		{
			return CobaltUtils.IsMetadataBlobsDirectWriteToAzureEnabled() || PartitionDefinition.Get(partition).WriteDirectToAzure;
		}

		// Token: 0x0600D2E4 RID: 53988 RVA: 0x00539BA4 File Offset: 0x00537DA4
		internal static bool IsDirectWriteToAzureEnabled(SPFarm farm, Guid databaseId, long? fileLength, byte partition, string fileExtension, out string disabledMessage)
		{
			disabledMessage = null;
			if (fileLength != null && fileLength.Value < 0L)
			{
				return false;
			}
			if (farm == null)
			{
				return false;
			}
			if (farm.ServerDebugFlags.Contains(6000))
			{
				disabledMessage = "DisableDirectWriteToAbs=On";
				return false;
			}
			if (!SPFileStreamStore.IsDirectWriteToAzureEnabledForPartition(partition))
			{
				disabledMessage = string.Format(CultureInfo.InvariantCulture, "Disabled for partition:{0}", new object[] { partition });
				return false;
			}
			if ((partition == PartitionDefinition.Preview.SqlId || partition == PartitionDefinition.DocVizPreview.SqlId || partition == PartitionDefinition.DeprecatedPreview.SqlId) && fileLength != null && fileLength.Value <= 262144L)
			{
				disabledMessage = "DisableDirectWriteToAbsForSmallSizePreviewFiles=On";
				return false;
			}
			if (fileExtension != null && (fileExtension.Equals("themedbmp", StringComparison.OrdinalIgnoreCase) || fileExtension.Equals("themedcss", StringComparison.OrdinalIgnoreCase) || fileExtension.Equals("themedgif", StringComparison.OrdinalIgnoreCase) || fileExtension.Equals("themedjpg", StringComparison.OrdinalIgnoreCase) || fileExtension.Equals("themedpng", StringComparison.OrdinalIgnoreCase)))
			{
				disabledMessage = string.Format(CultureInfo.InvariantCulture, "Disabled for extension:{0}", new object[] { fileExtension });
				return false;
			}
			bool flag = PartitionDefinition.Get(partition).Id == PartitionDefinition.Content.Id;
			if (!flag && farm.ServerDebugFlags.Contains(6003))
			{
				disabledMessage = "DisableNonContentDirectWriteToAbs=On";
				return false;
			}
			SPContentDatabase spcontentDatabase = (SPContentDatabase)farm.GetObject(databaseId);
			if (spcontentDatabase == null)
			{
				return false;
			}
			if (flag)
			{
				if (!spcontentDatabase.SupportsDirectWriteToAzure)
				{
					disabledMessage = string.Format(CultureInfo.InvariantCulture, "db:{0} has SupportsDirectWriteToAzure=Off", new object[] { spcontentDatabase.Id });
					return false;
				}
				if (!spcontentDatabase.EnableDirectWriteToAbs)
				{
					disabledMessage = string.Format(CultureInfo.InvariantCulture, "db:{0} has EnableDirectWriteToAbs=Off", new object[] { spcontentDatabase.Id });
					return false;
				}
				return true;
			}
			else
			{
				if (!spcontentDatabase.SupportsNonContentDirectWriteToAzure)
				{
					disabledMessage = string.Format(CultureInfo.InvariantCulture, "db:{0} has SupportsNonContentDirectWriteToAzure=Off", new object[] { spcontentDatabase.Id });
					return false;
				}
				if (!spcontentDatabase.EnableNonContentDirectWriteToAbs)
				{
					disabledMessage = string.Format(CultureInfo.InvariantCulture, "db:{0} has EnableNonContentDirectWriteToAbs=Off", new object[] { spcontentDatabase.Id });
					return false;
				}
				return true;
			}
		}

		// Token: 0x0600D2E5 RID: 53989 RVA: 0x00539E14 File Offset: 0x00538014
		internal static void WriteToAzure(Guid siteId, IList<AbsBlobInfo> writeBlobInfos, bool useSiteKey)
		{
			using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, global::Cobalt.Log.Level.Verbose, "WriteToAzure", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 3645))
			{
				global::AbsBlobStore.BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore != null)
				{
					Guid guid = ULS.CorrelationGetVisibleID();
					RequestConditions requestConditions = AbsHostServices.Instance.GetRequestConditions();
					if (requestConditions == null)
					{
						requestConditions = new RequestConditions(int.MaxValue, false, true, false, DeleteVerificationLevel.Full, false, CompressionInfo.CompressionType.None, 0U);
					}
					requestConditions.MaxDuration = SPFileStreamStore.GetMaxMillisecondsDuration(writeBlobInfos);
					string text = siteId.ToString();
					requestConditions.UseSiteKeyData = useSiteKey;
					requestConditions.DeleteUploadedBlobOnFailure = true;
					RequestInfo requestInfo = new RequestInfo(requestConditions, guid);
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.AzureBlobWrite, "ABS Blob Transmission", new object[0]))
					{
						using (AbsHostServices.CreateAbsMetricsProvider(guid, siteId.ToString()))
						{
							currentContentAbsStore.WriteBlobs(text, writeBlobInfos, requestInfo);
							int num = writeBlobInfos.Count<AbsBlobInfo>((AbsBlobInfo wb) => wb.Result.ErrorCode == ErrorCodes.Nil);
							ULS.PerfmonIncrement(PCID.ABSBlobWriteSuccess, (long)num);
							int num2 = writeBlobInfos.Count - num;
							ULS.PerfmonIncrement(PCID.ABSBlobWriteFailures, (long)num2);
						}
					}
				}
			}
		}

		// Token: 0x0600D2E6 RID: 53990 RVA: 0x00539F9C File Offset: 0x0053819C
		private SPSqlCommand GetPutStreamsCommand(bool allowInterleavedPuts, long bsnBump, List<long> blobIdsToRemoveFromFile, List<long> blobIdsToMoveFromAllocPartition, long maxSizePerPartition, bool bSupportsNonContentDirectWrite, bool bSupportAbsLocationIdOnAbsWrite, bool bSupportsPreviewAlloc, out SPStoredProceduresContent.tvpBSNMetadata2 tvpNewBsnData, out object tvpStreamData, out SPStoredProceduresContent.tvpBSNMetadata tvpBsnsAdd, out SPStoredProceduresContent.tvpBSNMetadata tvpBlobIdsDel)
		{
			SPStoredProceduresContent.tvpStreamData tvpStreamData2 = null;
			SPStoredProceduresContent.tvpStreamData2 tvpStreamData3 = null;
			SPStoredProceduresContent.tvpStreamData_WithAbsLocator tvpStreamData_WithAbsLocator = null;
			SPStoredProceduresContent.tvpArrayOfBigInts tvpArrayOfBigInts = null;
			SPSqlCommand spsqlCommand;
			if (bSupportsPreviewAlloc)
			{
				spsqlCommand = SPStoredProceduresContent.proc_PutStreamsWithPreviewAllocSupport(new Guid?(this.SiteId), new Guid?(this.ParentId), new Guid?(this.DocId), new int?(this.HistVersion), new byte?((byte)this.Level), allowInterleavedPuts ? null : this.ContentVersion, new byte?(this.Partition), allowInterleavedPuts ? null : new long?(this.CurrentStoreBSN), new long?(bsnBump), this.UserId, out tvpNewBsnData, out tvpStreamData_WithAbsLocator, out tvpBsnsAdd, out tvpBlobIdsDel, new bool?(blobIdsToRemoveFromFile == null), new long?(maxSizePerPartition), out tvpArrayOfBigInts);
				tvpStreamData = tvpStreamData_WithAbsLocator;
				if (blobIdsToMoveFromAllocPartition.Count <= 0)
				{
					return spsqlCommand;
				}
				using (List<long>.Enumerator enumerator = blobIdsToMoveFromAllocPartition.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						long num = enumerator.Current;
						tvpArrayOfBigInts.Add(new long?(num));
					}
					return spsqlCommand;
				}
			}
			if (bSupportAbsLocationIdOnAbsWrite)
			{
				spsqlCommand = SPStoredProceduresContent.proc_PutStreamsWithAbsLocationIdEx(new Guid?(this.SiteId), new Guid?(this.ParentId), new Guid?(this.DocId), new int?(this.HistVersion), new byte?((byte)this.Level), allowInterleavedPuts ? null : this.ContentVersion, new byte?(this.Partition), allowInterleavedPuts ? null : new long?(this.CurrentStoreBSN), new long?(bsnBump), this.UserId, out tvpNewBsnData, out tvpStreamData_WithAbsLocator, out tvpBsnsAdd, out tvpBlobIdsDel, new bool?(blobIdsToRemoveFromFile == null), new long?(maxSizePerPartition));
				tvpStreamData = tvpStreamData_WithAbsLocator;
			}
			else if (bSupportsNonContentDirectWrite)
			{
				spsqlCommand = SPStoredProceduresContent.proc_PutStreamsEx(new Guid?(this.SiteId), new Guid?(this.ParentId), new Guid?(this.DocId), new int?(this.HistVersion), new byte?((byte)this.Level), allowInterleavedPuts ? null : this.ContentVersion, new byte?(this.Partition), allowInterleavedPuts ? null : new long?(this.CurrentStoreBSN), new long?(bsnBump), this.UserId, out tvpNewBsnData, out tvpStreamData3, out tvpBsnsAdd, out tvpBlobIdsDel, new bool?(blobIdsToRemoveFromFile == null), new long?(maxSizePerPartition));
				tvpStreamData = tvpStreamData3;
			}
			else
			{
				spsqlCommand = SPStoredProceduresContent.proc_PutStreams(new Guid?(this.SiteId), new Guid?(this.ParentId), new Guid?(this.DocId), new int?(this.HistVersion), new byte?((byte)this.Level), allowInterleavedPuts ? null : this.ContentVersion, new byte?(this.Partition), allowInterleavedPuts ? null : new long?(this.CurrentStoreBSN), new long?(bsnBump), this.UserId, out tvpNewBsnData, out tvpStreamData2, out tvpBsnsAdd, out tvpBlobIdsDel, new bool?(blobIdsToRemoveFromFile == null), new long?(maxSizePerPartition));
				tvpStreamData = tvpStreamData2;
			}
			return spsqlCommand;
		}

		// Token: 0x0600D2E7 RID: 53991 RVA: 0x0053A2B0 File Offset: 0x005384B0
		private void UpdateStreamTVP<T>(long? bsn, byte[] data, int? offset, long? length, byte[] rbsId, Guid? absId, byte[] absInfo, string absLocatorId, T streamData)
		{
			if (!(streamData is SPStoredProceduresContent.tvpStreamData) && !(streamData is SPStoredProceduresContent.tvpStreamData2) && !(streamData is SPStoredProceduresContent.tvpStreamData_WithAbsLocator))
			{
				throw new InvalidOperationException(string.Format("streamData is of wrong type: {0}", streamData.GetType()));
			}
			if ((absId != null && absInfo == null) || (absId == null && absInfo != null))
			{
				throw new ArgumentException(string.Format("Exactly one of absId / absInfo is null. absId: {0} absInfo: {1}", absId == null, absInfo == null));
			}
			if (data == null && absId == null && rbsId == null)
			{
				throw new ArgumentException("All content / absId / rbsId are null.");
			}
			if (streamData is SPStoredProceduresContent.tvpStreamData2)
			{
				SPStoredProceduresContent.tvpStreamData2 tvpStreamData = streamData as SPStoredProceduresContent.tvpStreamData2;
				int? num = offset;
				tvpStreamData.Add(bsn, data, (num != null) ? new long?((long)num.GetValueOrDefault()) : null, length, rbsId, absId, absInfo);
				return;
			}
			if (streamData is SPStoredProceduresContent.tvpStreamData)
			{
				SPStoredProceduresContent.tvpStreamData tvpStreamData2 = streamData as SPStoredProceduresContent.tvpStreamData;
				int? num2 = offset;
				tvpStreamData2.Add(bsn, data, (num2 != null) ? new long?((long)num2.GetValueOrDefault()) : null, length, rbsId);
				return;
			}
			SPStoredProceduresContent.tvpStreamData_WithAbsLocator tvpStreamData_WithAbsLocator = streamData as SPStoredProceduresContent.tvpStreamData_WithAbsLocator;
			int? num3 = offset;
			tvpStreamData_WithAbsLocator.Add(bsn, data, (num3 != null) ? new long?((long)num3.GetValueOrDefault()) : null, length, rbsId, absId, absInfo, absLocatorId);
		}

		// Token: 0x0600D2E8 RID: 53992 RVA: 0x0053A43C File Offset: 0x0053863C
		public List<HostBlobStore.Blob> GetBlobsById(List<long> streamIds, bool doConsistencyCheck)
		{
			List<HostBlobStore.Blob> list = null;
			using (new SPMonitoredScope("SPFileStreamStore.GetBlobsById", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPRequestUsageCounter(0),
				new SPSqlQueryCounter(0),
				new SPMemoryCounter((long)SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile),
				new SPCPUCycleCounter(),
				new SPExecutionTimeCounter(500U)
			}))
			{
				using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, global::Cobalt.Log.Level.Verbose, "GetBlobsById", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 3884))
				{
					try
					{
						if (!this.FilePropertiesAndSqlAvailable)
						{
							throw new InvalidOperationException();
						}
						list = new List<HostBlobStore.Blob>();
						SPWebService contentService = SPWebService.ContentService;
						int num = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
						new List<SPCoordinatedStreamBuffer>();
						SPSqlCommand spsqlCommand = null;
						try
						{
							if (streamIds.Count == 1)
							{
								spsqlCommand = SPStoredProceduresContent.proc_GetStreamById(new Guid?(this.SiteId), new Guid?(this.ParentId), new Guid?(this.DocId), new byte?(this.Partition), new int?(this.HistVersion), new byte?((byte)this.Level), doConsistencyCheck ? this.ContentVersion : null, doConsistencyCheck ? new long?(this.CurrentStoreBSN) : null, new long?(streamIds[0]), new int?(num));
							}
							else
							{
								SPStoredProceduresContent.tvpArrayOfBigInts tvpArrayOfBigInts;
								spsqlCommand = SPStoredProceduresContent.proc_GetStreamsById(new Guid?(this.SiteId), new Guid?(this.ParentId), new Guid?(this.DocId), new byte?(this.Partition), new int?(this.HistVersion), new byte?((byte)this.Level), doConsistencyCheck ? this.ContentVersion : null, doConsistencyCheck ? new long?(this.CurrentStoreBSN) : null, out tvpArrayOfBigInts, new int?(num));
								foreach (long num2 in streamIds)
								{
									tvpArrayOfBigInts.Add(new long?(num2));
								}
							}
							using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
							{
								BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(this.SqlSession, spsqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current, null);
								foreach (BlobReader.BlobReadResult blobReadResult in blobsFromReader.Blobs)
								{
									HostBlobStore.Blob blob = new HostBlobStore.Blob((ulong)blobReadResult.DocumentStreamResult.streamId, (ulong)blobReadResult.DocumentStreamResult.bsn, blobReadResult.BlobData, BlobChangeFrequency.Unknown, this.ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blobReadResult.DocumentStreamResult.type), this.IsAllocStore ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
									list.Add(blob);
								}
							}
							if (spsqlCommand.ReturnValue != 0)
							{
								throw SPException.FromWin32(spsqlCommand.ReturnValue);
							}
						}
						catch (SqlException ex)
						{
							throw SPFileStreamStore.GetSPExceptionFromSqlException(this.SqlSession, ex);
						}
						finally
						{
							if (spsqlCommand != null)
							{
								spsqlCommand.Dispose();
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(22677538U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex2.ToString() });
						ULS.PerfmonIncrement(PCID.GetBlobsByIdFail, 1L);
						throw;
					}
					ULS.PerfmonIncrement(PCID.GetBlobsByIdSuccess, 1L);
				}
			}
			return list;
		}

		// Token: 0x0600D2E9 RID: 53993 RVA: 0x0053A85C File Offset: 0x00538A5C
		public List<HostBlobStore.Blob> GetBlobsAfterBSN(long bsnAfter, SPFileStreamType? typeFilter, bool doConsistencyCheck, out bool moreBlobs, bool allowExpiredBlobs = true, ulong? quotaInBytes = null, SPFileStreamType? typeLEQFilter = null, SPFileStreamType? typeGEQFilter = null)
		{
			if (SPKillSwitch.IsActivated(SPFileStreamStore.GetBlobsAfterBSNKillSwitch, "7/27/2017", "GetBlobsAfterBSNKillSwitch"))
			{
				return this.GetBlobsAfterBSN_KillSwitchVersion(bsnAfter, typeFilter, doConsistencyCheck, out moreBlobs, allowExpiredBlobs, quotaInBytes, typeLEQFilter, typeGEQFilter);
			}
			return this.GetBlobsAfterBSN_NewVersion(bsnAfter, typeFilter, doConsistencyCheck, out moreBlobs, allowExpiredBlobs, quotaInBytes, typeLEQFilter, typeGEQFilter);
		}

		// Token: 0x0600D2EA RID: 53994 RVA: 0x0053A8A8 File Offset: 0x00538AA8
		public List<HostBlobStore.Blob> GetBlobsAfterBSN_NewVersion(long bsnAfter, SPFileStreamType? typeFilter, bool doConsistencyCheck, out bool moreBlobs, bool allowExpiredBlobs = true, ulong? quotaInBytes = null, SPFileStreamType? typeLEQFilter = null, SPFileStreamType? typeGEQFilter = null)
		{
			List<HostBlobStore.Blob> list = null;
			using (ComponentTracer.Create(ComponentId.FsmGetBlobsAfterBSN, global::Cobalt.Log.Level.Verbose, "GetBlobsAfterBSN_NewVersion", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4044))
			{
				using (new SPMonitoredScope("SPFileStreamStore.GetBlobsAfterBsn", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPRequestUsageCounter(0),
					new SPSqlQueryCounter(0),
					new SPMemoryCounter((long)SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile),
					new SPCPUCycleCounter(),
					new SPExecutionTimeCounter(500U)
				}))
				{
					using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, global::Cobalt.Log.Level.Verbose, "GetBlobsAfterBSN_NewVersion", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4051))
					{
						try
						{
							if (!this.FilePropertiesAndSqlAvailable)
							{
								throw new InvalidOperationException();
							}
							if ((typeLEQFilter == null && typeGEQFilter != null) || (typeLEQFilter != null && typeGEQFilter == null))
							{
								throw SPUtility.GetStandardArgumentException("typeLEQFilter");
							}
							moreBlobs = false;
							list = new List<HostBlobStore.Blob>();
							SPWebService contentService = SPWebService.ContentService;
							int num = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
							new List<SPCoordinatedStreamBuffer>();
							long? num2;
							if (quotaInBytes == null)
							{
								num2 = null;
							}
							else
							{
								SPFarm local = SPFarm.Local;
								if (local != null)
								{
									SPContentDatabase spcontentDatabase = (SPContentDatabase)local.GetObject(this.DatabaseId);
									SPWebApplication webApplication = spcontentDatabase.WebApplication;
									quotaInBytes = new ulong?(Math.Min(quotaInBytes.Value, webApplication.GetMaxFileSizeForExtensionInBytes(this.FileExtension)));
									num2 = new long?((long)(1UL + quotaInBytes.Value / (ulong)((long)this.TargetBlobSize)));
								}
								else
								{
									num2 = null;
									quotaInBytes = null;
								}
							}
							try
							{
								Guid? guid = new Guid?(this.SiteId);
								Guid? guid2 = new Guid?(this.ParentId);
								Guid? guid3 = new Guid?(this.DocId);
								byte? b = new byte?(this.Partition);
								int? num3 = new int?(this.HistVersion);
								byte? b2 = new byte?((byte)this.Level);
								int? num4 = (doConsistencyCheck ? this.ContentVersion : null);
								long? num5 = (doConsistencyCheck ? new long?(this.CurrentStoreBSN) : null);
								long? num6 = new long?(bsnAfter);
								SPFileStreamType? spfileStreamType = typeFilter;
								byte? b3 = ((spfileStreamType != null) ? new byte?((byte)spfileStreamType.GetValueOrDefault()) : null);
								SPFileStreamType? spfileStreamType2 = typeGEQFilter;
								byte? b4 = ((spfileStreamType2 != null) ? new byte?((byte)spfileStreamType2.GetValueOrDefault()) : null);
								SPFileStreamType? spfileStreamType3 = typeLEQFilter;
								using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetStreamsAfterBSN(guid, guid2, guid3, b, num3, b2, num4, num5, num6, b3, b4, (spfileStreamType3 != null) ? new byte?((byte)spfileStreamType3.GetValueOrDefault()) : null, new bool?(allowExpiredBlobs), new int?(num), num2))
								{
									using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
									{
										BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(this.SqlSession, spsqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current, (quotaInBytes != null) ? new long?((long)quotaInBytes.Value) : null);
										foreach (BlobReader.BlobReadResult blobReadResult in blobsFromReader.Blobs)
										{
											HostBlobStore.Blob blob = new HostBlobStore.Blob((ulong)blobReadResult.DocumentStreamResult.streamId, (ulong)blobReadResult.DocumentStreamResult.bsn, blobReadResult.BlobData, BlobChangeFrequency.Unknown, this.ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blobReadResult.DocumentStreamResult.type), this.IsAllocStore ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
											list.Add(blob);
										}
										moreBlobs |= blobsFromReader.OverQuota;
									}
									if (spsqlCommand.ReturnValue != 0)
									{
										throw SPException.FromWin32(spsqlCommand.ReturnValue);
									}
								}
							}
							catch (SqlException ex)
							{
								throw SPFileStreamStore.GetSPExceptionFromSqlException(this.SqlSession, ex);
							}
							moreBlobs |= num2 == (long)list.Count;
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(5251164U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex2.ToString() });
							ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNFail, 1L);
							throw;
						}
						ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNSuccess, 1L);
					}
				}
			}
			return list;
		}

		// Token: 0x0600D2EB RID: 53995 RVA: 0x0053ADA4 File Offset: 0x00538FA4
		public List<HostBlobStore.Blob> GetBlobsAfterBSN_KillSwitchVersion(long bsnAfter, SPFileStreamType? typeFilter, bool doConsistencyCheck, out bool moreBlobs, bool allowExpiredBlobs = true, ulong? quotaInBytes = null, SPFileStreamType? typeLEQFilter = null, SPFileStreamType? typeGEQFilter = null)
		{
			List<HostBlobStore.Blob> list = null;
			using (ComponentTracer.Create(ComponentId.FsmGetBlobsAfterBSN, global::Cobalt.Log.Level.Verbose, "GetBlobsAfterBSN_KillSwitchVersion", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4189))
			{
				using (new SPMonitoredScope("SPFileStreamStore.GetBlobsAfterBsn", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPRequestUsageCounter(0),
					new SPSqlQueryCounter(0),
					new SPMemoryCounter((long)SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile),
					new SPCPUCycleCounter(),
					new SPExecutionTimeCounter(500U)
				}))
				{
					using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, global::Cobalt.Log.Level.Verbose, "GetBlobsAfterBSN_KillSwitchVersion", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4196))
					{
						try
						{
							if (!this.FilePropertiesAndSqlAvailable)
							{
								throw new InvalidOperationException();
							}
							if ((typeLEQFilter == null && typeGEQFilter != null) || (typeLEQFilter != null && typeGEQFilter == null))
							{
								throw SPUtility.GetStandardArgumentException("typeLEQFilter");
							}
							moreBlobs = true;
							list = new List<HostBlobStore.Blob>();
							SPWebService contentService = SPWebService.ContentService;
							int num = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
							new List<SPCoordinatedStreamBuffer>();
							long? num2;
							if (quotaInBytes == null)
							{
								num2 = null;
							}
							else
							{
								SPFarm local = SPFarm.Local;
								if (local != null)
								{
									SPContentDatabase spcontentDatabase = (SPContentDatabase)local.GetObject(this.DatabaseId);
									SPWebApplication webApplication = spcontentDatabase.WebApplication;
									quotaInBytes = new ulong?(Math.Min(quotaInBytes.Value, webApplication.GetMaxFileSizeForExtensionInBytes(this.FileExtension)));
									num2 = new long?((long)(1UL + quotaInBytes.Value / (ulong)((long)this.TargetBlobSize)));
								}
								else
								{
									num2 = null;
									quotaInBytes = null;
								}
							}
							ulong num3 = 0UL;
							try
							{
								Guid? guid = new Guid?(this.SiteId);
								Guid? guid2 = new Guid?(this.ParentId);
								Guid? guid3 = new Guid?(this.DocId);
								byte? b = new byte?(this.Partition);
								int? num4 = new int?(this.HistVersion);
								byte? b2 = new byte?((byte)this.Level);
								int? num5 = (doConsistencyCheck ? this.ContentVersion : null);
								long? num6 = (doConsistencyCheck ? new long?(this.CurrentStoreBSN) : null);
								long? num7 = new long?(bsnAfter);
								SPFileStreamType? spfileStreamType = typeFilter;
								byte? b3 = ((spfileStreamType != null) ? new byte?((byte)spfileStreamType.GetValueOrDefault()) : null);
								SPFileStreamType? spfileStreamType2 = typeGEQFilter;
								byte? b4 = ((spfileStreamType2 != null) ? new byte?((byte)spfileStreamType2.GetValueOrDefault()) : null);
								SPFileStreamType? spfileStreamType3 = typeLEQFilter;
								using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetStreamsAfterBSN(guid, guid2, guid3, b, num4, b2, num5, num6, num7, b3, b4, (spfileStreamType3 != null) ? new byte?((byte)spfileStreamType3.GetValueOrDefault()) : null, new bool?(allowExpiredBlobs), new int?(num), num2))
								{
									using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
									{
										BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(this.SqlSession, spsqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current, (quotaInBytes != null) ? new long?((long)quotaInBytes.Value) : null);
										foreach (BlobReader.BlobReadResult blobReadResult in blobsFromReader.Blobs)
										{
											HostBlobStore.Blob blob = new HostBlobStore.Blob((ulong)blobReadResult.DocumentStreamResult.streamId, (ulong)blobReadResult.DocumentStreamResult.bsn, blobReadResult.BlobData, BlobChangeFrequency.Unknown, this.ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blobReadResult.DocumentStreamResult.type), this.IsAllocStore ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
											list.Add(blob);
										}
									}
									if (spsqlCommand.ReturnValue != 0)
									{
										throw SPException.FromWin32(spsqlCommand.ReturnValue);
									}
								}
							}
							catch (SqlException ex)
							{
								throw SPFileStreamStore.GetSPExceptionFromSqlException(this.SqlSession, ex);
							}
							if (num2 == null)
							{
								moreBlobs = false;
							}
							else
							{
								moreBlobs = quotaInBytes <= num3 || num2 == (long)list.Count;
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(23978530U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex2.ToString() });
							ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNFail, 1L);
							throw;
						}
						ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNSuccess, 1L);
					}
				}
			}
			return list;
		}

		// Token: 0x0600D2EC RID: 53996 RVA: 0x0053B2C4 File Offset: 0x005394C4
		public void DeleteAllBlobs(bool allowThrow = true)
		{
			try
			{
				List<SPHostBlob> list = new List<SPHostBlob>();
				List<long> list2 = new List<long>();
				List<long> list3 = new List<long>();
				List<long> list4 = new List<long>();
				this.PutBlobs(1L, list, null, list4, list2, list3, false);
			}
			catch (Exception ex)
			{
				if (allowThrow)
				{
					throw;
				}
				ULS.SendTraceTag(2187934U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "DeleteAllBlobs failure ignored. Exception is {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600D2ED RID: 53997 RVA: 0x0053B38C File Offset: 0x0053958C
		public void CommitHostBlobStoreUpdateState(HostBlobStoreUpdateState updateState)
		{
			DateTime? expirationTime = PartitionDefinition.Get(this.Partition).Expiration;
			List<SPHostBlob> list = updateState.UpdatedBlobs.Values.Select<HostBlobStore.Blob, SPHostBlob>((HostBlobStore.Blob blob) => new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, blob.Data, this.ConvertBlobTagToSPFileStreamType(blob.Tag), expirationTime)).ToList<SPHostBlob>();
			HashSet<long> hashSet = new HashSet<long>(updateState.Deletes.Select<ulong, long>((ulong x) => (long)x));
			List<long> list2 = new List<long>();
			foreach (SPHostBlob sphostBlob in list)
			{
				list2.Add(sphostBlob.BSN);
				if (sphostBlob.Id <= (long)updateState.IdAllocator.StartingStoreBsn && !updateState.Deletes.Contains((ulong)sphostBlob.Id))
				{
					hashSet.Add(sphostBlob.Id);
				}
			}
			this.PutBlobs((long)(updateState.IdAllocator.FinishingStoreBsn - updateState.IdAllocator.StartingStoreBsn), list, hashSet.ToList<long>(), updateState.CommitMultiSessions.Cast<long>().ToList<long>(), list.Select<SPHostBlob, long>((SPHostBlob x) => x.BSN).ToList<long>(), list.Select<SPHostBlob, long>((SPHostBlob x) => x.Id).ToList<long>(), false);
		}

		// Token: 0x0600D2EE RID: 53998 RVA: 0x0053B518 File Offset: 0x00539718
		public void PutBlobs(long bsnBump, List<SPHostBlob> blobsToAdd, List<long> blobIdsToRemoveFromFile, List<long> blobIdsToMoveFromAllocPartition, List<long> bsnsToAddToFile, List<long> blobIdsToAddToFile, bool allowInterleavedPuts = false)
		{
			using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, global::Cobalt.Log.Level.Verbose, "PutBlobs", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4397))
			{
				try
				{
					if (!this.FilePropertiesAndSqlAvailable)
					{
						throw new InvalidOperationException();
					}
					if (bsnsToAddToFile.Count != blobIdsToAddToFile.Count)
					{
						throw SPUtility.GetStandardArgumentException("bsnsToAddToFile");
					}
					if (bsnBump < 0L)
					{
						throw SPUtility.GetStandardArgumentException("bsnBump");
					}
					SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;
					if (spbasePermissions != (spbasePermissions & this.EffectivePermMask))
					{
						SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
					}
					SPFarm local = SPFarm.Local;
					long num = long.MaxValue;
					bool flag = true;
					bool flag2 = false;
					bool flag3 = false;
					bool flag4 = false;
					bool flag5 = false;
					bool flag6 = false;
					bool flag7 = this.SiteHasSiteKeyEnabled;
					if (local != null)
					{
						SPContentDatabase spcontentDatabase = local.GetObject(this.DatabaseId) as SPContentDatabase;
						if (spcontentDatabase != null)
						{
							flag = !spcontentDatabase.SupportsABSForDocStreams;
							num = (long)spcontentDatabase.WebApplication.GetMaxFileSizeForExtensionInBytes(this.FileExtension);
							flag2 = spcontentDatabase.SupportsNonContentDirectWriteToAzure;
							flag3 = spcontentDatabase.EnableNonContentDirectWriteToAbs;
							flag4 = spcontentDatabase.SupportsAbsDirectWriteWithAbsLocator;
							flag5 = spcontentDatabase.SupportsPreviewAlloc;
							flag6 = spcontentDatabase.SupportsNewSiteKeyNotification;
						}
					}
					try
					{
						if (!SPKillSwitch.IsActivated(new Guid("b7313e1b-20f0-4a08-8683-6cbb21f1c0f5"), "6/18/2017", "SiteKey Enabled on Site"))
						{
							if (!flag6 && !flag7)
							{
								flag7 = SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(this.SiteId);
							}
						}
						else
						{
							flag7 = SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(this.SiteId);
						}
						Dictionary<long, AbsBlobInfo> dictionary = null;
						string text = null;
						if (blobsToAdd != null && blobsToAdd.Count > 0 && flag2 && flag3 && SPFileStreamStore.IsDirectWriteToAzureEnabled(local, this.DatabaseId, null, this.Partition, this.FileExtension, out text))
						{
							dictionary = new Dictionary<long, AbsBlobInfo>();
							foreach (SPHostBlob sphostBlob in blobsToAdd)
							{
								dictionary.Add(sphostBlob.Id, AbsBlobInfo.ForWrite(new StreamFromBytes(sphostBlob.Data, default(PositiveInt), false)));
							}
							SPFileStreamStore.WriteToAzure(this.SiteId, dictionary.Values.ToList<AbsBlobInfo>(), flag7);
						}
						else if (text != null)
						{
							ULS.SendTraceTag(18093892U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Abs direct write disabled: {0}", new object[] { text });
						}
						SPStoredProceduresContent.tvpBSNMetadata2 tvpBSNMetadata;
						object obj;
						SPStoredProceduresContent.tvpBSNMetadata tvpBSNMetadata2;
						SPStoredProceduresContent.tvpBSNMetadata tvpBSNMetadata3;
						using (SPSqlCommand putStreamsCommand = this.GetPutStreamsCommand(allowInterleavedPuts, bsnBump, blobIdsToRemoveFromFile, blobIdsToMoveFromAllocPartition, num, flag2, flag4, flag5, out tvpBSNMetadata, out obj, out tvpBSNMetadata2, out tvpBSNMetadata3))
						{
							foreach (SPHostBlob sphostBlob2 in blobsToAdd)
							{
								tvpBSNMetadata.Add(new Guid?(this.DocId), new byte?(this.Partition), new long?(sphostBlob2.BSN), new long?(sphostBlob2.Id), new byte?((byte)sphostBlob2.Type), new int?((int)sphostBlob2.Data.Length), sphostBlob2.ExpirationUTC);
								bool flag8 = false;
								byte[] array = null;
								if (dictionary != null && dictionary.ContainsKey(sphostBlob2.Id) && dictionary[sphostBlob2.Id].Result.ErrorCode == ErrorCodes.Nil)
								{
									AbsBlobInfo absBlobInfo = dictionary[sphostBlob2.Id];
									this.UpdateStreamTVP<object>(new long?(sphostBlob2.BSN), null, new int?(0), new long?(sphostBlob2.Data.Length), null, new Guid?(new Guid(absBlobInfo.AbsId)), absBlobInfo.AbsInfoBytes, absBlobInfo.AbsLocatorId, obj);
									ResourceMonitor.AddAbsBlobWrites(1UL);
								}
								else
								{
									SPCoordinatedStreamBufferFactory.WriteRemote(this.RbsCollectionId, this.DatabaseId, new StreamFromBytes(sphostBlob2.Data, default(PositiveInt), false), ContentStorage.AutoDetect, out flag8, out array);
									if (flag8)
									{
										this.UpdateStreamTVP<object>(new long?(sphostBlob2.BSN), null, new int?(0), new long?(sphostBlob2.Data.Length), array, null, null, null, obj);
									}
									else
									{
										Bytes data = sphostBlob2.Data;
										int num2 = 0;
										int num3 = (int)data.Length;
										int num4;
										for (;;)
										{
											num4 = Math.Min(num3, 64320);
											byte[] array2 = new byte[num4];
											int num5 = data.ReadIfPossible((long)num2, array2, 0, array2.Length);
											if (array2.Length != num5)
											{
												break;
											}
											this.UpdateStreamTVP<object>(new long?(sphostBlob2.BSN), array2, new int?(num2), new long?((long)num5), null, null, null, null, obj);
											num2 += num5;
											num3 -= num5;
											if (num5 <= 0 || num3 <= 0)
											{
												goto IL_04C3;
											}
										}
										ULS.SendTraceTag(6350279U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Stream read to the end unexpectedly. Stream length:[{0}]; totalOffset:[{1}]; expectedResultBufferSize:[{2}]", new object[]
										{
											sphostBlob2.Data.Length,
											num2,
											num4
										});
										throw new EndOfStreamException();
										IL_04C3:
										ResourceMonitor.AddSqlBlobWrites(1UL);
									}
								}
							}
							if (blobIdsToRemoveFromFile != null)
							{
								foreach (long num6 in blobIdsToRemoveFromFile)
								{
									tvpBSNMetadata3.Add(new Guid?(Guid.Empty), new byte?(0), new long?(0L), new long?(num6), new byte?(0), new int?(0));
								}
							}
							for (int i = 0; i < bsnsToAddToFile.Count; i++)
							{
								tvpBSNMetadata2.Add(new Guid?(Guid.Empty), new byte?(0), new long?(bsnsToAddToFile[i]), new long?(blobIdsToAddToFile[i]), new byte?(0), new int?(0));
							}
							bool bindRequestGuid = this.SqlSession.BindRequestGuid;
							try
							{
								this.SqlSession.BindRequestGuid = !flag;
								this.SqlSession.ExecuteNonQuery(putStreamsCommand);
							}
							finally
							{
								this.SqlSession.BindRequestGuid = bindRequestGuid;
							}
							if (putStreamsCommand.ReturnValue != 0)
							{
								ULS.SendTraceTag(24926296U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "NonZeroPutStreamsCmdReturnValue : {0}", new object[] { putStreamsCommand.ReturnValue });
								throw SPException.FromWin32(putStreamsCommand.ReturnValue);
							}
						}
					}
					catch (SqlException ex)
					{
						throw SPFileStreamStore.GetSPExceptionFromSqlException(this.SqlSession, ex);
					}
					this.UpdateProperties(this.CurrentStoreBSN + bsnBump);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(4573333U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex2.ToString() });
					ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
					throw;
				}
				ULS.PerfmonIncrement(PCID.PutBlobsSuccess, 1L);
			}
		}

		// Token: 0x040085E9 RID: 34281
		internal const long BSN_UNASSIGNED = 11L;

		// Token: 0x040085EA RID: 34282
		internal const long STREAMID_UNASSIGNED = 10L;

		// Token: 0x040085EB RID: 34283
		internal const long V_NEXTBSN_INITIALVALUE = 100L;

		// Token: 0x040085EC RID: 34284
		internal const byte CONTENT_PARTITION = 0;

		// Token: 0x040085ED RID: 34285
		private bool m_initedFromNativeCode;

		// Token: 0x040085EE RID: 34286
		private ISPFileStreamStoreDataSource m_dataSource;

		// Token: 0x040085EF RID: 34287
		internal static readonly Guid GetBlobsAfterBSNKillSwitch = new Guid("{81187821-757F-4EA1-9311-668FF033BA34}");
	}
}
