using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RevisionHistoryAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)64;

	public override string NavigateUrl
	{
		get
		{
			ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
			if (contextualListItemCached == null || ConsoleUtilities.ContextualFile == null)
			{
				return ConsoleUtilities.DeadLink;
			}
			ICachedList parentList = contextualListItemCached.ParentList;
			return SiteAdminUrls.GetUrl(SiteAdminPages.Versions) + "?list=" + SPHttpUtility.UrlKeyValueEncode(parentList.ListID.ToString()) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(contextualListItemCached.ListItemId.ToString(CultureInfo.InvariantCulture)) + "&FileName=" + SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.ContextualFile.ServerRelativeUrl) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(CommonUtilities.CurrentUri.PathAndQuery);
		}
	}

	public RevisionHistoryAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("ButtonTextVersionHistory", new object[0]));
	}
}
