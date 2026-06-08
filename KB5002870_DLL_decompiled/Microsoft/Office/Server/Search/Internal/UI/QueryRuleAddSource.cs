using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QueryRuleAddSource : SearchObjectAdminPageBase
{
	protected DropDownList federatedSources;

	protected InputFormTextBox sourceControlHidden;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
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
		if (!((Page)(object)this).IsPostBack)
		{
			DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
			string text = ((Control)(object)this).Page.Request["ssa"];
			_ = ((Control)(object)this).Page.Request["sourceControl"];
			Guid result = Guid.Empty;
			if (!Guid.TryParse(text, out result))
			{
				ErrorUtility.RedirectToStandardErrorPage(string.Format(StringResourceManager.GetString(LocStringId.EditQueryRule_SSAIncorrect_Error), text));
				return;
			}
			FederationManager federationManager = null;
			QueryRulesUtilities.PopulateResultSourceDropDownList(manager: (_PageLevel != SearchObjectLevel.Ssa) ? new FederationManager(_SearchApplication as SearchServiceApplicationProxy) : new FederationManager(_SearchApplication as SearchServiceApplication), dropdownList: federatedSources, owner: _PageOwner, level: _PageLevel ?? SearchObjectLevel.Ssa);
			federatedSources.Focus();
		}
	}

	protected void OnClickSave(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
			string text = federatedSources.SelectedItem.Text;
			string value = federatedSources.SelectedItem.Value;
			string text2 = ((Control)(object)this).Page.Request["sourceControl"];
			string text3 = ((Control)(object)this).Page.Request["persistId"];
			if (SPContext.Current.IsPopUI)
			{
				ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                    var ret = new Array();\r\n                    ret['sourceControl'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "'\r\n                    ret['sourceName'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'\r\n                    ret['sourceId'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(value) + "'\r\n                    ret['persistId'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "'\r\n                    window.frameElement.commonModalDialogClose(1, ret);\r\n                    </script>", addScriptTags: false);
			}
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">\r\n                     window.frameElement.commonModalDialogClose(0, null);\r\n                     </script>", addScriptTags: false);
		}
	}
}
