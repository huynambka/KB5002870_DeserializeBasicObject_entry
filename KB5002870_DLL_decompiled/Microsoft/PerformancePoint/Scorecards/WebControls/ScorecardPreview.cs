using System;
using System.Collections.Specialized;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ScorecardPreview : ItemPreview
{
	public ClientWebPart ppsscorecardpreview_webpart;

	public string scorecardTitle;

	private void GetScorecardItem(string siteLocation, string itemLocation, string listName)
	{
		ppsscorecardpreview_webpart.Title = ItemPreview.GetItemTitle(siteLocation, itemLocation, listName);
		scorecardTitle = ppsscorecardpreview_webpart.Title;
		ppsscorecardpreview_webpart.LocationUrl = SPHttpUtility.HtmlEncode(itemLocation);
	}

	protected override void OnInit(EventArgs e)
	{
		ServerUtils.SetThreadCultures();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		NameValueCollection queryString = ((Page)(object)this).Request.QueryString;
		if (queryString != null && queryString.Count > 0)
		{
			string itemLocation = "";
			string[] values = queryString.GetValues("SiteLocation");
			string siteLocation = "";
			if (values != null && values.Length > 0)
			{
				siteLocation = ItemPreview.GetSiteLocation(values[0]);
			}
			values = queryString.GetValues("ItemLocation");
			string listName = "";
			if (values != null && values.Length > 0)
			{
				itemLocation = values[0];
				listName = ItemPreview.GetListName(itemLocation);
			}
			GetScorecardItem(siteLocation, itemLocation, listName);
		}
	}
}
