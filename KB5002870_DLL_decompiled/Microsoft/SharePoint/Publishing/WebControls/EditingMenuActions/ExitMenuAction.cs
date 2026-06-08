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
public sealed class ExitMenuAction : ConsoleAction
{
	private const string ExitMenuPostBackEventArgument = "exitMenu";

	public override AuthoringStates RequiredStates => AuthoringStates.IsMasterPageGalleryFileFalse | AuthoringStates.InEditModeFalse | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.IsMajorVersionTrue | AuthoringStates.EditingMenuEnabled | AuthoringStates.SaveConflictExistsFalse | AuthoringStates.IsFormPageFalse;

	public override SPBasePermissions UserRights => ReviewPublishingPageAction.ShowConsoleRights;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "exitMenu");

	public ExitMenuAction()
	{
		if (SPContext.Current.Web.UIVersion >= 4)
		{
			DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsHideRibbonDisplayText"));
			Description = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsHideRibbonDescription"));
		}
		else
		{
			DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsHideEditingMenuDisplayText"));
			Description = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsHideEditingMenuDescription"));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_008f: Expected O, but got Unknown
		if (!(eventArgument == "exitMenu"))
		{
			return;
		}
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false))
			{
				ULS.SendTraceTag(929459811u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Current page saved: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleVisibleUtilities.ToggleConsoleOff();
				ULS.SendTraceTag(929459812u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Console hidden: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459813u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to save page: {0}", ((Exception)(object)ex2).Message);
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
