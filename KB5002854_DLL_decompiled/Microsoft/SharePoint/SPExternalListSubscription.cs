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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPExternalListSubscription
{
	internal static readonly string ForwarderType = "List";

	internal static Subscription Subscribe(SPList externalList, Guid subscribingItemId, SPExternalListSubscriberType itemType, SPEventReceiverType eventType)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (externalList == null)
		{
			ULS.SendTraceTag(1454477u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
			throw new ArgumentNullException("externalList");
		}
		if (!externalList.HasExternalDataSource)
		{
			ULS.SendTraceTag(1454478u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This is applicable only for External Lists");
			throw new ArgumentException("List is not an external list", "externalList");
		}
		using (new SPMonitoredScope("ExternalList Subscribe"))
		{
			SPListDataSource dataSource = externalList.DataSource;
			NotificationCallback val = CreateCallback(externalList, subscribingItemId, itemType);
			EntityEventType entityEventType = GetEntityEventType(eventType);
			IEntity entity = dataSource.Entity;
			EntityExtension val2 = new EntityExtension(entity);
			return val2.Subscribe(entityEventType, val, dataSource.LobSystemInstance);
		}
	}

	internal static void Unsubscribe(SPList externalList, Guid subscribingItemId, SPExternalListSubscriberType itemType)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		if (externalList == null)
		{
			ULS.SendTraceTag(1454479u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
			throw new ArgumentNullException("externalList");
		}
		if (!externalList.HasExternalDataSource)
		{
			ULS.SendTraceTag(1454480u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This is applicable only for External Lists");
			throw new ArgumentException("List is not an external list", "externalList");
		}
		using (new SPMonitoredScope("ExternalList Unsubscribe"))
		{
			SPListDataSource dataSource = externalList.DataSource;
			ExternalSubscriptionStoreItem subscription = GetSubscription(externalList, subscribingItemId, itemType);
			if (subscription == null)
			{
				ULS.SendTraceTag(832970u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "No subscription found for list={0} SubscribingItemId={1} SubscribingItemType={2}", new object[3] { externalList.ID, subscribingItemId, itemType }));
			}
			else
			{
				SubscriptionExtended businessSubscription = SubscriptionExtended.GetBusinessSubscription(subscription);
				IEntity entity = externalList.DataSource.Entity;
				EntityExtension val = new EntityExtension(entity);
				val.Unsubscribe(businessSubscription.GetSubscription(), dataSource.LobSystemInstance);
			}
		}
	}

	internal static ExternalSubscriptionStoreItem GetSubscription(SPList externalList, Guid subscribingItemId, SPExternalListSubscriberType itemType)
	{
		if (externalList == null)
		{
			ULS.SendTraceTag(1454481u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
			throw new ArgumentNullException("externalList");
		}
		if (!externalList.HasExternalDataSource)
		{
			ULS.SendTraceTag(1454482u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This is applicable only for External Lists");
			throw new ArgumentException("This is applicable only for External Lists", "externalList");
		}
		using (new SPMonitoredScope("ExternalList GetSubscription"))
		{
			NotificationCallback callback = CreateCallback(externalList, subscribingItemId, itemType);
			return GetSubscription(externalList.ParentWeb, callback);
		}
	}

	internal static NotificationCallback CreateCallback(SPList externalList, Guid subscribingItemId, SPExternalListSubscriberType itemType)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		if (externalList == null)
		{
			ULS.SendTraceTag(1454483u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
			throw new ArgumentNullException("externalList");
		}
		if (!externalList.HasExternalDataSource)
		{
			ULS.SendTraceTag(1454484u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This is applicable only for External Lists");
			throw new ArgumentException("This is applicable only for External Lists", "externalList");
		}
		SPWeb parentWeb = externalList.ParentWeb;
		Uri uri = new Uri(parentWeb.Url + "?" + GetHash(externalList.ID, subscribingItemId, itemType));
		NotificationCallback val = new NotificationCallback(uri.ToString());
		SPExternalListNotificationContext sPExternalListNotificationContext = new SPExternalListNotificationContext(externalList, subscribingItemId, itemType);
		val.NotificationContext = sPExternalListNotificationContext.GetEncodedMetadata();
		val.NotificationForwarderType = ForwarderType;
		return val;
	}

	internal static bool IsExternalEventsEnabled(SPList externalList)
	{
		if (externalList == null)
		{
			ULS.SendTraceTag(1454485u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "externalList is null");
			throw new ArgumentNullException("externalList");
		}
		if (externalList == null || !externalList.HasExternalDataSource)
		{
			ULS.SendTraceTag(1454486u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "This API is only for External Lists");
			throw new ArgumentException("This API is only for External Lists", "externalList");
		}
		return externalList.DataSource.SupportEvents && externalList.ParentWeb.ExternalSubscriptions.IsExternalSubscriptionFeatureEnabled();
	}

	internal static SPEventReceiverType GetEventReceiverType(SPEventType alertEventType)
	{
		SPEventReceiverType result = SPEventReceiverType.InvalidReceiver;
		switch (alertEventType)
		{
		case SPEventType.Add:
			result = SPEventReceiverType.ItemAdded;
			break;
		case SPEventType.Modify:
			result = SPEventReceiverType.ItemUpdated;
			break;
		case SPEventType.Delete:
			result = SPEventReceiverType.ItemDeleted;
			break;
		}
		return result;
	}

	internal static SPEventReceiverType GetEventReceiverType(EntityEventType entityEventType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		SPEventReceiverType result = SPEventReceiverType.InvalidReceiver;
		switch (entityEventType - 1)
		{
		case 0:
			result = SPEventReceiverType.ItemAdded;
			break;
		case 1:
			result = SPEventReceiverType.ItemUpdated;
			break;
		case 2:
			result = SPEventReceiverType.ItemDeleted;
			break;
		}
		return result;
	}

	internal static SPEventReceiverType GetEntityEventReceiverType(EntityEventType entityEventType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		SPEventReceiverType result = SPEventReceiverType.InvalidReceiver;
		switch (entityEventType - 1)
		{
		case 0:
			result = SPEventReceiverType.EntityInstanceAdded;
			break;
		case 1:
			result = SPEventReceiverType.EntityInstanceUpdated;
			break;
		case 2:
			result = SPEventReceiverType.EntityInstanceDeleted;
			break;
		}
		return result;
	}

	internal static EntityEventType GetEntityEventType(SPEventReceiverType eventReceiverType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		return (EntityEventType)(eventReceiverType switch
		{
			SPEventReceiverType.ItemAdded => 1, 
			SPEventReceiverType.ItemUpdated => 2, 
			SPEventReceiverType.ItemDeleted => 3, 
			_ => throw new ArgumentException(SPResource.GetString("ExternalListAlertsNotSupportedEventType")), 
		});
	}

	internal static bool IsEventTypeSupported(SPEventReceiverType eventType)
	{
		if (eventType != SPEventReceiverType.ItemAdded && eventType != SPEventReceiverType.ItemUpdated)
		{
			return eventType == SPEventReceiverType.ItemDeleted;
		}
		return true;
	}

	private static string GetHash(Guid externalListId, Guid subscribingItemId, SPExternalListSubscriberType itemType)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(externalListId);
		stringBuilder.Append(subscribingItemId.ToString());
		stringBuilder.Append(itemType.ToString());
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(stringBuilder.ToString()), writable: false);
		return SPUtility.ComputeStreamHash(stream);
	}

	private static ExternalSubscriptionStoreItem GetSubscription(SPWeb web, NotificationCallback callback)
	{
		ExternalSubscriptionStoreItem[] matchingSubscriptions = null;
		SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			matchingSubscriptions = elevatedWeb.ExternalSubscriptions.GetSubscriptionsByCallback(callback);
		});
		if (matchingSubscriptions == null || matchingSubscriptions.Length != 1)
		{
			string text = "Number of subscription for the given callback information is not exactly one. Actual Count = " + ((matchingSubscriptions != null) ? matchingSubscriptions.Length : 0);
			ULS.SendTraceTag(1454487u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, text);
			throw new InvalidOperationException(text);
		}
		return matchingSubscriptions[0];
	}
}
