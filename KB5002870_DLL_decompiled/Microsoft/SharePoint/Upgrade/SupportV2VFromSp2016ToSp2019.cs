namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.1")]
internal class SupportV2VFromSp2016ToSp2019 : SPSubscriptionSettingsDatabaseAction
{
	public override string Description => "Support V2V from SP2016 to SP2019.";

	public override void Upgrade()
	{
	}
}
