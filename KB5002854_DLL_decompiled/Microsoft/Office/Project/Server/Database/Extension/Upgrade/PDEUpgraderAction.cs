using System;
using System.Resources;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

internal abstract class PDEUpgraderAction : SPContentDatabaseExtensionUpgradeAction
{
	private readonly string[] BATCH_SEPARATOR = new string[1] { "\nGO" };

	protected static ResourceManager s_resourceManager = new ResourceManager("PDEGeneratedDatabaseUpgradeScripts", typeof(PDEUpgraderAction).Assembly);

	private Lazy<SPUpgradeContext> _upgradeContext;

	private SPUpgradeContext UpgradeContext => _upgradeContext.Value;

	public override bool ShouldRun
	{
		get
		{
			if (!(((SPAction)this).SPSequence is PDEUpgradeSequence pDEUpgradeSequence))
			{
				((SPAction)this).Log.ErrorTag(9204449u, "PDEUpgraderAction '{0}' called from a sequence which is not PDEUpgradeSequence. Skipping the action.", new object[1] { ((SPAction)this).Description });
				return true;
			}
			((SPAction)this).Log.DebugTag(9204450u, "PDEUpgraderAction '{0}' is being {1} because ShouldSkipUpgraders is set to {2}", new object[3]
			{
				((SPAction)this).Description,
				pDEUpgradeSequence.ShouldSkipUpgraders ? "skipped" : "executed",
				pDEUpgradeSequence.ShouldSkipUpgraders
			});
			return !pDEUpgradeSequence.ShouldSkipUpgraders;
		}
	}

	protected PDEUpgraderAction()
	{
		Func<SPUpgradeContext> valueFactory = delegate
		{
			object upgradableObject = ((SPAction)this).UpgradableObject;
			SPPersistedUpgradableObject val = (SPPersistedUpgradableObject)((upgradableObject is SPPersistedUpgradableObject) ? upgradableObject : null);
			return ((SPPersistedObject)(object)val != (SPPersistedObject)null) ? val.UpgradeContext : null;
		};
		_upgradeContext = new Lazy<SPUpgradeContext>(valueFactory);
	}

	protected void ExecuteUpgraderSqlScript(string sql)
	{
		((SPAction)this).Log.DebugTag(4281991u, $"Running {((object)this).GetType().Name}.");
		string[] array = sql.Split(BATCH_SEPARATOR, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = text.Trim();
			if (text2.Length >= 1)
			{
				Telemetry.ExecuteScriptWithTelemetry(((SPDatabaseAction)this).SqlSession, text2, ((SPAction)this).Log, areWarningsErrors: false);
			}
		}
	}

	protected void SetLatestSchemaProvisioned()
	{
		if (((SPAction)this).SPSequence is PDEUpgradeSequence pDEUpgradeSequence)
		{
			((SPAction)this).Log.DebugTag(9204451u, "Setting the ShouldSkipUpgraders flag to True to prevent the execution of other upgraders as the latest schema is already applied.");
			pDEUpgradeSequence.ShouldSkipUpgraders = true;
		}
		else
		{
			((SPAction)this).Log.ErrorTag(9204480u, "PDEUpgraderAction '{0}' called from a sequence which is not PDEUpgradeSequence.", new object[1] { ((SPAction)this).Description });
		}
	}
}
