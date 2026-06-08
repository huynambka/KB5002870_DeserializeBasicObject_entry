using System;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200342F RID: 13359
	internal class SubscriptionXmlBuilder : XmlBuilderBase<SyncSubscriptionResult>
	{
		// Token: 0x1700A09C RID: 41116
		// (get) Token: 0x0601F2B3 RID: 127667 RVA: 0x00AB858C File Offset: 0x00AB678C
		// (set) Token: 0x0601F2B4 RID: 127668 RVA: 0x00AB8594 File Offset: 0x00AB6794
		private XmlDocument XmlDoc { get; set; }

		// Token: 0x1700A09D RID: 41117
		// (get) Token: 0x0601F2B5 RID: 127669 RVA: 0x00AB859D File Offset: 0x00AB679D
		// (set) Token: 0x0601F2B6 RID: 127670 RVA: 0x00AB85A5 File Offset: 0x00AB67A5
		private SubscriptionOperationType SubscriptionOperationType { get; set; }

		// Token: 0x0601F2B7 RID: 127671 RVA: 0x00AB85AE File Offset: 0x00AB67AE
		internal SubscriptionXmlBuilder(SubscriptionOperationType subscriptionOperationType)
		{
			this.SubscriptionOperationType = subscriptionOperationType;
			this.XmlDoc = new XmlDocument();
		}

		// Token: 0x0601F2B8 RID: 127672 RVA: 0x00AB85C8 File Offset: 0x00AB67C8
		protected override XmlDocument BuildXml(SyncSubscriptionResult subscriptionResults)
		{
			if (this.SubscriptionOperationType == SubscriptionOperationType.Subscribe)
			{
				SyncUtils.LoadXmlDoc(this.XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><NotificationSubscription><SubscriptionId></SubscriptionId><Url></Url><SecondsToExpiry></SecondsToExpiry><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime></NotificationSubscription>");
			}
			else
			{
				if (this.SubscriptionOperationType != SubscriptionOperationType.Query)
				{
					ULS.SendTraceTag(4777305U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SubscriptionXmlBuilder.BuildXml: Invalid SubscriptionOperationType[{0}]", new object[] { this.SubscriptionOperationType });
					throw new ClientSyncInternalServerErrorException("SubscriptionXmlBuilder: Invalid SubscriptionOperationType");
				}
				SyncUtils.LoadXmlDoc(this.XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><NotificationSubscription><SubscriptionId></SubscriptionId><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime></NotificationSubscription>");
			}
			SyncUtils.SetElementValue(this.XmlDoc.DocumentElement, "SubscriptionId", subscriptionResults.SubscriptionId, true);
			SyncUtils.SetElementValue(this.XmlDoc.DocumentElement, "Scenarios", subscriptionResults.ScenarioType.ToString(), true);
			SyncUtils.SetElementValue(this.XmlDoc.DocumentElement, "DestinationType", subscriptionResults.DestinationType.ToString(), true);
			SyncUtils.SetElementValue(this.XmlDoc.DocumentElement, "SubmissionDateTime", subscriptionResults.Submitted.ToString(), true);
			SyncUtils.SetElementValue(this.XmlDoc.DocumentElement, "ExpirationDateTime", subscriptionResults.Expires.ToString(), true);
			if (this.SubscriptionOperationType == SubscriptionOperationType.Subscribe)
			{
				SyncUtils.SetElementValue(this.XmlDoc.DocumentElement, "Url", subscriptionResults.ChannelUri, true);
				SyncUtils.SetElementValue(this.XmlDoc.DocumentElement, "SecondsToExpiry", SyncUtils.ToString(subscriptionResults.SecondsToExpiry, "D"), true);
			}
			return this.XmlDoc;
		}

		// Token: 0x04019A6E RID: 105070
		private const string SubscriptionResponseXmlTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><NotificationSubscription><SubscriptionId></SubscriptionId><Url></Url><SecondsToExpiry></SecondsToExpiry><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime></NotificationSubscription>";

		// Token: 0x04019A6F RID: 105071
		private const string SubscriptionQueryResponseXmlTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><NotificationSubscription><SubscriptionId></SubscriptionId><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime></NotificationSubscription>";

		// Token: 0x04019A70 RID: 105072
		private const string ResourcePostXmlTemplate = "<SubscriptionId></SubscriptionId><Url></Url><SecondsToExpiry></SecondsToExpiry><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime>";

		// Token: 0x04019A71 RID: 105073
		private const string ResourceGetXmlTemplate = "<SubscriptionId></SubscriptionId><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime>";
	}
}
