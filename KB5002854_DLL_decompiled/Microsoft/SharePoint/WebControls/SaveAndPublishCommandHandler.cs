using System.Security.Permissions;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SaveAndPublishCommandHandler : PublishCommandHandler
{
	public override string ClientSideCommandId => "PageStateGroupSaveAndPublish";

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isSaveAndPublishEnabled();";

	public SaveAndPublishCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}
}
