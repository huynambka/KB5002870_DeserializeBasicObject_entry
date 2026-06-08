namespace Microsoft.SharePoint.Upgrade;

public abstract class SPWebAction : SPAction
{
	protected virtual SPWeb Web => base.UpgradableObject as SPWeb;

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
