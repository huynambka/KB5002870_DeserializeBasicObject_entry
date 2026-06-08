using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ItemPreview15 : LayoutsPageBase
{
	protected static string GetSiteLocation(string paramValue)
	{
		string text = paramValue;
		if (text != null)
		{
			string text2 = "";
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				text2 = SPContext.Current.Site.Url;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text = text.Replace(text2, "").TrimStart('/');
			}
		}
		return text;
	}

	protected static string GetListName(string itemLocation)
	{
		string text = "";
		if (itemLocation != null)
		{
			int length = itemLocation.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
			text = itemLocation.Substring(0, length);
			length = text.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
			if (length >= 0 && length < text.Length)
			{
				text = text.Substring(length + 1);
			}
		}
		return text;
	}

	protected static string GetItemTitle(string siteLocation, string itemLocation, string listName)
	{
		string result = "";
		try
		{
			SPListItem listItem = SPContext.Current.Web.GetListItem(itemLocation);
			if (listItem != null)
			{
				result = listItem.Title;
			}
		}
		catch
		{
			return result;
		}
		return result;
	}
}
