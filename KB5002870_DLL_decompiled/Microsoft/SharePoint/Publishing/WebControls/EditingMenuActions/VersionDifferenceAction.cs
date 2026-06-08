using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class VersionDifferenceAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)64;

	public override AuthoringStates RequiredStates => AuthoringStates.IsDocLibListItemTrue | AuthoringStates.CheckedInVersionExistsTrue;

	public override string NavigateUrl
	{
		get
		{
			ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
			if (contextualListItemCached == null)
			{
				return ConsoleUtilities.DeadLink;
			}
			int num = 0;
			int num2 = 0;
			ICachedObjectWrapper cachedObjectWrapper = CacheManagerFactory.GetManagerForContextSite().ObjectFactory.TryCreateListItemWrapperFromUrl(contextualListItemCached.Url);
			if (cachedObjectWrapper != null)
			{
				if (cachedObjectWrapper.MajorVersion is ICachedListItem cachedListItem)
				{
					num2 = cachedListItem.FileUIVersion;
				}
				ICachedListItem minorVersion = cachedObjectWrapper.MinorVersion;
				if (minorVersion != null)
				{
					num = minorVersion.FileUIVersion;
				}
			}
			int num3 = ((num2 > 0) ? num2 : num);
			ICachedList parentList = contextualListItemCached.ParentList;
			return SiteAdminUrls.GetUrl(SiteAdminPages.VersionDiff) + "?list=" + SPHttpUtility.UrlKeyValueEncode(parentList.UniqueId.ToString()) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(contextualListItemCached.ListItemId.ToString(CultureInfo.InvariantCulture)) + "&ComparedVersionNo=" + SPHttpUtility.UrlKeyValueEncode(num3.ToString(CultureInfo.InvariantCulture)) + "&VersionNo=" + SPHttpUtility.UrlKeyValueEncode(contextualListItemCached.FileUIVersion.ToString(CultureInfo.InvariantCulture));
		}
	}

	public VersionDifferenceAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("VersionDiffActionDisplayText"));
	}
}
