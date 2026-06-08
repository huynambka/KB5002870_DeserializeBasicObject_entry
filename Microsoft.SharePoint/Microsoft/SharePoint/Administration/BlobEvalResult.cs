using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000703 RID: 1795
	internal class BlobEvalResult
	{
		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x060045D4 RID: 17876 RVA: 0x0022B086 File Offset: 0x00229286
		// (set) Token: 0x060045D5 RID: 17877 RVA: 0x0022B08E File Offset: 0x0022928E
		public bool HasMoreBlobs { get; private set; }

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x060045D6 RID: 17878 RVA: 0x0022B097 File Offset: 0x00229297
		// (set) Token: 0x060045D7 RID: 17879 RVA: 0x0022B09F File Offset: 0x0022929F
		public int DeadBlobCount { get; private set; }

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x060045D8 RID: 17880 RVA: 0x0022B0A8 File Offset: 0x002292A8
		// (set) Token: 0x060045D9 RID: 17881 RVA: 0x0022B0B0 File Offset: 0x002292B0
		public ulong DeadBlobSize { get; private set; }

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x060045DA RID: 17882 RVA: 0x0022B0B9 File Offset: 0x002292B9
		// (set) Token: 0x060045DB RID: 17883 RVA: 0x0022B0C1 File Offset: 0x002292C1
		public IEnumerable<BlobRecord> DeadBlobs { get; private set; }

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x060045DC RID: 17884 RVA: 0x0022B0CA File Offset: 0x002292CA
		// (set) Token: 0x060045DD RID: 17885 RVA: 0x0022B0D2 File Offset: 0x002292D2
		public int SkippedBlobCount { get; private set; }

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x060045DE RID: 17886 RVA: 0x0022B0DB File Offset: 0x002292DB
		// (set) Token: 0x060045DF RID: 17887 RVA: 0x0022B0E3 File Offset: 0x002292E3
		public ulong SkippedBlobSize { get; private set; }

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x060045E0 RID: 17888 RVA: 0x0022B0EC File Offset: 0x002292EC
		// (set) Token: 0x060045E1 RID: 17889 RVA: 0x0022B0F4 File Offset: 0x002292F4
		public IEnumerable<BlobRecord> SkippedBlobs { get; private set; }

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x060045E2 RID: 17890 RVA: 0x0022B0FD File Offset: 0x002292FD
		// (set) Token: 0x060045E3 RID: 17891 RVA: 0x0022B105 File Offset: 0x00229305
		public int ClearedBlobCount { get; private set; }

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x060045E4 RID: 17892 RVA: 0x0022B10E File Offset: 0x0022930E
		// (set) Token: 0x060045E5 RID: 17893 RVA: 0x0022B116 File Offset: 0x00229316
		public ulong ClearedBlobSize { get; private set; }

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x060045E6 RID: 17894 RVA: 0x0022B11F File Offset: 0x0022931F
		// (set) Token: 0x060045E7 RID: 17895 RVA: 0x0022B127 File Offset: 0x00229327
		public IEnumerable<BlobRecord> ClearedBlobs { get; private set; }

		// Token: 0x060045E8 RID: 17896 RVA: 0x0022B130 File Offset: 0x00229330
		public BlobEvalResult(bool hasMoreBlobs, int deadBlobCount, ulong deadBlobSize, IEnumerable<BlobRecord> deadBlobs, int skippedBlobCount, ulong skippedBlobSize, IEnumerable<BlobRecord> skippedBlobs, int clearedBlobCount, ulong clearedBlobSize, IEnumerable<BlobRecord> clearedBlobs)
		{
			this.HasMoreBlobs = hasMoreBlobs;
			this.DeadBlobCount = deadBlobCount;
			this.DeadBlobSize = deadBlobSize;
			this.DeadBlobs = deadBlobs;
			this.SkippedBlobCount = skippedBlobCount;
			this.SkippedBlobSize = skippedBlobSize;
			this.SkippedBlobs = skippedBlobs;
			this.ClearedBlobCount = clearedBlobCount;
			this.ClearedBlobSize = clearedBlobSize;
			this.ClearedBlobs = clearedBlobs;
		}
	}
}
