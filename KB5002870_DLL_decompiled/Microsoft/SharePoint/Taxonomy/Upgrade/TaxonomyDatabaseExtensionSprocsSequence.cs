using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[ActionBaseType(typeof(TaxonomyDatabaseExtensionSprocsAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[ContentDatabaseExtension(typeof(TaxonomyDatabaseExtension))]
[Guid("EB4D44FD-6B30-41B0-91DE-31B715E6A2F2")]
[Phase(102)]
[TargetSchemaVersion("16.0.15.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal sealed class TaxonomyDatabaseExtensionSprocsSequence : SPDatabaseSprocsSequence
{
	private static readonly Guid storedProcedureCheckSumId1 = new Guid("D8D6396C-4B17-45DB-A6D3-E6700FAE7C70");

	private static readonly Guid storedProcedureCheckSumId2 = new Guid("D8D6396C-4B17-45DB-A6D3-E6700FAE7C71");

	protected override string SqlFilePath => TaxonomyDatabaseExtension.SqlScriptFilePath;

	protected override string DatabaseConnectionString
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			string databaseConnectionString = ((SPDatabaseSequence)this).Database.DatabaseConnectionString;
			if (databaseConnectionString == null)
			{
				string text = "Could not detect any database connection string";
				((SPDelegate)this).Log.ErrorTag(7135714u, text);
				throw new SPUpgradeException(text);
			}
			return databaseConnectionString;
		}
	}

	protected override string SchemaName => "tax";

	public override Version TargetBuildVersion => TaxonomyDatabaseSequence.ExecutingAssemblyVersion;

	protected override Guid StoredProcedureChecksumId1 => storedProcedureCheckSumId1;

	protected override Guid StoredProcedureChecksumId2 => storedProcedureCheckSumId2;
}
