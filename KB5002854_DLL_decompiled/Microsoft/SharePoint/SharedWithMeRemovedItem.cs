using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SharedWithMeRemovedItem
{
	private const string SharedWithRemovedItems = "SharedWithRemovedItems";

	private const int SharedWithMeExpireTimeInDays = 1;

	public Guid SiteId { get; set; }

	public Guid WebId { get; set; }

	public Guid UniqueId { get; set; }

	public DateTime DateRemoved { get; set; }

	public SharedWithMeRemovedItem()
	{
	}

	public SharedWithMeRemovedItem(Guid siteId, Guid webId, Guid uniqueId, DateTime dateRemoved)
	{
		SiteId = siteId;
		WebId = webId;
		UniqueId = uniqueId;
		DateRemoved = dateRemoved;
	}

	public static List<SharedWithMeRemovedItem> GetListOfRemovedItems(SPWeb currentWeb)
	{
		string text = currentWeb.Properties["SharedWithRemovedItems"];
		List<SharedWithMeRemovedItem> list = null;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		if (!string.IsNullOrEmpty(text))
		{
			list = javaScriptSerializer.Deserialize<List<SharedWithMeRemovedItem>>(text);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SharedWithMeRemovedItem.DeserializeWebProperty: Found existing property on the web with " + list.Count + " items.");
		}
		else
		{
			list = new List<SharedWithMeRemovedItem>();
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveSharedWithMeItem: No existing property on the web for list of removed SWM items. Creating a new property.");
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].DateRemoved < DateTime.UtcNow.AddDays(-1.0))
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveSharedWithMeItem: Removing expired item from list of removed SWM items.");
				list.RemoveAt(i--);
			}
		}
		return list;
	}

	public static void SetListOfRemovedItems(SPWeb currentWeb, List<SharedWithMeRemovedItem> removedItems)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		currentWeb.Properties["SharedWithRemovedItems"] = javaScriptSerializer.Serialize(removedItems);
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
		{
			currentWeb.Properties.Update();
		}
	}
}
