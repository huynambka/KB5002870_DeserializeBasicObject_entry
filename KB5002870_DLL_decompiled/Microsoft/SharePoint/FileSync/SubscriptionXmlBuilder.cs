using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionXmlBuilder : XmlBuilderBase<SyncSubscriptionResult>
{
	private const string SubscriptionResponseXmlTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><NotificationSubscription><SubscriptionId></SubscriptionId><Url></Url><SecondsToExpiry></SecondsToExpiry><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime></NotificationSubscription>";

	private const string SubscriptionQueryResponseXmlTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><NotificationSubscription><SubscriptionId></SubscriptionId><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime></NotificationSubscription>";

	private const string ResourcePostXmlTemplate = "<SubscriptionId></SubscriptionId><Url></Url><SecondsToExpiry></SecondsToExpiry><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime>";

	private const string ResourceGetXmlTemplate = "<SubscriptionId></SubscriptionId><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime>";

	private XmlDocument XmlDoc { get; set; }

	private SubscriptionOperationType SubscriptionOperationType { get; set; }

	internal SubscriptionXmlBuilder(SubscriptionOperationType subscriptionOperationType)
	{
		SubscriptionOperationType = subscriptionOperationType;
		XmlDoc = new XmlDocument();
	}

	protected override XmlDocument BuildXml(SyncSubscriptionResult subscriptionResults)
	{
		if (SubscriptionOperationType == SubscriptionOperationType.Subscribe)
		{
			SyncUtils.LoadXmlDoc(XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><NotificationSubscription><SubscriptionId></SubscriptionId><Url></Url><SecondsToExpiry></SecondsToExpiry><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime></NotificationSubscription>");
		}
		else
		{
			if (SubscriptionOperationType != SubscriptionOperationType.Query)
			{
				ULS.SendTraceTag(4777305u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SubscriptionXmlBuilder.BuildXml: Invalid SubscriptionOperationType[{0}]", SubscriptionOperationType);
				throw new ClientSyncInternalServerErrorException("SubscriptionXmlBuilder: Invalid SubscriptionOperationType");
			}
			SyncUtils.LoadXmlDoc(XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><NotificationSubscription><SubscriptionId></SubscriptionId><Scenarios></Scenarios><DestinationType></DestinationType><SubmissionDateTime></SubmissionDateTime><ExpirationDateTime></ExpirationDateTime></NotificationSubscription>");
		}
		SyncUtils.SetElementValue(XmlDoc.DocumentElement, "SubscriptionId", subscriptionResults.SubscriptionId);
		SyncUtils.SetElementValue(XmlDoc.DocumentElement, "Scenarios", subscriptionResults.ScenarioType.ToString());
		SyncUtils.SetElementValue(XmlDoc.DocumentElement, "DestinationType", subscriptionResults.DestinationType.ToString());
		SyncUtils.SetElementValue(XmlDoc.DocumentElement, "SubmissionDateTime", subscriptionResults.Submitted.ToString());
		SyncUtils.SetElementValue(XmlDoc.DocumentElement, "ExpirationDateTime", subscriptionResults.Expires.ToString());
		if (SubscriptionOperationType == SubscriptionOperationType.Subscribe)
		{
			SyncUtils.SetElementValue(XmlDoc.DocumentElement, "Url", subscriptionResults.ChannelUri);
			SyncUtils.SetElementValue(XmlDoc.DocumentElement, "SecondsToExpiry", SyncUtils.ToString(subscriptionResults.SecondsToExpiry));
		}
		return XmlDoc;
	}
}
