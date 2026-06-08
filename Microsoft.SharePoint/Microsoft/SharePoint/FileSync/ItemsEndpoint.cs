using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E2 RID: 13282
	internal class ItemsEndpoint : Endpoint
	{
		// Token: 0x1700A00C RID: 40972
		// (get) Token: 0x0601F0A6 RID: 127142 RVA: 0x00AB02F1 File Offset: 0x00AAE4F1
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.Items;
			}
		}

		// Token: 0x0601F0A7 RID: 127143 RVA: 0x00AB02F4 File Offset: 0x00AAE4F4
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
						{ "Allow", "GET" },
						{ "Allow", "BITS_POST" }
					};
					syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
				}
				else
				{
					syncRequestProcessor = new BitsUploadRequestProcessor(false);
				}
			}
			else
			{
				syncRequestProcessor = this.GetRequestProcessor(requestContext);
			}
			return syncRequestProcessor;
		}

		// Token: 0x0601F0A8 RID: 127144 RVA: 0x00AB0360 File Offset: 0x00AAE560
		private ISyncRequestProcessor GetRequestProcessor(SyncRequestContext requestContext)
		{
			if (SyncUtils.ContainsHeaderValue(requestContext.Headers, HeaderType.Accept, "Application/Web3s+xml"))
			{
				bool flag = Endpoint.IsFoldersOnly(requestContext.QueryStrings);
				return new ItemsRequestProcessor(flag);
			}
			return new ResourceRequestProcessor();
		}
	}
}
