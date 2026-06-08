using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033DE RID: 13278
	internal class SPFileSyncEndpoint : Endpoint
	{
		// Token: 0x1700A008 RID: 40968
		// (get) Token: 0x0601F099 RID: 127129 RVA: 0x00AB01CD File Offset: 0x00AAE3CD
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.SPFileSync;
			}
		}

		// Token: 0x0601F09A RID: 127130 RVA: 0x00AB01D0 File Offset: 0x00AAE3D0
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			return new SPFileSyncRequestProcessor();
		}

		// Token: 0x040199B1 RID: 104881
		private const string VerifyUriTemplatesValue = "UriTemplates";
	}
}
