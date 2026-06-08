using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003855 RID: 14421
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class BusinessNotificationCallbackHelper
	{
		// Token: 0x06021456 RID: 136278 RVA: 0x00B8981C File Offset: 0x00B87A1C
		internal static Microsoft.BusinessData.Runtime.Subscription Subscribe(Microsoft.BusinessData.Runtime.NotificationCallback callback, IEntity entity, ILobSystemInstance lobSystemInstance, Microsoft.BusinessData.Runtime.EntityEventType eventType, SubscribeCode code)
		{
			string deliveryAddress = null;
			Guid storeSiteId = Guid.Empty;
			Guid storeWebId = Guid.Empty;
			BusinessNotificationCallbackHelper.ValidateNotificationCallback(callback);
			Guid internalSubscriptionId = Guid.NewGuid();
			BusinessNotificationCallbackHelper.GetPermissibleStoreWebDetails(callback, entity, out storeSiteId, out storeWebId);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(storeSiteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(storeWebId))
					{
						spweb.ExternalSubscriptions.PreCheckAddSubscription();
						deliveryAddress = DeliveryAddress.GetDeliveryAddress(spweb, internalSubscriptionId);
					}
				}
			});
			Dictionary<string, object> dictionary = code(deliveryAddress);
			if (dictionary == null || dictionary.Count == 0)
			{
				ULS.SendTraceTag(1454499U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SubscriptionId returned by LOB is null.");
				throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdNotReturned);
			}
			string serializedLobSubscriptionId = SubscriptionExtended.GetSerializedLobSubscriptionId(dictionary);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite2 = new SPSite(storeSiteId))
				{
					using (SPWeb spweb2 = spsite2.OpenWeb(storeWebId))
					{
						bool allowUnsafeUpdates = spweb2.AllowUnsafeUpdates;
						try
						{
							spweb2.AllowUnsafeUpdates = true;
							spweb2.ExternalSubscriptions.AddSubscriptionToListen(internalSubscriptionId.ToString(), serializedLobSubscriptionId, entity, lobSystemInstance, callback, eventType);
						}
						finally
						{
							spweb2.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
					}
				}
			});
			SQM.DpIncrementOne(SQMDP.DATAID_NBR_OF_EVENTLISTENERS);
			SubscriptionExtended subscriptionExtended = new SubscriptionExtended(dictionary, internalSubscriptionId, storeSiteId, storeWebId);
			return subscriptionExtended.GetSubscription();
		}

		// Token: 0x06021457 RID: 136279 RVA: 0x00B899E8 File Offset: 0x00B87BE8
		internal static void Unsubscribe(Microsoft.BusinessData.Runtime.Subscription subscription, UnsubscribeCode code)
		{
			SubscriptionExtended concreteSubscription = SubscriptionExtended.GetBusinessSubscription(subscription);
			code();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(concreteSubscription.StoreSiteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(concreteSubscription.StoreWebId))
					{
						bool allowUnsafeUpdates = spweb.AllowUnsafeUpdates;
						try
						{
							spweb.AllowUnsafeUpdates = true;
							ExternalSubscriptionStoreItem subscription2 = spweb.ExternalSubscriptions.GetSubscription(concreteSubscription.InternalSubscriptionId.ToString());
							if (subscription2 != null)
							{
								subscription2.Delete();
							}
						}
						finally
						{
							spweb.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
					}
				}
			});
		}

		// Token: 0x06021458 RID: 136280 RVA: 0x00B89A20 File Offset: 0x00B87C20
		private static void GetPermissibleStoreWebDetails(Microsoft.BusinessData.Runtime.NotificationCallback callback, IEntity entity, out Guid storeSiteId, out Guid storeWebId)
		{
			bool flag = false;
			SPWeb spweb = null;
			try
			{
				spweb = BusinessNotificationCallbackHelper.GetStoreWeb(callback, entity, out flag);
				storeWebId = spweb.ID;
				storeSiteId = spweb.Site.ID;
				BusinessNotificationCallbackHelper.CheckStoreWebPermissions(spweb);
			}
			finally
			{
				if (flag && spweb != null)
				{
					spweb.Dispose();
					if (spweb.Site != null)
					{
						spweb.Site.Dispose();
					}
				}
			}
		}

		// Token: 0x06021459 RID: 136281 RVA: 0x00B89A90 File Offset: 0x00B87C90
		private static void CheckStoreWebPermissions(SPWeb web)
		{
			if (!web.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				ULS.SendTraceTag(1942619U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have enough privileges to open the store web.");
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x0602145A RID: 136282 RVA: 0x00B89ABC File Offset: 0x00B87CBC
		private static SPWeb GetStoreWeb(Microsoft.BusinessData.Runtime.NotificationCallback callback, IEntity entity, out bool shouldDisposeWebObject)
		{
			SPWeb spweb = null;
			shouldDisposeWebObject = false;
			switch (NotificationCallbackTypes.Instance.GetUrlType(callback.NotificationForwarderType))
			{
			case SubscriptionStoreLocation.DefaultStore:
			{
				DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = entity.Catalog as DatabaseBackedMetadataCatalog;
				if (databaseBackedMetadataCatalog == null)
				{
					ULS.SendTraceTag(1454529U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "When using default store, only DatabaseBackedMetadataCatalog should be used.");
					throw new BdcNotificationException(BdcNotificationErrorCode.DynamicEntityNotSupported);
				}
				BdcServiceApplicationProxy serviceApplicationProxy = databaseBackedMetadataCatalog.ServiceApplicationProxy;
				Guid partitionId = databaseBackedMetadataCatalog.PartitionId;
				AdministrationMetadataCatalog second = serviceApplicationProxy.GetCatalogPairForPartition(partitionId).Second;
				EntityNotificationWebSettingHelper entityNotificationWebSettingHelper = new EntityNotificationWebSettingHelper(second);
				Guid guid;
				Guid guid2;
				entityNotificationWebSettingHelper.GetWeb(out guid, out guid2);
				SPSite spsite = new SPSite(guid);
				try
				{
					spweb = spsite.OpenWeb(guid2);
				}
				catch (FileNotFoundException)
				{
					if (spsite != null)
					{
						spsite.Dispose();
					}
					throw;
				}
				shouldDisposeWebObject = true;
				if (spweb == null)
				{
					ULS.SendTraceTag(1454530U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Entity Notification web is not yet configured.");
					throw new InvalidOperationException(SPResource.GetString("BusinessData_Exception_AbsoluteStoreWebNotSet", new object[0]));
				}
				break;
			}
			case SubscriptionStoreLocation.DeliveryAddressRelative:
			{
				Uri uri = new Uri(callback.NotificationEndpoint, UriKind.Absolute);
				string text = uri.ToString();
				SPSite spsite2 = new SPSite(text);
				try
				{
					spweb = spsite2.OpenWeb();
				}
				catch (FileNotFoundException)
				{
					if (spsite2 != null)
					{
						spsite2.Dispose();
					}
					throw;
				}
				shouldDisposeWebObject = true;
				break;
			}
			case SubscriptionStoreLocation.CurrentContext:
				if (SPContext.Current == null || SPContext.Current.Web == null)
				{
					ULS.SendTraceTag(1942620U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "There is no web in current context, but NotificationForwarderType=CurrentContext has been used.");
					throw new InvalidOperationException(SPResource.GetString("BusinessData_CurrentContextWebNotFound", new object[0]));
				}
				spweb = SPContext.Current.Web;
				break;
			}
			return spweb;
		}

		// Token: 0x0602145B RID: 136283 RVA: 0x00B89C60 File Offset: 0x00B87E60
		private static void ValidateNotificationCallback(Microsoft.BusinessData.Runtime.NotificationCallback callback)
		{
			BusinessNotificationCallbackHelper.ValidateNotificationEndpoint(callback.NotificationEndpoint);
			BusinessNotificationCallbackHelper.ValidateNotificationContext(callback.NotificationContext);
		}

		// Token: 0x0602145C RID: 136284 RVA: 0x00B89C78 File Offset: 0x00B87E78
		private static void ValidateNotificationEndpoint(string notificationEndpoint)
		{
			if (string.IsNullOrEmpty(notificationEndpoint))
			{
				throw new ArgumentNullException("notificationEndpoint");
			}
			if (notificationEndpoint.Length > BusinessSubscriptionContants.CallbackUrlMaxLength)
			{
				ULS.SendTraceTag(1454498U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "NotificationEndpoint specified is too long. [Acutal={0}][Max allowed length={1}]", new object[]
				{
					notificationEndpoint.Length,
					BusinessSubscriptionContants.CallbackUrlMaxLength
				});
				string @string = SPResource.GetString("BusinessData_Exception_SubscriptionUriTooLong", new object[] { BusinessSubscriptionContants.CallbackUrlMaxLength });
				throw new BdcNotificationException(BdcNotificationErrorCode.CallbackUriTooLong, @string, null);
			}
		}

		// Token: 0x0602145D RID: 136285 RVA: 0x00B89D08 File Offset: 0x00B87F08
		private static void ValidateNotificationContext(string notificationContext)
		{
			if (notificationContext != null && notificationContext.Length > BusinessSubscriptionContants.NotificationContextMaxLength)
			{
				ULS.SendTraceTag(1454497U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "NotificationContext specified is too long. [Acutal={0}][Max allowed length={1}]", new object[]
				{
					notificationContext.Length,
					BusinessSubscriptionContants.NotificationContextMaxLength
				});
				string @string = SPResource.GetString("BusinessData_Exception_SubscriptionMetadataTooLong", new object[] { BusinessSubscriptionContants.NotificationContextMaxLength });
				throw new BdcNotificationException(BdcNotificationErrorCode.NotificationContextTooLong, @string, null);
			}
		}
	}
}
