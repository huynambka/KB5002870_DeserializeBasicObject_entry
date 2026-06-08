using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListServerNameMappings : SearchApplicationAdminPageBase, IPostBackEventHandler
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected SPGridView mappingGrid;

	protected ToolBarButton createToolbarButton;

	protected MenuItemTemplate editMenuItemTemplate;

	protected MenuItemTemplate deleteMenuItemTemplate;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (base.IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ListServerNameMappings_PageTitle_Label), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageTitle.Text = text;
		pageHeader.Text = text;
		editMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ListServerNameMappings_EditMenuItem_Label);
		deleteMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ListServerNameMappings_DeleteMenuItem_Label);
		createToolbarButton.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ListServerNameMappings_CreateToolbarButtton_Label);
		createToolbarButton.ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ListServerNameMappings_CreateToolbarButtton_Label);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("indexAddress"));
		dataTable.Columns.Add(new DataColumn("displayAddress"));
		dataTable.Columns.Add(new DataColumn("editUrl"));
		dataTable.Columns.Add(new DataColumn("deleteUrl"));
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)5, HttpContext.Current, "ErrorText=" + SPEncode.UrlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSSPSettings_SSPNotCreated_Error)));
			return;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(searchServiceApplication);
		string postBackEventReference = ((Page)(object)this).ClientScript.GetPostBackEventReference((Control)(object)this, "%1");
		foreach (CrawlMapping crawlMapping in content.CrawlMappings)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["indexAddress"] = crawlMapping.Source.ToString();
			dataRow["displayAddress"] = crawlMapping.Target.ToString();
			dataRow["editUrl"] = FormatPageUrlWithSSAId("addservernamemappings.aspx?source=" + SPHttpUtility.UrlKeyValueEncode(crawlMapping.Source.ToString()));
			dataRow["deleteUrl"] = postBackEventReference.Replace("%1", "delete;" + SPHttpUtility.EcmaScriptStringLiteralEncode(crawlMapping.Source.ToString()));
			dataTable.Rows.Add(dataRow);
		}
		((BaseDataBoundControl)(object)mappingGrid).DataSource = dataTable;
		((Control)(object)mappingGrid).DataBind();
	}

	protected void OnClickNewMapping(object sender, EventArgs e)
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("addservernamemappings.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}

	void IPostBackEventHandler.RaisePostBackEvent(string argsString)
	{
		if (!string.IsNullOrEmpty(argsString))
		{
			int num = argsString.IndexOf(';');
			if (num != -1)
			{
				string text = argsString.Substring(0, num);
				string text2 = argsString.Substring(num + 1);
				if (!string.IsNullOrEmpty(text2))
				{
					SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
					if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
					{
						SPUtility.Redirect("error.aspx", (SPRedirectFlags)5, HttpContext.Current, "ErrorText=" + SPEncode.UrlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSSPSettings_SSPNotCreated_Error)));
						return;
					}
					Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(searchServiceApplication);
					CrawlMapping crawlMapping = content.CrawlMappings[new Uri(text2)];
					string text3;
					if ((text3 = text) != null && text3 == "delete")
					{
						crawlMapping.Delete();
					}
				}
			}
		}
		SPUtility.Redirect(FormatPageUrlWithSSAId("listservernamemappings.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}
}
