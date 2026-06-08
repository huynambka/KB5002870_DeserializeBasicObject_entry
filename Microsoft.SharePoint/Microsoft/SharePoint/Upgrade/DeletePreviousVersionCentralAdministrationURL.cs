using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D7 RID: 13015
	[TargetSchemaVersion("4.0.1.0")]
	internal class DeletePreviousVersionCentralAdministrationURL : SPServerAction
	{
		// Token: 0x17009E70 RID: 40560
		// (get) Token: 0x0601EAAD RID: 125613 RVA: 0x00A89C2B File Offset: 0x00A87E2B
		public override string Description
		{
			get
			{
				return "Remove the CentralAdministrationURL and Config DSN in previous version of sharepoint registry.";
			}
		}

		// Token: 0x0601EAAE RID: 125614 RVA: 0x00A89C34 File Offset: 0x00A87E34
		public override void Upgrade()
		{
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSE12 + "\\WSS", true))
				{
					if (registryKey != null)
					{
						registryKey.DeleteValue(SPConstants.CentralAdministrationURLValueName, false);
					}
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2458433U, string.Format(CultureInfo.InvariantCulture, "Could not delete the CentralAdministrationURL in previous version of sharepoint registry. {0}", new object[] { ex }));
			}
			try
			{
				using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSE12 + "\\Secure\\ConfigDB", true))
				{
					if (registryKey2 != null)
					{
						registryKey2.DeleteValue(SPConstants.ConfigDbDsnValueName, false);
						registryKey2.DeleteValue(SPConstants.ConfigDbIdValueName, false);
					}
				}
			}
			catch (Exception ex2)
			{
				base.Log.ErrorTag(2458434U, string.Format(CultureInfo.InvariantCulture, "Could not delete the config dsn in previous version of sharepoint registry. {0}", new object[] { ex2 }));
			}
		}
	}
}
