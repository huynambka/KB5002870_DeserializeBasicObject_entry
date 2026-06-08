using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013B8 RID: 5048
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPExternalListNotificationProcessor : INotificationProcessor
	{
		// Token: 0x0600C9D6 RID: 51670 RVA: 0x0050BC08 File Offset: 0x00509E08
		public NotificationProcessorResult ProcessNotification(ISubscriptionProperties subscription, Stream inputStream)
		{
			if (subscription == null)
			{
				throw new ArgumentNullException("subscription");
			}
			if (inputStream == null)
			{
				ULS.SendTraceTag(832971U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "No input data received");
			}
			if (string.IsNullOrEmpty(subscription.CallbackDeliveryAddress) || string.IsNullOrEmpty(subscription.NotificationContext) || subscription.ForwarderType != SPExternalListSubscription.ForwarderType)
			{
				throw new ArgumentException("callback object is incorrectly formed");
			}
			SPExternalListNotificationContext spexternalListNotificationContext = new SPExternalListNotificationContext(subscription.NotificationContext);
			SPWeb web = SPContext.Current.Web;
			SPList listById = web.Lists.GetListById(spexternalListNotificationContext.ListId, false);
			if (listById == null)
			{
				ULS.SendTraceTag(832972U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "ListNotFound Exception in BusinessNotificationService. ");
				return NotificationProcessorResult.SubscriptionNotRequired;
			}
			this.CheckPermissions(listById, this.GetDemandPermissions(subscription.EventType));
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser == null)
			{
				ULS.SendTraceTag(1454490U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have access for this operation");
				throw new UnauthorizedAccessException();
			}
			ItemEventReceiverParams itemEventReceiverParams = new ItemEventReceiverParams
			{
				bstrAbsWebUrl = web.Path.DecodedUrl,
				bstrRelWebUrl = web.ServerRelativePath.DecodedUrl,
				bstrListTitle = listById.Title,
				bstrUrlPost = null,
				bstrUrlPre = null,
				bVersionless = 1,
				guidSiteId = web.Site.ID,
				guidListId = listById.ID,
				varPropertiesPost = null,
				varPropertiesPre = null,
				guidItemId = Guid.Empty,
				iListItemId = 0,
				eventType = (EventReceiverType)SPExternalListSubscription.GetEventReceiverType(subscription.EventType),
				currentUserId = currentUser.ID,
				bstrUserLoginName = currentUser.LoginName,
				bstrUserDisplayName = currentUser.Name,
				currentUserToken = currentUser.UserToken.BinaryToken
			};
			SPItemEventProperties spitemEventProperties = new SPItemEventProperties(currentUser.UserToken.BinaryToken, itemEventReceiverParams, false);
			byte[] array = null;
			using (MemoryStream memoryStream = new MemoryStream(2048))
			{
				if (inputStream != null)
				{
					inputStream.CopyTo(memoryStream);
					memoryStream.Flush();
				}
				array = memoryStream.ToArray();
			}
			spitemEventProperties.SetExternalNotificationMessage(array);
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				spitemEventProperties.ExternalNotificationHeaders = HttpContext.Current.Request.Headers;
			}
			if (spexternalListNotificationContext.SubscriberType == SPExternalListSubscriberType.Alert)
			{
				this.EnsureEntityMetadataIsCached(listById);
				return this.DeliverAlert(spexternalListNotificationContext, spitemEventProperties, currentUser.UserToken);
			}
			if (spexternalListNotificationContext.SubscriberType == SPExternalListSubscriberType.EventReceiver)
			{
				return this.DeliverEventToReceivers(listById, spexternalListNotificationContext, spitemEventProperties, currentUser.UserToken);
			}
			return NotificationProcessorResult.Success;
		}

		// Token: 0x0600C9D7 RID: 51671 RVA: 0x0050BEA8 File Offset: 0x0050A0A8
		private NotificationProcessorResult DeliverEventToReceivers(SPList list, SPExternalListNotificationContext metadata, SPItemEventProperties props, SPUserToken userToken)
		{
			SPEventReceiverDefinition speventReceiverDefinition = list.EventReceivers[metadata.SubscriberId];
			if (speventReceiverDefinition == null)
			{
				return NotificationProcessorResult.SubscriptionNotRequired;
			}
			SPEventReceiverDefinition[] array = new SPEventReceiverDefinition[] { speventReceiverDefinition };
			SPEventManager speventManager = new SPEventManager();
			byte[] binaryToken = userToken.BinaryToken;
			speventManager.EnqueueItemEventReceivers(binaryToken, array, props, SPEventReceiverOperationsType.ServiceAppRequest);
			return NotificationProcessorResult.Success;
		}

		// Token: 0x0600C9D8 RID: 51672 RVA: 0x0050BEF8 File Offset: 0x0050A0F8
		private NotificationProcessorResult DeliverAlert(SPExternalListNotificationContext metadata, SPItemEventProperties props, SPUserToken callingUserToken)
		{
			int userId = this.GetUserId(SPContext.Current.Web, metadata.SubscriberId);
			if (userId == -1)
			{
				ULS.SendTraceTag(832973U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Alert is deleted without removing the subscription.");
				return NotificationProcessorResult.SubscriptionNotRequired;
			}
			bool flag = SPAppRequestContext.Current != null && SPAppRequestContext.Current.IsAppOnlyRequest;
			SPExternalListNotificationProcessor.SPExternalListAlertWorkItemData spexternalListAlertWorkItemData = new SPExternalListNotificationProcessor.SPExternalListAlertWorkItemData(props, userId, flag);
			SPThreadPool.QueueUserWorkItemWithCurrentContext(new WaitCallback(this.FetchItemAndInsertAlertEvent), spexternalListAlertWorkItemData, callingUserToken);
			return NotificationProcessorResult.Success;
		}

		// Token: 0x0600C9D9 RID: 51673 RVA: 0x0050BFD4 File Offset: 0x0050A1D4
		private void FetchItemAndInsertAlertEvent(object callbackData)
		{
			ULS.SendTraceTag(2220361U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "FetchItemAndInsertAlertEvent -IN");
			SPExternalListNotificationProcessor.SPExternalListAlertWorkItemData workItemContextData = (SPExternalListNotificationProcessor.SPExternalListAlertWorkItemData)callbackData;
			SPItemEventProperties props = workItemContextData.ItemEventProperties;
			try
			{
				using (props.OpenSite())
				{
					using (SPWeb web = props.Web)
					{
						SPExternalListNotificationProcessor.SPExternalListAlertItemResult? itemResult = null;
						ULS.SendTraceTag(2220362U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "FetchItemAndInsertAlertEvent -IsAppOnlyContext = " + workItemContextData.IsAppOnlyContext);
						if (workItemContextData.IsAppOnlyContext)
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								itemResult = new SPExternalListNotificationProcessor.SPExternalListAlertItemResult?(this.GetAlertItemResult(props, workItemContextData));
							});
						}
						else
						{
							itemResult = new SPExternalListNotificationProcessor.SPExternalListAlertItemResult?(this.GetAlertItemResult(props, workItemContextData));
						}
						if (itemResult == null)
						{
							ULS.SendTraceTag(2220363U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetAlertItemResult failed to return a non-null value.");
							throw new NotSupportedException();
						}
						ULS.SendTraceTag(2220364U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "FetchItemAndInsertAlertEvent - Inserting alert item.");
						SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
						{
							this.InsertAlertItem(elevatedWeb, itemResult.Value);
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2220365U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Alert is not posted. Exception: " + ex.ToString());
				string @string = SPResource.GetString("BusinessData_AlertMailCreationFailed", new object[] { ex.Message });
				SPTenantLogUtility.WriteLogEntry(1002, 1, @string);
			}
			ULS.SendTraceTag(2220366U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "FetchItemAndInsertAlertEvent -OUT");
		}

		// Token: 0x0600C9DA RID: 51674 RVA: 0x0050C1F4 File Offset: 0x0050A3F4
		private SPExternalListNotificationProcessor.SPExternalListAlertItemResult GetAlertItemResult(SPItemEventProperties props, SPExternalListNotificationProcessor.SPExternalListAlertWorkItemData workItemContextData)
		{
			ULS.SendTraceTag(2220367U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult -IN");
			SPExternalListAlertData alertData = SPExternalListAlertData.GetAlertData(props);
			ULS.SendTraceTag(2220368U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult - Created alert data object");
			string text = alertData.GetBdcIdentity() ?? string.Empty;
			ULS.SendTraceTag(2220369U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult - Got BdcIdentity");
			string eventData = alertData.GetEventData();
			ULS.SendTraceTag(2220370U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult - Got event data");
			int eventType = alertData.GetEventType();
			byte[] acl = alertData.GetAcl(workItemContextData.AlertUserId);
			CultureInfo languageCulture = props.Web.LanguageCulture;
			string text2 = string.Format(languageCulture, SPResource.GetString(languageCulture, "ExternalListAlertTitleFormat", new object[0]), new object[] { props.List.Title });
			SPExternalListNotificationProcessor.SPExternalListAlertItemResult spexternalListAlertItemResult = new SPExternalListNotificationProcessor.SPExternalListAlertItemResult
			{
				ItemId = text,
				EventData = eventData,
				EventType = eventType,
				Acl = acl,
				Title = text2,
				SiteId = props.Site.ID,
				WebId = props.Web.ID,
				ListId = props.ListId,
				ModifierName = props.Site.SystemAccount.Name
			};
			ULS.SendTraceTag(2220371U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult - OUT");
			return spexternalListAlertItemResult;
		}

		// Token: 0x0600C9DB RID: 51675 RVA: 0x0050C364 File Offset: 0x0050A564
		private void InsertAlertItem(SPWeb web, SPExternalListNotificationProcessor.SPExternalListAlertItemResult itemResult)
		{
			ULS.SendTraceTag(2220372U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "InsertAlertItem - IN");
			web.Request.InsertAlertEvent(itemResult.ItemId, itemResult.EventType, itemResult.SiteId, itemResult.WebId, itemResult.ListId, 0U, itemResult.Title, itemResult.ModifierName, itemResult.EventData, itemResult.Acl, -1);
			ULS.SendTraceTag(2220373U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "InsertAlertItem - OUT");
		}

		// Token: 0x0600C9DC RID: 51676 RVA: 0x0050C434 File Offset: 0x0050A634
		private int GetUserId(SPWeb web, Guid alertId)
		{
			int userId = -1;
			SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				try
				{
					SPAlert spalert = elevatedWeb.Alerts[alertId];
					userId = spalert.UserId;
				}
				catch (SPException)
				{
				}
			});
			return userId;
		}

		// Token: 0x0600C9DD RID: 51677 RVA: 0x0050C470 File Offset: 0x0050A670
		private void CheckPermissions(SPList list, SPBasePermissions perms)
		{
			bool flag = list != null && list.ParentWeb != null && list.ParentWeb.CurrentUser != null;
			if (flag)
			{
				if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.IsAppOnlyRequest)
				{
					SPBasePermissions effectiveBasePermissions = list.GetEffectiveBasePermissions(false);
					flag = (effectiveBasePermissions & perms) == perms;
				}
				else
				{
					flag = list.DoesUserHavePermissions(perms);
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1454491U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have access for this operation");
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x0600C9DE RID: 51678 RVA: 0x0050C4EC File Offset: 0x0050A6EC
		private SPBasePermissions GetDemandPermissions(Microsoft.BusinessData.Runtime.EntityEventType eventType)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems;
			switch (eventType)
			{
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemAdded:
				spbasePermissions |= SPBasePermissions.AddListItems;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemUpdated:
				spbasePermissions |= SPBasePermissions.EditListItems;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemDeleted:
				spbasePermissions |= SPBasePermissions.DeleteListItems;
				break;
			}
			return spbasePermissions;
		}

		// Token: 0x0600C9DF RID: 51679 RVA: 0x0050C5C4 File Offset: 0x0050A7C4
		private void EnsureEntityMetadataIsCached(SPList list)
		{
			if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.IsAppOnlyRequest)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					try
					{
						ULS.SendTraceTag(2220374U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Ensure entity is loaded.");
						IEntity entity = list.DataSource.Entity;
						bool flag = entity != null;
						ULS.SendTraceTag(2220375U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Entity load status = " + flag);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2220376U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Unable to load the entity." + ex.ToString());
						throw;
					}
				});
			}
		}

		// Token: 0x020013B9 RID: 5049
		private struct SPExternalListAlertItemResult
		{
			// Token: 0x04008233 RID: 33331
			internal string ItemId;

			// Token: 0x04008234 RID: 33332
			internal int EventType;

			// Token: 0x04008235 RID: 33333
			internal Guid SiteId;

			// Token: 0x04008236 RID: 33334
			internal Guid WebId;

			// Token: 0x04008237 RID: 33335
			internal Guid ListId;

			// Token: 0x04008238 RID: 33336
			internal string Title;

			// Token: 0x04008239 RID: 33337
			internal string ModifierName;

			// Token: 0x0400823A RID: 33338
			internal string EventData;

			// Token: 0x0400823B RID: 33339
			internal byte[] Acl;
		}

		// Token: 0x020013BA RID: 5050
		private class SPExternalListAlertWorkItemData
		{
			// Token: 0x0600C9E0 RID: 51680 RVA: 0x0050C609 File Offset: 0x0050A809
			internal SPExternalListAlertWorkItemData(SPItemEventProperties itemEventProperties, int alertUserId, bool isAppOnlyContext)
			{
				this.ItemEventProperties = itemEventProperties;
				this.AlertUserId = alertUserId;
				this.IsAppOnlyContext = isAppOnlyContext;
			}

			// Token: 0x17003D03 RID: 15619
			// (get) Token: 0x0600C9E1 RID: 51681 RVA: 0x0050C626 File Offset: 0x0050A826
			// (set) Token: 0x0600C9E2 RID: 51682 RVA: 0x0050C62E File Offset: 0x0050A82E
			internal SPItemEventProperties ItemEventProperties { get; private set; }

			// Token: 0x17003D04 RID: 15620
			// (get) Token: 0x0600C9E3 RID: 51683 RVA: 0x0050C637 File Offset: 0x0050A837
			// (set) Token: 0x0600C9E4 RID: 51684 RVA: 0x0050C63F File Offset: 0x0050A83F
			internal int AlertUserId { get; private set; }

			// Token: 0x17003D05 RID: 15621
			// (get) Token: 0x0600C9E5 RID: 51685 RVA: 0x0050C648 File Offset: 0x0050A848
			// (set) Token: 0x0600C9E6 RID: 51686 RVA: 0x0050C650 File Offset: 0x0050A850
			internal bool IsAppOnlyContext { get; private set; }
		}
	}
}
