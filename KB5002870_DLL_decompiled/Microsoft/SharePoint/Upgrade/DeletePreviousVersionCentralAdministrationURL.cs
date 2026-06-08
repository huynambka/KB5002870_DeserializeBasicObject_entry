using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.1.0")]
internal class DeletePreviousVersionCentralAdministrationURL : SPServerAction
{
	public override string Description => "Remove the CentralAdministrationURL and Config DSN in previous version of sharepoint registry.";

	public override void Upgrade()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSE12 + "\\WSS", writable: true);
			registryKey?.DeleteValue(SPConstants.CentralAdministrationURLValueName, throwOnMissingValue: false);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2458433u, string.Format(CultureInfo.InvariantCulture, "Could not delete the CentralAdministrationURL in previous version of sharepoint registry. {0}", new object[1] { ex }));
		}
		try
		{
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSE12 + "\\Secure\\ConfigDB", writable: true);
			if (registryKey2 != null)
			{
				registryKey2.DeleteValue(SPConstants.ConfigDbDsnValueName, throwOnMissingValue: false);
				registryKey2.DeleteValue(SPConstants.ConfigDbIdValueName, throwOnMissingValue: false);
			}
		}
		catch (Exception ex2)
		{
			base.Log.ErrorTag(2458434u, string.Format(CultureInfo.InvariantCulture, "Could not delete the config dsn in previous version of sharepoint registry. {0}", new object[1] { ex2 }));
		}
	}
}
