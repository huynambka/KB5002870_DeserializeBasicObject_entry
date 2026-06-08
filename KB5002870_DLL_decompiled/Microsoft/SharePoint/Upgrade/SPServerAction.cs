namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPServerAction : SPAction
{
	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
