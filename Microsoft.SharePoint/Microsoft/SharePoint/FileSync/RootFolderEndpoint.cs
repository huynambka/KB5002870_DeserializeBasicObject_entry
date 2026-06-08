using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E1 RID: 13281
	internal class RootFolderEndpoint : Endpoint
	{
		// Token: 0x1700A00B RID: 40971
		// (get) Token: 0x0601F0A2 RID: 127138 RVA: 0x00AB0245 File Offset: 0x00AAE445
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.RootFolder;
			}
		}

		// Token: 0x0601F0A3 RID: 127139 RVA: 0x00AB0248 File Offset: 0x00AAE448
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			ISyncRequestProcessor syncRequestProcessor;
			switch (requestContext.HttpMethod)
			{
			case HTTPVerbType.GET:
				syncRequestProcessor = this.GetRequestProcessor(requestContext.QueryStrings);
				break;
			case HTTPVerbType.POST:
				syncRequestProcessor = new CRUDRequestProcessor();
				break;
			default:
			{
				base.LogNotSupportedHttpMethod();
				NameValueCollection nameValueCollection = new NameValueCollection
				{
					{ "Allow", "GET" },
					{ "Allow", "POST" }
				};
				syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
				break;
			}
			}
			return syncRequestProcessor;
		}

		// Token: 0x0601F0A4 RID: 127140 RVA: 0x00AB02C0 File Offset: 0x00AAE4C0
		private ISyncRequestProcessor GetRequestProcessor(Dictionary<QueryStringType, string> queryStrings)
		{
			bool flag = Endpoint.IsFoldersOnly(queryStrings);
			ISyncRequestProcessor syncRequestProcessor = Endpoint.GetSyncEnumerationRequestProcessor(queryStrings, flag);
			if (syncRequestProcessor == null)
			{
				syncRequestProcessor = new RootFolderInfoRequestProcessor(flag);
			}
			return syncRequestProcessor;
		}
	}
}
