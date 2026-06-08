using Cobalt;

namespace Microsoft.SharePoint;

internal class SPCobaltFilePartitionPullCommitWrapper : CobaltFilePartitionPullCommit
{
	public IHostBlobStoreUpdateCallback Callback { get; set; }

	public SPCobaltFilePartitionPullCommitWrapper(bool deferredAccess, DisposalEscrow disposal)
		: base(deferredAccess, disposal)
	{
	}
}
