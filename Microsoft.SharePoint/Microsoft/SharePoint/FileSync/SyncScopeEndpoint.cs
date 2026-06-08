using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033DF RID: 13279
	internal class SyncScopeEndpoint : Endpoint
	{
		// Token: 0x1700A009 RID: 40969
		// (get) Token: 0x0601F09C RID: 127132 RVA: 0x00AB01DF File Offset: 0x00AAE3DF
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.Sync;
			}
		}

		// Token: 0x0601F09D RID: 127133 RVA: 0x00AB01E2 File Offset: 0x00AAE3E2
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			return new SyncScopeRequestProcessor();
		}
	}
}
