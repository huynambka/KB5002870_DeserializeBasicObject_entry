using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreateNewPublishingPageAction : ConsoleAction
{
	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingSiteTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override string NavigateUrl
	{
		get
		{
			string text = FriendlyUrlUtilities.GetAdminPageUrlForCurrentTerm(SiteAdminPages.CreatePageDialog, includeSourceUrls: false, preserveExistingUrls: false).ToString(HttpUrlEncoding.Uri);
			if (ConsoleUtilities.ContextualWeb.UIVersion >= 4)
			{
				string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("javascript:");
				stringBuilder.Append("if (LaunchCreateHandler('PublishingPage')) { ");
				stringBuilder.Append("SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { var dlgOptions = { url:'" + text2 + "', autoSize: true, autoSizeStartWidth: 550 };  SP.UI.ModalDialog.showModalDialog(dlgOptions); });");
				stringBuilder.Append(" };");
				return stringBuilder.ToString();
			}
			return text;
		}
	}

	public CreateNewPublishingPageAction()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			DisplayText = (string)HttpContext.GetGlobalResourceObject("wss", "siteactions_addpage15", CultureInfo.CurrentUICulture);
		}
		else
		{
			DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsNewPageDisplayText"));
		}
		Description = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsCreatePageDescription"));
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!base.IsCurrentlyEnabled(currentState))
		{
			return false;
		}
		if (!(Page is WikiEditPage))
		{
			return ConsoleUtilities.DoesUserHavePageListPermissions(CreatePagePage.RequiredRightsMask);
		}
		return false;
	}
}
