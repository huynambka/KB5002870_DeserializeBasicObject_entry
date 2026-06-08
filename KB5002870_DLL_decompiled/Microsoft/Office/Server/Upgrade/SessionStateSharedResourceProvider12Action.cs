using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class SessionStateSharedResourceProvider12Action : SharedResourceProvider12Action
{
	public override void Rollback()
	{
		((SPAction)this).Log.InfoTag(2467668u, "SessionStateSharedResourceProvider12Action.Rollback called and doing nothing.");
	}

	public override void Commit()
	{
		((SPAction)this).Log.InfoTag(2467669u, "SessionStateSharedResourceProvider12Action.Commit called and doing nothing.");
	}
}
