using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.Server.Library;

internal sealed class SharePointListItem : ISharePointListItem
{
	private SPLimitedWebPartManager manager;

	private SPFile File { get; set; }

	private SPWebPartManager UIManager { get; set; }

	private SPLimitedWebPartManager Manager
	{
		get
		{
			if (manager == null)
			{
				manager = File.GetLimitedWebPartManager(PersonalizationScope.Shared);
			}
			return manager;
		}
	}

	public static ISharePointListItem GetInstance(SPListItem sharePointItem)
	{
		return new SharePointListItem(sharePointItem.File, null);
	}

	public static ISharePointListItem GetInstance(SPFile file)
	{
		return new SharePointListItem(file, null);
	}

	public static ISharePointListItem GetInstance(SPListItem sharePointItem, SPWebPartManager webPartManager)
	{
		return new SharePointListItem(sharePointItem.File, webPartManager);
	}

	private SharePointListItem(SPFile sharePointFile, SPWebPartManager webPartManager)
	{
		File = sharePointFile;
		UIManager = webPartManager;
	}

	public IEnumerable<WebPart> WebPartList()
	{
		List<WebPart> list = new List<WebPart>();
		if (UIManager != null)
		{
			foreach (WebPart webPart in ((WebPartManager)(object)UIManager).WebParts)
			{
				list.Add(webPart);
			}
		}
		else if (Manager != null)
		{
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)Manager.WebParts)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void DeleteWebPart(WebPart webPart)
	{
		DeleteWebParts(webPart);
	}

	public void DeleteWebParts(params WebPart[] webPartsToRemove)
	{
		if (Manager != null)
		{
			foreach (WebPart webPart in webPartsToRemove)
			{
				Manager.DeleteWebPart(webPart);
			}
			File.Update();
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["PS_WebPartList"] = null;
			}
		}
	}
}
