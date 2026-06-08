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
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchApplicationViewScopesPage : SearchApplicationScopesPageBase, IPostBackEventHandler
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelError;

	protected ToolBar PagingToolBar;

	protected SPGridViewPager Pager;

	protected ToolBarButton newScopeButton;

	protected ToolBarButton refreshButton;

	protected SPGridView gridViewListScopes;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private void Page_Load(object sender, EventArgs e)
	{
		try
		{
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
			string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ViewScopes_Central_PageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			pageTitle.Text = text;
			pageHeader.Text = text;
			SPWeb rootWeb = SPContext.Current.Site.RootWeb;
			if (rootWeb != null && rootWeb.AllProperties.Contains("SRCH_ENH_FTR_SCOPE") && (int)rootWeb.AllProperties["SRCH_ENH_FTR_SCOPE"] == 0)
			{
				pageLevelError.EncodedErrorText = StringResourceManager.GetString(LocStringId.Scopes_Error_EnhancedSrch_Disabled);
				return;
			}
			newScopeButton.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("scope.aspx", (IBackupRestore)(object)base.CurrentSearchApplication);
			newScopeButton.Text = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_NewScope_Text);
			newScopeButton.ToolTip = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_NewScope_ToolTip);
			((Control)(object)newScopeButton).Visible = false;
			refreshButton.NavigateUrl = SPUtility.OriginalServerRelativeRequestUrl;
			refreshButton.Text = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_Refresh_Text);
			refreshButton.ToolTip = refreshButton.Text;
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScopesUtilities.AddScriptToPage(((Control)(object)this).Page, (Control)(object)this);
		InitializeGridView(isPostBack: false);
	}

	private void PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
		((GridView)(object)gridViewListScopes).PageIndex = e.NewPageIndex;
		((Control)(object)gridViewListScopes).DataBind();
		((GridView)(object)gridViewListScopes).PageIndex = e.NewPageIndex;
	}

	private void InitializeGridView(bool isPostBack)
	{
		((GridView)(object)gridViewListScopes).AutoGenerateColumns = false;
		((GridView)(object)gridViewListScopes).AllowSorting = false;
		gridViewListScopes.AllowGrouping = true;
		((Control)(object)gridViewListScopes).EnableViewState = false;
		((GridView)(object)gridViewListScopes).PagerSettings.Mode = PagerButtons.Numeric;
		((GridView)(object)gridViewListScopes).PagerSettings.PageButtonCount = 10;
		((GridView)(object)gridViewListScopes).PageIndexChanging += PageIndexChanging;
		((GridView)(object)gridViewListScopes).EmptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ViewScopes_EmptyDataText));
		if (!isPostBack)
		{
			DataTable dataTable = ScopesUtilities.CreateScopesDataTable(bSiteAdmin: false);
			ScopesUtilities.GetListScopes(dataTable, base.ScopesManager, base.CurrentSearchApplication);
			((BaseDataBoundControl)(object)gridViewListScopes).DataSource = dataTable;
			((Control)(object)gridViewListScopes).DataBind();
			gridViewListScopes.DataBoundHasBeenRaised = true;
			if (PagingToolBar != null && Pager != null)
			{
				((Control)(object)Pager).Visible = gridViewListScopes != null && (((GridView)(object)gridViewListScopes).PageIndex > 0 || ((GridView)(object)gridViewListScopes).PageIndex < ((GridView)(object)gridViewListScopes).PageCount - 1);
			}
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		ScopesUtilities.ProcessCallBackEvents(eventArgument, base.ScopesManager);
		SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)64, HttpContext.Current);
	}
}
