using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.8.0")]
internal class UpgradeSPUsageSettings : SPFarmAction
{
	public override string Description => "Upgrades farm legacy usage settings into the usage logging infrastructure.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458324u, "Getting local SPFarm object.");
		SPFarm farm = base.Farm;
		if (null == farm)
		{
			throw new SPUpgradeException("Can't upgrade usage settings because this.Farm is null.");
		}
		base.Log.InfoTag(2458325u, "Ensuring usage manager instance.");
		SPUsageManager sPUsageManager = farm.GetChild<SPUsageManager>();
		if (sPUsageManager == null)
		{
			base.Log.InfoTag(2458326u, "Creating Usage Manager instance...");
			sPUsageManager = new SPUsageManager(farm);
			base.Log.InfoTag(2458327u, "Updating Usage Manager object...");
			sPUsageManager.Update(ensure: true);
		}
		base.Log.InfoTag(2458328u, "Looking for existing usage settings in administration SPWebService object.");
		bool flag = false;
		string text = null;
		SPWebService administrationService = SPWebService.AdministrationService;
		SPUsageSettings sPUsageSettings = ((administrationService != null) ? administrationService.UsageSettings : null);
		if (sPUsageSettings != null)
		{
			flag = sPUsageSettings.LoggingEnabled;
			text = sPUsageSettings.LogFilesDirectory;
			base.Log.InfoTag(2458329u, "Logging enabled value from usage settings is: {0}", flag);
			base.Log.InfoTag(2458330u, "Log directory value from usage settings is: {0}", text);
			if (!SPUtilityInternal.IsLogLocationValid(text, 181))
			{
				base.Log.InfoTag(2458331u, "Log directory from usage settings is invalid.");
				text = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Logs");
			}
			base.Log.InfoTag(2458332u, "Deleting legacy usage settings object...");
			SPUsageIdentityTable sPUsageIdentityTable = farm.GetObject(string.Empty, sPUsageSettings.Id, typeof(SPUsageIdentityTable)) as SPUsageIdentityTable;
			if (sPUsageIdentityTable != null)
			{
				base.Log.InfoTag(2458333u, "Deleting legacy usage identity table...");
				sPUsageIdentityTable.Delete();
				base.Log.InfoTag(2458334u, "Deleted legacy usage identity table successfully.");
			}
			sPUsageSettings.Delete();
			base.Log.InfoTag(2458335u, "Deleted legacy usage settings object successfully.");
		}
		else
		{
			base.Log.InfoTag(2458336u, "No previous usage settings were found. Default values will be used.");
			flag = false;
			text = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Logs");
		}
		base.Log.InfoTag(2458337u, "Initializing usage logging enabled to '{0}'.", flag);
		sPUsageManager.LoggingEnabled = flag;
		base.Log.InfoTag(2458338u, "Initializing usage log directory to '{0}'.", text);
		sPUsageManager.UsageLogDir = text;
		base.Log.InfoTag(2458339u, "Updating Usage Manager object...");
		sPUsageManager.Update(ensure: true);
		base.Log.InfoTag(2458368u, "Provisioning Usage Manager locally...");
		sPUsageManager.Provision();
		if (flag)
		{
			base.Log.InfoTag(2458369u, "Usage was previously enabled, so we'll ensure that the usage application is created.");
			SPUsageService.EnsureApplication();
			base.Log.InfoTag(2458370u, "Usage application has been created.");
		}
		base.Log.InfoTag(2458371u, "SPUsageManager has been added to farm.");
	}
}
