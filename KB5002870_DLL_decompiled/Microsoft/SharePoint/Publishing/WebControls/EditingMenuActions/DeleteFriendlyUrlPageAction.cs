using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DeleteFriendlyUrlPageAction : ConsoleAction
{
	[DataContract]
	internal class JsonDeleteFriendlyUrlPage
	{
		[DataMember]
		internal string deleteFriendlyUrlPageFn;
	}

	private const string DeleteNFurlPagePostBackEventArgument = "DeleteNFurlPage";

	private const string Delete1FurlPagePostBackEventArgument = "Delete1FurlPage";

	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingPageTrue | AuthoringStates.IsCheckedOutToOtherUserFalse | AuthoringStates.IsDefaultPageFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)8;

	public override string NavigateUrl => "javascript:" + DeleteFriendlyUrlPageFunction();

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (!base.IsCurrentlyEnabled(currentState))
		{
			return false;
		}
		NavigationTerm friendlyUrlTerm = TaxonomyNavigationContext.Current.FriendlyUrlTerm;
		if (friendlyUrlTerm != null && !TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(friendlyUrlTerm.TermSet, SPContext.Current.Web))
		{
			return false;
		}
		return true;
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	private string DeleteFriendlyUrlPageFunction()
	{
		string result = string.Empty;
		if (TaxonomyNavigationContext.Current.NavigationTerm is CachedNavigationTerm cachedNavigationTerm)
		{
			string resolvedTargetUrlWithoutQuery = cachedNavigationTerm.GetResolvedTargetUrlWithoutQuery();
			IList<NavigationTerm> friendlyUrlsForTargetUrl = TaxonomyNavigation.GetFriendlyUrlsForTargetUrl(ConsoleUtilities.ContextualWeb, resolvedTargetUrlWithoutQuery, includeInheritedSettings: true);
			if (friendlyUrlsForTargetUrl != null)
			{
				if (friendlyUrlsForTargetUrl.Count > 1)
				{
					string text = FriendlyUrlUtilities.GetAdminPageUrlForCurrentTerm(SiteAdminPages.DeleteSharedPageWarningDialog, includeSourceUrls: true, preserveExistingUrls: false).ToString(HttpUrlEncoding.Uri);
					result = "SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function(){var dialogOptions={showClose: true,autoSize: true,autoSizeStartWidth: 550,url: '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "',dialogReturnValueCallback: function(dlgResult, value){if (dlgResult === SP.UI.DialogResult.OK){if (value === 'DELETE'){" + Page.ClientScript.GetPostBackEventReference(this, "DeleteNFurlPage") + "}}}};SP.UI.ModalDialog.showModalDialog(dialogOptions);});";
				}
				else if (friendlyUrlsForTargetUrl.Count == 1)
				{
					string text2 = ((!ConsoleUtilities.ContextualSite.WebApplication.RecycleBinEnabled) ? string.Format(CultureInfo.CurrentUICulture, Resources.GetString("DeleteConfirmation")) : string.Format(CultureInfo.CurrentUICulture, Resources.GetString("RecycleConfirmation")));
					result = "if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "')) " + Page.ClientScript.GetPostBackEventReference(this, "Delete1FurlPage");
				}
			}
		}
		return result;
	}

	public override void RaisePostBackEvent(string eventArgument)
	{
		NavigationTerm navigationTerm = TaxonomyNavigationContext.Current.NavigationTerm;
		if (navigationTerm == null)
		{
			ULS.SendTraceTag(1975906u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DeleteFriendlyUrlPageAction: Could not extract context navigation term from URL: {0}", Page.Request.RawUrl);
			base.RaisePostBackEvent(eventArgument);
			return;
		}
		string text = ConsoleUtilities.ContextualWeb.ServerRelativeUrl;
		NavigationTerm parent = navigationTerm.Parent;
		if (parent != null)
		{
			text = SPUtility.ConcatUrls(text, parent.GetWebRelativeFriendlyUrl());
		}
		TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(ConsoleUtilities.ContextualWeb);
		using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
		{
			NavigationTerm asEditable = navigationTerm.GetAsEditable(taxonomySession);
			TermStore taxonomyTermStore = asEditable.GetTaxonomyTermStore();
			bool flag = false;
			bool flag2 = false;
			SPListItem listItem = null;
			if (eventArgument == "Delete1FurlPage")
			{
				flag2 = FriendlyUrlUtilities.CanDeleteFriendlyUrlPage(asEditable, ConsoleUtilities.ContextualWeb, out listItem);
			}
			if (eventArgument == "DeleteNFurlPage" || flag2)
			{
				FriendlyUrlUtilities.DeleteFriendlyUrlTerm(asEditable);
				flag = true;
			}
			if (flag)
			{
				taxonomyTermStore.CommitAll();
			}
			if (flag2)
			{
				CommonUtilities.DeleteListItem(listItem);
			}
			if (flag)
			{
				CachedObjectFactoryUtils.FlushCurrentItemCachedState();
				ConsoleUtilities.CleanRedirect(text, encodeUrl: true, endResponse: true);
			}
		}
		base.RaisePostBackEvent(eventArgument);
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonDeleteFriendlyUrlPage jsonDeleteFriendlyUrlPage = new JsonDeleteFriendlyUrlPage();
		jsonDeleteFriendlyUrlPage.deleteFriendlyUrlPageFn = NavigateUrl;
		jsonDeleteFriendlyUrlPage.OutputJson(Page, "deleteFriendlyUrlPage");
	}
}
