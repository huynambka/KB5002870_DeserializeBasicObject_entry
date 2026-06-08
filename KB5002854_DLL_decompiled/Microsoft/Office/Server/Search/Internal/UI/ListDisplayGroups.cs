using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListDisplayGroups : ScopesPageBase, IPostBackEventHandler
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelError;

	protected BreadcrumbSection breadcrumbs;

	protected ToolBar PagingToolBar;

	protected SPGridViewPager Pager;

	protected ToolBarButton newDisplayGroupButton;

	protected ToolBarButton refreshButton;

	protected ToolBarButton viewScopes;

	protected SPGridView gridViewListScopes;

	private bool fSiteSettingsUpgraded;

	private static string DeleteText = "delete";

	private void Page_Load(object sender, EventArgs e)
	{
		try
		{
			string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_DisplayGroups_Text));
			pageTitle.Text = text;
			pageHeader.Text = text;
			AddBreadcrumbs(breadcrumbs, ScopesPageType.ListDisplayGroups, 0);
			SPWeb rootWeb = SPContext.Current.Site.RootWeb;
			if (rootWeb != null && rootWeb.AllProperties.Contains("SRCH_ENH_FTR_SCOPE") && (int)rootWeb.AllProperties["SRCH_ENH_FTR_SCOPE"] == 0)
			{
				pageLevelError.EncodedErrorText = StringResourceManager.GetString(LocStringId.Scopes_Error_EnhancedSrch_Disabled);
				return;
			}
			SiteSettings siteSettings = new SiteSettings(SPContext.Current.Site);
			if (siteSettings.GetUpgradeStatus() == SiteSettingsUpgradeStatus.UpgradeComplete)
			{
				fSiteSettingsUpgraded = true;
			}
			viewScopes.NavigateUrl = "viewscopes.aspx";
			viewScopes.Text = StringResourceManager.GetString(LocStringId.ViewScopes_PageTitle_Text);
			refreshButton.NavigateUrl = SPUtility.OriginalServerRelativeRequestUrl;
			refreshButton.Text = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_Refresh_Text);
			refreshButton.ToolTip = refreshButton.Text;
			newDisplayGroupButton.NavigateUrl = "scopedisplaygroup.aspx";
			newDisplayGroupButton.Text = StringResourceManager.GetString(LocStringId.ViewScopes_Toolbar_NewDisplayGroup_Text);
			if (fSiteSettingsUpgraded)
			{
				((Control)(object)newDisplayGroupButton).Visible = false;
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
		gridViewListScopes.AllowGrouping = false;
		((Control)(object)gridViewListScopes).EnableViewState = false;
		((GridView)(object)gridViewListScopes).PagerSettings.Mode = PagerButtons.Numeric;
		((GridView)(object)gridViewListScopes).PagerSettings.PageButtonCount = 10;
		((GridView)(object)gridViewListScopes).PageIndexChanging += PageIndexChanging;
		if (!isPostBack)
		{
			ScopesUtilities.EnsureConsumer(base.ScopesManager);
			DataTable listDisplayGroups = ScopesUtilities.GetListDisplayGroups(base.ScopesManager);
			((BaseDataBoundControl)(object)gridViewListScopes).DataSource = listDisplayGroups;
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
		int num = eventArgument.IndexOf(";");
		if (-1 == num)
		{
			return;
		}
		string a = eventArgument.Substring(0, num);
		int num2 = int.Parse(eventArgument.Substring(num + 1), CultureInfo.InvariantCulture);
		Uri siteUrl = new Uri(SPContext.Current.Site.Url);
		if (string.Equals(a, DeleteText, StringComparison.OrdinalIgnoreCase))
		{
			foreach (ScopeDisplayGroup item in base.ScopesManager.GetDisplayGroupsForSite(siteUrl))
			{
				if (item.ID == num2)
				{
					item.Delete();
					break;
				}
			}
		}
		SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)64, HttpContext.Current);
	}
}
