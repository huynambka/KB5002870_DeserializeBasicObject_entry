using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

internal abstract class ServerAction : SPAction
{
	protected SearchServiceInstance SearchServiceInstance => (((SPAction)this).SPSequence as ServerSequence).SearchServiceInstance;

	protected SPServer Server => (((SPAction)this).SPSequence as ServerSequence).Server;

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
