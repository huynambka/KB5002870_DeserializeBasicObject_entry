using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F8 RID: 13304
	internal class ResourceRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A04C RID: 41036
		// (get) Token: 0x0601F148 RID: 127304 RVA: 0x00AB2998 File Offset: 0x00AB0B98
		public override RequestType RequestType
		{
			get
			{
				return RequestType.ItemResource;
			}
		}

		// Token: 0x0601F149 RID: 127305 RVA: 0x00AB299B File Offset: 0x00AB0B9B
		protected override SyncResponseContext ProcessSyncRequest()
		{
			throw new ClientSyncNotImplementedException();
		}

		// Token: 0x0601F14A RID: 127306 RVA: 0x00AB29A2 File Offset: 0x00AB0BA2
		protected override ISyncRequestValidator GetRequestValidator()
		{
			throw new ClientSyncNotImplementedException();
		}
	}
}
