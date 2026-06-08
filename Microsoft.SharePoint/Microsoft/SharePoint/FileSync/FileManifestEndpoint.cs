using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E8 RID: 13288
	internal class FileManifestEndpoint : Endpoint
	{
		// Token: 0x1700A012 RID: 40978
		// (get) Token: 0x0601F0B9 RID: 127161 RVA: 0x00AB05B5 File Offset: 0x00AAE7B5
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.FileManifest;
			}
		}

		// Token: 0x0601F0BA RID: 127162 RVA: 0x00AB05BC File Offset: 0x00AAE7BC
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			HTTPVerbType httpMethod = requestContext.HttpMethod;
			ISyncRequestProcessor syncRequestProcessor;
			if (httpMethod == HTTPVerbType.GET)
			{
				syncRequestProcessor = new FileManifestRequestProcessor();
			}
			else
			{
				base.LogNotSupportedHttpMethod();
				NameValueCollection nameValueCollection = new NameValueCollection { { "Allow", "GET" } };
				syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
			}
			return syncRequestProcessor;
		}
	}
}
