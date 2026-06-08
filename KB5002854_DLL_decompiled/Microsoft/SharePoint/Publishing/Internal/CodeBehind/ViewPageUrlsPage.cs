using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ViewPageUrlsPage : BasePublishingPage
{
	protected HyperLink physicalPageLink;

	protected HyperLink addUrlLink;

	protected InputFormSection physicalPageSection;

	protected InputFormSection urlsSection;

	protected System.Web.UI.WebControls.Label welcomePageDescription;

	protected HyperLink welcomePageFriendlyUrl;

	protected HtmlGenericControl welcomePageDiv;

	protected HtmlTable pageUrlsTable;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4;

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(3539589u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Smooth Page Creation: view page URLs");
		base.OnLoad(e);
		bool isCatalog = false;
		Term friendlyUrlTerm = null;
		PublishingPage currentPage = null;
		SPWeb pageWebToClose = null;
		try
		{
			FriendlyUrlUtilities.GetContextPageAndTerm(TaxonomyNavigationContext.Current, ((Page)(object)this).Request, ((UnsecuredLayoutsPageBase)this).Site, ((UnsecuredLayoutsPageBase)this).Web, out currentPage, out friendlyUrlTerm, out pageWebToClose);
			if (currentPage != null)
			{
				InitializePage(currentPage, isCatalog);
			}
		}
		finally
		{
			if (pageWebToClose != null)
			{
				pageWebToClose.Close();
			}
		}
	}

	private void InitializePage(PublishingPage currentPage, bool isCatalog)
	{
		HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(currentPage.Uri);
		physicalPageLink.Text = httpUrlBuilder.ToString(HttpUrlEncoding.Iri);
		physicalPageLink.NavigateUrl = httpUrlBuilder.ToString(HttpUrlEncoding.Uri);
		string serverRelativeUrl = currentPage.ListItem.File.ServerRelativeUrl;
		string targetForRootFriendlyUrl = TaxonomyNavigation.GetTargetForRootFriendlyUrl(currentPage.PublishingWeb.Web);
		bool flag = false;
		flag = !string.IsNullOrEmpty(targetForRootFriendlyUrl) && StringComparer.OrdinalIgnoreCase.Compare(serverRelativeUrl, targetForRootFriendlyUrl) == 0;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (flag)
			{
				welcomePageDiv.Style.Value = "display:inline";
				welcomePageFriendlyUrl.Text = SPContext.Current.Site.Url;
				welcomePageFriendlyUrl.NavigateUrl = SPContext.Current.Web.Url;
			}
			if (isCatalog)
			{
				physicalPageSection.Description = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsPhysicalPageSectionCatalogDescription"));
				urlsSection.Title = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsUrlsSectionCatalogTitle"));
				urlsSection.Description = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsUrlsSectionCatalogDescription"));
			}
			else
			{
				physicalPageSection.Description = Resources.GetString("ViewPageUrlsPhysicalPageSectionDescription");
				urlsSection.Title = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsUrlsSectionFriendlyUrlTitle"));
				urlsSection.Description = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsUrlsSectionFriendlyUrlDescription"));
			}
		}
		bool flag2 = InitializeTableOfUrls(currentPage, isCatalog);
		bool flag3 = false;
		TaxonomySession taxonomySession = new TaxonomySession(((UnsecuredLayoutsPageBase)this).Web, updateCache: false);
		foreach (NavigationTermSet item in TaxonomyNavigation.EnumerateNavigationTermSetsForWeb(new CachedAreaLookupBase(SPContext.Current.Web), includeInheritedSettings: true, enableExclusions: false))
		{
			TermSet termSetFromTaxonomy = NavigationHelpers.GetTermSetFromTaxonomy(taxonomySession, item.TermStoreId, item.Id, exceptionIfNotFound: false);
			if (termSetFromTaxonomy != null)
			{
				flag3 = true;
				break;
			}
		}
		if (isCatalog)
		{
			addUrlLink.Text = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsAddCategoryLink"));
			return;
		}
		if ((flag && !flag2) || !flag3)
		{
			addUrlLink.Visible = false;
			return;
		}
		addUrlLink.Text = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsAddFriendlyUrlLink"));
		string text = FriendlyUrlUtilities.GetAdminPageUrlForCurrentTerm(SiteAdminPages.AddFriendlyUrlDialog, includeSourceUrls: true, preserveExistingUrls: true).ToString(HttpUrlEncoding.Uri);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("javascript:");
		stringBuilder.Append("SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { var dlgOptions = { url:'" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', autoSize: true, autoSizeStartWidth: 500, dialogReturnValueCallback: RefreshPage };  SP.UI.ModalDialog.showModalDialog(dlgOptions); });");
		addUrlLink.NavigateUrl = stringBuilder.ToString();
	}

	private bool InitializeTableOfUrls(PublishingPage currentPage, bool isCatalog)
	{
		IList<NavigationTerm> friendlyUrlsForListItem = TaxonomyNavigation.GetFriendlyUrlsForListItem(currentPage.ListItem, includeInheritedSettings: true);
		if (friendlyUrlsForListItem.Count > 0)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (isCatalog)
			{
				empty = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsCatalogUrlSpaceColumnHeader"));
				empty2 = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsCatalogCategoryColumnHeader"));
			}
			else
			{
				empty = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsUrlColumnHeader"));
				empty2 = SPHttpUtility.HtmlEncode(Resources.GetString("ViewPageUrlsTermColumnHeader"));
			}
			pageUrlsTable.Rows[0].Cells[0].InnerHtml = empty2;
			pageUrlsTable.Rows[0].Cells[1].InnerHtml = empty;
			int num = 0;
			foreach (NavigationTerm item in friendlyUrlsForListItem)
			{
				num = checked(num + 1);
				string fullyQualifiedFriendlyUrl = FriendlyUrlUtilities.GetFullyQualifiedFriendlyUrl(item, ((UnsecuredLayoutsPageBase)this).Site);
				pageUrlsTable.Rows.Add(new HtmlTableRow());
				pageUrlsTable.Rows[num].Cells.Add(new HtmlTableCell());
				pageUrlsTable.Rows[num].Cells.Add(new HtmlTableCell());
				pageUrlsTable.Rows[num].Cells[0].InnerHtml = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("ViewPageUrlsAssociatedTermValue", item.TaxonomyName, item.TermSet.TaxonomyName));
				pageUrlsTable.Rows[num].Cells[1].InnerHtml = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2]
				{
					SPHttpUtility.HtmlUrlAttributeEncode(fullyQualifiedFriendlyUrl),
					SPHttpUtility.HtmlEncode(fullyQualifiedFriendlyUrl)
				}));
			}
		}
		return friendlyUrlsForListItem.Count > 0;
	}
}
