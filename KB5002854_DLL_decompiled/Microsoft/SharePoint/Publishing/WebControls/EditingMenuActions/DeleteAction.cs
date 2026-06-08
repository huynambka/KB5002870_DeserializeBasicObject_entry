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
public sealed class DeleteAction : ConsoleAction
{
	private const string DeletePagePostBackEventArgument = "deletePage";

	public override SPBasePermissions UserRights => (SPBasePermissions)8;

	public override AuthoringStates RequiredStates => DeletePageRequiredStates;

	internal override AuthoringStatesEx RequiredStatesEx => AuthoringStatesEx.PageAccessedUsingFriendlyUrlFalse;

	internal static AuthoringStates DeletePageRequiredStates => AuthoringStates.IsDocLibListItemTrue | AuthoringStates.IsCheckedOutToOtherUserFalse | AuthoringStates.IsDefaultPageFalse;

	public override string NavigateUrl
	{
		get
		{
			string text = ((!ConsoleUtilities.ContextualSite.WebApplication.RecycleBinEnabled) ? string.Format(CultureInfo.CurrentUICulture, Resources.GetString("DeleteConfirmation")) : string.Format(CultureInfo.CurrentUICulture, Resources.GetString("RecycleConfirmation")));
			return "javascript:if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')) " + Page.ClientScript.GetPostBackEventReference(this, "deletePage");
		}
	}

	public DeleteAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("DeletePage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_002a: Expected O, but got Unknown
		if (!(eventArgument == "deletePage"))
		{
			return;
		}
		try
		{
			SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
			string defaultPageUrl = ConsoleUtilities.DefaultPageUrl;
			CommonUtilities.DeleteListItem(contextualListItem);
			ConsoleUtilities.CleanRedirect(defaultPageUrl, encodeUrl: true, endResponse: true);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459317u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to delete page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode actions = new ConsoleNode();
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, actions));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
