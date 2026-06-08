using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreateNewsLinkAction : ConsoleAction
{
	private const int NewsCategoryTemplateId = 32;

	private const int NewsHomeTemplateId = 33;

	public override AuthoringStates RequiredStates => AuthoringStates.EmptyMask;

	public override SPBasePermissions UserRights => (SPBasePermissions)2;

	public override string NavigateUrl => SiteAdminUrls.GetUrl(SiteAdminPages.CreatePage) + "?LayoutName=RedirectPageLayout&CancelSource=" + SPHttpUtility.UrlKeyValueEncode(CommonUtilities.CurrentUri.PathAndQuery);

	public CreateNewsLinkAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("CreateNewsLinkAction"));
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			return false;
		}
		if (contextWeb.WebTemplateId == 33 || contextWeb.WebTemplateId == 32)
		{
			return true;
		}
		return false;
	}
}
