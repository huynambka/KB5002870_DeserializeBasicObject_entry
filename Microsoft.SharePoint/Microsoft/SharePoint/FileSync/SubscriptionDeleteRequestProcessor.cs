using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033FC RID: 13308
	internal class SubscriptionDeleteRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A051 RID: 41041
		// (get) Token: 0x0601F15D RID: 127325 RVA: 0x00AB2EE2 File Offset: 0x00AB10E2
		public override RequestType RequestType
		{
			get
			{
				return RequestType.SubscriptionDelete;
			}
		}

		// Token: 0x0601F15E RID: 127326 RVA: 0x00AB2EE8 File Offset: 0x00AB10E8
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<string> syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.NoContent);
			string uriParameter = SyncUtils.GetUriParameter(UriParameterType.SubscriptionId, base.RequestContext.UriParameters);
			bool flag = false;
			string text;
			if (base.RequestContext.Headers.TryGetValue(HeaderType.XEnableDeleteAllSubscriptions, out text) && string.Equals(text, "True", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			base.DataRetriever.DeleteSubscription(uriParameter, flag);
			return syncResponseBuilder.BuildResponse(null);
		}

		// Token: 0x0601F15F RID: 127327 RVA: 0x00AB2F4E File Offset: 0x00AB114E
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new SubscriptionDeleteRequestValidator();
		}
	}
}
