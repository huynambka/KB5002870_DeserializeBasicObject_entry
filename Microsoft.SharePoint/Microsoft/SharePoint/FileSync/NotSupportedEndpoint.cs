using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033DD RID: 13277
	internal class NotSupportedEndpoint : Endpoint
	{
		// Token: 0x1700A007 RID: 40967
		// (get) Token: 0x0601F096 RID: 127126 RVA: 0x00AB01B6 File Offset: 0x00AAE3B6
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.NotSupported;
			}
		}

		// Token: 0x0601F097 RID: 127127 RVA: 0x00AB01B9 File Offset: 0x00AAE3B9
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			return new RequestProcessor(HttpStatusCode.NotFound);
		}
	}
}
