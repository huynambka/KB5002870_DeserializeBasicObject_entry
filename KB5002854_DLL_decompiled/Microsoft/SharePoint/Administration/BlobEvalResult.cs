using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class BlobEvalResult
{
	public bool HasMoreBlobs { get; private set; }

	public int DeadBlobCount { get; private set; }

	public ulong DeadBlobSize { get; private set; }

	public IEnumerable<BlobRecord> DeadBlobs { get; private set; }

	public int SkippedBlobCount { get; private set; }

	public ulong SkippedBlobSize { get; private set; }

	public IEnumerable<BlobRecord> SkippedBlobs { get; private set; }

	public int ClearedBlobCount { get; private set; }

	public ulong ClearedBlobSize { get; private set; }

	public IEnumerable<BlobRecord> ClearedBlobs { get; private set; }

	public BlobEvalResult(bool hasMoreBlobs, int deadBlobCount, ulong deadBlobSize, IEnumerable<BlobRecord> deadBlobs, int skippedBlobCount, ulong skippedBlobSize, IEnumerable<BlobRecord> skippedBlobs, int clearedBlobCount, ulong clearedBlobSize, IEnumerable<BlobRecord> clearedBlobs)
	{
		HasMoreBlobs = hasMoreBlobs;
		DeadBlobCount = deadBlobCount;
		DeadBlobSize = deadBlobSize;
		DeadBlobs = deadBlobs;
		SkippedBlobCount = skippedBlobCount;
		SkippedBlobSize = skippedBlobSize;
		SkippedBlobs = skippedBlobs;
		ClearedBlobCount = clearedBlobCount;
		ClearedBlobSize = clearedBlobSize;
		ClearedBlobs = clearedBlobs;
	}
}
