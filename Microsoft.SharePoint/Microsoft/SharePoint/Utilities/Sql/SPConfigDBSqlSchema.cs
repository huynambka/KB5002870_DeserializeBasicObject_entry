using System;
using System.Data;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034A1 RID: 13473
	[Serializable]
	internal class SPConfigDBSqlSchema : SqlSchema
	{
		// Token: 0x1700A200 RID: 41472
		// (get) Token: 0x0601F693 RID: 128659 RVA: 0x00ACB1E2 File Offset: 0x00AC93E2
		public static SPConfigDBSqlSchema Schema
		{
			get
			{
				if (SPConfigDBSqlSchema.s_schema == null)
				{
					SPConfigDBSqlSchema.s_schema = SPConfigDBSqlSchema.BuildSchema();
				}
				return SPConfigDBSqlSchema.s_schema;
			}
		}

		// Token: 0x1700A201 RID: 41473
		// (get) Token: 0x0601F694 RID: 128660 RVA: 0x00ACB1FA File Offset: 0x00AC93FA
		public static SPConfigDBSqlSchema SchemaLatest
		{
			get
			{
				if (SPConfigDBSqlSchema.s_schemaUpgraded == null)
				{
					SPConfigDBSqlSchema.s_schemaUpgraded = SPConfigDBSqlSchema.BuildSchemaLatest();
				}
				return SPConfigDBSqlSchema.s_schemaUpgraded;
			}
		}

		// Token: 0x0601F695 RID: 128661 RVA: 0x00ACB212 File Offset: 0x00AC9412
		public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
		{
			return false;
		}

		// Token: 0x0601F696 RID: 128662 RVA: 0x00ACB215 File Offset: 0x00AC9415
		internal override void AddTVF(string tvfName, Index idx, params Restriction[] args)
		{
			base.AddTVF(tvfName, idx, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
		}

		// Token: 0x0601F697 RID: 128663 RVA: 0x00ACB227 File Offset: 0x00AC9427
		internal override void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, params Restriction[] args)
		{
			base.AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
		}

		// Token: 0x0601F698 RID: 128664 RVA: 0x00ACB23C File Offset: 0x00AC943C
		private static SPConfigDBSqlSchema BuildSchema()
		{
			SPConfigDBSqlSchema spconfigDBSqlSchema = new SPConfigDBSqlSchema(null);
			spconfigDBSqlSchema.AddTableValuedType("tvpArrayOfGuids", new Column[]
			{
				new Column("GuidValue", SqlDbType.UniqueIdentifier, false)
			});
			spconfigDBSqlSchema.AddTableValuedType("tvpSiteUrls2", new Column[]
			{
				new Column("HostHeader", SqlDbType.NVarChar, 128, false),
				new Column("Scheme", SqlDbType.NVarChar, 5, false),
				new Column("UrlZone", SqlDbType.TinyInt, false),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, true)
			});
			Table table = spconfigDBSqlSchema.AddTable("Binaries", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column[]
			{
				new Column("ObjectId", SqlDbType.UniqueIdentifier, false),
				new Column("FileImage", SqlDbType.VarBinary, -1, false)
			});
			spconfigDBSqlSchema.AddIndex("PK_ObjectId", table, IndexType.ClusteredPrimaryKey, new string[] { "ObjectId" });
			spconfigDBSqlSchema.AddFKConstraint("FK_Binaries1_Objects", table, new string[] { "ObjectId" }, "Objects", new string[] { "Id" }, ForeignKeyConstraint.FKOptions.OnDeleteCascade);
			Table table2 = spconfigDBSqlSchema.AddTable("Classes", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("BaseClassId", SqlDbType.UniqueIdentifier, false),
				new Column("FullName", SqlDbType.NVarChar, 256, false)
			});
			Index index = spconfigDBSqlSchema.AddIndex("PK_Classes", table2, IndexType.NonClusteredPrimaryKey, new string[] { "Id" });
			Index index2 = spconfigDBSqlSchema.AddIndex("IX_Classes_BaseClassId", table2, IndexType.ClusteredNonUnique, new string[] { "BaseClassId" });
			spconfigDBSqlSchema.AddTVF("TVF_Classes_Id", index, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("Id")
			});
			spconfigDBSqlSchema.AddTVF("TVF_Classes_BaseClassId", index2, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("BaseClassId")
			});
			spconfigDBSqlSchema.AddFKConstraint("FK_Classes_Classes", table2, new string[] { "BaseClassId" }, "Classes", new string[] { "Id" }, ForeignKeyConstraint.FKOptions.None);
			Table table3 = spconfigDBSqlSchema.AddTable("Dependencies", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("ObjectId", SqlDbType.UniqueIdentifier, false),
				new Column("DependantId", SqlDbType.UniqueIdentifier, false)
			});
			Index index3 = spconfigDBSqlSchema.AddIndex("IX_Dependencies_ObjectId", table3, IndexType.ClusteredNonUnique, new string[] { "ObjectId" });
			spconfigDBSqlSchema.AddTVF("TVF_Dependencies_ObjectId", index3, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("ObjectId")
			});
			spconfigDBSqlSchema.AddFKConstraint("FK_Dependencies1_Objects", table3, new string[] { "ObjectId" }, "Objects", new string[] { "Id" }, ForeignKeyConstraint.FKOptions.None);
			spconfigDBSqlSchema.AddFKConstraint("FK_Dependencies1_Objects1", table3, new string[] { "DependantId" }, "Objects", new string[] { "Id" }, ForeignKeyConstraint.FKOptions.OnDeleteCascade);
			Table table4 = spconfigDBSqlSchema.AddTable("Objects", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("ClassId", SqlDbType.UniqueIdentifier, false),
				new Column("ParentId", SqlDbType.UniqueIdentifier, false),
				new Column("Name", SqlDbType.NVarChar, 128, false),
				new Column("Status", SqlDbType.Int, false),
				new Column("Version", SqlDbType.Timestamp, false),
				new Column("Properties", SqlDbType.NVarChar, -1, true)
			});
			Index index4 = spconfigDBSqlSchema.AddIndex("PK_Objects", table4, IndexType.NonClusteredPrimaryKey, new string[] { "Id" });
			spconfigDBSqlSchema.AddIndex("IX_Objects_Version", table4, IndexType.ClusteredNonUnique, new string[] { "Version", "Id" });
			Index index5 = spconfigDBSqlSchema.AddIndex("IX_Objects_ClassId_ParentId_Name", table4, IndexType.NonClusteredUnique, new string[] { "ClassId", "ParentId", "Name" });
			spconfigDBSqlSchema.AddTVF("TVF_Objects_Id", index4, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new Restriction[]
			{
				new ParameterRestriction("Id")
			});
			spconfigDBSqlSchema.AddTVF("TVF_Objects_Class", index5, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("ClassId")
			});
			spconfigDBSqlSchema.AddTVF("TVF_Objects_ClassParentName", index5, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("ClassId"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("Name")
			});
			spconfigDBSqlSchema.AddFKConstraint("FK_Objects_Classes", table4, new string[] { "ClassId" }, "Classes", new string[] { "Id" }, ForeignKeyConstraint.FKOptions.None);
			spconfigDBSqlSchema.AddFKConstraint("FK_Objects_Objects", table4, new string[] { "ParentId" }, "Objects", new string[] { "Id" }, ForeignKeyConstraint.FKOptions.None);
			Table table5 = spconfigDBSqlSchema.AddTable("SiteMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("DeletionTime", SqlDbType.DateTime, true),
				new Column("ApplicationId", SqlDbType.UniqueIdentifier, false),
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
			Index index6 = spconfigDBSqlSchema.AddIndex("PK_SiteMap", table5, IndexType.NonClusteredPrimaryKey, new string[] { "Id", "DeleteTransactionId" });
			Index index7 = spconfigDBSqlSchema.AddIndex("IX_SiteMap_ApplicationId_Path", table5, IndexType.ClusteredUnique, new string[] { "Path", "ApplicationId", "DeleteTransactionId" });
			spconfigDBSqlSchema.AddIndex("IX_SiteMap_DatabaseId_SubscriptionId", table5, IndexType.NonClusteredNonUnique, new string[] { "DatabaseId", "SubscriptionId" });
			spconfigDBSqlSchema.AddIndex("IX_SiteMap_SubscriptionId_ApplicationId", table5, IndexType.NonClusteredNonUnique, new string[] { "SubscriptionId", "ApplicationId" });
			spconfigDBSqlSchema.AddIndex("IX_SiteMap_Path_HostHeaderIsSiteName", table5, IndexType.NonClusteredNonUnique, new string[] { "Path", "HostHeaderIsSiteName" });
			spconfigDBSqlSchema.AddIndex("IX_SiteMap_AppSiteDomainPrefix", table5, IndexType.NonClusteredNonUnique, new string[] { "SubscriptionName", "AppSiteDomainId" });
			spconfigDBSqlSchema.AddIndex("IX_SiteMap_ApplicationId_DeletionTime", table5, IndexType.NonClusteredNonUnique, new string[] { "ApplicationId", "DeletionTime" });
			spconfigDBSqlSchema.AddFKConstraint("FK_SiteMap_Application", table5, new string[] { "ApplicationId" }, "Objects", new string[] { "Id" }, ForeignKeyConstraint.FKOptions.None);
			spconfigDBSqlSchema.AddFKConstraint("FK_SiteMap_Database", table5, new string[] { "DatabaseId" }, "Objects", new string[] { "Id" }, ForeignKeyConstraint.FKOptions.OnDeleteCascade);
			spconfigDBSqlSchema.AddTVF("TVF_SiteMap_Visible_EvalSites", index7, new Restriction[]
			{
				new ParameterRestriction("ApplicationId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ConstantIsNotNullRestriction("SourceSiteId")
			});
			spconfigDBSqlSchema.AddTVF("TVF_SiteMap_Id", index6, new Restriction[]
			{
				new ParameterRestriction("Id")
			});
			Table table6 = spconfigDBSqlSchema.AddTable("SiteCounts", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DatabaseId", SqlDbType.UniqueIdentifier, false),
				new Column("NumSites", SqlDbType.Int, false)
			});
			spconfigDBSqlSchema.AddIndex("PK_DatabaseId", table6, IndexType.ClusteredPrimaryKey, new string[] { "DatabaseId" });
			Table table7 = spconfigDBSqlSchema.AddTable("SiteUrlMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("Scheme", SqlDbType.TinyInt, false),
				new Column("HostAndPath", SqlDbType.NVarChar, 128, false),
				new Column("UrlZone", SqlDbType.TinyInt, false),
				new Column("SubscriptionName", SqlDbType.NVarChar, 48, true),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, true)
			});
			spconfigDBSqlSchema.AddIndex("PK_SiteUrlMap", table7, IndexType.ClusteredPrimaryKey, new string[] { "DeleteTransactionId", "HostAndPath", "Scheme" });
			Index index8 = spconfigDBSqlSchema.AddIndex("IX_SiteUrlMap_SiteId", table7, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DeleteTransactionId" });
			spconfigDBSqlSchema.AddIndex("IX_SiteUrlMap_AppSiteDomainPrefix", table7, IndexType.NonClusteredNonUnique, new string[] { "SubscriptionName", "AppSiteDomainId" });
			spconfigDBSqlSchema.AddFKConstraint("FK_SiteUrlMap_Site", table7, new string[] { "SiteId", "DeleteTransactionId" }, "SiteMap", new string[] { "Id", "DeleteTransactionId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
			spconfigDBSqlSchema.AddTVF("TVF_SiteUrlMap_SiteId", index8, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x")
			});
			Table table8 = spconfigDBSqlSchema.AddTable("SiteAppMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, false, "0x"),
				new Column("SubscriptionName", SqlDbType.NVarChar, 48, false),
				new Column("AppSiteDomainId", SqlDbType.VarChar, 6, false)
			});
			Index index9 = spconfigDBSqlSchema.AddIndex("PK_SiteAppMap", table8, IndexType.ClusteredPrimaryKey, new string[] { "SubscriptionName", "AppSiteDomainId" });
			spconfigDBSqlSchema.AddIndex("IX_SiteAppMap_SiteId", table8, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "DeleteTransactionId" });
			spconfigDBSqlSchema.AddFKConstraint("FK_SiteAppMap_SiteMap", table8, new string[] { "SiteId", "DeleteTransactionId" }, "SiteMap", new string[] { "Id", "DeleteTransactionId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
			spconfigDBSqlSchema.AddTVF("TVF_SiteAppMap_AppSiteDomainPrefix", index9, new Restriction[]
			{
				new ParameterRestriction("SubscriptionName"),
				new ParameterRestriction("AppSiteDomainId")
			});
			Table table9 = spconfigDBSqlSchema.AddTable("Tombstones", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Id", SqlDbType.UniqueIdentifier, false),
				new Column("Version", SqlDbType.Timestamp, false)
			});
			spconfigDBSqlSchema.AddIndex("PK_Tombstones", table9, IndexType.NonClusteredPrimaryKey, new string[] { "Id" });
			spconfigDBSqlSchema.AddIndex("IX_Tombstones_Version", table9, IndexType.ClusteredNonUnique, new string[] { "Version" });
			Table table10 = spconfigDBSqlSchema.AddTable("LastUpdate", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Value", SqlDbType.Int, false),
				new Column("Version", SqlDbType.Timestamp, false)
			});
			spconfigDBSqlSchema.AddIndex("PK_LastUpdate", table10, IndexType.ClusteredPrimaryKey, new string[] { "Value" });
			Table table11 = spconfigDBSqlSchema.AddTable("EmailEnabledLists", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Alias", SqlDbType.NVarChar, 128, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("ListId", SqlDbType.UniqueIdentifier, false),
				new Column("Deleted", SqlDbType.Bit, false, "0")
			});
			spconfigDBSqlSchema.AddIndex("PK_EmailEnabledLists", table11, IndexType.ClusteredPrimaryKey, new string[] { "Alias" });
			spconfigDBSqlSchema.AddIndex("IX_EmailEnabledLists_ListId", table11, IndexType.NonClusteredNonUnique, new string[] { "SiteId", "WebId", "ListId" });
			Table table12 = spconfigDBSqlSchema.AddTable("ServerVersionInformation", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column[]
			{
				new Column("ServerId", SqlDbType.UniqueIdentifier, false),
				new Column("Product", SqlDbType.NVarChar, 1023, false),
				new Column("Version", SqlDbType.NVarChar, 64, false),
				new Column("PatchableUnit", SqlDbType.NVarChar, 1023, true),
				new Column("PatchableUnitName", SqlDbType.NVarChar, 1023, true),
				new Column("PatchName", SqlDbType.NVarChar, 1023, true),
				new Column("PatchUrl", SqlDbType.NVarChar, 260, true),
				new Column("Flags", SqlDbType.Int, true),
				new Column("CustomData", SqlDbType.NVarChar, -1, true)
			});
			spconfigDBSqlSchema.AddIndex("IX_ServerVersionInformation_ServerId_Product_PatchableUnit_PatchName", table12, IndexType.ClusteredUnique, new string[] { "ServerId", "Product", "PatchableUnit", "PatchName" });
			Table table13 = spconfigDBSqlSchema.AddTable("PendingDistributionLists", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("GroupName", SqlDbType.NVarChar, 255, false),
				new Column("ModifiedBy", SqlDbType.NVarChar, 255, false),
				new Column("Version", SqlDbType.Timestamp, false)
			});
			spconfigDBSqlSchema.AddIndex("PK_PendingDistributionLists", table13, IndexType.ClusteredPrimaryKey, new string[] { "Version" });
			Table table14 = spconfigDBSqlSchema.AddTable("Locks", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column[]
			{
				new Column("LockId", SqlDbType.UniqueIdentifier, false),
				new Column("Type", SqlDbType.Int, false),
				new Column("Server", SqlDbType.NVarChar, 1024, false),
				new Column("Object", SqlDbType.NVarChar, 1024, false),
				new Column("ProcessId", SqlDbType.Int, false),
				new Column("ThreadId", SqlDbType.Int, false),
				new Column("Created", SqlDbType.DateTime, false),
				new Column("Updated", SqlDbType.DateTime, false),
				new Column("Flags", SqlDbType.Int, true),
				new Column("CommandLine", SqlDbType.NVarChar, 1024, true),
				new Column("Resource", SqlDbType.VarBinary, -1, true)
			});
			spconfigDBSqlSchema.AddIndex("Locks_PK", table14, IndexType.ClusteredPrimaryKey, new string[] { "LockId", "Type" });
			Table table15 = spconfigDBSqlSchema.AddTable("CacheClusterConfig", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column[]
			{
				new Column("EntryKey", SqlDbType.NVarChar, 320, false),
				new Column("EntryType", SqlDbType.NVarChar, 64, false),
				new Column("CurrentVersion", SqlDbType.BigInt, false),
				new Column("Value", SqlDbType.VarBinary, -1, false)
			});
			Index index10 = spconfigDBSqlSchema.AddIndex("PK_CacheClusterConfig", table15, IndexType.ClusteredPrimaryKey, new string[] { "EntryKey", "EntryType" });
			Index index11 = spconfigDBSqlSchema.AddIndex("IX_CacheClusterConfig_Type", table15, IndexType.NonClusteredNonUnique, new string[] { "EntryType" });
			spconfigDBSqlSchema.AddTVF("TVF_CacheClusterConfig_EntryKey", index10, new Restriction[]
			{
				new ParameterRestriction("EntryKey")
			});
			spconfigDBSqlSchema.AddTVF("TVF_CacheClusterConfig_EntryType", index11, new Restriction[]
			{
				new ParameterRestriction("EntryType")
			});
			spconfigDBSqlSchema.AddTVF("TVF_CacheClusterConfig_EntryKey_EntryType", index10, new Restriction[]
			{
				new ParameterRestriction("EntryKey"),
				new ParameterRestriction("EntryType")
			});
			spconfigDBSqlSchema.AddTVF("TVF_CacheClusterConfig_EntryKey_EntryType_Version", index10, new Restriction[]
			{
				new ParameterRestriction("EntryKey"),
				new ParameterRestriction("EntryType"),
				new ParameterRestriction("CurrentVersion")
			});
			Table table16 = spconfigDBSqlSchema.AddTable("CacheClusterConfigSchemaVersion", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Major", SqlDbType.Int, false),
				new Column("Minor", SqlDbType.Int, false),
				new Column("Build", SqlDbType.Int, false),
				new Column("Revision", SqlDbType.Int, false)
			});
			Index index12 = spconfigDBSqlSchema.AddIndex("PK_CacheClusterConfigSchemaVersion", table16, IndexType.ClusteredPrimaryKey, new string[] { "Major" });
			spconfigDBSqlSchema.AddTVF("TVF_CacheClusterConfigSchemaVersion_Major", index12, new Restriction[]
			{
				new ParameterRestriction("Major")
			});
			Table table17 = spconfigDBSqlSchema.AddTable("TimerTargetInstances", PartitionOptions.None, LargeValueTypesOffRowOption.Off, null, new Column[]
			{
				new Column("JobId", SqlDbType.UniqueIdentifier, false),
				new Column("TargetInstanceId", SqlDbType.UniqueIdentifier, false),
				new Column("State", SqlDbType.VarBinary, -1, true)
			});
			spconfigDBSqlSchema.AddIndex("IX_TimerTargetInstances_JobId_TargetInstanceId", table17, IndexType.ClusteredNonUnique, new string[] { "JobId", "TargetInstanceId" });
			Table table18 = spconfigDBSqlSchema.AddTable("TimerLocks", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("JobId", SqlDbType.UniqueIdentifier, true),
				new Column("LockedByServerId", SqlDbType.UniqueIdentifier, true),
				new Column("LockedTime", SqlDbType.DateTime, false)
			});
			spconfigDBSqlSchema.AddIndex("IX_TimerLocks_JobId", table18, IndexType.ClusteredUnique, new string[] { "JobId" });
			spconfigDBSqlSchema.AddIndex("IX_TimerLocks_LockedByServerId", table18, IndexType.NonClusteredNonUnique, new string[] { "LockedByServerId" });
			Table table19 = spconfigDBSqlSchema.AddTable("TimerRunningJobs", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("ServiceId", SqlDbType.UniqueIdentifier, false),
				new Column("VirtualServerId", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("JobId", SqlDbType.UniqueIdentifier, false),
				new Column("JobTitle", SqlDbType.NVarChar, 255, true),
				new Column("ServerId", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("Status", SqlDbType.Int, false),
				new Column("StartTime", SqlDbType.DateTime, false),
				new Column("CurrentTarget", SqlDbType.Int, false),
				new Column("TargetCount", SqlDbType.Int, false),
				new Column("CurrentTargetPercentDone", SqlDbType.Int, true)
			});
			spconfigDBSqlSchema.AddIndex("IX_TimerRunningJobs_ServiceId_VirtualServerId_JobId_ServerId", table19, IndexType.ClusteredUnique, new string[] { "ServiceId", "VirtualServerId", "JobId", "ServerId" });
			spconfigDBSqlSchema.AddIndex("IX_TimerRunningJobs_ServerId_Status", table19, IndexType.NonClusteredNonUnique, new string[] { "ServerId", "Status" });
			Table table20 = spconfigDBSqlSchema.AddTable("TimerJobHistory", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("ServiceId", SqlDbType.UniqueIdentifier, false),
				new Column("WebApplicationId", SqlDbType.UniqueIdentifier, true),
				new Column("JobId", SqlDbType.UniqueIdentifier, false),
				new Column("ServerId", SqlDbType.UniqueIdentifier, false),
				new Column("Status", SqlDbType.Int, false),
				new Column("StartTime", SqlDbType.DateTime, false),
				new Column("EndTime", SqlDbType.DateTime, false),
				new Column("WebApplicationName", SqlDbType.NVarChar, 255, true),
				new Column("JobTitle", SqlDbType.NVarChar, 255, true),
				new Column("ServerName", SqlDbType.NVarChar, 128, false),
				new Column("DatabaseName", SqlDbType.NVarChar, 128, true),
				new Column("ErrorMessage", SqlDbType.NVarChar, 1000, true)
			});
			spconfigDBSqlSchema.AddIndex("IX_TimerJobHistory_Id", table20, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "Id" });
			spconfigDBSqlSchema.AddIndex("IX_TimerJobHistory_JobId_Id", table20, IndexType.NonClusteredUnique, new string[] { "JobId", "Id" });
			spconfigDBSqlSchema.AddIndex("IX_TimerJobHistory_ServerId_Id", table20, IndexType.NonClusteredUnique, new string[] { "ServerId", "Id" });
			spconfigDBSqlSchema.AddIndex("IX_TimerJobHistory_ServiceId_Id", table20, IndexType.NonClusteredUnique, new string[] { "ServiceId", "Id" });
			spconfigDBSqlSchema.AddIndex("IX_TimerJobHistory_WebApplicationId_Id", table20, IndexType.NonClusteredUnique, new string[] { "WebApplicationId", "Id" });
			spconfigDBSqlSchema.AddIndex("IX_TimerJobHistory_Status_Id", table20, IndexType.NonClusteredUnique, new string[] { "Status", "Id" });
			spconfigDBSqlSchema.AddIndex("IX_TimerJobHistory_StartTime_Id", table20, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "StartTime", "Id" });
			Table table21 = spconfigDBSqlSchema.AddTable("TimerScheduledJobs", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("ServiceId", SqlDbType.UniqueIdentifier, false),
				new Column("WebApplicationId", SqlDbType.UniqueIdentifier, true),
				new Column("ServerId", SqlDbType.UniqueIdentifier, false),
				new Column("JobId", SqlDbType.UniqueIdentifier, false),
				new Column("StartTime", SqlDbType.DateTime, false)
			});
			spconfigDBSqlSchema.AddIndex("IX_TimerScheduledJobs_JobId_ServerId", table21, IndexType.ClusteredUnique, new string[] { "JobId", "ServerId" });
			Table table22 = spconfigDBSqlSchema.AddTable("ExtensionMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SiteSubscriptionId", SqlDbType.UniqueIdentifier, false),
				new Column("DatabaseId", SqlDbType.UniqueIdentifier, false),
				new Column("PartitionId", SqlDbType.NVarChar, 64, true),
				new Column("MapValue", SqlDbType.Int, false),
				new Column("Mode", SqlDbType.Int, true),
				new Column("Timestamp", SqlDbType.DateTime, true)
			});
			spconfigDBSqlSchema.AddIndex("PK_ExtensionMap", table22, IndexType.ClusteredPrimaryKey, new string[] { "SiteSubscriptionId", "DatabaseId" });
			spconfigDBSqlSchema.AddDefaultRoles();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n-- Grant DELETE on TimerLocks table\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[TimerLocks]') AND TYPE_DESC=N'USER_TABLE')\r\nBEGIN\r\n    GRANT DELETE ON [dbo].[TimerLocks] TO [SPDataAccess]\r\nEND");
			stringBuilder.Append("\r\n-- Grant DELETE on TimerRunningJobs table\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[TimerRunningJobs]') AND TYPE_DESC=N'USER_TABLE')\r\nBEGIN\r\n    GRANT DELETE ON [dbo].[TimerRunningJobs] TO [SPDataAccess]\r\nEND");
			stringBuilder.Append("\r\n-- Grant DELETE on Locks table\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[Locks]') AND TYPE_DESC=N'USER_TABLE')\r\nBEGIN\r\n    GRANT DELETE ON [dbo].[Locks] TO [SPDataAccess]\r\nEND");
			spconfigDBSqlSchema.Roles["SPDataAccess"].AddPermission(stringBuilder);
			return spconfigDBSqlSchema;
		}

		// Token: 0x0601F699 RID: 128665 RVA: 0x00ACCAB4 File Offset: 0x00ACACB4
		private static SPConfigDBSqlSchema BuildSchemaLatest()
		{
			SPConfigDBSqlSchema spconfigDBSqlSchema = (SPConfigDBSqlSchema)SPConfigDBSqlSchema.Schema.Copy();
			SPConfigDBSqlSchema.ApplyUpgradeActions(spconfigDBSqlSchema, null);
			return spconfigDBSqlSchema;
		}

		// Token: 0x0601F69A RID: 128666 RVA: 0x00ACCADA File Offset: 0x00ACACDA
		internal static SqlSchema ApplyUpgradeActions(SqlSchema schema, TextWriter tw)
		{
			SPConfigDBSqlSchemaUpgradeActions.AddVersionColumn().UpdateSchema(schema, tw);
			SPConfigDBSqlSchemaUpgradeActions.AddDependenciesDependantIdIndex().UpdateSchema(schema, tw);
			SPConfigDBSqlSchemaUpgradeActions.AddDependenciesDependantIdTVF().UpdateSchema(schema, tw);
			SPConfigDBSqlSchemaUpgradeActions.AddIndexOnVersionColumnSiteMapTable().UpdateSchema(schema, tw);
			SPConfigDBSqlSchemaUpgradeActions.AddMovedSitesTable().UpdateSchema(schema, tw);
			return schema;
		}

		// Token: 0x0601F69B RID: 128667 RVA: 0x00ACCB19 File Offset: 0x00ACAD19
		public SPConfigDBSqlSchema(SqlDbType? partitionType)
			: base(partitionType)
		{
		}

		// Token: 0x0601F69C RID: 128668 RVA: 0x00ACCB24 File Offset: 0x00ACAD24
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

		// Token: 0x0601F69D RID: 128669 RVA: 0x00ACCB71 File Offset: 0x00ACAD71
		internal override void GenerateSchemaForUpgrade(TextWriter sw)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601F69E RID: 128670 RVA: 0x00ACCB78 File Offset: 0x00ACAD78
		internal override void GenerateCustomTypes(TextWriter tw, bool dropExisting)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateCustomTypes(tw, dropExisting);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F69F RID: 128671 RVA: 0x00ACCB98 File Offset: 0x00ACAD98
		internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateTables(tw, dropExisting, createIfNotExists);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6A0 RID: 128672 RVA: 0x00ACCBB9 File Offset: 0x00ACADB9
		internal override void GenerateTVFs(TextWriter tw, bool dropExisting)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateTVFs(tw, dropExisting);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6A1 RID: 128673 RVA: 0x00ACCBD9 File Offset: 0x00ACADD9
		internal override void GenerateRoles(TextWriter tw)
		{
			tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     SharePoint ConfigDB SQL Roles\r\n/// </summary>\r\n/// <owner alias='ximiyu' />\r\n///----------------------------------------------------------------------------\r\n");
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateRoles(tw);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6A2 RID: 128674 RVA: 0x00ACCC03 File Offset: 0x00ACAE03
		public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, params Restriction[] args)
		{
			this.AddTVFWithUnionAllForLastParam(tvfName, idx, ciIndexForUnion, TVF.LockHint.None, args);
		}

		// Token: 0x0601F6A3 RID: 128675 RVA: 0x00ACCC14 File Offset: 0x00ACAE14
		public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, TVF.LockHint lockHints, params Restriction[] args)
		{
			tvfName = tvfName.Substring(4);
			int num = tvfName.IndexOf('_');
			string text = tvfName.Substring(0, num);
			string text2 = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
			base.AddTVFWithUnionAllForLastParam(text, text2, idx, ciIndexForUnion, lockHints, args);
		}

		// Token: 0x04019CC6 RID: 105670
		private static SPConfigDBSqlSchema s_schema;

		// Token: 0x04019CC7 RID: 105671
		private static SPConfigDBSqlSchema s_schemaUpgraded;
	}
}
