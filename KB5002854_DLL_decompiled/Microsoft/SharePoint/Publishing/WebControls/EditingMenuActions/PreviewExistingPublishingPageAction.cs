using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PreviewExistingPublishingPageAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)1;

	public override string NavigateUrl
	{
		get
		{
			string text = ConsoleUtilities.PreviewUrl(CommonUtilities.CurrentUri);
			return "javascript:window.top.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', '_blank');";
		}
	}

	public PreviewExistingPublishingPageAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PreviewExistingPageVersion"));
	}
}
