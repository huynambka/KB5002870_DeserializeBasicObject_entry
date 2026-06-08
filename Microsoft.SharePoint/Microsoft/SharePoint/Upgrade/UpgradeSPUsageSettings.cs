using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C0 RID: 12736
	[TargetSchemaVersion("4.0.8.0")]
	internal class UpgradeSPUsageSettings : SPFarmAction
	{
		// Token: 0x17009D2C RID: 40236
		// (get) Token: 0x0601E6ED RID: 124653 RVA: 0x00A7B439 File Offset: 0x00A79639
		public override string Description
		{
			get
			{
				return "Upgrades farm legacy usage settings into the usage logging infrastructure.";
			}
		}

		// Token: 0x0601E6EE RID: 124654 RVA: 0x00A7B440 File Offset: 0x00A79640
		public override void Upgrade()
		{
			base.Log.InfoTag(2458324U, "Getting local SPFarm object.");
			SPFarm farm = base.Farm;
			if (null == farm)
			{
				throw new SPUpgradeException("Can't upgrade usage settings because this.Farm is null.");
			}
			base.Log.InfoTag(2458325U, "Ensuring usage manager instance.");
			SPUsageManager spusageManager = farm.GetChild<SPUsageManager>();
			if (spusageManager == null)
			{
				base.Log.InfoTag(2458326U, "Creating Usage Manager instance...");
				spusageManager = new SPUsageManager(farm);
				base.Log.InfoTag(2458327U, "Updating Usage Manager object...");
				spusageManager.Update(true);
			}
			base.Log.InfoTag(2458328U, "Looking for existing usage settings in administration SPWebService object.");
			SPWebService administrationService = SPWebService.AdministrationService;
			SPUsageSettings spusageSettings = ((administrationService != null) ? administrationService.UsageSettings : null);
			bool flag;
			string text;
			if (spusageSettings != null)
			{
				flag = spusageSettings.LoggingEnabled;
				text = spusageSettings.LogFilesDirectory;
				base.Log.InfoTag(2458329U, "Logging enabled value from usage settings is: {0}", new object[] { flag });
				base.Log.InfoTag(2458330U, "Log directory value from usage settings is: {0}", new object[] { text });
				if (!SPUtilityInternal.IsLogLocationValid(text, 181))
				{
					base.Log.InfoTag(2458331U, "Log directory from usage settings is invalid.");
					text = SPUtility.GetCurrentGenericSetupPath("Logs");
				}
				base.Log.InfoTag(2458332U, "Deleting legacy usage settings object...");
				SPUsageIdentityTable spusageIdentityTable = farm.GetObject(string.Empty, spusageSettings.Id, typeof(SPUsageIdentityTable)) as SPUsageIdentityTable;
				if (spusageIdentityTable != null)
				{
					base.Log.InfoTag(2458333U, "Deleting legacy usage identity table...");
					spusageIdentityTable.Delete();
					base.Log.InfoTag(2458334U, "Deleted legacy usage identity table successfully.");
				}
				spusageSettings.Delete();
				base.Log.InfoTag(2458335U, "Deleted legacy usage settings object successfully.");
			}
			else
			{
				base.Log.InfoTag(2458336U, "No previous usage settings were found. Default values will be used.");
				flag = false;
				text = SPUtility.GetCurrentGenericSetupPath("Logs");
			}
			base.Log.InfoTag(2458337U, "Initializing usage logging enabled to '{0}'.", new object[] { flag });
			spusageManager.LoggingEnabled = flag;
			base.Log.InfoTag(2458338U, "Initializing usage log directory to '{0}'.", new object[] { text });
			spusageManager.UsageLogDir = text;
			base.Log.InfoTag(2458339U, "Updating Usage Manager object...");
			spusageManager.Update(true);
			base.Log.InfoTag(2458368U, "Provisioning Usage Manager locally...");
			spusageManager.Provision();
			if (flag)
			{
				base.Log.InfoTag(2458369U, "Usage was previously enabled, so we'll ensure that the usage application is created.");
				SPUsageService.EnsureApplication();
				base.Log.InfoTag(2458370U, "Usage application has been created.");
			}
			base.Log.InfoTag(2458371U, "SPUsageManager has been added to farm.");
		}
	}
}
