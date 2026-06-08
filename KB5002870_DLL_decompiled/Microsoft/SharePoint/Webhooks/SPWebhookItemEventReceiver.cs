using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks;

internal class SPWebhookItemEventReceiver : SPItemEventReceiver
{
	internal const string ItemAddedEventName = "ItemAddedEventName";

	internal const string ItemFileConvertedEventName = "ItemFileConverted";

	internal const string ItemVersionDeletedEventName = "ItemVersionDeleted";

	internal const string ItemUncheckedOutEventName = "ItemUncheckedOut";

	internal const string ItemFileMovedEventName = "ItemFileMoved";

	internal const string ItemUpdatedEventName = "ItemUpdated";

	internal const string ItemDeletedEventName = "ItemDeleted";

	internal const string ItemCheckedOutEventName = "ItemCheckedOut";

	internal const string ItemCheckedInEventName = "ItemCheckedIn";

	internal const string ItemAttachmentDeletedEventName = "ItemAttachmentDeleted";

	internal const string ItemAttachmentAddedEventName = "ItemAttachmentAdded";

	public override void ItemAttachmentAdded(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemAttachmentAdded");
	}

	public override void ItemAttachmentDeleted(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemAttachmentDeleted");
	}

	public override void ItemCheckedIn(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemCheckedIn");
	}

	public override void ItemCheckedOut(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemCheckedOut");
	}

	public override void ItemDeleted(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemDeleted");
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemUpdated");
	}

	public override void ItemFileMoved(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemFileMoved");
	}

	public override void ItemUncheckedOut(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemUncheckedOut");
	}

	public override void ItemVersionDeleted(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemVersionDeleted");
	}

	public override void ItemFileConverted(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemFileConverted");
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		AddWorkItem(properties, "ItemAddedEventName");
	}

	protected virtual void EnqueueWorkItem(SPSite targetSite, string eventType, SPItemEventProperties properties, SPWebhookProperties webhookProperties, SPWebhookWorkItemProperties workItemProperties, SPReliabilityMonitor monitor)
	{
		JavaScriptSerializer serializer = new JavaScriptSerializer();
		string text = SPWebhookProcessingJobDefinition.SerializeWebhookWorkItemProperties(serializer, workItemProperties);
		if (!string.IsNullOrEmpty(text))
		{
			Guid iD = properties.Web.ID;
			Guid siteId = properties.SiteId;
			int listItemId = properties.ListItemId;
			Guid listItemUniqueId = properties.ListItemUniqueId;
			int currentUserId = properties.CurrentUserId;
			SPUserEngagement.WriteLog("WebhooksEnsureWorkItem", new Dictionary<string, object>
			{
				{ "SubId", workItemProperties.SubscriptionId },
				{ "ListItemUniqueId", listItemUniqueId },
				{ "ListId", properties.ListId },
				{ "WebId", iD },
				{ "SiteId", siteId },
				{ "TenantId", workItemProperties.TenantId },
				{
					"CallbackHost",
					workItemProperties.CallbackUri.Host
				},
				{ "EventType", eventType }
			});
			try
			{
				EnsureWorkItem(targetSite, iD, siteId, listItemId, listItemUniqueId, currentUserId, workItemProperties.SubscriptionId, text);
				monitor.Success();
				return;
			}
			catch (SPException ex)
			{
				ULS.SendExceptionTag(18163141u, ULSCat.msoulscat_WSS_General, ex, "Caught exception adding the work item, so work item could not be queued.");
				ULS.SendTraceTag(18163142u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "webId: {0}; siteId: {1}; listItemUniqueId: {2}; currentUserId: {3}; serializedWorkItemProperties: {4}", iD, siteId, listItemUniqueId, currentUserId, text);
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409229u), ex);
				return;
			}
		}
		string text2 = "Event properties could not be serialized so item could not be queued.";
		ULS.SendTraceTag(18163143u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
		monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409230u), text2);
	}

	private void AddWorkItem(SPItemEventProperties properties, string eventType)
	{
		using (new SPMonitoredScope("SPWebhookItemEventReceiver.AddWorkItem", TraceSeverity.High, new SPSqlQueryCounter(3)))
		{
			SPSite sPSite = null;
			if (properties != null)
			{
				try
				{
					sPSite = properties.Site;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18163138u, ULSCat.msoulscat_WSS_General, ex, "Caught exception getting the site collection from the work item properties.");
				}
			}
			if (sPSite != null)
			{
				string callbackUrl = GetCallbackUrl(properties);
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookItemEventReceiver_AddWorkItem", TaggingUtilities.ReserveTag(18409226u), TaggingUtilities.ReserveTag(18409227u), TaggingUtilities.ReserveTag(18409228u), SPLogType.Diagnostic, new Dictionary<string, object> { { "CallbackUrl", callbackUrl } });
				Uri uri = null;
				try
				{
					uri = new Uri(callbackUrl);
				}
				catch (UriFormatException ex2)
				{
					ULS.SendExceptionTag(18163139u, ULSCat.msoulscat_WSS_General, ex2, "Caught exception creating the callback URL.");
				}
				if (uri != null)
				{
					ULS.SendTraceTag(17313824u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Queuing work item for event type {0}", eventType);
					SPUserEngagement.WriteLog("WebhooksSP list event fired");
					if (properties.Web != null)
					{
						SPWebhookProperties sPWebhookProperties = new SPWebhookProperties();
						if (sPWebhookProperties.TryDeserializeFromString(properties.ReceiverData))
						{
							SPWebhookWorkItemProperties workItemProperties = PopulateWorkItemProperties(uri, sPWebhookProperties, properties, sPSite);
							EnqueueWorkItem(sPSite, eventType, properties, sPWebhookProperties, workItemProperties, sPReliabilityMonitor);
						}
						else
						{
							string text = "Subscription properties could not be deserialized so item could not be queued.";
							ULS.SendTraceTag(18986138u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18986139u), text);
						}
					}
					else
					{
						string text2 = "Event properties not set so item could not be queued.";
						ULS.SendTraceTag(17313825u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409231u), text2);
					}
				}
				else
				{
					string output = "Callback URL is null, so item could not be queued.";
					ULS.SendTraceTag(18163144u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409232u), "Callback URL is null, so item could not be queued.");
				}
				return;
			}
			ULS.SendTraceTag(18163146u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "properties.Site is null, so item could not be queued");
		}
	}

	private static void EnsureWorkItem(SPSite targetSite, Guid webId, Guid siteId, int listItemId, Guid listItemUniqueId, int currentUserId, Guid subscriptionId, string serializedWorkItemProperties)
	{
		if (SPWorkItemCollection.DoesWorkItemWithPayloadExist(targetSite.ContentDatabase, siteId, subscriptionId, false, 1, Guid.Empty, serializedWorkItemProperties, out var _, SPWebhookProcessingJobDefinition.SPWebhookWorkItemType))
		{
			ULS.SendTraceTag(18989063u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Existing work item for subscription {0} found", subscriptionId);
		}
		else
		{
			Guid guid = targetSite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPWebhookProcessingJobDefinition.SPWebhookWorkItemType, Guid.Empty, webId, subscriptionId, listItemId, fSetWebId: true, listItemUniqueId, listItemUniqueId, currentUserId, null, serializedWorkItemProperties, Guid.Empty, useExponentialRetryBackOff: false, noAdminCheck: true);
			ULS.SendTraceTag(18989064u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Work item queued; work item ID is {0}", guid);
		}
	}

	internal static string GetCallbackUrl(SPItemEventProperties properties)
	{
		string receiverUrl = null;
		string receiverAppIdentifier = null;
		SPEventManager.ParseUrlAppIdentifier(properties.Url, out receiverUrl, out receiverAppIdentifier);
		return receiverUrl;
	}

	internal static SPWebhookWorkItemProperties PopulateWorkItemProperties(Uri callbackUri, SPWebhookProperties webhookProperties, SPItemEventProperties properties, SPSite targetSite)
	{
		SPWebhookWorkItemProperties sPWebhookWorkItemProperties = new SPWebhookWorkItemProperties();
		sPWebhookWorkItemProperties.CallbackUri = callbackUri;
		sPWebhookWorkItemProperties.Context = webhookProperties.Context;
		sPWebhookWorkItemProperties.ExpirationDateTime = webhookProperties.ExpirationDateTime;
		sPWebhookWorkItemProperties.NumberOfRetries = 0;
		sPWebhookWorkItemProperties.Resource = properties.ListId.ToString();
		sPWebhookWorkItemProperties.SiteUrl = targetSite.ServerRelativeUrl;
		sPWebhookWorkItemProperties.TenantId = webhookProperties.TenantId;
		sPWebhookWorkItemProperties.SubscriptionId = webhookProperties.Id;
		return sPWebhookWorkItemProperties;
	}
}
