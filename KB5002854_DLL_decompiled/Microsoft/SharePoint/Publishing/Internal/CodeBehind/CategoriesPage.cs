using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CategoriesPage : BasePublishingPage
{
	private class Constants
	{
		internal const string HtmlID = "pagesCbq";

		internal const string UrlListID = "ListID";

		internal const string UrlFieldName = "FieldName";

		internal const string UrlFieldValue = "FieldValue";

		internal const int DefaultMaxResults = 100;

		internal const string DefaultStyle = "WithDocIcon";

		internal const int DefaultColumns = 3;

		private Constants()
		{
		}
	}

	protected System.Web.UI.WebControls.Label titleField;

	protected System.Web.UI.WebControls.Label descriptionField;

	protected Panel pagesPanel;

	protected HyperLink searchPageLink;

	private string defaultSearchPage = "OSSSearchResults.aspx";

	private string termToSearch;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string g = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString["ListID"]);
		string fieldName = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString["FieldName"]);
		string g2 = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString["FieldValue"]);
		Guid guid = new Guid(g);
		Guid termGuid = new Guid(g2);
		SPWeb web = SPContext.Current.Web;
		SPList val = null;
		try
		{
			val = web.Lists[guid];
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1680894821u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CategoriesPage::OnLoad() - web.Lists[listGuid={0}]. {1}", guid.ToString("B"), ex.Message);
			throw;
		}
		if (val == null)
		{
			throw new ArgumentOutOfRangeException(Resources.GetFormattedString("CategoriesListNotFoundException", guid.ToString("B")));
		}
		HideQuickLaunchFooter();
		CreateContentQueryInPanel(val, fieldName, termGuid);
		CreateSearchLink(val);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}

	private void CreateSearchLink(SPList list)
	{
		if (list != null && !string.IsNullOrEmpty(termToSearch))
		{
			StringBuilder stringBuilder = new StringBuilder(SPUtility.GetWebLayoutsFolder(list.ParentWeb) + defaultSearchPage);
			stringBuilder.Append("?k=WikiCategory=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(termToSearch));
			stringBuilder.Append("&cs=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(Resources.GetString("SearchBoxThisListLabel")));
			stringBuilder.Append("&u=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPUtility.GetFullUrl(list.ParentWeb.Site, list.RootFolder.ServerRelativeUrl)));
			searchPageLink.NavigateUrl = SPHttpUtility.UrlPathEncode(stringBuilder.ToString(), false);
			searchPageLink.Text = SPHttpUtility.HtmlEncode(Resources.GetString("SearchLinkOnCategoriesPage"));
		}
	}

	private void CreateContentQueryInPanel(SPList wikiList, string fieldName, Guid termGuid)
	{
		SPFieldCollection fields = wikiList.Fields;
		TaxonomyField taxonomyField = null;
		try
		{
			taxonomyField = fields.GetFieldByInternalName(fieldName) as TaxonomyField;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1680894822u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CategoriesPage::CreateContentQueryInPanel() - GetFieldByInternalName(fieldName={0}). {1}", fieldName, ex.Message);
			throw;
		}
		if (taxonomyField == null || (((SPField)taxonomyField).TypeAsString != "TaxonomyFieldType" && ((SPField)taxonomyField).TypeAsString != "TaxonomyFieldTypeMulti"))
		{
			throw new ArgumentOutOfRangeException(Resources.GetFormattedString("CategoriesFilterFieldNotFoundException", fieldName));
		}
		SPField sortField = fields[SPBuiltInFieldId.ID];
		if (SetTitleAndDescription(taxonomyField, termGuid))
		{
			ContentByQueryWebPart contentByQueryWebPart = new ContentByQueryWebPart();
			contentByQueryWebPart.WebUrl = wikiList.ParentWeb.ServerRelativeUrl;
			contentByQueryWebPart.ListGuid = wikiList.ID.ToString("B");
			StringBuilder stringBuilder = new StringBuilder();
			BuildWhereClause(stringBuilder, taxonomyField, termGuid);
			BuildOrderByClause(stringBuilder, sortField);
			contentByQueryWebPart.QueryOverride = stringBuilder.ToString();
			((Control)(object)contentByQueryWebPart).ID = "pagesCbq";
			((Part)(object)contentByQueryWebPart).Title = "";
			((Part)(object)contentByQueryWebPart).Description = "";
			((Part)(object)contentByQueryWebPart).ChromeType = PartChromeType.None;
			((Part)(object)contentByQueryWebPart).ChromeState = PartChromeState.Normal;
			contentByQueryWebPart.ItemLimit = 100;
			contentByQueryWebPart.ItemStyle = "WithDocIcon";
			contentByQueryWebPart.DisplayColumns = 3;
			pagesPanel.Controls.Add((Control)(object)contentByQueryWebPart);
		}
	}

	private bool SetTitleAndDescription(TaxonomyField field, Guid termGuid)
	{
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		if (taxonomySession == null)
		{
			throw new InvalidOperationException(Resources.GetString("CategoriesTaxSessionNotFoundException"));
		}
		TermSet termSet = null;
		Term term = null;
		TermStore termStore = taxonomySession.TermStores[field.SspId];
		if (termStore != null)
		{
			termSet = termStore.GetTermSet(field.TermSetId);
			if (termSet != null)
			{
				term = termSet.GetTerm(termGuid);
			}
		}
		if (term == null)
		{
			ULS.SendTraceTag(1701721975u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CategoriesPage::GetTerm() - Cannot find term with ID {0}", termGuid.ToString("B"));
			titleField.Text = SPHttpUtility.HtmlEncode(Resources.GetString("CategoriesTermNotFoundTitle"));
			descriptionField.Text = SPHttpUtility.HtmlEncode(Resources.GetString("CategoriesTermNotFoundMessage"));
			return false;
		}
		termToSearch = term.Name;
		titleField.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("CategoriesTitle", term.Name));
		descriptionField.Text = SPHttpUtility.HtmlEncode(term.GetDescription());
		return true;
	}

	private static void BuildWhereClause(StringBuilder queryBuilder, TaxonomyField filterField, Guid termGuid)
	{
		List<int> itemIds = null;
		if (!filterField.GetWssIdsOfTerm(Guid.Empty, termGuid, out itemIds) || itemIds == null || itemIds.Count < 1)
		{
			throw new ArgumentOutOfRangeException(Resources.GetFormattedString("CategoriesWssIdNotFoundException", termGuid.ToString("B")));
		}
		queryBuilder.Append("<Where><In>");
		queryBuilder.AppendFormat("<FieldRef Name=\"{0}\" LookupId=\"TRUE\"/>", ((SPField)filterField).InternalName);
		queryBuilder.Append("<Values>");
		foreach (int item in itemIds)
		{
			queryBuilder.AppendFormat("<Value Type=\"Counter\">{0}</Value>", item.ToString(CultureInfo.InvariantCulture));
		}
		queryBuilder.Append("</Values></In></Where>");
	}

	private static void BuildOrderByClause(StringBuilder queryBuilder, SPField sortField)
	{
		queryBuilder.Append("<OrderBy><FieldRef Name=\"");
		queryBuilder.Append(sortField.InternalName);
		queryBuilder.Append("\" Nullable=\"True\" Type=\"");
		queryBuilder.Append(sortField.TypeAsString);
		queryBuilder.Append("\" Ascending=\"FALSE\"/></OrderBy>");
	}

	private void HideQuickLaunchFooter()
	{
		if (((Control)(object)this).Page.Master != null && ((Control)(object)this).Page.Master.FindControl("PlaceHolderLeftNavBar") is ContentPlaceHolder contentPlaceHolder && contentPlaceHolder.FindControl("PlaceHolderQuickLaunchBottom") is ContentPlaceHolder contentPlaceHolder2)
		{
			contentPlaceHolder2.Visible = false;
		}
	}
}
