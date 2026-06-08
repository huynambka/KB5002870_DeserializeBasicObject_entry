using System;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003420 RID: 13344
	internal class SubscriptionGetResponseBuilder : SyncResponseBuilderBase<SyncSubscriptionResult>
	{
		// Token: 0x0601F23B RID: 127547 RVA: 0x00AB6164 File Offset: 0x00AB4364
		protected override HttpStatusCode GetHttpStatusCode(SyncSubscriptionResult responseData)
		{
			if (!string.IsNullOrEmpty(responseData.SubscriptionId))
			{
				return HttpStatusCode.OK;
			}
			return HttpStatusCode.BadRequest;
		}

		// Token: 0x0601F23C RID: 127548 RVA: 0x00AB617E File Offset: 0x00AB437E
		protected override string GetContentType()
		{
			return "Application/Web3s+xml";
		}

		// Token: 0x0601F23D RID: 127549 RVA: 0x00AB6188 File Offset: 0x00AB4388
		protected override Stream GetResponseContentStream(SyncSubscriptionResult responseData)
		{
			Stream stream = null;
			if (responseData != null)
			{
				IXmlBuilder<SyncSubscriptionResult> xmlBuilder = new SubscriptionXmlBuilder(SubscriptionOperationType.Query);
				stream = xmlBuilder.BuildXmlStream(responseData);
			}
			return stream;
		}
	}
}
