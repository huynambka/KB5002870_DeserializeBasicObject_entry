using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003801 RID: 14337
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class ExternalSubscriptionStoreItem : ISubscriptionProperties, ICloneable
	{
		// Token: 0x060211D6 RID: 135638 RVA: 0x00B7E234 File Offset: 0x00B7C434
		internal ExternalSubscriptionStoreItem(ExternalSubscriptionStore collection, string lobSubscriptionId, string entityName, string entityNamespace, string lobSystemInstanceName, Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback)
		{
			this.Id = Guid.Empty;
			this.ExternalSubscriptionId = lobSubscriptionId;
			this.subscriptions = collection;
			this.EntityName = entityName;
			this.EntityNamespace = entityNamespace;
			this.LobSystemInstanceName = lobSystemInstanceName;
			this.EventType = eventType;
			this.Callback = callback;
		}

		// Token: 0x060211D7 RID: 135639 RVA: 0x00B7E288 File Offset: 0x00B7C488
		internal ExternalSubscriptionStoreItem(ExternalSubscriptionStore collection, SPListItem item)
		{
			this.subscriptions = collection;
			this.Id = new Guid(item.Title);
			this.Item = item;
			this.ExternalSubscriptionId = (string)item[ExternalSubscriptionStoreConstants.LobSubscriptionFldId];
			this.EntityName = (string)item[ExternalSubscriptionStoreConstants.EntityNameFldId];
			this.EntityNamespace = (string)item[ExternalSubscriptionStoreConstants.EntityNamespaceFldId];
			this.LobSystemInstanceName = (string)item[ExternalSubscriptionStoreConstants.LsiNameFldId];
			this.EventType = (Microsoft.BusinessData.Runtime.EntityEventType)item[ExternalSubscriptionStoreConstants.EntityEventTypeFldId];
			string text = (string)item[ExternalSubscriptionStoreConstants.CallbackUrlFldId];
			if (!string.IsNullOrEmpty(text))
			{
				this.Callback = new Microsoft.BusinessData.Runtime.NotificationCallback(text);
				this.Callback.NotificationForwarderType = (string)item[ExternalSubscriptionStoreConstants.ForwarderTypeFldId];
				this.Callback.NotificationContext = (string)item[ExternalSubscriptionStoreConstants.NotificationContextFldId];
			}
		}

		// Token: 0x1700A7CD RID: 42957
		// (get) Token: 0x060211D8 RID: 135640 RVA: 0x00B7E383 File Offset: 0x00B7C583
		// (set) Token: 0x060211D9 RID: 135641 RVA: 0x00B7E38B File Offset: 0x00B7C58B
		internal Guid Id { get; private set; }

		// Token: 0x1700A7CE RID: 42958
		// (get) Token: 0x060211DA RID: 135642 RVA: 0x00B7E394 File Offset: 0x00B7C594
		internal ExternalSubscriptionStore Subscriptions
		{
			get
			{
				return this.subscriptions;
			}
		}

		// Token: 0x1700A7CF RID: 42959
		// (get) Token: 0x060211DB RID: 135643 RVA: 0x00B7E39C File Offset: 0x00B7C59C
		// (set) Token: 0x060211DC RID: 135644 RVA: 0x00B7E3A4 File Offset: 0x00B7C5A4
		internal Microsoft.BusinessData.Runtime.NotificationCallback Callback { get; private set; }

		// Token: 0x1700A7D0 RID: 42960
		// (get) Token: 0x060211DD RID: 135645 RVA: 0x00B7E3AD File Offset: 0x00B7C5AD
		// (set) Token: 0x060211DE RID: 135646 RVA: 0x00B7E3B5 File Offset: 0x00B7C5B5
		public string ExternalSubscriptionId { get; private set; }

		// Token: 0x1700A7D1 RID: 42961
		// (get) Token: 0x060211DF RID: 135647 RVA: 0x00B7E3BE File Offset: 0x00B7C5BE
		// (set) Token: 0x060211E0 RID: 135648 RVA: 0x00B7E3C6 File Offset: 0x00B7C5C6
		public Microsoft.BusinessData.Runtime.EntityEventType EventType { get; private set; }

		// Token: 0x1700A7D2 RID: 42962
		// (get) Token: 0x060211E1 RID: 135649 RVA: 0x00B7E3CF File Offset: 0x00B7C5CF
		// (set) Token: 0x060211E2 RID: 135650 RVA: 0x00B7E3D7 File Offset: 0x00B7C5D7
		public string EntityName { get; private set; }

		// Token: 0x1700A7D3 RID: 42963
		// (get) Token: 0x060211E3 RID: 135651 RVA: 0x00B7E3E0 File Offset: 0x00B7C5E0
		// (set) Token: 0x060211E4 RID: 135652 RVA: 0x00B7E3E8 File Offset: 0x00B7C5E8
		public string EntityNamespace { get; private set; }

		// Token: 0x1700A7D4 RID: 42964
		// (get) Token: 0x060211E5 RID: 135653 RVA: 0x00B7E3F1 File Offset: 0x00B7C5F1
		// (set) Token: 0x060211E6 RID: 135654 RVA: 0x00B7E3F9 File Offset: 0x00B7C5F9
		public string LobSystemInstanceName { get; private set; }

		// Token: 0x1700A7D5 RID: 42965
		// (get) Token: 0x060211E7 RID: 135655 RVA: 0x00B7E402 File Offset: 0x00B7C602
		public string CallbackDeliveryAddress
		{
			get
			{
				if (this.Callback == null || this.Callback.NotificationEndpoint == null)
				{
					return null;
				}
				return this.Callback.NotificationEndpoint;
			}
		}

		// Token: 0x1700A7D6 RID: 42966
		// (get) Token: 0x060211E8 RID: 135656 RVA: 0x00B7E426 File Offset: 0x00B7C626
		public string ForwarderType
		{
			get
			{
				if (this.Callback == null)
				{
					return null;
				}
				return this.Callback.NotificationForwarderType;
			}
		}

		// Token: 0x1700A7D7 RID: 42967
		// (get) Token: 0x060211E9 RID: 135657 RVA: 0x00B7E43D File Offset: 0x00B7C63D
		public string NotificationContext
		{
			get
			{
				if (this.Callback == null)
				{
					return null;
				}
				return this.Callback.NotificationContext;
			}
		}

		// Token: 0x060211EA RID: 135658 RVA: 0x00B7E454 File Offset: 0x00B7C654
		public object Clone()
		{
			return new ExternalSubscriptionStoreItem(this.subscriptions, this.ExternalSubscriptionId, this.EntityName, this.EntityNamespace, this.LobSystemInstanceName, this.EventType, this.Callback);
		}

		// Token: 0x060211EB RID: 135659 RVA: 0x00B7E492 File Offset: 0x00B7C692
		internal void Update()
		{
			if (this.IsDirty)
			{
				ULS.SendTraceTag(1454495U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Updating dirty object.");
				throw new InvalidOperationException("Object is dirty");
			}
			this.Item.Update();
			this.IsDirty = true;
		}

		// Token: 0x060211EC RID: 135660 RVA: 0x00B7E4CF File Offset: 0x00B7C6CF
		internal void Delete()
		{
			if (this.IsDirty)
			{
				ULS.SendTraceTag(1454496U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Deleting dirty object.");
				throw new InvalidOperationException("Object is dirty");
			}
			this.Item.Delete();
			this.IsDirty = true;
		}

		// Token: 0x1700A7D8 RID: 42968
		// (get) Token: 0x060211ED RID: 135661 RVA: 0x00B7E50C File Offset: 0x00B7C70C
		// (set) Token: 0x060211EE RID: 135662 RVA: 0x00B7E514 File Offset: 0x00B7C714
		internal bool IsDirty { get; private set; }

		// Token: 0x1700A7D9 RID: 42969
		// (get) Token: 0x060211EF RID: 135663 RVA: 0x00B7E51D File Offset: 0x00B7C71D
		// (set) Token: 0x060211F0 RID: 135664 RVA: 0x00B7E525 File Offset: 0x00B7C725
		private SPListItem Item { get; set; }

		// Token: 0x0401AE1D RID: 110109
		private ExternalSubscriptionStore subscriptions;
	}
}
