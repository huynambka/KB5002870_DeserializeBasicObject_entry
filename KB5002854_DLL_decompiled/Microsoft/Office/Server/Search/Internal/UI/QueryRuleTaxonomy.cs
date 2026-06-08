using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QueryRuleTaxonomy : SearchObjectAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected System.Web.UI.WebControls.Label pageLevelError;

	protected TaxonomyItemPicker managedTaxonomyItemPicker;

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
		pageLevelError.Visible = false;
		pageLevelError.Text = SPHttpUtility.HtmlEncode(string.Empty);
		pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ImportFromTaxonomy_Title));
		pageHeader.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ImportFromTaxonomy_Title));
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

	protected void OnClickOK(object sender, EventArgs e)
	{
		DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
		_ = string.Empty;
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		string text = SPHttpUtility.HtmlEncode(((Control)(object)this).Page.Request["controlid"]);
		string text2 = SPHttpUtility.HtmlEncode(((Control)(object)this).Page.Request["persistId"]);
		string text3 = SPHttpUtility.HtmlEncode(((Control)(object)this).Page.Request["selId"]);
		string text4 = SPHttpUtility.HtmlEncode(((Control)(object)this).Page.Request["peopleDescr"]);
		string text5 = SPHttpUtility.HtmlEncode(((Control)(object)this).Page.Request["startQueryId"]);
		string text6 = SPHttpUtility.HtmlEncode(((Control)(object)this).Page.Request["endQueryId"]);
		string text7 = SPHttpUtility.HtmlEncode(((Control)(object)this).Page.Request["conditionId"]);
		Guid termStoreId = managedTaxonomyItemPicker.TermStoreId;
		Guid termSetId = managedTaxonomyItemPicker.TermSetId;
		Guid termId = managedTaxonomyItemPicker.TermId;
		if (termStoreId == Guid.Empty || termSetId == Guid.Empty)
		{
			pageLevelError.Visible = true;
			pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ImportFromTaxonomy_NoTermSelected));
			return;
		}
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		Microsoft.SharePoint.Taxonomy.TermStore termStore = taxonomySession.TermStores[termStoreId];
		if (termStore == null)
		{
			pageLevelError.Visible = true;
			pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ImportFromTaxonomy_InvalidTermStore));
			return;
		}
		TermSet termSet = termStore.GetTermSet(termSetId);
		if (termSet == null)
		{
			pageLevelError.Visible = true;
			pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ImportFromTaxonomy_InvalidTermSet));
			return;
		}
		string empty = string.Empty;
		if (termId != Guid.Empty)
		{
			Term term = termSet.GetTerm(termId);
			if (term == null)
			{
				pageLevelError.Visible = true;
				pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryCondition_ImportFromTaxonomy_InvalidTerm));
				return;
			}
			empty = SPHttpUtility.HtmlEncode(term.Name);
		}
		else
		{
			empty = SPHttpUtility.HtmlEncode(termSet.Name);
		}
		string text8 = string.Format(CultureInfo.InvariantCulture, "{0};{1};{2}", new object[3]
		{
			termStoreId.ToString(),
			termSetId.ToString(),
			termId.ToString()
		});
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                        var ret = new Array();\r\n                        ret['ControlId'] = '" + text + "'\r\n                        ret['persistId'] = '" + text2 + "'\r\n                        ret['selId'] = '" + text3 + "'\r\n                        ret['DisplayName'] = '" + empty + "'\r\n                        ret['DictData'] = '" + text8 + "'\r\n                        ret['PeopleDescr'] = '" + text4 + "'\r\n                        ret['startQueryId'] = '" + text5 + "'\r\n                        ret['endQueryId'] = '" + text6 + "'\r\n                        ret['conditionId'] = '" + text7 + "'\r\n                        window.frameElement.commonModalDialogClose(1, ret);\r\n                        </script>", addScriptTags: false);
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
