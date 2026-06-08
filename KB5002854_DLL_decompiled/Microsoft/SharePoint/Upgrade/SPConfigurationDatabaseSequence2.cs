using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPConfigurationDatabaseAction2))]
[BackwardsCompatibleSchemaVersion("15.0.1.0")]
[Guid("F4D348C4-A6E9-4ed5-BDB2-2358B74EF902")]
[Phase(1)]
[TargetSchemaVersion("15.0.1.0")]
[TargetUpgradableObject(typeof(SPConfigurationDatabase))]
internal sealed class SPConfigurationDatabaseSequence2 : SPDatabaseWssSequence
{
	private SPConfigurationDatabase ConfigurationDatabase => base.UpgradableObject as SPConfigurationDatabase;

	protected override string DatabaseConnectionString
	{
		get
		{
			string text = ConfigurationDatabase.UpgradeContext["ConfigurationDatabase"];
			if (text == null && null != ConfigurationDatabase)
			{
				text = ConfigurationDatabase.DatabaseConnectionString;
			}
			if (text == null)
			{
				string text2 = "Could not detect any configuration database connection string";
				base.Log.ErrorTag(2459584u, text2);
				throw new SPUpgradeException(text2);
			}
			return text;
		}
	}

	public override bool IsApplicable
	{
		get
		{
			string text = ConfigurationDatabase.UpgradeContext["DatabaseSchemaOnly"];
			if (text != null)
			{
				return false;
			}
			return base.IsApplicable;
		}
	}

	public override void Upgrade()
	{
		ConfigurationDatabase.ResolveObjectAndClassVersions(base.Log);
		base.Upgrade();
	}

	public override void PostUpgrade()
	{
		SPFarm local = SPFarm.Local;
		if (null != local && local.ConfigurationDatabase != null)
		{
			local.ConfigurationDatabase.Invalidate();
		}
		base.PostUpgrade();
	}
}
