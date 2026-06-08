using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class BusinessNotificationCallbackHelper
{
	internal static Subscription Subscribe(NotificationCallback callback, IEntity entity, ILobSystemInstance lobSystemInstance, EntityEventType eventType, SubscribeCode code)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		string deliveryAddress = null;
		Guid storeSiteId = Guid.Empty;
		Guid storeWebId = Guid.Empty;
		ValidateNotificationCallback(callback);
		Guid internalSubscriptionId = Guid.NewGuid();
		GetPermissibleStoreWebDetails(callback, entity, out storeSiteId, out storeWebId);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(storeSiteId);
			using SPWeb sPWeb = sPSite.OpenWeb(storeWebId);
			sPWeb.ExternalSubscriptions.PreCheckAddSubscription();
			deliveryAddress = DeliveryAddress.GetDeliveryAddress(sPWeb, internalSubscriptionId);
		});
		Dictionary<string, object> dictionary = code(deliveryAddress);
		if (dictionary == null || dictionary.Count == 0)
		{
			ULS.SendTraceTag(1454499u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SubscriptionId returned by LOB is null.");
			throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdNotReturned);
		}
		string serializedLobSubscriptionId = SubscriptionExtended.GetSerializedLobSubscriptionId(dictionary);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			using SPSite sPSite = new SPSite(storeSiteId);
			using SPWeb sPWeb = sPSite.OpenWeb(storeWebId);
			bool allowUnsafeUpdates = sPWeb.AllowUnsafeUpdates;
			try
			{
				sPWeb.AllowUnsafeUpdates = true;
				sPWeb.ExternalSubscriptions.AddSubscriptionToListen(internalSubscriptionId.ToString(), serializedLobSubscriptionId, entity, lobSystemInstance, callback, eventType);
			}
			finally
			{
				sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		});
		SQM.DpIncrementOne(SQMDP.DATAID_NBR_OF_EVENTLISTENERS);
		SubscriptionExtended subscriptionExtended = new SubscriptionExtended(dictionary, internalSubscriptionId, storeSiteId, storeWebId);
		return subscriptionExtended.GetSubscription();
	}

	internal static void Unsubscribe(Subscription subscription, UnsubscribeCode code)
	{
		SubscriptionExtended concreteSubscription = SubscriptionExtended.GetBusinessSubscription(subscription);
		code();
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(concreteSubscription.StoreSiteId);
			using SPWeb sPWeb = sPSite.OpenWeb(concreteSubscription.StoreWebId);
			bool allowUnsafeUpdates = sPWeb.AllowUnsafeUpdates;
			try
			{
				sPWeb.AllowUnsafeUpdates = true;
				sPWeb.ExternalSubscriptions.GetSubscription(concreteSubscription.InternalSubscriptionId.ToString())?.Delete();
			}
			finally
			{
				sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		});
	}

	private static void GetPermissibleStoreWebDetails(NotificationCallback callback, IEntity entity, out Guid storeSiteId, out Guid storeWebId)
	{
		bool shouldDisposeWebObject = false;
		SPWeb sPWeb = null;
		try
		{
			sPWeb = GetStoreWeb(callback, entity, out shouldDisposeWebObject);
			storeWebId = sPWeb.ID;
			storeSiteId = sPWeb.Site.ID;
			CheckStoreWebPermissions(sPWeb);
		}
		finally
		{
			if (shouldDisposeWebObject && sPWeb != null)
			{
				sPWeb.Dispose();
				if (sPWeb.Site != null)
				{
					sPWeb.Site.Dispose();
				}
			}
		}
	}

	private static void CheckStoreWebPermissions(SPWeb web)
	{
		if (!web.DoesUserHavePermissions(SPBasePermissions.Open))
		{
			ULS.SendTraceTag(1942619u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have enough privileges to open the store web.");
			throw new UnauthorizedAccessException();
		}
	}

	private static SPWeb GetStoreWeb(NotificationCallback callback, IEntity entity, out bool shouldDisposeWebObject)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		SPWeb sPWeb = null;
		shouldDisposeWebObject = false;
		switch (NotificationCallbackTypes.Instance.GetUrlType(callback.NotificationForwarderType))
		{
		case SubscriptionStoreLocation.DeliveryAddressRelative:
		{
			Uri uri = new Uri(callback.NotificationEndpoint, UriKind.Absolute);
			string requestUrl = uri.ToString();
			SPSite sPSite2 = new SPSite(requestUrl);
			try
			{
				sPWeb = sPSite2.OpenWeb();
			}
			catch (FileNotFoundException)
			{
				sPSite2?.Dispose();
				throw;
			}
			shouldDisposeWebObject = true;
			break;
		}
		case SubscriptionStoreLocation.DefaultStore:
		{
			if (!(((IDataClass)entity).Catalog is DatabaseBackedMetadataCatalog { ServiceApplicationProxy: var serviceApplicationProxy, PartitionId: var partitionId }))
			{
				ULS.SendTraceTag(1454529u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "When using default store, only DatabaseBackedMetadataCatalog should be used.");
				throw new BdcNotificationException(BdcNotificationErrorCode.DynamicEntityNotSupported);
			}
			AdministrationMetadataCatalog second = serviceApplicationProxy.GetCatalogPairForPartition(partitionId).Second;
			EntityNotificationWebSettingHelper entityNotificationWebSettingHelper = new EntityNotificationWebSettingHelper(second);
			entityNotificationWebSettingHelper.GetWeb(out var siteId, out var webId);
			SPSite sPSite = new SPSite(siteId);
			try
			{
				sPWeb = sPSite.OpenWeb(webId);
			}
			catch (FileNotFoundException)
			{
				sPSite?.Dispose();
				throw;
			}
			shouldDisposeWebObject = true;
			if (sPWeb == null)
			{
				ULS.SendTraceTag(1454530u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Entity Notification web is not yet configured.");
				throw new InvalidOperationException(SPResource.GetString("BusinessData_Exception_AbsoluteStoreWebNotSet"));
			}
			break;
		}
		case SubscriptionStoreLocation.CurrentContext:
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				sPWeb = SPContext.Current.Web;
				break;
			}
			ULS.SendTraceTag(1942620u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "There is no web in current context, but NotificationForwarderType=CurrentContext has been used.");
			throw new InvalidOperationException(SPResource.GetString("BusinessData_CurrentContextWebNotFound"));
		}
		return sPWeb;
	}

	private static void ValidateNotificationCallback(NotificationCallback callback)
	{
		ValidateNotificationEndpoint(callback.NotificationEndpoint);
		ValidateNotificationContext(callback.NotificationContext);
	}

	private static void ValidateNotificationEndpoint(string notificationEndpoint)
	{
		if (string.IsNullOrEmpty(notificationEndpoint))
		{
			throw new ArgumentNullException("notificationEndpoint");
		}
		if (notificationEndpoint.Length > BusinessSubscriptionContants.CallbackUrlMaxLength)
		{
			ULS.SendTraceTag(1454498u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "NotificationEndpoint specified is too long. [Acutal={0}][Max allowed length={1}]", notificationEndpoint.Length, BusinessSubscriptionContants.CallbackUrlMaxLength);
			string message = SPResource.GetString("BusinessData_Exception_SubscriptionUriTooLong", BusinessSubscriptionContants.CallbackUrlMaxLength);
			throw new BdcNotificationException(BdcNotificationErrorCode.CallbackUriTooLong, message, null);
		}
	}

	private static void ValidateNotificationContext(string notificationContext)
	{
		if (notificationContext != null && notificationContext.Length > BusinessSubscriptionContants.NotificationContextMaxLength)
		{
			ULS.SendTraceTag(1454497u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "NotificationContext specified is too long. [Acutal={0}][Max allowed length={1}]", notificationContext.Length, BusinessSubscriptionContants.NotificationContextMaxLength);
			string message = SPResource.GetString("BusinessData_Exception_SubscriptionMetadataTooLong", BusinessSubscriptionContants.NotificationContextMaxLength);
			throw new BdcNotificationException(BdcNotificationErrorCode.NotificationContextTooLong, message, null);
		}
	}
}
