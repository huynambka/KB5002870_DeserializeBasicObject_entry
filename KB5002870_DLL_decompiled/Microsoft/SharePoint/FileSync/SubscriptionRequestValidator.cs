using System;
using System.Net;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		if (!ContainsInvalidQueryString() && IsContentType("Application/Web3s+xml") && IsValidPayloadXml())
		{
			base.StatusCode = HttpStatusCode.OK;
			return true;
		}
		throw new ClientSyncBadRequestException(base.ErrorMessage);
	}

	private bool IsValidPayloadXml()
	{
		XmlDocument payloadXmlDoc = new XmlDocument();
		if (!LoadPayloadXml(payloadXmlDoc))
		{
			base.ErrorMessage = "Loading payload Xml failed.";
			return false;
		}
		base.SubscriptionCreateInfo = GetSubscriptionBody(payloadXmlDoc);
		if (base.SubscriptionCreateInfo != null)
		{
			return true;
		}
		base.ErrorMessage = "Invalid SubscriptionCreate payload Xml.";
		return false;
	}

	private bool LoadPayloadXml(XmlDocument payloadXmlDoc)
	{
		try
		{
			SyncUtils.LoadXmlDoc(payloadXmlDoc, base.RequestPayload);
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendExceptionTag(4777298u, ULSCat.msoulscat_WSS_SkySync, ex);
			return false;
		}
		catch (XmlException ex2)
		{
			ULS.SendExceptionTag(4777299u, ULSCat.msoulscat_WSS_SkySync, ex2);
			return false;
		}
		return true;
	}

	private SyncSubscriptionCreationParameters GetSubscriptionBody(XmlDocument payloadXmlDoc)
	{
		XmlNode documentElement = payloadXmlDoc.DocumentElement;
		if (!SyncUtils.HasChildElement(documentElement))
		{
			return null;
		}
		if (string.Compare(documentElement.Name, "NotificationSubscription", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return null;
		}
		SyncSubscriptionCreationParameters syncSubscriptionCreationParameters = new SyncSubscriptionCreationParameters();
		GetSubscriptionProperties(syncSubscriptionCreationParameters, documentElement);
		return syncSubscriptionCreationParameters;
	}

	private bool GetSubscriptionProperties(SyncSubscriptionCreationParameters subScriptionParams, XmlNode Node)
	{
		subScriptionParams.ChannelUri = SyncUtils.GetElementValue(Node, "Url");
		string elementValue = SyncUtils.GetElementValue(Node, "SecondsToExpiry");
		subScriptionParams.ExpirySecs = SyncUtils.ToInt32(elementValue);
		string elementValue2 = SyncUtils.GetElementValue(Node, "Scenarios");
		if (string.Compare(elementValue2, SubscriptionScenarioType.SkyDriveFileSync.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			subScriptionParams.ScenarioType = SubscriptionScenarioType.SkyDriveFileSync;
		}
		string elementValue3 = SyncUtils.GetElementValue(Node, "DestinationType");
		if (SPWnsConfigurationSettings.UseWebPushFramework)
		{
			Enum.TryParse<SubscriptionDestinationType>(elementValue3, ignoreCase: true, out var result);
			subScriptionParams.DestinationType = result;
			if (result == SubscriptionDestinationType.WebPush)
			{
				string elementValue4 = SyncUtils.GetElementValue(Node, "WebPushAppServerPublicKey");
				if (!string.IsNullOrEmpty(elementValue4))
				{
					subScriptionParams.WebPushAppServerPublicKey = WebPushAppServerPublicKeyUtility.FromChannelCreateFormat(elementValue4);
				}
			}
		}
		else if (string.Compare(elementValue3, SubscriptionDestinationType.WNS.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			subScriptionParams.DestinationType = SubscriptionDestinationType.WNS;
		}
		if (!SPFarm.CheckFlag((ServerDebugFlags)25050))
		{
			string elementValue5 = SyncUtils.GetElementValue(Node, "SubscriptionId");
			subScriptionParams.SubscriptionId = elementValue5;
		}
		return true;
	}
}
