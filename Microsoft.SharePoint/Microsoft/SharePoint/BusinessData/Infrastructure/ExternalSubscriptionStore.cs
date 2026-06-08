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

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020037FF RID: 14335
	[ClientCallableType(ServerTypeId = "B5D4DFA9-E948-4068-A32B-012EEA5A1A61", ScriptClientNamespace = "SP.BusinessData.Infrastructure", ManagedClientNamespace = "Microsoft.BusinessData.Infrastructure")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class ExternalSubscriptionStore
	{
		// Token: 0x060211C2 RID: 135618 RVA: 0x00B7DD90 File Offset: 0x00B7BF90
		[ClientCallable]
		internal ExternalSubscriptionStore([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.web = web;
		}

		// Token: 0x1700A7C3 RID: 42947
		// (get) Token: 0x060211C3 RID: 135619 RVA: 0x00B7DDAD File Offset: 0x00B7BFAD
		internal SPWeb ParentWeb
		{
			get
			{
				return this.web;
			}
		}

		// Token: 0x060211C4 RID: 135620 RVA: 0x00B7DDB5 File Offset: 0x00B7BFB5
		internal void PreCheckAddSubscription()
		{
			this.EnsureExternalSubscriptionList();
		}

		// Token: 0x060211C5 RID: 135621 RVA: 0x00B7DDBD File Offset: 0x00B7BFBD
		internal bool IsExternalSubscriptionFeatureEnabled()
		{
			return this.web.Features[ExternalSubscriptionStoreConstants.FeatureId] != null;
		}

		// Token: 0x060211C6 RID: 135622 RVA: 0x00B7DDDC File Offset: 0x00B7BFDC
		internal void AddSubscriptionToListen(string subscriptionId, string lobSubscriptionId, IEntity entity, ILobSystemInstance lsi, Microsoft.BusinessData.Runtime.NotificationCallback callback, Microsoft.BusinessData.Runtime.EntityEventType eventType)
		{
			this.EnsureExternalSubscriptionList();
			this.PreCheckAddSubscription();
			SPListItem splistItem = this.ExternalSubscriptionList.AddItem();
			splistItem[ExternalSubscriptionStoreConstants.SubscriptionFldId] = subscriptionId;
			splistItem[ExternalSubscriptionStoreConstants.LobSubscriptionFldId] = lobSubscriptionId;
			splistItem[ExternalSubscriptionStoreConstants.EntityNameFldId] = entity.Name;
			splistItem[ExternalSubscriptionStoreConstants.EntityNamespaceFldId] = entity.Namespace;
			splistItem[ExternalSubscriptionStoreConstants.LsiNameFldId] = lsi.Name;
			splistItem[ExternalSubscriptionStoreConstants.EntityEventTypeFldId] = (int)eventType;
			splistItem[ExternalSubscriptionStoreConstants.CallbackUrlFldId] = callback.NotificationEndpoint;
			splistItem[ExternalSubscriptionStoreConstants.ForwarderTypeFldId] = callback.NotificationForwarderType;
			splistItem[ExternalSubscriptionStoreConstants.NotificationContextFldId] = callback.NotificationContext;
			splistItem.Update();
		}

		// Token: 0x060211C7 RID: 135623 RVA: 0x00B7DE9C File Offset: 0x00B7C09C
		internal ExternalSubscriptionStoreItem GetSubscription(string subscriptionId)
		{
			if (string.IsNullOrEmpty(subscriptionId))
			{
				throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdNotFound);
			}
			this.EnsureExternalSubscriptionList();
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format(CultureInfo.InvariantCulture, ExternalSubscriptionStoreConstants.SubscriptionIdQuery, new object[] { subscriptionId });
			spquery.RowLimit = 1U;
			SPListItemCollection items = this.ExternalSubscriptionList.GetItems(spquery);
			ExternalSubscriptionStoreItem externalSubscriptionStoreItem = null;
			if (items.Count >= 1)
			{
				if (items.Count > 1)
				{
					ULS.SendTraceTag(832978U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "More than one (Count={0}) subscriptions found for subscriptionId={1}. ListUrl={2}", new object[]
					{
						items.Count,
						subscriptionId,
						this.ExternalSubscriptionList.DefaultViewUrl
					});
				}
				externalSubscriptionStoreItem = new ExternalSubscriptionStoreItem(this, items[0]);
			}
			return externalSubscriptionStoreItem;
		}

		// Token: 0x060211C8 RID: 135624 RVA: 0x00B7DF60 File Offset: 0x00B7C160
		internal ExternalSubscriptionStoreItem[] GetSubscriptionsByCallback(Microsoft.BusinessData.Runtime.NotificationCallback callback)
		{
			this.EnsureExternalSubscriptionList();
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format(CultureInfo.InvariantCulture, ExternalSubscriptionStoreConstants.CallbackQuery, new object[] { callback.NotificationForwarderType, callback.NotificationContext });
			spquery.RowLimit = 10U;
			SPListItemCollection items = this.ExternalSubscriptionList.GetItems(spquery);
			List<ExternalSubscriptionStoreItem> list = new List<ExternalSubscriptionStoreItem>();
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				list.Add(new ExternalSubscriptionStoreItem(this, splistItem));
			}
			return list.ToArray();
		}

		// Token: 0x060211C9 RID: 135625 RVA: 0x00B7E024 File Offset: 0x00B7C224
		internal void BreakRoleInheritance()
		{
			this.EnsureExternalSubscriptionList();
			this.ExternalSubscriptionList.BreakRoleInheritance(false);
			this.ExternalSubscriptionList.Update();
		}

		// Token: 0x060211CA RID: 135626 RVA: 0x00B7E044 File Offset: 0x00B7C244
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "unauthorizedaccess", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to index the external subscription store.")]
		[ClientCallableExceptionConstraint(FixedId = "bdcexception", ErrorType = typeof(BdcException), Condition = "External Subscription Feature is not enabled or External Subscriptions List is not found.")]
		internal void IndexStore()
		{
			this.EnsureExternalSubscriptionList();
			SPList externalSubscriptionList = this.ExternalSubscriptionList;
			SPField fieldById = externalSubscriptionList.Fields.GetFieldById(ExternalSubscriptionStoreConstants.SubscriptionFldId, false);
			if (fieldById == null)
			{
				ULS.SendTraceTag(1942617U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Title field is missing in the external subscription store in web " + this.web.Url);
				throw new InvalidOperationException(SPResource.GetString("BusinessData_Exception_ExternalSubscriptionListTampered", new object[0]));
			}
			if (!fieldById.Indexed)
			{
				ULS.SendTraceTag(1942618U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Adding index for external subscription store in web " + this.web.Url);
				fieldById.Indexed = true;
				fieldById.Update();
			}
		}

		// Token: 0x1700A7C4 RID: 42948
		// (get) Token: 0x060211CB RID: 135627 RVA: 0x00B7E0EA File Offset: 0x00B7C2EA
		// (set) Token: 0x060211CC RID: 135628 RVA: 0x00B7E0F2 File Offset: 0x00B7C2F2
		private SPList ExternalSubscriptionList { get; set; }

		// Token: 0x060211CD RID: 135629 RVA: 0x00B7E0FC File Offset: 0x00B7C2FC
		private void EnsureExternalSubscriptionList()
		{
			if (this.web.Features[ExternalSubscriptionStoreConstants.FeatureId] == null)
			{
				ULS.SendTraceTag(1454493U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "ExternalSubscription feature is not activated in web " + this.web.Url);
				SPFeatureDefinition spfeatureDefinition = SPFarm.Local.FeatureDefinitions[ExternalSubscriptionStoreConstants.FeatureId];
				string text = ((spfeatureDefinition != null) ? spfeatureDefinition.GetTitle(CultureInfo.CurrentUICulture) : ExternalSubscriptionStoreConstants.FeatureId.ToString());
				throw new BdcNotificationException(BdcNotificationErrorCode.ExternalSubscriptionFeatureNotActivated, SPResource.GetString("BusinessData_ExtSubsFeatureNotActivated", new object[] { text }), null);
			}
			if (!this.initializedSubscriptionList && this.ExternalSubscriptionList == null)
			{
				string text2 = SPUrlUtility.CombineUrl(this.web.ServerRelativeUrl, ExternalSubscriptionStoreConstants.FolderUrl);
				SPList splist = null;
				try
				{
					splist = this.web.GetList(text2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1454494U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "ExternalSubscription list is not found in web " + this.web.Url);
					throw new BdcNotificationException(BdcNotificationErrorCode.ExternalSubscriptionListNotFound, ex);
				}
				this.ExternalSubscriptionList = splist;
				this.initializedSubscriptionList = true;
			}
		}

		// Token: 0x0401AE1A RID: 110106
		private SPWeb web;

		// Token: 0x0401AE1B RID: 110107
		private bool initializedSubscriptionList;
	}
}
