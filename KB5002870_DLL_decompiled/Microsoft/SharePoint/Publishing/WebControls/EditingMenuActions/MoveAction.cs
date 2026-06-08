using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MoveAction : ConsoleAction
{
	private const string MovePagePostBackEventArgument = "movePage";

	public override AuthoringStates RequiredStates => AuthoringStates.IsCheckedOutToCurrentUserFalse | DeleteAction.DeletePageRequiredStates;

	internal override AuthoringStatesEx RequiredStatesEx => AuthoringStatesEx.PageAccessedUsingFriendlyUrlFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)10;

	public override string NavigateUrl
	{
		get
		{
			if (ConsoleUtilities.IsDocLibListItem())
			{
				SPPageContentManager.RegisterHiddenField(Page, "MSO_AuthoringCopyDestination", string.Empty);
				string text = "function LaunchPickerForMove()\n{\nvar callback = function(dest){\nif (dest != null && dest != undefined && dest[0] != null)\n{\n document.getElementById(\"MSO_AuthoringCopyDestination\").value = dest[0];\n    " + Page.ClientScript.GetPostBackEventReference(this, "movePage") + ";\n}}; //End of callback\nLaunchPickerTreeDialog(\"SmtMoveTitle\",\"SmtMoveText\",\"\",\"\",\"" + ConsoleUtilities.ContextualSite.ServerRelativeUrl + "\",\"" + CopyAction.ThisListObjectId + "\",\"\",\"\",\"/_layouts/images/Copy16.gif\", \"" + CopyAction.ThisPageObjectId + "\", callback, \"\", \"\");\n\n}";
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(MoveAction), "pickerLaunchScript", text);
				ScriptLink.Register(Page, "PickerTreeDialog.js", SPUtility.ContextCompatibilityLevel < 15);
				return "javascript:LaunchPickerForMove()";
			}
			return ConsoleUtilities.DeadLink;
		}
	}

	public MoveAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("MovePage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0089: Expected O, but got Unknown
		if (!(eventArgument == "movePage"))
		{
			return;
		}
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false))
			{
				string destSmtObjectId = HttpContext.Current.Request.Form.Get("MSO_AuthoringCopyDestination");
				string[] sourceSmtObjectIds = new string[1] { CopyAction.ThisPageObjectId };
				ULS.SendTraceTag(929459320u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Retrieval of source and destination IDs succeeded.  About to move page: {0}", CommonUtilities.CurrentUri.OriginalString);
				SmtInvokeCommonOperations.MoveItems(sourceSmtObjectIds, destSmtObjectId, string.Empty);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459321u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to move page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode actions = new ConsoleNode();
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, actions));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
