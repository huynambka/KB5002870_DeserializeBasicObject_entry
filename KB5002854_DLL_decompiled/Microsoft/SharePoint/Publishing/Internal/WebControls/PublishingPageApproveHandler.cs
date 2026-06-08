using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingPageApproveHandler : ApproveCommandHandler
{
	public override string HandlerCommand => ((SPRibbonCommandHandler)this).DefaultPostbackHandlerCommand;

	public PublishingPageApproveHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		if (!(eventArgument == ((SPRibbonCommandHandler)this).ClientSideCommandId))
		{
			return;
		}
		PublishingPageStateControl publishingPageStateControl = ((SPRibbonCommandHandler)this).parentStateControl as PublishingPageStateControl;
		if (publishingPageStateControl.EnsureSchedulingStateIsValid())
		{
			if (((SPRibbonCommandHandler)this).WorkflowPostbackCommand != null)
			{
				((ApproveCommandHandler)this).RaisePostBackEvent(eventArgument);
				return;
			}
			((ApproveCommandHandler)this).ApproveFileWithComments();
			ConsoleUtilities.CleanRedirect(((SPRibbonCommandHandler)this).parentStateControl.ContextUri, encodeUrl: false, endResponse: true);
		}
	}
}
