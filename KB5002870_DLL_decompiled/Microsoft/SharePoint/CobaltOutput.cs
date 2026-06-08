using System.Collections.Generic;
using AbsBlobStore;
using Cobalt;

namespace Microsoft.SharePoint;

internal class CobaltOutput
{
	public List<HostBlobStore.Blob> NewBlobs { get; private set; }

	public List<ulong> DeleteBlobs { get; private set; }

	public Dictionary<ulong, AbsBlobInfo> BlobsWrittenToAzure { get; set; }

	public IEnumerable<ulong> BlobsToMoveFromContentAlloc { get; private set; }

	public ulong BsnLast { get; private set; }

	public CobaltFilePartition.Schema FileSchema { get; private set; }

	public SPFileStreamSchema CellSchema { get; private set; }

	public HostBlobStoreSchema BlobStoreSchema { get; private set; }

	public bool DeleteAllExistingState { get; private set; }

	public bool FinalMrtMoveToContentAlloc { get; private set; }

	public CobaltOutput(CobaltFilePartition.Schema newFileSchema, SPFileStreamSchema newCellSchema, HostBlobStoreSchema newBlobStoreSchema, List<HostBlobStore.Blob> newBlobs, List<ulong> deleteBlobs, IEnumerable<ulong> moveBlobs, bool deleteAllExistingState, ulong bsnLast, bool finalMrtMoveToContentAlloc)
	{
		FileSchema = newFileSchema;
		CellSchema = newCellSchema;
		BlobStoreSchema = newBlobStoreSchema;
		NewBlobs = newBlobs;
		DeleteBlobs = deleteBlobs;
		DeleteAllExistingState = deleteAllExistingState;
		BsnLast = bsnLast;
		BlobsToMoveFromContentAlloc = moveBlobs;
		FinalMrtMoveToContentAlloc = finalMrtMoveToContentAlloc;
	}
}
