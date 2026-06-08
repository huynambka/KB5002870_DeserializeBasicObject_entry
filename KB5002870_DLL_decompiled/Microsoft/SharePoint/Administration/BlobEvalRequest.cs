using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class BlobEvalRequest
{
	public int BatchSize { get; private set; }

	public IEnumerable<Guid> IncludeSiteIds { get; private set; }

	public IEnumerable<Guid> ExcludeSiteIds { get; private set; }

	public DateTime Eval1DateUtc { get; private set; }

	public bool KeepSkippedBlobs { get; private set; }

	public BlobEvalRequest(int batchSize, IEnumerable<Guid> includeSiteIds, IEnumerable<Guid> excludeSiteIds, DateTime eval1DateUtc, bool keepSkippedBlobs)
	{
		BatchSize = batchSize;
		IncludeSiteIds = includeSiteIds;
		ExcludeSiteIds = excludeSiteIds;
		Eval1DateUtc = eval1DateUtc;
		KeepSkippedBlobs = keepSkippedBlobs;
	}
}
