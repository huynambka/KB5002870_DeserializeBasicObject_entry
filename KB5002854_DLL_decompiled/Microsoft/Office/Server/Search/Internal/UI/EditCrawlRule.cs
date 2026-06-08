using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Internal.UI.WebControls;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditCrawlRule : SearchApplicationAdminPageBase
{
	protected PageLevelError pageLevelWarning;

	protected EditCrawlRuleControl editCrawlRuleControl;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelError;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected Button BtnOkBottom;

	protected Button BtnCancelBottom;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		editCrawlRuleControl.SearchApp = base.CurrentSearchApplication;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string value = ((Page)(object)this).Request.QueryString["path"];
		if (string.IsNullOrEmpty(value))
		{
			string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_AddPageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			pageTitle.Text = text;
			pageHeader.Text = text;
		}
		else
		{
			string text2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_PageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			pageTitle.Text = text2;
			pageHeader.Text = text2;
		}
		if (StringSupport.StringCompareInvariantCulture(SPAlternateUrl.ContextUri.Scheme, "https", ignoreCase: true) != 0)
		{
			pageLevelWarning.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SvrAdminGeneral_SSL_Not_Used_Warning);
		}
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
		editCrawlRuleControl.Commit();
		if (((Page)(object)this).IsValid)
		{
			SPUtility.Redirect(FormatPageUrlWithSSAId("managecrawlrules.aspx?start=" + editCrawlRuleControl.StartAt), (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs args)
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("managecrawlrules.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}
}
