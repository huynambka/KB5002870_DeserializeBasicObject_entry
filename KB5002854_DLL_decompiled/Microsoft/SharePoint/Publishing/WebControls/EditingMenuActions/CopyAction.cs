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
public sealed class CopyAction : ConsoleAction
{
	internal const string DestinationIdField = "MSO_AuthoringCopyDestination";

	private const string CopyPagePostBackEventArgument = "copyPage";

	public override AuthoringStates RequiredStates => AuthoringStates.IsCheckedOutToCurrentUserFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)2;

	public override string NavigateUrl
	{
		get
		{
			if (ConsoleUtilities.IsDocLibListItem())
			{
				SPPageContentManager.RegisterHiddenField(Page, "MSO_AuthoringCopyDestination", string.Empty);
				string text = "function LaunchPickerForCopy()\n{\nvar callback = function(dest)\n{\nif (dest != null && dest != undefined && dest[0] != null) {\n    document.getElementById(\"MSO_AuthoringCopyDestination\").value = dest[0];\n    " + Page.ClientScript.GetPostBackEventReference(this, "copyPage") + ";\n}\n}; // End of var callback \nLaunchPickerTreeDialog(\"SmtCopyTitle\",\"SmtCopyText\",\"\",\"\",\"" + ConsoleUtilities.ContextualSite.ServerRelativeUrl + "\",\"" + ThisPageObjectId + "\",\"\",\"\",\"/_layouts/images/Copy16.gif\", \"" + ThisPageObjectId + "\", callback, \"\", \"\");\n}";
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(CopyAction), "pickerLaunchScript", text);
				ScriptLink.Register(Page, "PickerTreeDialog.js", SPUtility.ContextCompatibilityLevel < 15);
				return "javascript:LaunchPickerForCopy()";
			}
			return ConsoleUtilities.DeadLink;
		}
	}

	internal static string ThisPageObjectId => ObjectSerializer.GetObjectSerializerId(ConsoleUtilities.ContextualListItemCached);

	internal static string ThisListObjectId => ObjectSerializer.GetObjectSerializerId(ConsoleUtilities.ContextualListItemCached.ParentList);

	public CopyAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("CopyPage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0089: Expected O, but got Unknown
		if (!(eventArgument == "copyPage"))
		{
			return;
		}
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false))
			{
				string destSmtObjectId = HttpContext.Current.Request.Form.Get("MSO_AuthoringCopyDestination");
				string[] sourceSmtObjectIds = new string[1] { ThisPageObjectId };
				ULS.SendTraceTag(929459318u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Retrieval of source and destination IDs succeeded.  About to copy page: {0}", CommonUtilities.CurrentUri.OriginalString);
				SmtInvokeCommonOperations.Copy(sourceSmtObjectIds, destSmtObjectId, string.Empty);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459319u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to copy page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode actions = new ConsoleNode();
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, actions));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
