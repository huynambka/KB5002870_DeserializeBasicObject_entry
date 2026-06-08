using System;
using Cobalt;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001133 RID: 4403
	internal class SPLockAndCoauthoringRequestProcessor : LockAndCoauthoringRequestProcessor
	{
		// Token: 0x0600B0A8 RID: 45224 RVA: 0x00470CA4 File Offset: 0x0046EEA4
		public SPLockAndCoauthoringRequestProcessor(HostFile hostFile)
			: base(hostFile)
		{
		}

		// Token: 0x0600B0A9 RID: 45225 RVA: 0x00470CB0 File Offset: 0x0046EEB0
		public override bool HandlesRequest(Request request)
		{
			return (request.PartitionId == FilePartitionId.O14EditorsTable && (request is QueryChangesRequest || request is PutChangesRequest)) || (request.RequestCategory == RequestCategory.Coauth || request.RequestCategory == RequestCategory.CoauthExtensions || request.RequestCategory == RequestCategory.EditorsTable);
		}
	}
}
