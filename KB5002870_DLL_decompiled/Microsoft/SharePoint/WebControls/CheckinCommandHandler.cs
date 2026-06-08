using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class CheckinCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupCheckin";

	protected override string WaitForCallbackStringId => "PageStateWaitScreenCheckingIn";

	public override string HandlerCommand => base.DefaultPostbackHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isCheckinEnabled();";

	public CheckinCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == ClientSideCommandId && parentStateControl.EnsureItemSavedIfEditMode(forceSave: false))
		{
			if (!SPPageStateContext.IsCheckedOutByOtherUser(SPPageStateContext.ContextualFile))
			{
				SPPageStateControl.RedirectToEditPropertiesPageIfAnyMissingRequiredFields(isUpload: true);
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
				SPPageStateContext.ContextualFile.CheckIn(value, SPCheckinType.MinorCheckIn);
				ULS.SendTraceTag(909402489u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Console: Checked in current page: {0}", parentStateControl.ContextUri);
				PageStateUtilities.CleanRedirect(parentStateControl.ContextUri, encodeUrl: false, endResponse: true);
			}
			else
			{
				ULS.SendTraceTag(909402979u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Failed to check in page: {0}, because it is checked out to another user", parentStateControl.ContextUri);
				SetGenericErrorMessage(SPResource.GetString("PageStatePageCheckedOutBySomebodyElse"));
			}
		}
	}
}
