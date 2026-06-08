using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Internal.UI.WebControls;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AddContentSource : SearchApplicationAdminPageBase
{
	protected AddContentSourceControl addContentSourceControl;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Button BtnOkBottom;

	protected Button BtnCancelBottom;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		addContentSourceControl.SearchApp = base.CurrentSearchApplication;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_PageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageTitle.Text = text;
		pageHeader.Text = text;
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
	}

	protected void BtnOk_Click(object sender, EventArgs args)
	{
		addContentSourceControl.Commit();
		if (((Page)(object)this).IsValid)
		{
			SPUtility.Redirect(FormatPageUrlWithSSAId("ListContentSources.aspx"), (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs args)
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("ListContentSources.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}
}
