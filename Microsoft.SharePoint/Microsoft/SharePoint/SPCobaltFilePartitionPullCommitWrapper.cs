using System;
using Cobalt;

namespace Microsoft.SharePoint
{
	// Token: 0x02001455 RID: 5205
	internal class SPCobaltFilePartitionPullCommitWrapper : CobaltFilePartitionPullCommit
	{
		// Token: 0x0600D1B8 RID: 53688 RVA: 0x00536401 File Offset: 0x00534601
		public SPCobaltFilePartitionPullCommitWrapper(bool deferredAccess, DisposalEscrow disposal)
			: base(deferredAccess, disposal)
		{
		}

		// Token: 0x17003FCF RID: 16335
		// (get) Token: 0x0600D1B9 RID: 53689 RVA: 0x0053640B File Offset: 0x0053460B
		// (set) Token: 0x0600D1BA RID: 53690 RVA: 0x00536413 File Offset: 0x00534613
		public IHostBlobStoreUpdateCallback Callback { get; set; }
	}
}
