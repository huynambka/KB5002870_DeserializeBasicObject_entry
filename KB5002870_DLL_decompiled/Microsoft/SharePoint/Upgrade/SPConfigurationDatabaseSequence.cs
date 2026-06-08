using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPConfigurationDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.10.0")]
[Guid("60B1F2BE-5130-45AB-AF1D-EDD34E626B5D")]
[Phase(0)]
[TargetSchemaVersion("16.0.10.0")]
[TargetUpgradableObject(typeof(SPConfigurationDatabase))]
internal sealed class SPConfigurationDatabaseSequence : SPDatabaseWssSequence
{
	internal const string ExtensionMapVersionColumn = "16.0.5.0";

	internal const string AddDependenciesDependantIdIndex = "16.0.6.0";

	internal const string AddDependenciesDependantIdTVF = "16.0.7.0";

	internal const string ConfigCollectionCache = "16.0.7.0";

	internal const string AddIndexOnVersionColumnSiteMapTable = "16.0.8.0";

	internal const string AddMovedSitesTable = "16.0.9.0";

	internal const string GrantPermissionToMovedSitesSprocs = "16.0.10.0";

	internal override SqlSchema BaseSqlSchema => (SqlSchema)SPConfigDBSqlSchema.Schema.Copy();

	internal override SqlSchema UpgradedSqlSchema => SPConfigDBSqlSchema.SchemaLatest;

	internal static SqlFile SqlFileProvisionUpgrade => SqlFile.ConfigurationDatabaseUpgrade;

	internal static SqlFile SqlFileProvision => SqlFile.ConfigurationDatabase;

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
				base.Log.ErrorTag(2459552u, text2);
				throw new SPUpgradeException(text2);
			}
			return text;
		}
	}

	public override void Upgrade()
	{
		TriState isBackwardsCompatible = IsBackwardsCompatible;
		if (isBackwardsCompatible == TriState.NA)
		{
			throw new InvalidOperationException(SPResource.GetString("UnSupportedContentDatabase"));
		}
		base.Upgrade();
	}

	public override void PostUpgrade()
	{
		base.PostUpgrade();
		ConfigurationDatabase.CreateContentSafeStoredProcedureRole();
	}
}
