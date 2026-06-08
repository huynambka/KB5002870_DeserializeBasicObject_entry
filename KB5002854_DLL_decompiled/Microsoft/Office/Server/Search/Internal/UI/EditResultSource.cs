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
public class EditResultSource : SearchObjectAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelWarning;

	protected HtmlGenericControl sourceInfoSection;

	protected EditResultSourceControl editResultSources;

	protected SPPageStatusSetter pageStatus;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
		if (!_PageLevel.HasValue)
		{
			ErrorUtility.RedirectToStandardErrorPage(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.IncorrectSearchObjectLevel), new object[1] { string.Empty }));
			return;
		}
		SearchObjectOwner pageOwner = _PageOwner;
		editResultSources.objectOwner = pageOwner;
		if (_PageLevel.Value == SearchObjectLevel.Ssa)
		{
			editResultSources.ssa = _SearchApplication as SearchServiceApplication;
		}
		else
		{
			editResultSources.ssaProxy = _SearchApplication as SearchServiceApplicationProxy;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		ResultSourcePageMode pageControlValues = CalculatePageMode();
		SetPageControlValues(pageControlValues);
		SetPageStatus(pageControlValues);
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

	private void SetPageStatus(ResultSourcePageMode pageMode)
	{
		if (pageMode == ResultSourcePageMode.AddSourceMode || pageMode == ResultSourcePageMode.CopySourceMode)
		{
			if (_PageLevel == SearchObjectLevel.SPSite)
			{
				string text = ((SPAlternateUrl.ContextUri != null) ? SPAlternateUrl.ContextUri.ToString() : string.Empty);
				string pageLevelParam = SearchObjectAdminPageBase.GetPageLevelParam(SearchObjectLevel.SPSite);
				string pageLevelParam2 = SearchObjectAdminPageBase.GetPageLevelParam(SearchObjectLevel.SPWeb);
				text = text.Replace(pageLevelParam, pageLevelParam2);
				string text2 = "<a href='" + HttpEncodingUtility.HtmlAttributeEncode(text) + "'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditResultSource_SiteLevel_WarningLink)) + "</a>";
				string text3 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditResultSource_SiteLevel_Warning), new object[1] { text2 });
				pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.EditResultSource_StatusTitle), text3, (SPPageStatusColor)0);
			}
			else if (_PageLevel == SearchObjectLevel.SPSiteSubscription)
			{
				pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.EditResultSource_StatusTitle), StringResourceManager.GetString(LocStringId.EditResultSource_TenantLevel_Warning), (SPPageStatusColor)0);
			}
			else if (_PageLevel == SearchObjectLevel.Ssa)
			{
				pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.EditResultSource_StatusTitle), StringResourceManager.GetString(LocStringId.EditResultSource_SSALevel_Warning), (SPPageStatusColor)0);
			}
		}
	}

	private void SetPageControlValues(ResultSourcePageMode pageMode)
	{
		switch (pageMode)
		{
		case ResultSourcePageMode.ViewSourceMode:
			if (_PageLevel.Value == SearchObjectLevel.Ssa)
			{
				SearchServiceApplication searchServiceApplication2 = _SearchApplication as SearchServiceApplication;
				pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ViewResultSourceSSA_PageTitle_Text), new object[1] { ((SPPersistedObject)searchServiceApplication2).Name }));
				pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ViewResultSourceSSA_PageTitle_Text), new object[1] { ((SPPersistedObject)searchServiceApplication2).Name }));
			}
			else
			{
				pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ViewResultSource_PageTitle_Text));
				pageHeader.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ViewResultSource_PageTitle_Text));
			}
			pageLevelWarning.ErrorText = StringResourceManager.GetString(LocStringId.EditResultSource_ViewCredentialsWarning_Text);
			sourceInfoSection.Visible = false;
			return;
		case ResultSourcePageMode.TestSourceMode:
			pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.TestResultSource_PageTitle_Text));
			pageHeader.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.TestResultSource_PageTitle_Text));
			sourceInfoSection.Visible = false;
			return;
		case ResultSourcePageMode.EditSourceMode:
			if (_PageLevel.Value == SearchObjectLevel.Ssa)
			{
				SearchServiceApplication searchServiceApplication = _SearchApplication as SearchServiceApplication;
				pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditResultSourceSSA_PageTitle_Text), new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
				pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.EditResultSourceSSA_PageTitle_Text), new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
			}
			else
			{
				pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditResultSource_PageTitle_Text));
				pageHeader.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditResultSource_PageTitle_Text));
			}
			return;
		}
		if (_PageLevel.Value == SearchObjectLevel.Ssa)
		{
			SearchServiceApplication searchServiceApplication3 = _SearchApplication as SearchServiceApplication;
			pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.AddResultSourceSSA_PageTitle_Text), new object[1] { ((SPPersistedObject)searchServiceApplication3).Name }));
			pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.AddResultSourceSSA_PageTitle_Text), new object[1] { ((SPPersistedObject)searchServiceApplication3).Name }));
		}
		else
		{
			pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.AddResultSource_PageTitle_Text));
			pageHeader.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.AddResultSource_PageTitle_Text));
		}
		if (pageMode == ResultSourcePageMode.CopySourceMode)
		{
			pageLevelWarning.ErrorText = StringResourceManager.GetString(LocStringId.EditResultSource_CopyCredentialsWarning_Text);
		}
	}

	private ResultSourcePageMode CalculatePageMode()
	{
		string value = ((Page)(object)this).Request.QueryString["sourceid"];
		string value2 = ((Page)(object)this).Request.QueryString["copymode"];
		string value3 = ((Page)(object)this).Request.QueryString["view"];
		string value4 = ((Page)(object)this).Request.QueryString["test"];
		if (!string.IsNullOrEmpty(value))
		{
			if (!string.IsNullOrEmpty(value2))
			{
				return ResultSourcePageMode.CopySourceMode;
			}
			if (!string.IsNullOrEmpty(value3))
			{
				return ResultSourcePageMode.ViewSourceMode;
			}
			if (!string.IsNullOrEmpty(value4))
			{
				return ResultSourcePageMode.TestSourceMode;
			}
			return ResultSourcePageMode.EditSourceMode;
		}
		return ResultSourcePageMode.AddSourceMode;
	}
}
