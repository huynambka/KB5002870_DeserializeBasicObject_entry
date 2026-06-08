using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal interface IDeadAbsBlobsDbHelper
{
	BlobEvalResult EvalDeadBlobs(BlobEvalRequest request);

	void ClearDeadBlobs(IEnumerable<BlobRecord> deadBlobs);

	void ProcessSkippedBlobs(IEnumerable<BlobRecord> skippedBlobs);

	void ProcessClearedBlobs(IEnumerable<BlobRecord> clearedBlobs);
}
