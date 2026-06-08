using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ModifyPagesLibrarySettingsAction : ConsoleAction
{
	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingSiteTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override string NavigateUrl
	{
		get
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SPContext.Current.Web);
			_ = publishingWeb.PagesListId;
			if (publishingWeb.PagesListId == Guid.Empty)
			{
				return ConsoleUtilities.DeadLink;
			}
			return SiteAdminUrls.GetUrl(SiteAdminPages.LibrarySettings) + "?List=" + SPHttpUtility.UrlKeyValueEncode(publishingWeb.PagesListId.ToString());
		}
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (base.IsCurrentlyEnabled(currentState))
		{
			return ConsoleUtilities.DoesUserHavePageListPermissions((SPBasePermissions)2048);
		}
		return false;
	}
}
