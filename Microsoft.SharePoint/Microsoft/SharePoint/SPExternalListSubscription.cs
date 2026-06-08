using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013BC RID: 5052
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPExternalListSubscription
	{
		// Token: 0x0600C9E9 RID: 51689 RVA: 0x0050C6C4 File Offset: 0x0050A8C4
		internal static Microsoft.BusinessData.Runtime.Subscription Subscribe(SPList externalList, Guid subscribingItemId, SPExternalListSubscriberType itemType, SPEventReceiverType eventType)
		{
			if (externalList == null)
			{
				ULS.SendTraceTag(1454477U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
				throw new ArgumentNullException("externalList");
			}
			if (!externalList.HasExternalDataSource)
			{
				ULS.SendTraceTag(1454478U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This is applicable only for External Lists");
				throw new ArgumentException("List is not an external list", "externalList");
			}
			Microsoft.BusinessData.Runtime.Subscription subscription;
			using (new SPMonitoredScope("ExternalList Subscribe"))
			{
				SPListDataSource dataSource = externalList.DataSource;
				Microsoft.BusinessData.Runtime.NotificationCallback notificationCallback = SPExternalListSubscription.CreateCallback(externalList, subscribingItemId, itemType);
				Microsoft.BusinessData.Runtime.EntityEventType entityEventType = SPExternalListSubscription.GetEntityEventType(eventType);
				IEntity entity = dataSource.Entity;
				EntityExtension entityExtension = new EntityExtension(entity);
				subscription = entityExtension.Subscribe(entityEventType, notificationCallback, dataSource.LobSystemInstance);
			}
			return subscription;
		}

		// Token: 0x0600C9EA RID: 51690 RVA: 0x0050C788 File Offset: 0x0050A988
		internal static void Unsubscribe(SPList externalList, Guid subscribingItemId, SPExternalListSubscriberType itemType)
		{
			if (externalList == null)
			{
				ULS.SendTraceTag(1454479U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
				throw new ArgumentNullException("externalList");
			}
			if (!externalList.HasExternalDataSource)
			{
				ULS.SendTraceTag(1454480U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This is applicable only for External Lists");
				throw new ArgumentException("List is not an external list", "externalList");
			}
			using (new SPMonitoredScope("ExternalList Unsubscribe"))
			{
				SPListDataSource dataSource = externalList.DataSource;
				ExternalSubscriptionStoreItem subscription = SPExternalListSubscription.GetSubscription(externalList, subscribingItemId, itemType);
				if (subscription == null)
				{
					ULS.SendTraceTag(832970U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "No subscription found for list={0} SubscribingItemId={1} SubscribingItemType={2}", new object[] { externalList.ID, subscribingItemId, itemType }));
				}
				else
				{
					SubscriptionExtended businessSubscription = SubscriptionExtended.GetBusinessSubscription(subscription);
					IEntity entity = externalList.DataSource.Entity;
					EntityExtension entityExtension = new EntityExtension(entity);
					entityExtension.Unsubscribe(businessSubscription.GetSubscription(), dataSource.LobSystemInstance);
				}
			}
		}

		// Token: 0x0600C9EB RID: 51691 RVA: 0x0050C8A0 File Offset: 0x0050AAA0
		internal static ExternalSubscriptionStoreItem GetSubscription(SPList externalList, Guid subscribingItemId, SPExternalListSubscriberType itemType)
		{
			if (externalList == null)
			{
				ULS.SendTraceTag(1454481U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
				throw new ArgumentNullException("externalList");
			}
			if (!externalList.HasExternalDataSource)
			{
				ULS.SendTraceTag(1454482U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This is applicable only for External Lists");
				throw new ArgumentException("This is applicable only for External Lists", "externalList");
			}
			ExternalSubscriptionStoreItem subscription;
			using (new SPMonitoredScope("ExternalList GetSubscription"))
			{
				Microsoft.BusinessData.Runtime.NotificationCallback notificationCallback = SPExternalListSubscription.CreateCallback(externalList, subscribingItemId, itemType);
				subscription = SPExternalListSubscription.GetSubscription(externalList.ParentWeb, notificationCallback);
			}
			return subscription;
		}

		// Token: 0x0600C9EC RID: 51692 RVA: 0x0050C940 File Offset: 0x0050AB40
		internal static Microsoft.BusinessData.Runtime.NotificationCallback CreateCallback(SPList externalList, Guid subscribingItemId, SPExternalListSubscriberType itemType)
		{
			if (externalList == null)
			{
				ULS.SendTraceTag(1454483U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
				throw new ArgumentNullException("externalList");
			}
			if (!externalList.HasExternalDataSource)
			{
				ULS.SendTraceTag(1454484U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This is applicable only for External Lists");
				throw new ArgumentException("This is applicable only for External Lists", "externalList");
			}
			SPWeb parentWeb = externalList.ParentWeb;
			Uri uri = new Uri(parentWeb.Url + "?" + SPExternalListSubscription.GetHash(externalList.ID, subscribingItemId, itemType));
			Microsoft.BusinessData.Runtime.NotificationCallback notificationCallback = new Microsoft.BusinessData.Runtime.NotificationCallback(uri.ToString());
			SPExternalListNotificationContext spexternalListNotificationContext = new SPExternalListNotificationContext(externalList, subscribingItemId, itemType);
			notificationCallback.NotificationContext = spexternalListNotificationContext.GetEncodedMetadata();
			notificationCallback.NotificationForwarderType = SPExternalListSubscription.ForwarderType;
			return notificationCallback;
		}

		// Token: 0x0600C9ED RID: 51693 RVA: 0x0050C9F8 File Offset: 0x0050ABF8
		internal static bool IsExternalEventsEnabled(SPList externalList)
		{
			if (externalList == null)
			{
				ULS.SendTraceTag(1454485U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
				throw new ArgumentNullException("externalList");
			}
			if (externalList == null || !externalList.HasExternalDataSource)
			{
				ULS.SendTraceTag(1454486U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This API is only for External Lists");
				throw new ArgumentException("This API is only for External Lists", "externalList");
			}
			bool supportEvents = externalList.DataSource.SupportEvents;
			return supportEvents && externalList.ParentWeb.ExternalSubscriptions.IsExternalSubscriptionFeatureEnabled();
		}

		// Token: 0x0600C9EE RID: 51694 RVA: 0x0050CA80 File Offset: 0x0050AC80
		internal static SPEventReceiverType GetEventReceiverType(SPEventType alertEventType)
		{
			SPEventReceiverType speventReceiverType = SPEventReceiverType.InvalidReceiver;
			switch (alertEventType)
			{
			case SPEventType.Add:
				speventReceiverType = SPEventReceiverType.ItemAdded;
				break;
			case SPEventType.Modify:
				speventReceiverType = SPEventReceiverType.ItemUpdated;
				break;
			case SPEventType.Delete:
				speventReceiverType = SPEventReceiverType.ItemDeleted;
				break;
			}
			return speventReceiverType;
		}

		// Token: 0x0600C9EF RID: 51695 RVA: 0x0050CAC4 File Offset: 0x0050ACC4
		internal static SPEventReceiverType GetEventReceiverType(Microsoft.BusinessData.Runtime.EntityEventType entityEventType)
		{
			SPEventReceiverType speventReceiverType = SPEventReceiverType.InvalidReceiver;
			switch (entityEventType)
			{
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemAdded:
				speventReceiverType = SPEventReceiverType.ItemAdded;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemUpdated:
				speventReceiverType = SPEventReceiverType.ItemUpdated;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemDeleted:
				speventReceiverType = SPEventReceiverType.ItemDeleted;
				break;
			}
			return speventReceiverType;
		}

		// Token: 0x0600C9F0 RID: 51696 RVA: 0x0050CB04 File Offset: 0x0050AD04
		internal static SPEventReceiverType GetEntityEventReceiverType(Microsoft.BusinessData.Runtime.EntityEventType entityEventType)
		{
			SPEventReceiverType speventReceiverType = SPEventReceiverType.InvalidReceiver;
			switch (entityEventType)
			{
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemAdded:
				speventReceiverType = SPEventReceiverType.EntityInstanceAdded;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemUpdated:
				speventReceiverType = SPEventReceiverType.EntityInstanceUpdated;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemDeleted:
				speventReceiverType = SPEventReceiverType.EntityInstanceDeleted;
				break;
			}
			return speventReceiverType;
		}

		// Token: 0x0600C9F1 RID: 51697 RVA: 0x0050CB44 File Offset: 0x0050AD44
		internal static Microsoft.BusinessData.Runtime.EntityEventType GetEntityEventType(SPEventReceiverType eventReceiverType)
		{
			Microsoft.BusinessData.Runtime.EntityEventType entityEventType;
			switch (eventReceiverType)
			{
			case SPEventReceiverType.ItemAdded:
				entityEventType = Microsoft.BusinessData.Runtime.EntityEventType.ItemAdded;
				break;
			case SPEventReceiverType.ItemUpdated:
				entityEventType = Microsoft.BusinessData.Runtime.EntityEventType.ItemUpdated;
				break;
			case SPEventReceiverType.ItemDeleted:
				entityEventType = Microsoft.BusinessData.Runtime.EntityEventType.ItemDeleted;
				break;
			default:
				throw new ArgumentException(SPResource.GetString("ExternalListAlertsNotSupportedEventType", new object[0]));
			}
			return entityEventType;
		}

		// Token: 0x0600C9F2 RID: 51698 RVA: 0x0050CB90 File Offset: 0x0050AD90
		internal static bool IsEventTypeSupported(SPEventReceiverType eventType)
		{
			return eventType == SPEventReceiverType.ItemAdded || eventType == SPEventReceiverType.ItemUpdated || eventType == SPEventReceiverType.ItemDeleted;
		}

		// Token: 0x0600C9F3 RID: 51699 RVA: 0x0050CBAC File Offset: 0x0050ADAC
		private static string GetHash(Guid externalListId, Guid subscribingItemId, SPExternalListSubscriberType itemType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(externalListId);
			stringBuilder.Append(subscribingItemId.ToString());
			stringBuilder.Append(itemType.ToString());
			string text;
			using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(stringBuilder.ToString()), false))
			{
				text = SPUtility.ComputeStreamHash(memoryStream);
			}
			return text;
		}

		// Token: 0x0600C9F4 RID: 51700 RVA: 0x0050CC54 File Offset: 0x0050AE54
		private static ExternalSubscriptionStoreItem GetSubscription(SPWeb web, Microsoft.BusinessData.Runtime.NotificationCallback callback)
		{
			ExternalSubscriptionStoreItem[] matchingSubscriptions = null;
			SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				matchingSubscriptions = elevatedWeb.ExternalSubscriptions.GetSubscriptionsByCallback(callback);
			});
			if (matchingSubscriptions == null || matchingSubscriptions.Length != 1)
			{
				string text = "Number of subscription for the given callback information is not exactly one. Actual Count = " + ((matchingSubscriptions != null) ? matchingSubscriptions.Length : 0);
				ULS.SendTraceTag(1454487U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, text);
				throw new InvalidOperationException(text);
			}
			return matchingSubscriptions[0];
		}

		// Token: 0x04008247 RID: 33351
		internal static readonly string ForwarderType = "List";
	}
}
