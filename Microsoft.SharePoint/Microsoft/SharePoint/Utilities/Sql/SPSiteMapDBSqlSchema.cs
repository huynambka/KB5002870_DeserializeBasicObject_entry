using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034A3 RID: 13475
	[Serializable]
	internal class SPSiteMapDBSqlSchema : SqlSchema
	{
		// Token: 0x1700A202 RID: 41474
		// (get) Token: 0x0601F6A9 RID: 128681 RVA: 0x00ACCE5D File Offset: 0x00ACB05D
		internal static SPSiteMapDBSqlSchema SchemaBase
		{
			get
			{
				return SPSiteMapDBSqlSchema.s_schemaBase;
			}
		}

		// Token: 0x1700A203 RID: 41475
		// (get) Token: 0x0601F6AA RID: 128682 RVA: 0x00ACCE64 File Offset: 0x00ACB064
		internal static SPSiteMapDBSqlSchema SchemaLatest
		{
			get
			{
				return SPSiteMapDBSqlSchema.s_schemaUpgraded;
			}
		}

		// Token: 0x0601F6AB RID: 128683 RVA: 0x00ACCE6C File Offset: 0x00ACB06C
		internal static SPSiteMapDBSqlSchema GetSchemaForVersion(Version ver, SPSiteMapDBSqlSchema schema = null, TextWriter tw = null)
		{
			if (schema == null)
			{
				schema = (SPSiteMapDBSqlSchema)SPSiteMapDBSqlSchema.SchemaBase.Copy();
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

		// Token: 0x0601F6AC RID: 128684 RVA: 0x00ACCF4E File Offset: 0x00ACB14E
		public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
		{
			return false;
		}

		// Token: 0x0601F6AD RID: 128685 RVA: 0x00ACCF51 File Offset: 0x00ACB151
		internal override void AddTVF(string tvfName, Index idx, params Restriction[] args)
		{
			base.AddTVF(tvfName, idx, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
		}

		// Token: 0x0601F6AE RID: 128686 RVA: 0x00ACCF63 File Offset: 0x00ACB163
		internal override void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, params Restriction[] args)
		{
			base.AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
		}

		// Token: 0x0601F6AF RID: 128687 RVA: 0x00ACCF78 File Offset: 0x00ACB178
		private static SPSiteMapDBSqlSchema BuildSchema()
		{
			SPSiteMapDBSqlSchema spsiteMapDBSqlSchema = new SPSiteMapDBSqlSchema(null);
			spsiteMapDBSqlSchema.AddTableValuedType("tvpArrayOfGuids", new Column[]
			{
				new Column("GuidValue", SqlDbType.UniqueIdentifier, false)
			});
			spsiteMapDBSqlSchema.AddTableValuedType("tvpSiteUrls2", new Column[]
			{
				new Column("HostHeader", SqlDbType.NVarChar, 128, false),
				new Column("Scheme", SqlDbType.NVarChar, 5, false),
				new Column("UrlZone", SqlDbType.TinyInt, false),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, true)
			});
			Table table = spsiteMapDBSqlSchema.AddTable("SiteMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("DeletionTime", SqlDbType.DateTime, true),
				new Column("DatabaseId", SqlDbType.UniqueIdentifier, false),
				new Column("Path", SqlDbType.NVarChar, 128, false),
				new Column("Pairing", SqlDbType.TinyInt, false, "0"),
				new Column("Status", SqlDbType.Int, false),
				new Column("Version", SqlDbType.Timestamp, false),
				new Column("RedirectUrl", SqlDbType.NVarChar, 512, true),
				new Column("HostHeaderIsSiteName", SqlDbType.Bit, false, "0"),
				new Column("SubscriptionId", SqlDbType.UniqueIdentifier, true),
				new SparseColumn("SourceSiteId", SqlDbType.UniqueIdentifier),
				new Column("SubscriptionName", SqlDbType.NVarChar, 48, true),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, true)
			});
			Index index = spsiteMapDBSqlSchema.AddIndex("PK_SiteMap", table, IndexType.NonClusteredPrimaryKey, new string[] { "Id", "DeleteTransactionId" });
			Index index2 = spsiteMapDBSqlSchema.AddIndex("IX_SiteMap_DatabaseId_Path", table, IndexType.ClusteredUnique, new string[] { "Path", "DatabaseId", "DeleteTransactionId" });
			spsiteMapDBSqlSchema.AddIndex("IX_SiteMap_DatabaseId_SubscriptionId", table, IndexType.NonClusteredNonUnique, new string[] { "DatabaseId", "SubscriptionId" });
			spsiteMapDBSqlSchema.AddIndex("IX_SiteMap_SubscriptionId_DatabaseId", table, IndexType.NonClusteredNonUnique, new string[] { "SubscriptionId", "DatabaseId" });
			spsiteMapDBSqlSchema.AddIndex("IX_SiteMap_Path_HostHeaderIsSiteName", table, IndexType.NonClusteredNonUnique, new string[] { "Path", "HostHeaderIsSiteName" });
			spsiteMapDBSqlSchema.AddIndex("IX_SiteMap_AppSiteDomainPrefix", table, IndexType.NonClusteredNonUnique, new string[] { "SubscriptionName", "AppSiteDomainId" });
			spsiteMapDBSqlSchema.AddIndex("IX_SiteMap_DatabaseId_DeletionTime", table, IndexType.NonClusteredNonUnique, new string[] { "DatabaseId", "DeletionTime" });
			spsiteMapDBSqlSchema.AddTVF("TVF_SiteMap_Visible_EvalSites", index2, new Restriction[]
			{
				new ParameterRestriction("DatabaseId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ConstantIsNotNullRestriction("SourceSiteId")
			});
			spsiteMapDBSqlSchema.AddTVF("TVF_SiteMap_Id_Visible", index, new Restriction[]
			{
				new ParameterRestriction("Id"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			spsiteMapDBSqlSchema.AddTVF("TVF_SiteMap_Path", index2, new Restriction[]
			{
				new ParameterRestriction("Path")
			});
			spsiteMapDBSqlSchema.AddTVF("TVF_SiteMap_Id", index, new Restriction[]
			{
				new ParameterRestriction("Id")
			});
			Table table2 = spsiteMapDBSqlSchema.AddTable("DatabaseRegistration", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DatabaseId", SqlDbType.UniqueIdentifier, false),
				new Column("FarmId", SqlDbType.UniqueIdentifier, false),
				new Column("ApplicationId", SqlDbType.UniqueIdentifier, false)
			});
			Index index3 = spsiteMapDBSqlSchema.AddIndex("IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId", table2, IndexType.ClusteredUnique, new string[] { "DatabaseId", "FarmId", "ApplicationId" });
			spsiteMapDBSqlSchema.AddIndex("IX_DatabaseRegistration_FarmId_ApplicationId", table2, IndexType.NonClusteredNonUnique, new string[] { "FarmId", "ApplicationId" });
			spsiteMapDBSqlSchema.AddTVF("TVF_DatabaseRegistration_PK", index3, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("DatabaseId"),
				new ParameterRestriction("FarmId"),
				new ParameterRestriction("ApplicationId")
			});
			spsiteMapDBSqlSchema.AddTVF("TVF_DatabaseRegistration_DatabaseId_FarmId", index3, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("DatabaseId"),
				new ParameterRestriction("FarmId")
			});
			spsiteMapDBSqlSchema.AddTVF("TVF_DatabaseRegistration_DatabaseId", index3, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("DatabaseId")
			});
			Table table3 = spsiteMapDBSqlSchema.AddTable("SiteCounts", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DatabaseId", SqlDbType.UniqueIdentifier, false),
				new Column("NumSites", SqlDbType.Int, false)
			});
			spsiteMapDBSqlSchema.AddIndex("PK_DatabaseId", table3, IndexType.ClusteredPrimaryKey, new string[] { "DatabaseId" });
			Table table4 = spsiteMapDBSqlSchema.AddTable("SiteUrlMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("Scheme", SqlDbType.TinyInt, false),
				new Column("HostAndPath", SqlDbType.NVarChar, 128, false),
				new Column("UrlZone", SqlDbType.TinyInt, false),
				new Column("SubscriptionName", SqlDbType.NVarChar, 48, true),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, true)
			});
			spsiteMapDBSqlSchema.AddIndex("PK_SiteUrlMap", table4, IndexType.ClusteredPrimaryKey, new string[] { "DeleteTransactionId", "HostAndPath", "Scheme" });
			Index index4 = spsiteMapDBSqlSchema.AddIndex("IX_SiteUrlMap_SiteId", table4, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DeleteTransactionId" });
			spsiteMapDBSqlSchema.AddIndex("IX_SiteUrlMap_AppSiteDomainPrefix", table4, IndexType.NonClusteredNonUnique, new string[] { "SubscriptionName", "AppSiteDomainId" });
			spsiteMapDBSqlSchema.AddFKConstraint("FK_SiteUrlMap_Site", table4, new string[] { "SiteId", "DeleteTransactionId" }, "SiteMap", new string[] { "Id", "DeleteTransactionId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
			spsiteMapDBSqlSchema.AddTVF("TVF_SiteUrlMap_SiteId", index4, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			Table table5 = spsiteMapDBSqlSchema.AddTable("SiteAppMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("SubscriptionName", SqlDbType.NVarChar, 48, false),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, false)
			});
			Index index5 = spsiteMapDBSqlSchema.AddIndex("PK_SiteAppMap", table5, IndexType.ClusteredPrimaryKey, new string[] { "SubscriptionName", "AppSiteDomainId" });
			spsiteMapDBSqlSchema.AddIndex("IX_SiteAppMap_SiteId", table5, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DeleteTransactionId" });
			spsiteMapDBSqlSchema.AddFKConstraint("FK_SiteAppMap_SiteMap", table5, new string[] { "SiteId", "DeleteTransactionId" }, "SiteMap", new string[] { "Id", "DeleteTransactionId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
			spsiteMapDBSqlSchema.AddTVF("TVF_SiteAppMap_AppSiteDomainPrefix", index5, new Restriction[]
			{
				new ParameterRestriction("SubscriptionName"),
				new ParameterRestriction("AppSiteDomainId")
			});
			spsiteMapDBSqlSchema.AddDefaultRoles();
			return spsiteMapDBSqlSchema;
		}

		// Token: 0x0601F6B0 RID: 128688 RVA: 0x00ACD7CF File Offset: 0x00ACB9CF
		public SPSiteMapDBSqlSchema(SqlDbType? partitionType)
			: base(partitionType)
		{
		}

		// Token: 0x0601F6B1 RID: 128689 RVA: 0x00ACD7D8 File Offset: 0x00ACB9D8
		internal override void GenerateSchemaForClean(TextWriter sw)
		{
			base.GenerateSchemaForClean(sw);
			this.GenerateCustomTypes(sw, true);
			this.GenerateTables(sw, true, false);
			this.GenerateTableOptions(sw);
			this.GenerateIndicies(sw, false, true);
			this.GenerateIndexOptions(sw);
			this.GenerateTVFs(sw, true);
			this.GenerateConstraints(sw, true, false);
		}

		// Token: 0x0601F6B2 RID: 128690 RVA: 0x00ACD825 File Offset: 0x00ACBA25
		internal override void GenerateSchemaForUpgrade(TextWriter sw)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601F6B3 RID: 128691 RVA: 0x00ACD82C File Offset: 0x00ACBA2C
		internal override void GenerateCustomTypes(TextWriter tw, bool dropExisting)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateCustomTypes(tw, dropExisting);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6B4 RID: 128692 RVA: 0x00ACD84C File Offset: 0x00ACBA4C
		internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateTables(tw, dropExisting, createIfNotExists);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6B5 RID: 128693 RVA: 0x00ACD86D File Offset: 0x00ACBA6D
		internal override void GenerateTVFs(TextWriter tw, bool dropExisting)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateTVFs(tw, dropExisting);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6B6 RID: 128694 RVA: 0x00ACD88D File Offset: 0x00ACBA8D
		internal override void GenerateRoles(TextWriter tw)
		{
			tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     SharePoint SiteMapDB SQL Roles\r\n/// </summary>\r\n/// <owner alias='ximiyu' />\r\n///----------------------------------------------------------------------------\r\n");
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateRoles(tw);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6B7 RID: 128695 RVA: 0x00ACD8B7 File Offset: 0x00ACBAB7
		public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, params Restriction[] args)
		{
			this.AddTVFWithUnionAllForLastParam(tvfName, idx, ciIndexForUnion, TVF.LockHint.None, args);
		}

		// Token: 0x0601F6B8 RID: 128696 RVA: 0x00ACD8C8 File Offset: 0x00ACBAC8
		public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, TVF.LockHint lockHints, params Restriction[] args)
		{
			tvfName = tvfName.Substring(4);
			int num = tvfName.IndexOf('_');
			string text = tvfName.Substring(0, num);
			string text2 = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
			base.AddTVFWithUnionAllForLastParam(text, text2, idx, ciIndexForUnion, lockHints, args);
		}

		// Token: 0x04019CC8 RID: 105672
		private static SPSiteMapDBSqlSchema s_schemaBase = SPSiteMapDBSqlSchema.BuildSchema();

		// Token: 0x04019CC9 RID: 105673
		private static SPSiteMapDBSqlSchema s_schemaUpgraded = SPSiteMapDBSqlSchema.GetSchemaForVersion(new Version(int.MaxValue, int.MaxValue), null, null);
	}
}
