using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[ClientCallableType(ServerTypeId = "B5D4DFA9-E948-4068-A32B-012EEA5A1A61", ScriptClientNamespace = "SP.BusinessData.Infrastructure", ManagedClientNamespace = "Microsoft.BusinessData.Infrastructure")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ExternalSubscriptionStore
{
	private SPWeb web;

	private bool initializedSubscriptionList;

	internal SPWeb ParentWeb => web;

	private SPList ExternalSubscriptionList { get; set; }

	[ClientCallable]
	internal ExternalSubscriptionStore([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		this.web = web;
	}

	internal void PreCheckAddSubscription()
	{
		EnsureExternalSubscriptionList();
	}

	internal bool IsExternalSubscriptionFeatureEnabled()
	{
		return web.Features[ExternalSubscriptionStoreConstants.FeatureId] != null;
	}

	internal void AddSubscriptionToListen(string subscriptionId, string lobSubscriptionId, IEntity entity, ILobSystemInstance lsi, NotificationCallback callback, EntityEventType eventType)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected I4, but got Unknown
		EnsureExternalSubscriptionList();
		PreCheckAddSubscription();
		SPListItem sPListItem = ExternalSubscriptionList.AddItem();
		sPListItem[ExternalSubscriptionStoreConstants.SubscriptionFldId] = subscriptionId;
		sPListItem[ExternalSubscriptionStoreConstants.LobSubscriptionFldId] = lobSubscriptionId;
		sPListItem[ExternalSubscriptionStoreConstants.EntityNameFldId] = ((IMetadataStruct)entity).Name;
		sPListItem[ExternalSubscriptionStoreConstants.EntityNamespaceFldId] = ((IDataClass)entity).Namespace;
		sPListItem[ExternalSubscriptionStoreConstants.LsiNameFldId] = ((IMetadataStruct)lsi).Name;
		sPListItem[ExternalSubscriptionStoreConstants.EntityEventTypeFldId] = (int)eventType;
		sPListItem[ExternalSubscriptionStoreConstants.CallbackUrlFldId] = callback.NotificationEndpoint;
		sPListItem[ExternalSubscriptionStoreConstants.ForwarderTypeFldId] = callback.NotificationForwarderType;
		sPListItem[ExternalSubscriptionStoreConstants.NotificationContextFldId] = callback.NotificationContext;
		sPListItem.Update();
	}

	internal ExternalSubscriptionStoreItem GetSubscription(string subscriptionId)
	{
		if (string.IsNullOrEmpty(subscriptionId))
		{
			throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdNotFound);
		}
		EnsureExternalSubscriptionList();
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, ExternalSubscriptionStoreConstants.SubscriptionIdQuery, new object[1] { subscriptionId });
		sPQuery.RowLimit = 1u;
		SPListItemCollection items = ExternalSubscriptionList.GetItems(sPQuery);
		ExternalSubscriptionStoreItem result = null;
		if (items.Count >= 1)
		{
			if (items.Count > 1)
			{
				ULS.SendTraceTag(832978u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "More than one (Count={0}) subscriptions found for subscriptionId={1}. ListUrl={2}", items.Count, subscriptionId, ExternalSubscriptionList.DefaultViewUrl);
			}
			result = new ExternalSubscriptionStoreItem(this, items[0]);
		}
		return result;
	}

	internal ExternalSubscriptionStoreItem[] GetSubscriptionsByCallback(NotificationCallback callback)
	{
		EnsureExternalSubscriptionList();
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, ExternalSubscriptionStoreConstants.CallbackQuery, new object[2] { callback.NotificationForwarderType, callback.NotificationContext });
		sPQuery.RowLimit = 10u;
		SPListItemCollection items = ExternalSubscriptionList.GetItems(sPQuery);
		List<ExternalSubscriptionStoreItem> list = new List<ExternalSubscriptionStoreItem>();
		foreach (SPListItem item in items)
		{
			list.Add(new ExternalSubscriptionStoreItem(this, item));
		}
		return list.ToArray();
	}

	internal void BreakRoleInheritance()
	{
		EnsureExternalSubscriptionList();
		ExternalSubscriptionList.BreakRoleInheritance(copyRoleAssignments: false);
		ExternalSubscriptionList.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "bdcexception", ErrorType = typeof(BdcException), Condition = "External Subscription Feature is not enabled or External Subscriptions List is not found.")]
	[ClientCallableExceptionConstraint(FixedId = "unauthorizedaccess", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to index the external subscription store.")]
	[ClientCallable]
	internal void IndexStore()
	{
		EnsureExternalSubscriptionList();
		SPList externalSubscriptionList = ExternalSubscriptionList;
		SPField fieldById = externalSubscriptionList.Fields.GetFieldById(ExternalSubscriptionStoreConstants.SubscriptionFldId, bThrowException: false);
		if (fieldById == null)
		{
			ULS.SendTraceTag(1942617u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Title field is missing in the external subscription store in web " + web.Url);
			throw new InvalidOperationException(SPResource.GetString("BusinessData_Exception_ExternalSubscriptionListTampered"));
		}
		if (!fieldById.Indexed)
		{
			ULS.SendTraceTag(1942618u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Adding index for external subscription store in web " + web.Url);
			fieldById.Indexed = true;
			fieldById.Update();
		}
	}

	private void EnsureExternalSubscriptionList()
	{
		SPFeature sPFeature = web.Features[ExternalSubscriptionStoreConstants.FeatureId];
		if (sPFeature == null)
		{
			ULS.SendTraceTag(1454493u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "ExternalSubscription feature is not activated in web " + web.Url);
			SPFeatureDefinition sPFeatureDefinition = SPFarm.Local.FeatureDefinitions[ExternalSubscriptionStoreConstants.FeatureId];
			string text = ((sPFeatureDefinition != null) ? sPFeatureDefinition.GetTitle(CultureInfo.CurrentUICulture) : ExternalSubscriptionStoreConstants.FeatureId.ToString());
			throw new BdcNotificationException(BdcNotificationErrorCode.ExternalSubscriptionFeatureNotActivated, SPResource.GetString("BusinessData_ExtSubsFeatureNotActivated", text), null);
		}
		if (!initializedSubscriptionList && ExternalSubscriptionList == null)
		{
			string strUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, ExternalSubscriptionStoreConstants.FolderUrl);
			SPList sPList = null;
			try
			{
				sPList = web.GetList(strUrl);
			}
			catch (Exception innerException)
			{
				ULS.SendTraceTag(1454494u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "ExternalSubscription list is not found in web " + web.Url);
				throw new BdcNotificationException(BdcNotificationErrorCode.ExternalSubscriptionListNotFound, innerException);
			}
			ExternalSubscriptionList = sPList;
			initializedSubscriptionList = true;
		}
	}
}
