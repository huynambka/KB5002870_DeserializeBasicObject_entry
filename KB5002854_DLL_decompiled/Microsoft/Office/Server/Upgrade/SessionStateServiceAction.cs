using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class SessionStateServiceAction : SPAction
{
	public override void Rollback()
	{
		((SPAction)this).Log.InfoTag(2467592u, "SessionStateServiceAction.Rollback called and doing nothing.");
	}

	public override void Commit()
	{
		((SPAction)this).Log.InfoTag(2467593u, "SessionStateServiceAction.Commit called and doing nothing.");
	}
}
