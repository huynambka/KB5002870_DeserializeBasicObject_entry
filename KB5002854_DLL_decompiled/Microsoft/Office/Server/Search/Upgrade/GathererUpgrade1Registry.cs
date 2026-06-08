using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("13.0.2.0")]
internal class GathererUpgrade1Registry : ServerAction
{
	public override string Description => "GathererUpgrade1Registry";

	public override void Upgrade()
	{
		try
		{
			((SPAction)this).Log.DebugTag(2474311u, "GathererUpgrade1Registry.Upgrade");
			SearchServiceInstance searchServiceInstance = base.SearchServiceInstance;
			if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
			{
				((SPAction)this).Log.DebugTag(2474312u, "No SearchServiceInstance on this server. GathererUpgrade1Registry action is skipped.");
				return;
			}
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search\\Global\\Gathering Manager", writable: true);
			if (registryKey != null && registryKey.GetValue("PluginPingFrequency") != null)
			{
				registryKey.SetValue("PluginPingFrequency", 1);
			}
		}
		finally
		{
			((SPAction)this).Log.DebugTag(2474313u, "Finished GathererUpgrade1Registry.Upgrade");
		}
	}
}
