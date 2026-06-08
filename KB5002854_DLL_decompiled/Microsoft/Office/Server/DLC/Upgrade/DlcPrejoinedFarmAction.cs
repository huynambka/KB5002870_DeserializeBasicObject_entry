using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

internal abstract class DlcPrejoinedFarmAction : SPAction
{
	protected SPWindowsService LauncherService => (((SPAction)this).SPSequence as DlcPrejoinedFarmSequence).LauncherService;

	protected SPWindowsService LoadBalancerService => (((SPAction)this).SPSequence as DlcPrejoinedFarmSequence).LoadBalancerService;

	public override void Rollback()
	{
	}

	public override void Commit()
	{
	}
}
