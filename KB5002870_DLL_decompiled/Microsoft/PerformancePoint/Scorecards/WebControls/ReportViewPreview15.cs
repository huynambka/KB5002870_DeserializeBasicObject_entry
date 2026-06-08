using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.Common;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ReportViewPreview15 : ItemPreview15
{
	public ClientWebPart ppsreportpreview_webpart;

	private void GetReportItem(string siteLocation, string itemLocation, string listName)
	{
		ppsreportpreview_webpart.Title = ItemPreview15.GetItemTitle(siteLocation, itemLocation, listName);
		ppsreportpreview_webpart.LocationUrl = SPHttpUtility.HtmlEncode(itemLocation);
		MasterPage master = ((Control)(object)this).Page.Master;
		if (master != null)
		{
			master.FindControl("PlaceHolderPageTitle")?.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(ppsreportpreview_webpart.Title)));
			PlaceholderHider.HideSuperfluousPlaceholders(master.Controls, new List<string> { "PlaceHolderPageTitle", "PlaceHolderMain", "PlaceHolderAdditionalPageHead" });
		}
	}

	private void CreateClientConsumerRecord()
	{
		ClientConsumerRecord clientConsumerRecord = new ClientConsumerRecord();
		XmlSerializableDictionary<string, string> val = new XmlSerializableDictionary<string, string>();
		((Dictionary<string, string>)(object)val).Add(ScriptConstants.OpenInNewWindowKey, "True");
		clientConsumerRecord.ViewState = val;
		ClientConsumerRecord clientConsumerRecord2 = clientConsumerRecord;
		ppsreportpreview_webpart.LoadClientViewState((Dictionary<string, string>)(object)clientConsumerRecord2.ViewState);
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
			GetReportItem(siteLocation, itemLocation, listName);
			CreateClientConsumerRecord();
		}
	}
}
