using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008DF RID: 2271
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFileStoreSettings : SPAutoSerializingObject
	{
		// Token: 0x17001A42 RID: 6722
		// (get) Token: 0x06005DD2 RID: 24018 RVA: 0x002CCA6F File Offset: 0x002CAC6F
		// (set) Token: 0x06005DD3 RID: 24019 RVA: 0x002CCA77 File Offset: 0x002CAC77
		public int UploadBufferLength
		{
			get
			{
				return this.m_uploadBufferLength;
			}
			set
			{
				this.m_uploadBufferLength = value;
			}
		}

		// Token: 0x17001A43 RID: 6723
		// (get) Token: 0x06005DD4 RID: 24020 RVA: 0x002CCA80 File Offset: 0x002CAC80
		// (set) Token: 0x06005DD5 RID: 24021 RVA: 0x002CCA88 File Offset: 0x002CAC88
		public int UploadBufferBlockSize
		{
			get
			{
				return this.m_uploadBufferBlockSize;
			}
			set
			{
				this.m_uploadBufferBlockSize = value;
			}
		}

		// Token: 0x17001A44 RID: 6724
		// (get) Token: 0x06005DD6 RID: 24022 RVA: 0x002CCA91 File Offset: 0x002CAC91
		// (set) Token: 0x06005DD7 RID: 24023 RVA: 0x002CCA99 File Offset: 0x002CAC99
		public int MemoryBudgetForTemporaryBufferAllocations
		{
			get
			{
				return this.m_memoryBudgetForTemporaryBufferAllocations;
			}
			set
			{
				this.m_memoryBudgetForTemporaryBufferAllocations = value;
			}
		}

		// Token: 0x17001A45 RID: 6725
		// (get) Token: 0x06005DD8 RID: 24024 RVA: 0x002CCAA2 File Offset: 0x002CACA2
		// (set) Token: 0x06005DD9 RID: 24025 RVA: 0x002CCAAA File Offset: 0x002CACAA
		public int AlwaysInMemoryThresholdForTemporaryBufferAllocations
		{
			get
			{
				return this.m_alwaysInMemoryThresholdForTemporaryBufferAllocations;
			}
			set
			{
				this.m_alwaysInMemoryThresholdForTemporaryBufferAllocations = value;
			}
		}

		// Token: 0x17001A46 RID: 6726
		// (get) Token: 0x06005DDA RID: 24026 RVA: 0x002CCAB3 File Offset: 0x002CACB3
		// (set) Token: 0x06005DDB RID: 24027 RVA: 0x002CCABB File Offset: 0x002CACBB
		public int SizeThresholdForTrackingTemporaryBufferAllocations
		{
			get
			{
				return this.m_thresholdForTrackingTemporaryBufferAllocations;
			}
			set
			{
				this.m_thresholdForTrackingTemporaryBufferAllocations = value;
			}
		}

		// Token: 0x17001A47 RID: 6727
		// (get) Token: 0x06005DDC RID: 24028 RVA: 0x002CCAC4 File Offset: 0x002CACC4
		// (set) Token: 0x06005DDD RID: 24029 RVA: 0x002CCACC File Offset: 0x002CACCC
		public int StreamPrefetchSize
		{
			get
			{
				return this.m_streamPrefetchSize;
			}
			set
			{
				this.m_streamPrefetchSize = value;
			}
		}

		// Token: 0x17001A48 RID: 6728
		// (get) Token: 0x06005DDE RID: 24030 RVA: 0x002CCAD5 File Offset: 0x002CACD5
		// (set) Token: 0x06005DDF RID: 24031 RVA: 0x002CCADD File Offset: 0x002CACDD
		public int AlternateStreamPrefetchSize
		{
			get
			{
				return this.m_alternateStreamPrefetchSize;
			}
			set
			{
				this.m_alternateStreamPrefetchSize = value;
			}
		}

		// Token: 0x17001A49 RID: 6729
		// (get) Token: 0x06005DE0 RID: 24032 RVA: 0x002CCAE6 File Offset: 0x002CACE6
		// (set) Token: 0x06005DE1 RID: 24033 RVA: 0x002CCAEE File Offset: 0x002CACEE
		public int MaxPerRequestParallelSqlBlobReads
		{
			get
			{
				return this.m_maxPerRequestParallelSqlBlobReads;
			}
			set
			{
				this.m_maxPerRequestParallelSqlBlobReads = value;
			}
		}

		// Token: 0x17001A4A RID: 6730
		// (get) Token: 0x06005DE2 RID: 24034 RVA: 0x002CCAF7 File Offset: 0x002CACF7
		// (set) Token: 0x06005DE3 RID: 24035 RVA: 0x002CCAFF File Offset: 0x002CACFF
		public int MaxPerRequestParallelRbsBlobReads
		{
			get
			{
				return this.m_maxPerRequestParallelRbsBlobReads;
			}
			set
			{
				this.m_maxPerRequestParallelRbsBlobReads = value;
			}
		}

		// Token: 0x17001A4B RID: 6731
		// (get) Token: 0x06005DE4 RID: 24036 RVA: 0x002CCB08 File Offset: 0x002CAD08
		// (set) Token: 0x06005DE5 RID: 24037 RVA: 0x002CCB10 File Offset: 0x002CAD10
		public int BlobIndexBranchingFactor
		{
			get
			{
				return this.m_blobIndexBranchingFactor;
			}
			set
			{
				this.m_blobIndexBranchingFactor = value;
			}
		}

		// Token: 0x17001A4C RID: 6732
		// (get) Token: 0x06005DE6 RID: 24038 RVA: 0x002CCB19 File Offset: 0x002CAD19
		// (set) Token: 0x06005DE7 RID: 24039 RVA: 0x002CCB21 File Offset: 0x002CAD21
		public int BlobIndexKeySize
		{
			get
			{
				return this.m_blobIndexKeySize;
			}
			set
			{
				this.m_blobIndexKeySize = value;
			}
		}

		// Token: 0x17001A4D RID: 6733
		// (get) Token: 0x06005DE8 RID: 24040 RVA: 0x002CCB2A File Offset: 0x002CAD2A
		// (set) Token: 0x06005DE9 RID: 24041 RVA: 0x002CCB32 File Offset: 0x002CAD32
		public int BlobIndexValueSize
		{
			get
			{
				return this.m_blobIndexValueSize;
			}
			set
			{
				this.m_blobIndexValueSize = value;
			}
		}

		// Token: 0x17001A4E RID: 6734
		// (get) Token: 0x06005DEA RID: 24042 RVA: 0x002CCB3B File Offset: 0x002CAD3B
		// (set) Token: 0x06005DEB RID: 24043 RVA: 0x002CCB43 File Offset: 0x002CAD43
		public int SqlIndexBlobTargetSize
		{
			get
			{
				return this.m_sqlIndexBlobTargetSize;
			}
			set
			{
				this.m_sqlIndexBlobTargetSize = value;
			}
		}

		// Token: 0x17001A4F RID: 6735
		// (get) Token: 0x06005DEC RID: 24044 RVA: 0x002CCB4C File Offset: 0x002CAD4C
		// (set) Token: 0x06005DED RID: 24045 RVA: 0x002CCB54 File Offset: 0x002CAD54
		public int AbsIndexBlobTargetSize
		{
			get
			{
				return this.m_absIndexBlobTargetSize;
			}
			set
			{
				this.m_absIndexBlobTargetSize = value;
			}
		}

		// Token: 0x17001A50 RID: 6736
		// (get) Token: 0x06005DEE RID: 24046 RVA: 0x002CCB5D File Offset: 0x002CAD5D
		// (set) Token: 0x06005DEF RID: 24047 RVA: 0x002CCB65 File Offset: 0x002CAD65
		public int PreviewStreamsFlushGenerationNumber
		{
			get
			{
				return this.m_previewFlushGenerationNumber;
			}
			set
			{
				this.m_previewFlushGenerationNumber = value;
			}
		}

		// Token: 0x040038A6 RID: 14502
		[Persisted]
		private int m_uploadBufferLength = 10;

		// Token: 0x040038A7 RID: 14503
		[Persisted]
		private int m_uploadBufferBlockSize = 12582912;

		// Token: 0x040038A8 RID: 14504
		[Persisted]
		private int m_memoryBudgetForTemporaryBufferAllocations = 16777216;

		// Token: 0x040038A9 RID: 14505
		[Persisted]
		private int m_alwaysInMemoryThresholdForTemporaryBufferAllocations = 1048576;

		// Token: 0x040038AA RID: 14506
		[Persisted]
		private int m_thresholdForTrackingTemporaryBufferAllocations = 12288;

		// Token: 0x040038AB RID: 14507
		[Persisted]
		private int m_streamPrefetchSize = 25165824;

		// Token: 0x040038AC RID: 14508
		[Persisted]
		private int m_maxPerRequestParallelSqlBlobReads = 10;

		// Token: 0x040038AD RID: 14509
		[Persisted]
		private int m_maxPerRequestParallelRbsBlobReads = 10;

		// Token: 0x040038AE RID: 14510
		[Persisted]
		private int m_alternateStreamPrefetchSize = 16777216;

		// Token: 0x040038AF RID: 14511
		[Persisted]
		private int m_blobIndexBranchingFactor = 800;

		// Token: 0x040038B0 RID: 14512
		[Persisted]
		private int m_blobIndexKeySize = 24;

		// Token: 0x040038B1 RID: 14513
		[Persisted]
		private int m_blobIndexValueSize = 82;

		// Token: 0x040038B2 RID: 14514
		[Persisted]
		private int m_sqlIndexBlobTargetSize = 65536;

		// Token: 0x040038B3 RID: 14515
		[Persisted]
		private int m_absIndexBlobTargetSize = 1048576;

		// Token: 0x040038B4 RID: 14516
		[Persisted]
		private int m_previewFlushGenerationNumber;
	}
}
