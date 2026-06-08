using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ViewScopesPage : ScopesPageBase, IPostBackEventHandler
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelError;

	protected BreadcrumbSection breadcrumbs;

	protected ToolBar PagingToolBar;

	protected SPGridViewPager Pager;

	protected ToolBarButton newScopeButton;

	protected ToolBarButton refreshButton;

	protected ToolBarButton listDisplayGroupLink;

	protected SPGridView gridViewListScopes;

	private bool fSiteSettingsUpgraded;

	private void Page_Load(object sender, EventArgs e)
	{
		try
		{
			if (SPContext.Current != null)
			{
				UserVerification.ThrowIfNotSiteAuditor(SPContext.Current.Site);
			}
			string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ViewScopes_PageTitle_Text));
			pageTitle.Text = text;
			pageHeader.Text = text;
			AddBreadcrumbs(breadcrumbs, ScopesPageType.ViewScopes, 0);
			SPWeb rootWeb = SPContext.Current.Site.RootWeb;
			SiteSettings siteSettings = new SiteSettings(SPContext.Current.Site);
			if (siteSettings.GetUpgradeStatus() == SiteSettingsUpgradeStatus.UpgradeComplete)
			{
				fSiteSettingsUpgraded = true;
			}
			if (rootWeb != null && rootWeb.AllProperties.Contains("SRCH_ENH_FTR_SCOPE") && (int)rootWeb.AllProperties["SRCH_ENH_FTR_SCOPE"] == 0)
			{
				pageLevelError.EncodedErrorText = StringResourceManager.GetString(LocStringId.Scopes_Error_EnhancedSrch_Disabled);
				return;
			}
			newScopeButton.NavigateUrl = "scope.aspx";
			newScopeButton.Text = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_NewScope_Text);
			newScopeButton.ToolTip = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_NewScope_ToolTip);
			if (fSiteSettingsUpgraded)
			{
				((Control)(object)newScopeButton).Visible = false;
			}
			refreshButton.NavigateUrl = SPUtility.OriginalServerRelativeRequestUrl;
			refreshButton.Text = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_Refresh_Text);
			refreshButton.ToolTip = refreshButton.Text;
			listDisplayGroupLink.NavigateUrl = "listdisplaygroups.aspx";
			listDisplayGroupLink.Text = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_DisplayGroups_Text);
			if (fSiteSettingsUpgraded)
			{
				((Control)(object)listDisplayGroupLink).Visible = false;
			}
			if (SPContext.Current.Site.WebApplication is SPAdministrationWebApplication)
			{
				DisplayError(StringResourceManager.GetString(LocStringId.SearchAdmin_AdminSite_Warning_Text), canRetry: false);
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
	}

	private void DisplayError(string message, bool canRetry)
	{
		pageLevelError.ErrorText = message;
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
			ScopesUtilities.EnsureConsumer(base.ScopesManager);
			DataTable dataTable = ScopesUtilities.CreateScopesDataTable(bSiteAdmin: false);
			ScopesUtilities.GetListSiteAdminScopes(dataTable, base.ScopesManager, fSiteSettingsUpgraded);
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
