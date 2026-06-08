using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class VersionInfoAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override string NavigateUrl
	{
		get
		{
			string result = "javascript:";
			if (ConsoleUtilities.ContextualFile != null)
			{
				string text = SiteAdminUrls.GetUrl(SiteAdminPages.PageVersionInfo) + "?FileName=" + SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.ContextualFile.ServerRelativeUrl);
				result = "javascript:window.commonShowModalDialog('" + text + "', 'dialogHeight: 380px; status: no; scroll: no; help: no', null, null)";
			}
			return result;
		}
	}
}
