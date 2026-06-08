using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E21 RID: 7713
	internal class SharedWithMeRemovedItem
	{
		// Token: 0x17005B8F RID: 23439
		// (get) Token: 0x06012FFF RID: 77823 RVA: 0x007523C6 File Offset: 0x007505C6
		// (set) Token: 0x06013000 RID: 77824 RVA: 0x007523CE File Offset: 0x007505CE
		public Guid SiteId { get; set; }

		// Token: 0x17005B90 RID: 23440
		// (get) Token: 0x06013001 RID: 77825 RVA: 0x007523D7 File Offset: 0x007505D7
		// (set) Token: 0x06013002 RID: 77826 RVA: 0x007523DF File Offset: 0x007505DF
		public Guid WebId { get; set; }

		// Token: 0x17005B91 RID: 23441
		// (get) Token: 0x06013003 RID: 77827 RVA: 0x007523E8 File Offset: 0x007505E8
		// (set) Token: 0x06013004 RID: 77828 RVA: 0x007523F0 File Offset: 0x007505F0
		public Guid UniqueId { get; set; }

		// Token: 0x17005B92 RID: 23442
		// (get) Token: 0x06013005 RID: 77829 RVA: 0x007523F9 File Offset: 0x007505F9
		// (set) Token: 0x06013006 RID: 77830 RVA: 0x00752401 File Offset: 0x00750601
		public DateTime DateRemoved { get; set; }

		// Token: 0x06013007 RID: 77831 RVA: 0x0075240A File Offset: 0x0075060A
		public SharedWithMeRemovedItem()
		{
		}

		// Token: 0x06013008 RID: 77832 RVA: 0x00752412 File Offset: 0x00750612
		public SharedWithMeRemovedItem(Guid siteId, Guid webId, Guid uniqueId, DateTime dateRemoved)
		{
			this.SiteId = siteId;
			this.WebId = webId;
			this.UniqueId = uniqueId;
			this.DateRemoved = dateRemoved;
		}

		// Token: 0x06013009 RID: 77833 RVA: 0x00752438 File Offset: 0x00750638
		public static List<SharedWithMeRemovedItem> GetListOfRemovedItems(SPWeb currentWeb)
		{
			string text = currentWeb.Properties["SharedWithRemovedItems"];
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			List<SharedWithMeRemovedItem> list;
			if (!string.IsNullOrEmpty(text))
			{
				list = javaScriptSerializer.Deserialize<List<SharedWithMeRemovedItem>>(text);
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SharedWithMeRemovedItem.DeserializeWebProperty: Found existing property on the web with " + list.Count + " items.");
			}
			else
			{
				list = new List<SharedWithMeRemovedItem>();
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveSharedWithMeItem: No existing property on the web for list of removed SWM items. Creating a new property.");
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].DateRemoved < DateTime.UtcNow.AddDays(-1.0))
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveSharedWithMeItem: Removing expired item from list of removed SWM items.");
					list.RemoveAt(i--);
				}
			}
			return list;
		}

		// Token: 0x0601300A RID: 77834 RVA: 0x00752508 File Offset: 0x00750708
		public static void SetListOfRemovedItems(SPWeb currentWeb, List<SharedWithMeRemovedItem> removedItems)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			currentWeb.Properties["SharedWithRemovedItems"] = javaScriptSerializer.Serialize(removedItems);
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				currentWeb.Properties.Update();
			}
		}

		// Token: 0x0400C725 RID: 50981
		private const string SharedWithRemovedItems = "SharedWithRemovedItems";

		// Token: 0x0400C726 RID: 50982
		private const int SharedWithMeExpireTimeInDays = 1;
	}
}
