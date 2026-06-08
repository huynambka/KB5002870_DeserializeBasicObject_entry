using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.Central;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchCenterSettings : SearchApplicationAdminPageBase
{
	protected InputFormTextBox TextBoxUrl;

	protected Button ButtonCancel;

	protected Button ButtonSave;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnInit(EventArgs e)
	{
		if (!(SPContext.Current.Site.WebApplication is SPAdministrationWebApplication))
		{
			ULS.SendTraceTag(1922388u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Site is not central admin.");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SearchObjectAccessChecker.CheckParentFarmRights(base.CurrentSearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
	}

	protected override void OnLoad(EventArgs e)
	{
		DataVerification.ThrowIfNull(TextBoxUrl, "TextBoxUrl");
		DataVerification.ThrowIfNull(ButtonCancel, "ButtonCancel");
		DataVerification.ThrowIfNull(ButtonSave, "ButtonSave");
		CssRegistration.Register("Themable/layouts.css");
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
		if (((Page)(object)this).IsPostBack)
		{
			SPUtility.ValidateFormDigest();
		}
		else if ((SPPersistedObject)(object)base.CurrentSearchApplication != (SPPersistedObject)null)
		{
			((TextBox)(object)TextBoxUrl).Text = base.CurrentSearchApplication.SearchCenterUrl;
		}
		((Page)(object)this).SetFocus((Control)(object)TextBoxUrl);
		base.OnLoad(e);
	}

	protected void ButtonSave_Click(object sender, EventArgs e)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(base.CurrentSearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		string text = ((TextBox)(object)TextBoxUrl).Text;
		if ((SPPersistedObject)(object)base.CurrentSearchApplication != (SPPersistedObject)null && text != null)
		{
			text = text.Trim().TrimEnd('/');
			base.CurrentSearchApplication.SearchCenterUrl = text;
			((SPPersistedObject)base.CurrentSearchApplication).Update();
		}
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                     var ret ='refreshpanel()';\r\n                     window.frameElement.commonModalDialogClose(1, ret);\r\n                     </script>", addScriptTags: false);
		}
		else
		{
			Redirect();
		}
	}

	protected void ButtonCancel_Click(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">\r\n                     if(null!=window.frameElement) window.frameElement.cancelPopUp();\r\n                     </script>", addScriptTags: false);
		}
		else
		{
			Redirect();
		}
	}

	private void Redirect()
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("/searchadministration.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}
}
