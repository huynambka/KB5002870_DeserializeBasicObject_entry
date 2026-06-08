using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000702 RID: 1794
	internal class BlobEvalRequest
	{
		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x060045C9 RID: 17865 RVA: 0x0022B004 File Offset: 0x00229204
		// (set) Token: 0x060045CA RID: 17866 RVA: 0x0022B00C File Offset: 0x0022920C
		public int BatchSize { get; private set; }

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x060045CB RID: 17867 RVA: 0x0022B015 File Offset: 0x00229215
		// (set) Token: 0x060045CC RID: 17868 RVA: 0x0022B01D File Offset: 0x0022921D
		public IEnumerable<Guid> IncludeSiteIds { get; private set; }

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x060045CD RID: 17869 RVA: 0x0022B026 File Offset: 0x00229226
		// (set) Token: 0x060045CE RID: 17870 RVA: 0x0022B02E File Offset: 0x0022922E
		public IEnumerable<Guid> ExcludeSiteIds { get; private set; }

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x060045CF RID: 17871 RVA: 0x0022B037 File Offset: 0x00229237
		// (set) Token: 0x060045D0 RID: 17872 RVA: 0x0022B03F File Offset: 0x0022923F
		public DateTime Eval1DateUtc { get; private set; }

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x060045D1 RID: 17873 RVA: 0x0022B048 File Offset: 0x00229248
		// (set) Token: 0x060045D2 RID: 17874 RVA: 0x0022B050 File Offset: 0x00229250
		public bool KeepSkippedBlobs { get; private set; }

		// Token: 0x060045D3 RID: 17875 RVA: 0x0022B059 File Offset: 0x00229259
		public BlobEvalRequest(int batchSize, IEnumerable<Guid> includeSiteIds, IEnumerable<Guid> excludeSiteIds, DateTime eval1DateUtc, bool keepSkippedBlobs)
		{
			this.BatchSize = batchSize;
			this.IncludeSiteIds = includeSiteIds;
			this.ExcludeSiteIds = excludeSiteIds;
			this.Eval1DateUtc = eval1DateUtc;
			this.KeepSkippedBlobs = keepSkippedBlobs;
		}
	}
}
