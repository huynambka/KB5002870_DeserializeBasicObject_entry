namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.0")]
internal class UpgradeSyncBackgroundPollShortIntervalSetting : SPWebApplicationAction
{
	public override string Description => "Sets BackgroundPollShortIntervalStart and BackgroundPollShortIntervalEnd to around 5 minutes.";

	public override void Upgrade()
	{
	}
}
