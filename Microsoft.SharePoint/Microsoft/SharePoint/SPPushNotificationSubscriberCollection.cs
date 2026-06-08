using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DC5 RID: 7621
	[ClientCallableType(Name = "PushNotificationSubscriberCollection", ServerTypeId = "{99676B16-B4C9-429A-B3D9-DE883C42C4D5}", CollectionIndexerMethodClientName = "GetByStoreId", CollectionChildItemType = typeof(SPPushNotificationSubscriber))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPushNotificationSubscriberCollection : SPBaseCollection
	{
		// Token: 0x17005AF2 RID: 23282
		public SPPushNotificationSubscriber this[int index]
		{
			get
			{
				return this.ItemAtIndex(index) as SPPushNotificationSubscriber;
			}
		}

		// Token: 0x17005AF3 RID: 23283
		// (get) Token: 0x06012D35 RID: 77109 RVA: 0x0073880E File Offset: 0x00736A0E
		public override int Count
		{
			get
			{
				return this.m_subscriberCollection.Count<SPPushNotificationSubscriber>();
			}
		}

		// Token: 0x06012D36 RID: 77110 RVA: 0x0073881B File Offset: 0x00736A1B
		internal SPPushNotificationSubscriberCollection(SPWeb web, IEnumerable<SPPushNotificationSubscriber> subscriberCollection)
		{
			this.m_web = web;
			this.m_subscriberCollection = subscriberCollection;
		}

		// Token: 0x17005AF4 RID: 23284
		// (get) Token: 0x06012D37 RID: 77111 RVA: 0x00738831 File Offset: 0x00736A31
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06012D38 RID: 77112 RVA: 0x00738834 File Offset: 0x00736A34
		internal override object ItemAtIndex(int iIndex)
		{
			if (iIndex < 0 || iIndex >= this.Count)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(98758U, ULSCat.msoulscat_WSS_General, "iIndex", typeof(ArgumentOutOfRangeException));
			}
			return this.m_subscriberCollection.ElementAt<SPPushNotificationSubscriber>(iIndex);
		}

		// Token: 0x06012D39 RID: 77113 RVA: 0x0073886D File Offset: 0x00736A6D
		internal override void Undirty()
		{
		}

		// Token: 0x06012D3A RID: 77114 RVA: 0x00738870 File Offset: 0x00736A70
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPPushNotificationSubscriber GetByStoreId(string id)
		{
			int num = Convert.ToInt32(id, CultureInfo.InvariantCulture);
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this.m_web);
			return sppushNotificationSubscriberProvider.ReadSubscriber(num);
		}

		// Token: 0x0400C5B4 RID: 50612
		private IEnumerable<SPPushNotificationSubscriber> m_subscriberCollection;

		// Token: 0x0400C5B5 RID: 50613
		private SPWeb m_web;
	}
}
