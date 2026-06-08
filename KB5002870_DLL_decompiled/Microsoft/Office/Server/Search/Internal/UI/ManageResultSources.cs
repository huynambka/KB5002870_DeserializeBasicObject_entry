using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI.WebControls;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageResultSources : SearchObjectAdminPageBase, IPostBackEventHandler
{
	private const string UpgradeWithRedirectPostParam = "upgrade=";

	protected PageLevelError pageLevelError;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Literal pageDescription;

	protected ManageResultSourcesControl manageResultSources;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override bool IsSiteSettingsUpgradeRequired()
	{
		return true;
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
		if (!_PageLevel.HasValue)
		{
			ErrorUtility.RedirectToStandardErrorPage(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.IncorrectSearchObjectLevel), new object[1] { string.Empty }));
			return;
		}
		manageResultSources.objectOwner = _PageOwner;
		if (_PageLevel.Value == SearchObjectLevel.Ssa)
		{
			manageResultSources.ssa = _SearchApplication as SearchServiceApplication;
			manageResultSources.editPageWithLevel = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl("EditResultSourceSSA.aspx?" + base.PageLevelParam, _SearchApplication as SearchServiceApplication);
		}
		else
		{
			manageResultSources.ssaProxy = _SearchApplication as SearchServiceApplicationProxy;
			manageResultSources.editPageWithLevel = "EditResultSource.aspx?" + base.PageLevelParam;
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		((LayoutsPageBase)this).OnLoad(args);
		if (_PageLevel.Value == SearchObjectLevel.Ssa)
		{
			SearchServiceApplication searchServiceApplication = _SearchApplication as SearchServiceApplication;
			pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManageResultSourcesSSA_PageTitle_Text), new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
			pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManageResultSourcesSSA_PageTitle_Text), new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
			string text = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={{{2}}}", new object[3]
			{
				"viewscopes.aspx",
				"appid",
				((SPPersistedObject)searchServiceApplication).Id.ToString()
			});
			pageDescription.Text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManageResultSources_Description_Clickable_Label), new object[1] { text });
		}
		else
		{
			pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultSources_PageTitle_Text));
			pageHeader.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultSources_PageTitle_Text));
			if (_PageLevel.Value != SearchObjectLevel.SPSiteSubscription)
			{
				string text2 = "viewscopes.aspx";
				pageDescription.Text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManageResultSources_Description_Clickable_Label), new object[1] { "javascript:UpgradeSiteSettingsWithRedirect('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "');" });
			}
		}
		if (S2LeftNav_CentralAdmin != null && S2LeftNav_Searchfarmdashboard != null && S2LeftNav_Dashboard != null && Diagnostics != null && CrawlContent != null && QueriesAndResults != null && S2LeftNav_Searchfarmdashboard_Item != null)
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
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (!string.IsNullOrEmpty(eventArgument) && eventArgument.StartsWith("upgrade=", StringComparison.OrdinalIgnoreCase))
		{
			string redirectLink = eventArgument.Remove(0, "upgrade=".Length);
			UpgradeSiteSettingsWithRedirect(redirectLink, (SPRedirectFlags)69);
		}
	}
}
