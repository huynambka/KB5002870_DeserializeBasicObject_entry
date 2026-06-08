namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.26.0")]
internal class MeetingsWorkSpaceMasterPageProvision_NoOp : SPSiteWssAction
{
	public override string Description => "Upgrade actions that must act on all meetings workspace webs to provision the new master page.";

	public override void Upgrade()
	{
	}
}
