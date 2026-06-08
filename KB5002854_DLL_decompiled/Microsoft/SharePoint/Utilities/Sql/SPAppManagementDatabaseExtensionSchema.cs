using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SPAppManagementDatabaseExtensionSchema : SqlSchema
{
	internal const string AppManagementSchema = "am";

	internal const string PartitionKeyName = "CompositePartitionKey";

	internal const int PartitionKeySize = 529;

	internal override bool UseSchemaNameInTypeAndTvpDropScript => true;

	private static void ApplyUpgradeActions(SqlSchema schema, TextWriter tw)
	{
		if (tw == null)
		{
		}
	}

	private static SPAppManagementDatabaseExtensionSchema BuildSchemaUpgraded()
	{
		SPAppManagementDatabaseExtensionSchema sPAppManagementDatabaseExtensionSchema = BuildUpgradedLegacySchema();
		ApplyUpgradeActions(sPAppManagementDatabaseExtensionSchema, null);
		return sPAppManagementDatabaseExtensionSchema;
	}

	internal static SPAppManagementDatabaseExtensionSchema BuildSchemaLatest()
	{
		SPAppManagementDatabaseExtensionSchema sPAppManagementDatabaseExtensionSchema = BuildSchemaUpgraded();
		sPAppManagementDatabaseExtensionSchema.AddDefaultRoles();
		return sPAppManagementDatabaseExtensionSchema;
	}

	internal static SPAppManagementDatabaseExtensionSchema BuildUpgradedLegacySchema()
	{
		SPAppManagementDatabaseExtensionSchema sPAppManagementDatabaseExtensionSchema = new SPAppManagementDatabaseExtensionSchema();
		SPAppManagementSqlSchema.BuildUpgradedLegacySchema(sPAppManagementDatabaseExtensionSchema, null);
		return sPAppManagementDatabaseExtensionSchema;
	}

	internal static SPAppManagementDatabaseExtensionSchema BuildBaseMinDbSchema()
	{
		SPAppManagementDatabaseExtensionSchema sPAppManagementDatabaseExtensionSchema = new SPAppManagementDatabaseExtensionSchema();
		SPAppManagementSqlSchema.BuildSchema15(sPAppManagementDatabaseExtensionSchema);
		SPAppManagementSqlSchemaUpgradeActions.AddArrayOfGuidsTVP().UpdateSchema(sPAppManagementDatabaseExtensionSchema, null);
		SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserPermsTable().UpdateSchema(sPAppManagementDatabaseExtensionSchema, null);
		SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserRevocationsTable().UpdateSchema(sPAppManagementDatabaseExtensionSchema, null);
		SPAppManagementSqlSchemaUpgradeActions.AddApprovedAppsTable().UpdateSchema(sPAppManagementDatabaseExtensionSchema, null);
		return sPAppManagementDatabaseExtensionSchema;
	}

	public SPAppManagementDatabaseExtensionSchema()
		: base(SqlDbType.VarBinary, "am", "dbo", foreignKeysEnforced: true)
	{
	}

	internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		tw.WriteLine();
		tw.WriteLine("#ifdef CLEAN_INSTALL");
		base.GenerateTables(tw, dropExisting, createIfNotExists);
		tw.WriteLine();
		tw.WriteLine("#endif");
		tw.WriteLine();
	}

	internal override void GenerateSchemaForClean(TextWriter sw)
	{
		GenerateSchemaForClean(sw, includeTables: true);
	}

	internal void GenerateSchemaForClean(TextWriter sw, bool includeTables)
	{
		base.GenerateSchemaForClean(sw);
		GenerateDropStoredProceduresWithTVP(sw);
		GenerateCustomTypes(sw, dropExisting: true);
		if (includeTables)
		{
			GenerateTables(sw, dropExisting: false, createIfNotExists: true);
			GenerateTableOptions(sw);
			GenerateIndicies(sw, dropExisting: false, createIfNotExists: true);
		}
		GenerateTVFs(sw, dropExisting: true);
		GenerateConstraints(sw, dropExisting: true, createIfNotExists: false);
		GenerateStoredProcedures(sw, dropExistingWithTVP: false, dropExistingWithoutTVP: true);
	}

	internal override void GenerateSchemaForUpgrade(TextWriter tw)
	{
		throw new NotImplementedException();
	}

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		return copyType == SqlPartitionType.SiteSubscriptionId;
	}
}
