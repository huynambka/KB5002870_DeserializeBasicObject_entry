using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DeleteSharedPageWarningDialog : BasePublishingPage
{
	protected HyperLink viewPageUrlsLink;

	protected Label deleteCurrentFurlDescription;

	protected Button buttonDeletePage;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ScriptLink.RegisterOnDemand((Control)(object)this, ((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		if (!((Page)(object)this).IsPostBack)
		{
			viewPageUrlsLink.Target = "_blank";
			viewPageUrlsLink.NavigateUrl = FriendlyUrlUtilities.GetAdminPageUrlForCurrentTerm(SiteAdminPages.EditPageUrls, includeSourceUrls: true, preserveExistingUrls: true).ToString(HttpUrlEncoding.Uri);
			NavigationTerm navigationTerm = TaxonomyNavigationContext.Current.NavigationTerm;
			if (navigationTerm.Terms.Count > 0)
			{
				deleteCurrentFurlDescription.Text = Resources.GetString("DeleteSharedPageDisassociateUrlDescription");
				buttonDeletePage.Text = Resources.GetString("DeleteSharedPageDisassociateUrlButtonText");
			}
			else
			{
				deleteCurrentFurlDescription.Text = Resources.GetString("DeleteSharedPageDeleteUrlDescription");
				buttonDeletePage.Text = Resources.GetString("DeleteSharedPageDeleteUrlButtonText");
			}
			buttonDeletePage.OnClientClick = "javascript:closeDialogAndReturnValue('DELETE');";
		}
	}
}
