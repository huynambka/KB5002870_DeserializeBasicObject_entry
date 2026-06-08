using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[TargetSchemaVersion("14.0.1.0")]
internal class DlcUpgradeConversionObjects : DlcPrejoinedFarmAction
{
	public override string Description => "Rename Document Conversions services.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(2467423u, "Started DLCUpgradeConversionObjects.Upgrade.");
		try
		{
			((SPAction)this).Log.DebugTag(2467424u, "Upgrading the Microsoft Launcher name");
			if ((SPPersistedObject)(object)base.LauncherService != (SPPersistedObject)null)
			{
				((SPPersistedObject)base.LauncherService).Name = "DCLauncher16";
				((SPPersistedObject)base.LauncherService).Update();
				((SPAction)this).Log.DebugTag(2467425u, "Updated Launcher Service");
			}
			else
			{
				((SPAction)this).Log.DebugTag(2467426u, "No Launcher Service to update");
			}
			((SPAction)this).Log.DebugTag(2467427u, "Upgrading the Microsoft LoadBalancer name");
			if ((SPPersistedObject)(object)base.LoadBalancerService != (SPPersistedObject)null)
			{
				((SPPersistedObject)base.LoadBalancerService).Name = "DCLoadBalancer16";
				((SPPersistedObject)base.LoadBalancerService).Update();
				((SPAction)this).Log.DebugTag(2467456u, "Updated LoadBalancer Service");
			}
			else
			{
				((SPAction)this).Log.DebugTag(2467457u, "No LoadBalancer Service to update");
			}
		}
		catch (Exception ex)
		{
			((SPAction)this).Log.DebugTag(2467458u, ex.ToString());
			throw;
		}
		finally
		{
			((SPAction)this).Log.DebugTag(2467459u, "Finished DlcUpgradeConversionObjects.Upgrade");
		}
	}
}
