using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033E6 RID: 13286
	internal class StatsEndpoint : Endpoint
	{
		// Token: 0x1700A010 RID: 40976
		// (get) Token: 0x0601F0B3 RID: 127155 RVA: 0x00AB04E5 File Offset: 0x00AAE6E5
		public override EndpointType EndpointType
		{
			get
			{
				return EndpointType.Stats;
			}
		}

		// Token: 0x0601F0B4 RID: 127156 RVA: 0x00AB04EC File Offset: 0x00AAE6EC
		protected override ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext)
		{
			HTTPVerbType httpMethod = requestContext.HttpMethod;
			ISyncRequestProcessor syncRequestProcessor;
			if (httpMethod == HTTPVerbType.POST)
			{
				syncRequestProcessor = new StatsRequestProcessor();
			}
			else
			{
				base.LogNotSupportedHttpMethod();
				NameValueCollection nameValueCollection = new NameValueCollection { { "Allow", "POST" } };
				syncRequestProcessor = base.GetNotAllowedRequestProcessor(nameValueCollection);
			}
			return syncRequestProcessor;
		}
	}
}
