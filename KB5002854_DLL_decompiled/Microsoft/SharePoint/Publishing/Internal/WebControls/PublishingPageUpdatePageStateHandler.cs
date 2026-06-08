using System.Security.Permissions;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingPageUpdatePageStateHandler : UpdatePageStateCommandHandler
{
	public PublishingPageUpdatePageStateHandler(SPPageStateControl psc)
		: base(psc)
	{
		((SPRibbonCommandHandler)this).waitScreenTitle = Resources.GetString("SchedulingWaitScreenTitle");
		((SPRibbonCommandHandler)this).waitScreenText = Resources.GetString("SchedulingWaitScreenText");
	}
}
