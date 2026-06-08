using System;
using System.Net;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200340B RID: 13323
	internal class SubscriptionRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1D4 RID: 127444 RVA: 0x00AB402D File Offset: 0x00AB222D
		protected override bool IsRequestValid()
		{
			if (!base.ContainsInvalidQueryString() && base.IsContentType("Application/Web3s+xml") && this.IsValidPayloadXml())
			{
				base.StatusCode = HttpStatusCode.OK;
				return true;
			}
			throw new ClientSyncBadRequestException(base.ErrorMessage);
		}

		// Token: 0x0601F1D5 RID: 127445 RVA: 0x00AB4064 File Offset: 0x00AB2264
		private bool IsValidPayloadXml()
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (!this.LoadPayloadXml(xmlDocument))
			{
				base.ErrorMessage = "Loading payload Xml failed.";
				return false;
			}
			base.SubscriptionCreateInfo = this.GetSubscriptionBody(xmlDocument);
			if (base.SubscriptionCreateInfo != null)
			{
				return true;
			}
			base.ErrorMessage = "Invalid SubscriptionCreate payload Xml.";
			return false;
		}

		// Token: 0x0601F1D6 RID: 127446 RVA: 0x00AB40B0 File Offset: 0x00AB22B0
		private bool LoadPayloadXml(XmlDocument payloadXmlDoc)
		{
			try
			{
				SyncUtils.LoadXmlDoc(payloadXmlDoc, base.RequestPayload);
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendExceptionTag(4777298U, ULSCat.msoulscat_WSS_SkySync, ex);
				return false;
			}
			catch (XmlException ex2)
			{
				ULS.SendExceptionTag(4777299U, ULSCat.msoulscat_WSS_SkySync, ex2);
				return false;
			}
			return true;
		}

		// Token: 0x0601F1D7 RID: 127447 RVA: 0x00AB4114 File Offset: 0x00AB2314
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
			this.GetSubscriptionProperties(syncSubscriptionCreationParameters, documentElement);
			return syncSubscriptionCreationParameters;
		}

		// Token: 0x0601F1D8 RID: 127448 RVA: 0x00AB4158 File Offset: 0x00AB2358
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
				SubscriptionDestinationType subscriptionDestinationType;
				Enum.TryParse<SubscriptionDestinationType>(elementValue3, true, out subscriptionDestinationType);
				subScriptionParams.DestinationType = subscriptionDestinationType;
				if (subscriptionDestinationType == SubscriptionDestinationType.WebPush)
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
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableSubscriptionIdInput))
			{
				string elementValue5 = SyncUtils.GetElementValue(Node, "SubscriptionId");
				subScriptionParams.SubscriptionId = elementValue5;
			}
			return true;
		}
	}
}
