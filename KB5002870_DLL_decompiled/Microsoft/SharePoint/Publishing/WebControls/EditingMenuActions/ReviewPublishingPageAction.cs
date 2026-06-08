using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ReviewPublishingPageAction : ConsoleAction
{
	private const string ReviewPagePostBackEventArgument = "reviewPage";

	public override AuthoringStates RequiredStates => AuthoringStates.IsMasterPageGalleryFileFalse | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.EditingMenuDisabled | AuthoringStates.SaveConflictExistsFalse | AuthoringStates.IsFormPageFalse;

	public override SPBasePermissions UserRights => ShowConsoleRights;

	internal static SPBasePermissions ShowConsoleRights => (SPBasePermissions)4;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "reviewPage");

	public ReviewPublishingPageAction()
	{
		if (SPContext.Current.Web.UIVersion >= 4)
		{
			DisplayText = string.Format(CultureInfo.CurrentCulture, Resources.GetString("SiteActionsShowRibbonDisplayText"));
			Description = string.Format(CultureInfo.CurrentCulture, Resources.GetString("SiteActionsShowRibbonDescription"));
		}
		else
		{
			DisplayText = string.Format(CultureInfo.CurrentCulture, Resources.GetString("SiteActionsShowEditingMenuDisplayText"));
			Description = string.Format(CultureInfo.CurrentCulture, Resources.GetString("SiteActionsShowEditingMenuDescription"));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_008f: Expected O, but got Unknown
		if (!(eventArgument == "reviewPage"))
		{
			return;
		}
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false))
			{
				ULS.SendTraceTag(929459766u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Current page saved: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleVisibleUtilities.ToggleConsoleOn();
				ULS.SendTraceTag(929459767u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Console made visible: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459768u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to save page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "savePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
