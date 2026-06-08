using System;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E7 RID: 13287
	internal class ItemsResourceEndpoint : Endpoint
	{
		// Token: 0x1700A011 RID: 40977
		// (get) Token: 0x0601F0B6 RID: 127158 RVA: 0x00AB053D File Offset: 0x00AAE73D
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.ItemResource;
			}
		}

		// Token: 0x0601F0B7 RID: 127159 RVA: 0x00AB0540 File Offset: 0x00AAE740
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			HTTPVerbType httpMethod = requestContext.HttpMethod;
			ISyncRequestProcessor syncRequestProcessor;
			if (httpMethod != HTTPVerbType.GET)
			{
				if (httpMethod != HTTPVerbType.BITS_POST)
				{
					base.LogNotSupportedHttpMethod();
					NameValueCollection nameValueCollection = new NameValueCollection
					{
						{ "Allow", "POST" },
						{ "Allow", "BITS_POST" }
					};
					syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
				}
				else
				{
					syncRequestProcessor = new BitsUploadRequestProcessor(true);
				}
			}
			else
			{
				syncRequestProcessor = new RequestProcessor(HttpStatusCode.NotImplemented);
			}
			return syncRequestProcessor;
		}
	}
}
