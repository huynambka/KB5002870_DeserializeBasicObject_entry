using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SPSiteMapDBSqlSchema : SqlSchema
{
	private static SPSiteMapDBSqlSchema s_schemaBase = BuildSchema();

	private static SPSiteMapDBSqlSchema s_schemaUpgraded = GetSchemaForVersion(new Version(int.MaxValue, int.MaxValue));

	internal static SPSiteMapDBSqlSchema SchemaBase => s_schemaBase;

	internal static SPSiteMapDBSqlSchema SchemaLatest => s_schemaUpgraded;

	internal static SPSiteMapDBSqlSchema GetSchemaForVersion(Version ver, SPSiteMapDBSqlSchema schema = null, TextWriter tw = null)
	{
		if (schema == null)
		{
			schema = (SPSiteMapDBSqlSchema)SchemaBase.Copy();
		}
		if (ver >= new Version("16.0.1.0"))
		{
			SPSqlSiteMapSchemaUpgradeActions.AddExtensionMapTable().UpdateSchema(schema, tw);
		}
		if (ver >= new Version("16.0.3.0"))
		{
			SPSqlSiteMapSchemaUpgradeActions.UpdateTVF_SiteMap_Id_Visible().UpdateSchema(schema, tw);
			SPSqlSiteMapSchemaUpgradeActions.UpdateTVF_SiteMap_Path().UpdateSchema(schema, tw);
		}
		if (ver >= new Version("16.0.4.0"))
		{
			SPSqlSiteMapSchemaUpgradeActions.AddVersionColumn().UpdateSchema(schema, tw);
		}
		if (ver >= new Version("16.0.5.0"))
		{
			SPSqlSiteMapSchemaUpgradeActions.AddIndexOnVersionColumnSiteMapTable().UpdateSchema(schema, tw);
		}
		if (ver >= new Version("16.0.6.0"))
		{
			SPSqlSiteMapSchemaUpgradeActions.AddIndexOnVersionColumnExtensionMapTable().UpdateSchema(schema, tw);
		}
		if (ver >= new Version("16.0.7.0"))
		{
			SPSqlSiteMapSchemaUpgradeActions.AddMovedSitesTable().UpdateSchema(schema, tw);
		}
		return schema;
	}

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		return false;
	}

	internal override void AddTVF(string tvfName, Index idx, params Restriction[] args)
	{
		AddTVF(tvfName, idx, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
	}

	internal override void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, params Restriction[] args)
	{
		AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
	}

	private static SPSiteMapDBSqlSchema BuildSchema()
	{
		SPSiteMapDBSqlSchema sPSiteMapDBSqlSchema = new SPSiteMapDBSqlSchema(null);
		sPSiteMapDBSqlSchema.AddTableValuedType("tvpArrayOfGuids", new Column("GuidValue", SqlDbType.UniqueIdentifier, nullable: false));
		sPSiteMapDBSqlSchema.AddTableValuedType("tvpSiteUrls2", new Column("HostHeader", SqlDbType.NVarChar, 128, nullable: false), new Column("Scheme", SqlDbType.NVarChar, 5, nullable: false), new Column("UrlZone", SqlDbType.TinyInt, nullable: false), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: true));
		Table tbl = sPSiteMapDBSqlSchema.AddTable("SiteMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("DeletionTime", SqlDbType.DateTime, nullable: true), new Column("DatabaseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Path", SqlDbType.NVarChar, 128, nullable: false), new Column("Pairing", SqlDbType.TinyInt, nullable: false, "0"), new Column("Status", SqlDbType.Int, nullable: false), new Column("Version", SqlDbType.Timestamp, nullable: false), new Column("RedirectUrl", SqlDbType.NVarChar, 512, nullable: true), new Column("HostHeaderIsSiteName", SqlDbType.Bit, nullable: false, "0"), new Column("SubscriptionId", SqlDbType.UniqueIdentifier, nullable: true), new SparseColumn("SourceSiteId", SqlDbType.UniqueIdentifier), new Column("SubscriptionName", SqlDbType.NVarChar, 48, nullable: true), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: true));
		Index idx = sPSiteMapDBSqlSchema.AddIndex("PK_SiteMap", tbl, IndexType.NonClusteredPrimaryKey, "Id", "DeleteTransactionId");
		Index idx2 = sPSiteMapDBSqlSchema.AddIndex("IX_SiteMap_DatabaseId_Path", tbl, IndexType.ClusteredUnique, "Path", "DatabaseId", "DeleteTransactionId");
		sPSiteMapDBSqlSchema.AddIndex("IX_SiteMap_DatabaseId_SubscriptionId", tbl, IndexType.NonClusteredNonUnique, "DatabaseId", "SubscriptionId");
		sPSiteMapDBSqlSchema.AddIndex("IX_SiteMap_SubscriptionId_DatabaseId", tbl, IndexType.NonClusteredNonUnique, "SubscriptionId", "DatabaseId");
		sPSiteMapDBSqlSchema.AddIndex("IX_SiteMap_Path_HostHeaderIsSiteName", tbl, IndexType.NonClusteredNonUnique, "Path", "HostHeaderIsSiteName");
		sPSiteMapDBSqlSchema.AddIndex("IX_SiteMap_AppSiteDomainPrefix", tbl, IndexType.NonClusteredNonUnique, "SubscriptionName", "AppSiteDomainId");
		sPSiteMapDBSqlSchema.AddIndex("IX_SiteMap_DatabaseId_DeletionTime", tbl, IndexType.NonClusteredNonUnique, "DatabaseId", "DeletionTime");
		sPSiteMapDBSqlSchema.AddTVF("TVF_SiteMap_Visible_EvalSites", idx2, new ParameterRestriction("DatabaseId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ConstantIsNotNullRestriction("SourceSiteId"));
		sPSiteMapDBSqlSchema.AddTVF("TVF_SiteMap_Id_Visible", idx, new ParameterRestriction("Id"), new ConstantRestriction("DeleteTransactionId", "0x"));
		sPSiteMapDBSqlSchema.AddTVF("TVF_SiteMap_Path", idx2, new ParameterRestriction("Path"));
		sPSiteMapDBSqlSchema.AddTVF("TVF_SiteMap_Id", idx, new ParameterRestriction("Id"));
		Table tbl2 = sPSiteMapDBSqlSchema.AddTable("DatabaseRegistration", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DatabaseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FarmId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx3 = sPSiteMapDBSqlSchema.AddIndex("IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId", tbl2, IndexType.ClusteredUnique, "DatabaseId", "FarmId", "ApplicationId");
		sPSiteMapDBSqlSchema.AddIndex("IX_DatabaseRegistration_FarmId_ApplicationId", tbl2, IndexType.NonClusteredNonUnique, "FarmId", "ApplicationId");
		sPSiteMapDBSqlSchema.AddTVF("TVF_DatabaseRegistration_PK", idx3, TVF.LockHint.NoLock, new ParameterRestriction("DatabaseId"), new ParameterRestriction("FarmId"), new ParameterRestriction("ApplicationId"));
		sPSiteMapDBSqlSchema.AddTVF("TVF_DatabaseRegistration_DatabaseId_FarmId", idx3, TVF.LockHint.NoLock, new ParameterRestriction("DatabaseId"), new ParameterRestriction("FarmId"));
		sPSiteMapDBSqlSchema.AddTVF("TVF_DatabaseRegistration_DatabaseId", idx3, TVF.LockHint.NoLock, new ParameterRestriction("DatabaseId"));
		Table tbl3 = sPSiteMapDBSqlSchema.AddTable("SiteCounts", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DatabaseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("NumSites", SqlDbType.Int, nullable: false));
		sPSiteMapDBSqlSchema.AddIndex("PK_DatabaseId", tbl3, IndexType.ClusteredPrimaryKey, "DatabaseId");
		Table table = sPSiteMapDBSqlSchema.AddTable("SiteUrlMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("Scheme", SqlDbType.TinyInt, nullable: false), new Column("HostAndPath", SqlDbType.NVarChar, 128, nullable: false), new Column("UrlZone", SqlDbType.TinyInt, nullable: false), new Column("SubscriptionName", SqlDbType.NVarChar, 48, nullable: true), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: true));
		sPSiteMapDBSqlSchema.AddIndex("PK_SiteUrlMap", table, IndexType.ClusteredPrimaryKey, "DeleteTransactionId", "HostAndPath", "Scheme");
		Index idx4 = sPSiteMapDBSqlSchema.AddIndex("IX_SiteUrlMap_SiteId", table, IndexType.NonClusteredNonUnique, "SiteId", "DeleteTransactionId");
		sPSiteMapDBSqlSchema.AddIndex("IX_SiteUrlMap_AppSiteDomainPrefix", table, IndexType.NonClusteredNonUnique, "SubscriptionName", "AppSiteDomainId");
		sPSiteMapDBSqlSchema.AddFKConstraint("FK_SiteUrlMap_Site", table, new string[2] { "SiteId", "DeleteTransactionId" }, "SiteMap", new string[2] { "Id", "DeleteTransactionId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sPSiteMapDBSqlSchema.AddTVF("TVF_SiteUrlMap_SiteId", idx4, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		Table table2 = sPSiteMapDBSqlSchema.AddTable("SiteAppMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("SubscriptionName", SqlDbType.NVarChar, 48, nullable: false), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: false));
		Index idx5 = sPSiteMapDBSqlSchema.AddIndex("PK_SiteAppMap", table2, IndexType.ClusteredPrimaryKey, "SubscriptionName", "AppSiteDomainId");
		sPSiteMapDBSqlSchema.AddIndex("IX_SiteAppMap_SiteId", table2, IndexType.NonClusteredNonUnique, "SiteId", "DeleteTransactionId");
		sPSiteMapDBSqlSchema.AddFKConstraint("FK_SiteAppMap_SiteMap", table2, new string[2] { "SiteId", "DeleteTransactionId" }, "SiteMap", new string[2] { "Id", "DeleteTransactionId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sPSiteMapDBSqlSchema.AddTVF("TVF_SiteAppMap_AppSiteDomainPrefix", idx5, new ParameterRestriction("SubscriptionName"), new ParameterRestriction("AppSiteDomainId"));
		sPSiteMapDBSqlSchema.AddDefaultRoles();
		return sPSiteMapDBSqlSchema;
	}

	public SPSiteMapDBSqlSchema(SqlDbType? partitionType)
		: base(partitionType)
	{
	}

	internal override void GenerateSchemaForClean(TextWriter sw)
	{
		base.GenerateSchemaForClean(sw);
		GenerateCustomTypes(sw, dropExisting: true);
		GenerateTables(sw, dropExisting: true, createIfNotExists: false);
		GenerateTableOptions(sw);
		GenerateIndicies(sw, dropExisting: false, createIfNotExists: true);
		GenerateIndexOptions(sw);
		GenerateTVFs(sw, dropExisting: true);
		GenerateConstraints(sw, dropExisting: true, createIfNotExists: false);
	}

	internal override void GenerateSchemaForUpgrade(TextWriter sw)
	{
		throw new NotImplementedException();
	}

	internal override void GenerateCustomTypes(TextWriter tw, bool dropExisting)
	{
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateCustomTypes(tw, dropExisting);
		tw.WriteLine("\r\n#endif\r\n");
	}

	internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateTables(tw, dropExisting, createIfNotExists);
		tw.WriteLine("\r\n#endif\r\n");
	}

	internal override void GenerateTVFs(TextWriter tw, bool dropExisting)
	{
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateTVFs(tw, dropExisting);
		tw.WriteLine("\r\n#endif\r\n");
	}

	internal override void GenerateRoles(TextWriter tw)
	{
		tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     SharePoint SiteMapDB SQL Roles\r\n/// </summary>\r\n/// <owner alias='ximiyu' />\r\n///----------------------------------------------------------------------------\r\n");
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateRoles(tw);
		tw.WriteLine("\r\n#endif\r\n");
	}

	public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, params Restriction[] args)
	{
		AddTVFWithUnionAllForLastParam(tvfName, idx, ciIndexForUnion, TVF.LockHint.None, args);
	}

	public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, TVF.LockHint lockHints, params Restriction[] args)
	{
		tvfName = tvfName.Substring(4);
		int num = tvfName.IndexOf('_');
		string tableNamePrefix = tvfName.Substring(0, num);
		string tvfNameSuffix = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
		AddTVFWithUnionAllForLastParam(tableNamePrefix, tvfNameSuffix, idx, ciIndexForUnion, lockHints, args);
	}
}
