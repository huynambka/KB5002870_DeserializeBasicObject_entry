using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ScorecardPreview15 : ItemPreview15
{
	public ClientWebPart ppsscorecardpreview_webpart;

	private void GetScorecardItem(string siteLocation, string itemLocation, string listName)
	{
		ppsscorecardpreview_webpart.Title = ItemPreview15.GetItemTitle(siteLocation, itemLocation, listName);
		ppsscorecardpreview_webpart.LocationUrl = SPHttpUtility.HtmlEncode(itemLocation);
		MasterPage master = ((Control)(object)this).Page.Master;
		master?.FindControl("PlaceHolderPageTitle")?.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(ppsscorecardpreview_webpart.Title)));
		PlaceholderHider.HideSuperfluousPlaceholders(master.Controls, new List<string> { "PlaceHolderPageTitle", "PlaceHolderMain", "PlaceHolderAdditionalPageHead" });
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
				siteLocation = ItemPreview15.GetSiteLocation(values[0]);
			}
			values = queryString.GetValues("ItemLocation");
			string listName = "";
			if (values != null && values.Length > 0)
			{
				itemLocation = values[0];
				listName = ItemPreview15.GetListName(itemLocation);
			}
			GetScorecardItem(siteLocation, itemLocation, listName);
		}
	}
}
