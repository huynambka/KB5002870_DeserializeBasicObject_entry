using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200341E RID: 13342
	internal class SubscriptionResponseBuilder : SyncResponseBuilderBase<SyncSubscriptionResult>
	{
		// Token: 0x0601F232 RID: 127538 RVA: 0x00AB6075 File Offset: 0x00AB4275
		protected override HttpStatusCode GetHttpStatusCode(SyncSubscriptionResult responseData)
		{
			if (!string.IsNullOrEmpty(responseData.SubscriptionId))
			{
				return HttpStatusCode.Created;
			}
			return HttpStatusCode.BadRequest;
		}

		// Token: 0x0601F233 RID: 127539 RVA: 0x00AB608F File Offset: 0x00AB428F
		protected override string GetContentType()
		{
			return "Application/Web3s+xml";
		}

		// Token: 0x0601F234 RID: 127540 RVA: 0x00AB6098 File Offset: 0x00AB4298
		protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, SyncSubscriptionResult responseData)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (statusCode == HttpStatusCode.Created)
			{
				if (string.IsNullOrWhiteSpace(responseData.ChannelUri))
				{
					ULS.SendTraceTag(4777304U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SubscriptionResponseBuilder.GetResponseHeaders: ChannelUri is null. SubscriptionId: {0}.", new object[] { responseData.SubscriptionId });
					throw new ClientSyncInternalServerErrorException("ChannelUri is null.");
				}
				nameValueCollection.Add("Content-Location", responseData.SubscriptionIdUri);
				nameValueCollection.Add("Location", responseData.SubscriptionIdUri);
			}
			return nameValueCollection;
		}

		// Token: 0x0601F235 RID: 127541 RVA: 0x00AB6118 File Offset: 0x00AB4318
		protected override Stream GetResponseContentStream(SyncSubscriptionResult responseData)
		{
			Stream stream = null;
			if (responseData != null)
			{
				IXmlBuilder<SyncSubscriptionResult> xmlBuilder = new SubscriptionXmlBuilder(SubscriptionOperationType.Subscribe);
				stream = xmlBuilder.BuildXmlStream(responseData);
			}
			return stream;
		}
	}
}
