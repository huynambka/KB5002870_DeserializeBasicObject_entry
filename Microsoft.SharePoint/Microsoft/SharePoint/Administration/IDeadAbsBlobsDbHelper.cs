using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000700 RID: 1792
	internal interface IDeadAbsBlobsDbHelper
	{
		// Token: 0x060045C0 RID: 17856
		BlobEvalResult EvalDeadBlobs(BlobEvalRequest request);

		// Token: 0x060045C1 RID: 17857
		void ClearDeadBlobs(IEnumerable<BlobRecord> deadBlobs);

		// Token: 0x060045C2 RID: 17858
		void ProcessSkippedBlobs(IEnumerable<BlobRecord> skippedBlobs);

		// Token: 0x060045C3 RID: 17859
		void ProcessClearedBlobs(IEnumerable<BlobRecord> clearedBlobs);
	}
}
