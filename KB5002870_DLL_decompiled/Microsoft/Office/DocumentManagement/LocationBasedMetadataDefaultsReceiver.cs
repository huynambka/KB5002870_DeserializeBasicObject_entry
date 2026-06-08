using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement;

internal class LocationBasedMetadataDefaultsReceiver : SPItemEventReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdded(SPItemEventProperties properties)
	{
		if (properties != null && properties.ListItem != null && properties.List != null)
		{
			SPListItem listItem = properties.ListItem;
			SPWeb web = listItem.Web;
			MetadataDefaults metadataDefaults = new MetadataDefaults(properties.List);
			string url = listItem.Url;
			string folderPath = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, url.Substring(0, url.LastIndexOf('/')));
			if (metadataDefaults.HasFieldDefaults(folderPath) && metadataDefaults.ApplyDefaults(listItem, properties.List.Fields))
			{
				listItem.SystemUpdate(false);
			}
		}
	}
}
