using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x0200243F RID: 9279
	internal class SPWebhookItemEventReceiver : SPItemEventReceiver
	{
		// Token: 0x06016D4C RID: 93516 RVA: 0x008B7048 File Offset: 0x008B5248
		public override void ItemAttachmentAdded(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemAttachmentAdded");
		}

		// Token: 0x06016D4D RID: 93517 RVA: 0x008B7056 File Offset: 0x008B5256
		public override void ItemAttachmentDeleted(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemAttachmentDeleted");
		}

		// Token: 0x06016D4E RID: 93518 RVA: 0x008B7064 File Offset: 0x008B5264
		public override void ItemCheckedIn(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemCheckedIn");
		}

		// Token: 0x06016D4F RID: 93519 RVA: 0x008B7072 File Offset: 0x008B5272
		public override void ItemCheckedOut(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemCheckedOut");
		}

		// Token: 0x06016D50 RID: 93520 RVA: 0x008B7080 File Offset: 0x008B5280
		public override void ItemDeleted(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemDeleted");
		}

		// Token: 0x06016D51 RID: 93521 RVA: 0x008B708E File Offset: 0x008B528E
		public override void ItemUpdated(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemUpdated");
		}

		// Token: 0x06016D52 RID: 93522 RVA: 0x008B709C File Offset: 0x008B529C
		public override void ItemFileMoved(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemFileMoved");
		}

		// Token: 0x06016D53 RID: 93523 RVA: 0x008B70AA File Offset: 0x008B52AA
		public override void ItemUncheckedOut(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemUncheckedOut");
		}

		// Token: 0x06016D54 RID: 93524 RVA: 0x008B70B8 File Offset: 0x008B52B8
		public override void ItemVersionDeleted(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemVersionDeleted");
		}

		// Token: 0x06016D55 RID: 93525 RVA: 0x008B70C6 File Offset: 0x008B52C6
		public override void ItemFileConverted(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemFileConverted");
		}

		// Token: 0x06016D56 RID: 93526 RVA: 0x008B70D4 File Offset: 0x008B52D4
		public override void ItemAdded(SPItemEventProperties properties)
		{
			this.AddWorkItem(properties, "ItemAddedEventName");
		}

		// Token: 0x06016D57 RID: 93527 RVA: 0x008B70E4 File Offset: 0x008B52E4
		protected virtual void EnqueueWorkItem(SPSite targetSite, string eventType, SPItemEventProperties properties, SPWebhookProperties webhookProperties, SPWebhookWorkItemProperties workItemProperties, SPReliabilityMonitor monitor)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string text = SPWebhookProcessingJobDefinition.SerializeWebhookWorkItemProperties(javaScriptSerializer, workItemProperties);
			if (!string.IsNullOrEmpty(text))
			{
				Guid id = properties.Web.ID;
				Guid siteId = properties.SiteId;
				int listItemId = properties.ListItemId;
				Guid listItemUniqueId = properties.ListItemUniqueId;
				int currentUserId = properties.CurrentUserId;
				SPUserEngagement.WriteLog("WebhooksEnsureWorkItem", new Dictionary<string, object>
				{
					{ "SubId", workItemProperties.SubscriptionId },
					{ "ListItemUniqueId", listItemUniqueId },
					{ "ListId", properties.ListId },
					{ "WebId", id },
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
					SPWebhookItemEventReceiver.EnsureWorkItem(targetSite, id, siteId, listItemId, listItemUniqueId, currentUserId, workItemProperties.SubscriptionId, text);
					monitor.Success(null);
					return;
				}
				catch (SPException ex)
				{
					ULS.SendExceptionTag(18163141U, ULSCat.msoulscat_WSS_General, ex, "Caught exception adding the work item, so work item could not be queued.", new object[0]);
					ULS.SendTraceTag(18163142U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "webId: {0}; siteId: {1}; listItemUniqueId: {2}; currentUserId: {3}; serializedWorkItemProperties: {4}", new object[] { id, siteId, listItemUniqueId, currentUserId, text });
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409229U), ex, null);
					return;
				}
			}
			string text2 = "Event properties could not be serialized so item could not be queued.";
			ULS.SendTraceTag(18163143U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409230U), text2, null);
		}

		// Token: 0x06016D58 RID: 93528 RVA: 0x008B72D0 File Offset: 0x008B54D0
		private void AddWorkItem(SPItemEventProperties properties, string eventType)
		{
			using (new SPMonitoredScope("SPWebhookItemEventReceiver.AddWorkItem", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(3)
			}))
			{
				SPSite spsite = null;
				if (properties != null)
				{
					try
					{
						spsite = properties.Site;
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(18163138U, ULSCat.msoulscat_WSS_General, ex, "Caught exception getting the site collection from the work item properties.", new object[0]);
					}
				}
				if (spsite != null)
				{
					string callbackUrl = SPWebhookItemEventReceiver.GetCallbackUrl(properties);
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookItemEventReceiver_AddWorkItem", TaggingUtilities.ReserveTag(18409226U), TaggingUtilities.ReserveTag(18409227U), TaggingUtilities.ReserveTag(18409228U), SPLogType.Diagnostic, new Dictionary<string, object> { { "CallbackUrl", callbackUrl } }))
					{
						Uri uri = null;
						try
						{
							uri = new Uri(callbackUrl);
						}
						catch (UriFormatException ex2)
						{
							ULS.SendExceptionTag(18163139U, ULSCat.msoulscat_WSS_General, ex2, "Caught exception creating the callback URL.", new object[0]);
						}
						if (uri != null)
						{
							ULS.SendTraceTag(17313824U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Queuing work item for event type {0}", new object[] { eventType });
							SPUserEngagement.WriteLog("WebhooksSP list event fired", null);
							if (properties.Web != null)
							{
								SPWebhookProperties spwebhookProperties = new SPWebhookProperties();
								if (spwebhookProperties.TryDeserializeFromString(properties.ReceiverData))
								{
									SPWebhookWorkItemProperties spwebhookWorkItemProperties = SPWebhookItemEventReceiver.PopulateWorkItemProperties(uri, spwebhookProperties, properties, spsite);
									this.EnqueueWorkItem(spsite, eventType, properties, spwebhookProperties, spwebhookWorkItemProperties, spreliabilityMonitor);
								}
								else
								{
									string text = "Subscription properties could not be deserialized so item could not be queued.";
									ULS.SendTraceTag(18986138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18986139U), text, null);
								}
							}
							else
							{
								string text2 = "Event properties not set so item could not be queued.";
								ULS.SendTraceTag(17313825U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409231U), text2, null);
							}
						}
						else
						{
							string text3 = "Callback URL is null, so item could not be queued.";
							ULS.SendTraceTag(18163144U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409232U), "Callback URL is null, so item could not be queued.", null);
						}
						goto IL_01F3;
					}
				}
				ULS.SendTraceTag(18163146U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "properties.Site is null, so item could not be queued");
				IL_01F3:;
			}
		}

		// Token: 0x06016D59 RID: 93529 RVA: 0x008B7544 File Offset: 0x008B5744
		private static void EnsureWorkItem(SPSite targetSite, Guid webId, Guid siteId, int listItemId, Guid listItemUniqueId, int currentUserId, Guid subscriptionId, string serializedWorkItemProperties)
		{
			Guid guid;
			bool flag = SPWorkItemCollection.DoesWorkItemWithPayloadExist(targetSite.ContentDatabase, siteId, subscriptionId, false, 1, Guid.Empty, serializedWorkItemProperties, out guid, new Guid[] { SPWebhookProcessingJobDefinition.SPWebhookWorkItemType });
			if (flag)
			{
				ULS.SendTraceTag(18989063U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Existing work item for subscription {0} found", new object[] { subscriptionId });
				return;
			}
			Guid guid2 = targetSite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPWebhookProcessingJobDefinition.SPWebhookWorkItemType, Guid.Empty, new Guid?(webId), subscriptionId, listItemId, true, new Guid?(listItemUniqueId), new Guid?(listItemUniqueId), currentUserId, null, serializedWorkItemProperties, new Guid?(Guid.Empty), false, true);
			ULS.SendTraceTag(18989064U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Work item queued; work item ID is {0}", new object[] { guid2 });
		}

		// Token: 0x06016D5A RID: 93530 RVA: 0x008B7624 File Offset: 0x008B5824
		internal static string GetCallbackUrl(SPItemEventProperties properties)
		{
			string text = null;
			string text2 = null;
			SPEventManager.ParseUrlAppIdentifier(properties.Url, out text, out text2);
			return text;
		}

		// Token: 0x06016D5B RID: 93531 RVA: 0x008B7648 File Offset: 0x008B5848
		internal static SPWebhookWorkItemProperties PopulateWorkItemProperties(Uri callbackUri, SPWebhookProperties webhookProperties, SPItemEventProperties properties, SPSite targetSite)
		{
			return new SPWebhookWorkItemProperties
			{
				CallbackUri = callbackUri,
				Context = webhookProperties.Context,
				ExpirationDateTime = webhookProperties.ExpirationDateTime,
				NumberOfRetries = 0,
				Resource = properties.ListId.ToString(),
				SiteUrl = targetSite.ServerRelativeUrl,
				TenantId = webhookProperties.TenantId,
				SubscriptionId = webhookProperties.Id
			};
		}

		// Token: 0x0400E949 RID: 59721
		internal const string ItemAddedEventName = "ItemAddedEventName";

		// Token: 0x0400E94A RID: 59722
		internal const string ItemFileConvertedEventName = "ItemFileConverted";

		// Token: 0x0400E94B RID: 59723
		internal const string ItemVersionDeletedEventName = "ItemVersionDeleted";

		// Token: 0x0400E94C RID: 59724
		internal const string ItemUncheckedOutEventName = "ItemUncheckedOut";

		// Token: 0x0400E94D RID: 59725
		internal const string ItemFileMovedEventName = "ItemFileMoved";

		// Token: 0x0400E94E RID: 59726
		internal const string ItemUpdatedEventName = "ItemUpdated";

		// Token: 0x0400E94F RID: 59727
		internal const string ItemDeletedEventName = "ItemDeleted";

		// Token: 0x0400E950 RID: 59728
		internal const string ItemCheckedOutEventName = "ItemCheckedOut";

		// Token: 0x0400E951 RID: 59729
		internal const string ItemCheckedInEventName = "ItemCheckedIn";

		// Token: 0x0400E952 RID: 59730
		internal const string ItemAttachmentDeletedEventName = "ItemAttachmentDeleted";

		// Token: 0x0400E953 RID: 59731
		internal const string ItemAttachmentAddedEventName = "ItemAttachmentAdded";
	}
}
