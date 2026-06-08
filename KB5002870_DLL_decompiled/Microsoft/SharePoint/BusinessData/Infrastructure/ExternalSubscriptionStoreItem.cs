using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ExternalSubscriptionStoreItem : ISubscriptionProperties, ICloneable
{
	private ExternalSubscriptionStore subscriptions;

	internal Guid Id { get; private set; }

	internal ExternalSubscriptionStore Subscriptions => subscriptions;

	internal NotificationCallback Callback { get; private set; }

	public string ExternalSubscriptionId { get; private set; }

	public EntityEventType EventType { get; private set; }

	public string EntityName { get; private set; }

	public string EntityNamespace { get; private set; }

	public string LobSystemInstanceName { get; private set; }

	public string CallbackDeliveryAddress
	{
		get
		{
			if (Callback == null || Callback.NotificationEndpoint == null)
			{
				return null;
			}
			return Callback.NotificationEndpoint;
		}
	}

	public string ForwarderType
	{
		get
		{
			if (Callback == null)
			{
				return null;
			}
			return Callback.NotificationForwarderType;
		}
	}

	public string NotificationContext
	{
		get
		{
			if (Callback == null)
			{
				return null;
			}
			return Callback.NotificationContext;
		}
	}

	internal bool IsDirty { get; private set; }

	private SPListItem Item { get; set; }

	internal ExternalSubscriptionStoreItem(ExternalSubscriptionStore collection, string lobSubscriptionId, string entityName, string entityNamespace, string lobSystemInstanceName, EntityEventType eventType, NotificationCallback callback)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Id = Guid.Empty;
		ExternalSubscriptionId = lobSubscriptionId;
		subscriptions = collection;
		EntityName = entityName;
		EntityNamespace = entityNamespace;
		LobSystemInstanceName = lobSystemInstanceName;
		EventType = eventType;
		Callback = callback;
	}

	internal ExternalSubscriptionStoreItem(ExternalSubscriptionStore collection, SPListItem item)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		subscriptions = collection;
		Id = new Guid(item.Title);
		Item = item;
		ExternalSubscriptionId = (string)item[ExternalSubscriptionStoreConstants.LobSubscriptionFldId];
		EntityName = (string)item[ExternalSubscriptionStoreConstants.EntityNameFldId];
		EntityNamespace = (string)item[ExternalSubscriptionStoreConstants.EntityNamespaceFldId];
		LobSystemInstanceName = (string)item[ExternalSubscriptionStoreConstants.LsiNameFldId];
		EventType = (EntityEventType)item[ExternalSubscriptionStoreConstants.EntityEventTypeFldId];
		string text = (string)item[ExternalSubscriptionStoreConstants.CallbackUrlFldId];
		if (!string.IsNullOrEmpty(text))
		{
			Callback = new NotificationCallback(text);
			Callback.NotificationForwarderType = (string)item[ExternalSubscriptionStoreConstants.ForwarderTypeFldId];
			Callback.NotificationContext = (string)item[ExternalSubscriptionStoreConstants.NotificationContextFldId];
		}
	}

	public object Clone()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return new ExternalSubscriptionStoreItem(subscriptions, ExternalSubscriptionId, EntityName, EntityNamespace, LobSystemInstanceName, EventType, Callback);
	}

	internal void Update()
	{
		if (IsDirty)
		{
			ULS.SendTraceTag(1454495u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Updating dirty object.");
			throw new InvalidOperationException("Object is dirty");
		}
		Item.Update();
		IsDirty = true;
	}

	internal void Delete()
	{
		if (IsDirty)
		{
			ULS.SendTraceTag(1454496u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Deleting dirty object.");
			throw new InvalidOperationException("Object is dirty");
		}
		Item.Delete();
		IsDirty = true;
	}
}
