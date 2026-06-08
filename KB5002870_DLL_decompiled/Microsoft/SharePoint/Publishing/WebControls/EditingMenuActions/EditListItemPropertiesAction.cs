using System;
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
public sealed class EditListItemPropertiesAction : ConsoleAction
{
	private const string EditListItemPropertiesPostBackEventArgument = "editListItemProperties";

	public override AuthoringStates RequiredStates => AuthoringStates.IsCheckedOutToOtherUserFalse | AuthoringStates.InSharedView | AuthoringStates.SaveConflictExistsFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			if ((int)ConsoleUtilities.FormContextMode == 2 && !ConsoleUtilities.IsCheckedOutToCurrentUser(ConsoleUtilities.ContextualFile))
			{
				return GetConfirmJSWithPageHead("EditPropertiesPageNotCheckedOutSaveWarning", "editListItemProperties");
			}
			return "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "editListItemProperties");
		}
	}

	public EditListItemPropertiesAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("EditProperties"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_00bb: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!(eventArgument == "editListItemProperties"))
		{
			return;
		}
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false))
			{
				SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
				if (contextualListItem == null)
				{
					ULS.SendTraceTag(946549362u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Couldn't edit list item properties of current page: {0}, because list item was null", CommonUtilities.CurrentUri.AbsoluteUri);
					throw new SPException();
				}
				string urlForListItemEditPage = PublishingObjectStatus.GetUrlForListItemEditPage(contextualListItem, isReusableContent: false, editMode: true);
				ULS.SendTraceTag(946549363u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console: Current list item whose properties are being edited: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				urlForListItemEditPage = ConsoleUtilities.AddQueryStringParameterToUrl(urlForListItemEditPage, "Source", SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.PathAndQuery)));
				ConsoleUtilities.CleanRedirect(urlForListItemEditPage);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(946549364u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to edit list item properties for page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "editListItemPropertiesErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
