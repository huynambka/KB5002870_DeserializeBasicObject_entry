using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.UserProfiles;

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
		string text = ((StringDictionary)(object)currentWeb.Properties)["SharedWithRemovedItems"];
		List<SharedWithMeRemovedItem> list = null;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		if (!string.IsNullOrEmpty(text))
		{
			list = javaScriptSerializer.Deserialize<List<SharedWithMeRemovedItem>>(text);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SharedWithMeRemovedItem.DeserializeWebProperty: Found existing property on the web with " + list.Count + " items.");
		}
		else
		{
			list = new List<SharedWithMeRemovedItem>();
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveSharedWithMeItem: No existing property on the web for list of removed SWM items. Creating a new property.");
		}
		checked
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].DateRemoved < DateTime.UtcNow.AddDays(-1.0))
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveSharedWithMeItem: Removing expired item from list of removed SWM items.");
					list.RemoveAt(i--);
				}
			}
			return list;
		}
	}

	public static void SetListOfRemovedItems(SPWeb currentWeb, List<SharedWithMeRemovedItem> removedItems)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		((StringDictionary)(object)currentWeb.Properties)["SharedWithRemovedItems"] = javaScriptSerializer.Serialize(removedItems);
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			currentWeb.Properties.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
