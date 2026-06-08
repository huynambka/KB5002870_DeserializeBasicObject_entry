using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ExitWithoutSavingAction : ConsoleAction
{
	private const string ExitWithoutSavingPostBackEventArgument = "exitWithoutSaving";

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override string NavigateUrl
	{
		get
		{
			if (ConsoleUtilities.IsCurrentlyInSomeEditMode(Page))
			{
				return "javascript:if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ExitNoSaveConfirmation"))) + "')) {" + Page.ClientScript.GetPostBackEventReference(this, "exitWithoutSaving") + "}";
			}
			return "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "exitWithoutSaving");
		}
	}

	public override string DisplayText
	{
		get
		{
			if (ConsoleUtilities.IsCurrentlyInSomeEditMode(Page))
			{
				return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ExitWithoutSaving"));
			}
			return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ExitWithoutSavingDisplayMode"));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "exitWithoutSaving")
		{
			ULS.SendTraceTag(929459765u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Current page exited without saving: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
		}
	}
}
