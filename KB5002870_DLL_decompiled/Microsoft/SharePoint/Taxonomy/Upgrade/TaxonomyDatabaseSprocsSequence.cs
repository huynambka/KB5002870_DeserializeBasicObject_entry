using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[ActionBaseType(typeof(TaxonomyDatabaseSprocsAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[Guid("286067C2-A9B5-40D8-803E-C7F926450998")]
[Phase(1)]
[TargetSchemaVersion("16.0.15.0")]
[TargetUpgradableObject(typeof(MetadataWebServiceDatabase))]
internal sealed class TaxonomyDatabaseSprocsSequence : SPDatabaseSprocsSequence
{
	internal const string TargetSchemaVersionString = "16.0.15.0";

	protected override SPStoredProcedureVerifier StoredProcedureVerifier
	{
		get
		{
			SPStoredProcedureVerifier storedProcedureVerifier = ((SPDatabaseSprocsSequence)this).StoredProcedureVerifier;
			storedProcedureVerifier.SetPermissionManager((SPDatabaseObjectPermissionManager)null);
			return storedProcedureVerifier;
		}
	}

	protected override string SqlFilePath => MetadataWebServiceDatabase.SqlScriptFilePath;

	protected override string DatabaseConnectionString
	{
		get
		{
			MetadataWebServiceDatabase metadataWebServiceDatabase = ((SPSequence)this).UpgradableObject as MetadataWebServiceDatabase;
			return ((SPDatabase)metadataWebServiceDatabase).DatabaseConnectionString;
		}
	}

	public override Version TargetBuildVersion => TaxonomyDatabaseSequence.ExecutingAssemblyVersion;
}
