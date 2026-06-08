using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CopySharedPagePage : BasePublishingPage
{
	protected HyperLink editSharedTemplateLink;

	protected HyperLink viewPageUrlsLink;

	protected HyperLink editSingleInstanceLink;

	protected Literal pageTitle;

	protected Literal pageTitleinTitlePage;

	protected System.Web.UI.WebControls.Label pageDescription;

	protected System.Web.UI.WebControls.Label editSharedTemplateDescription;

	protected System.Web.UI.WebControls.Label editSingleInstanceDescription;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ScriptLink.RegisterOnDemand((Control)(object)this, ((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		string text = Resources.GetString("SwitchToAuthoringMode");
		string text2 = Resources.GetString("EditFriendlyUrlPageDescription");
		pageTitle.Text = SPHttpUtility.HtmlEncode(text);
		pageTitleinTitlePage.Text = SPHttpUtility.HtmlEncode(text);
		pageDescription.Text = SPHttpUtility.HtmlEncode(text2);
		editSharedTemplateLink.Text = Resources.GetString("EditFriendlyUrlPageTemplateButtonTitle");
		SPWeb pageWebToClose = null;
		IList<NavigationTerm> list = null;
		string text3 = FriendlyUrlUtilities.GetAdminPageUrlForCurrentTerm(SiteAdminPages.EditPageUrls, includeSourceUrls: true, preserveExistingUrls: true).ToString(HttpUrlEncoding.Uri);
		try
		{
			PublishingPage currentPage = null;
			Term friendlyUrlTerm = null;
			FriendlyUrlUtilities.GetContextPageAndTerm(TaxonomyNavigationContext.Current, ((Page)(object)this).Request, ((UnsecuredLayoutsPageBase)this).Site, ((UnsecuredLayoutsPageBase)this).Web, out currentPage, out friendlyUrlTerm, out pageWebToClose);
			list = TaxonomyNavigation.GetFriendlyUrlsForListItem(currentPage.ListItem, includeInheritedSettings: true);
			viewPageUrlsLink.Text = Resources.GetFormattedString("EditFriendlyUrlPageLinkToPageUrls", list.Count);
			viewPageUrlsLink.Target = "_blank";
		}
		finally
		{
			if (pageWebToClose != null)
			{
				pageWebToClose.Close();
			}
		}
		TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
		if (current != null && current.FriendlyUrlTerm != null)
		{
			if (TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(current.FriendlyUrlTerm.TermSet, ((UnsecuredLayoutsPageBase)this).Web))
			{
				editSharedTemplateDescription.Text = Resources.GetString("EditFriendlyUrlPageTemplateButtonDescription");
				NavigationTerm friendlyUrlTerm2 = current.FriendlyUrlTerm;
				editSingleInstanceLink.Text = Resources.GetFormattedString("EditFriendlyUrlPageSingleButtonTitle", friendlyUrlTerm2.TaxonomyName);
				editSingleInstanceDescription.Text = Resources.GetString("EditFriendlyUrlPageSingleButtonDescription");
			}
			else
			{
				editSharedTemplateDescription.Text = Resources.GetString("EditFriendlyUrlPageTemplateButtonDescriptionWithoutTermContext");
			}
		}
		else
		{
			editSharedTemplateDescription.Text = Resources.GetString("EditFriendlyUrlPageTemplateButtonDescriptionWithoutTermContext");
			if (list != null && list.Count > 0)
			{
				Term taxonomyTerm = list[0].GetTaxonomyTerm(new TaxonomySession(((UnsecuredLayoutsPageBase)this).Site));
				text3 += ((text3.IndexOf("?", StringComparison.Ordinal) == -1) ? "?" : "&");
				text3 += TaxonomyContext.GetUrlParamString(taxonomyTerm);
			}
		}
		viewPageUrlsLink.NavigateUrl = text3;
	}
}
