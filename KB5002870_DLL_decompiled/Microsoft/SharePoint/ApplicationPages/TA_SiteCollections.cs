using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class TA_SiteCollections : TenantAdminPageBase, IPostBackEventHandler
{
	protected SPGridView SPGridView1;

	protected DataTable Sites;

	protected DataView StatsView;

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.Ribbon.js", false, true);
		string text = "function _init() { SP.Ribbon.TenantAdmin.TenantAdminPageComponent.initialize(); }\r\nExecuteOrDelayUntilScriptLoaded(_init, \"SP.Ribbon.js\");";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), ((Control)(object)this).ClientID, text);
		SPRibbon current = SPRibbon.GetCurrent((Page)(object)this);
		if (current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.SiteCollections");
			((Ribbon)(object)current).InitialTabId = "Ribbon.SiteCollections";
			((Ribbon)(object)current).Minimized = false;
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		Sites = GetNewDataSet();
		PopulateStats(Sites);
		StatsView = new DataView(Sites);
		((BaseDataBoundControl)(object)SPGridView1).DataSource = StatsView;
		((Control)(object)SPGridView1).DataBind();
		foreach (GridViewRow row in ((GridView)(object)SPGridView1).Rows)
		{
			row.Attributes.Add("onclick", "javascript:TRClick(this);");
			row.Attributes.Add("onmouseover", "javascript:TROnMouseOver(this);");
			row.Attributes.Add("onmouseout", "javascript:TROnMouseOut(this);");
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
	}

	public static DataTable GetNewDataSet()
	{
		DataTable dataTable = new DataTable("Sites");
		dataTable.Columns.Add("Url", typeof(string));
		dataTable.Columns.Add("Manage", typeof(string));
		return dataTable;
	}

	private void PopulateStats(DataTable SitesToPopulate)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		foreach (SPSite item in (SPBaseCollection)SPContext.Current.SiteSubscription.Sites)
		{
			SPSite val = item;
			if (val != null && val.ID != SPContext.Current.Site.ID)
			{
				DataRow dataRow = SitesToPopulate.NewRow();
				dataRow["Url"] = val.Url;
				dataRow["Manage"] = val.Url + "/" + SPUtility.GetLayoutsFolder(val) + "/settings.aspx";
				SitesToPopulate.Rows.Add(dataRow);
				val.Dispose();
			}
		}
	}
}
