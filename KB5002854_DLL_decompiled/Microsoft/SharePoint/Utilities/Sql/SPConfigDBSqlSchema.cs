using System;
using System.Data;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SPConfigDBSqlSchema : SqlSchema
{
	private static SPConfigDBSqlSchema s_schema;

	private static SPConfigDBSqlSchema s_schemaUpgraded;

	public static SPConfigDBSqlSchema Schema
	{
		get
		{
			if (s_schema == null)
			{
				s_schema = BuildSchema();
			}
			return s_schema;
		}
	}

	public static SPConfigDBSqlSchema SchemaLatest
	{
		get
		{
			if (s_schemaUpgraded == null)
			{
				s_schemaUpgraded = BuildSchemaLatest();
			}
			return s_schemaUpgraded;
		}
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

	private static SPConfigDBSqlSchema BuildSchema()
	{
		SPConfigDBSqlSchema sPConfigDBSqlSchema = new SPConfigDBSqlSchema(null);
		sPConfigDBSqlSchema.AddTableValuedType("tvpArrayOfGuids", new Column("GuidValue", SqlDbType.UniqueIdentifier, nullable: false));
		sPConfigDBSqlSchema.AddTableValuedType("tvpSiteUrls2", new Column("HostHeader", SqlDbType.NVarChar, 128, nullable: false), new Column("Scheme", SqlDbType.NVarChar, 5, nullable: false), new Column("UrlZone", SqlDbType.TinyInt, nullable: false), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: true));
		Table table = sPConfigDBSqlSchema.AddTable("Binaries", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column("ObjectId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FileImage", SqlDbType.VarBinary, -1, nullable: false));
		sPConfigDBSqlSchema.AddIndex("PK_ObjectId", table, IndexType.ClusteredPrimaryKey, "ObjectId");
		sPConfigDBSqlSchema.AddFKConstraint("FK_Binaries1_Objects", table, new string[1] { "ObjectId" }, "Objects", new string[1] { "Id" }, ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		Table table2 = sPConfigDBSqlSchema.AddTable("Classes", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("BaseClassId", SqlDbType.UniqueIdentifier, nullable: false), new Column("FullName", SqlDbType.NVarChar, 256, nullable: false));
		Index idx = sPConfigDBSqlSchema.AddIndex("PK_Classes", table2, IndexType.NonClusteredPrimaryKey, "Id");
		Index idx2 = sPConfigDBSqlSchema.AddIndex("IX_Classes_BaseClassId", table2, IndexType.ClusteredNonUnique, "BaseClassId");
		sPConfigDBSqlSchema.AddTVF("TVF_Classes_Id", idx, TVF.LockHint.NoLock, new ParameterRestriction("Id"));
		sPConfigDBSqlSchema.AddTVF("TVF_Classes_BaseClassId", idx2, TVF.LockHint.NoLock, new ParameterRestriction("BaseClassId"));
		sPConfigDBSqlSchema.AddFKConstraint("FK_Classes_Classes", table2, new string[1] { "BaseClassId" }, "Classes", new string[1] { "Id" }, ForeignKeyConstraint.FKOptions.None);
		Table table3 = sPConfigDBSqlSchema.AddTable("Dependencies", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ObjectId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DependantId", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx3 = sPConfigDBSqlSchema.AddIndex("IX_Dependencies_ObjectId", table3, IndexType.ClusteredNonUnique, "ObjectId");
		sPConfigDBSqlSchema.AddTVF("TVF_Dependencies_ObjectId", idx3, TVF.LockHint.NoLock, new ParameterRestriction("ObjectId"));
		sPConfigDBSqlSchema.AddFKConstraint("FK_Dependencies1_Objects", table3, new string[1] { "ObjectId" }, "Objects", new string[1] { "Id" }, ForeignKeyConstraint.FKOptions.None);
		sPConfigDBSqlSchema.AddFKConstraint("FK_Dependencies1_Objects1", table3, new string[1] { "DependantId" }, "Objects", new string[1] { "Id" }, ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		Table table4 = sPConfigDBSqlSchema.AddTable("Objects", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("ClassId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ParentId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Name", SqlDbType.NVarChar, 128, nullable: false), new Column("Status", SqlDbType.Int, nullable: false), new Column("Version", SqlDbType.Timestamp, nullable: false), new Column("Properties", SqlDbType.NVarChar, -1, nullable: true));
		Index idx4 = sPConfigDBSqlSchema.AddIndex("PK_Objects", table4, IndexType.NonClusteredPrimaryKey, "Id");
		sPConfigDBSqlSchema.AddIndex("IX_Objects_Version", table4, IndexType.ClusteredNonUnique, "Version", "Id");
		Index idx5 = sPConfigDBSqlSchema.AddIndex("IX_Objects_ClassId_ParentId_Name", table4, IndexType.NonClusteredUnique, "ClassId", "ParentId", "Name");
		sPConfigDBSqlSchema.AddTVF("TVF_Objects_Id", idx4, TVF.LockHint.NoLock | TVF.LockHint.UpdLock, new ParameterRestriction("Id"));
		sPConfigDBSqlSchema.AddTVF("TVF_Objects_Class", idx5, TVF.LockHint.NoLock, new ParameterRestriction("ClassId"));
		sPConfigDBSqlSchema.AddTVF("TVF_Objects_ClassParentName", idx5, TVF.LockHint.NoLock, new ParameterRestriction("ClassId"), new ParameterRestriction("ParentId"), new ParameterRestriction("Name"));
		sPConfigDBSqlSchema.AddFKConstraint("FK_Objects_Classes", table4, new string[1] { "ClassId" }, "Classes", new string[1] { "Id" }, ForeignKeyConstraint.FKOptions.None);
		sPConfigDBSqlSchema.AddFKConstraint("FK_Objects_Objects", table4, new string[1] { "ParentId" }, "Objects", new string[1] { "Id" }, ForeignKeyConstraint.FKOptions.None);
		Table table5 = sPConfigDBSqlSchema.AddTable("SiteMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("DeletionTime", SqlDbType.DateTime, nullable: true), new Column("ApplicationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DatabaseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Path", SqlDbType.NVarChar, 128, nullable: false), new Column("Pairing", SqlDbType.TinyInt, nullable: false, "0"), new Column("Status", SqlDbType.Int, nullable: false), new Column("Version", SqlDbType.Timestamp, nullable: false), new Column("RedirectUrl", SqlDbType.NVarChar, 512, nullable: true), new Column("HostHeaderIsSiteName", SqlDbType.Bit, nullable: false, "0"), new Column("SubscriptionId", SqlDbType.UniqueIdentifier, nullable: true), new SparseColumn("SourceSiteId", SqlDbType.UniqueIdentifier), new Column("SubscriptionName", SqlDbType.NVarChar, 48, nullable: true), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: true));
		Index idx6 = sPConfigDBSqlSchema.AddIndex("PK_SiteMap", table5, IndexType.NonClusteredPrimaryKey, "Id", "DeleteTransactionId");
		Index idx7 = sPConfigDBSqlSchema.AddIndex("IX_SiteMap_ApplicationId_Path", table5, IndexType.ClusteredUnique, "Path", "ApplicationId", "DeleteTransactionId");
		sPConfigDBSqlSchema.AddIndex("IX_SiteMap_DatabaseId_SubscriptionId", table5, IndexType.NonClusteredNonUnique, "DatabaseId", "SubscriptionId");
		sPConfigDBSqlSchema.AddIndex("IX_SiteMap_SubscriptionId_ApplicationId", table5, IndexType.NonClusteredNonUnique, "SubscriptionId", "ApplicationId");
		sPConfigDBSqlSchema.AddIndex("IX_SiteMap_Path_HostHeaderIsSiteName", table5, IndexType.NonClusteredNonUnique, "Path", "HostHeaderIsSiteName");
		sPConfigDBSqlSchema.AddIndex("IX_SiteMap_AppSiteDomainPrefix", table5, IndexType.NonClusteredNonUnique, "SubscriptionName", "AppSiteDomainId");
		sPConfigDBSqlSchema.AddIndex("IX_SiteMap_ApplicationId_DeletionTime", table5, IndexType.NonClusteredNonUnique, "ApplicationId", "DeletionTime");
		sPConfigDBSqlSchema.AddFKConstraint("FK_SiteMap_Application", table5, new string[1] { "ApplicationId" }, "Objects", new string[1] { "Id" }, ForeignKeyConstraint.FKOptions.None);
		sPConfigDBSqlSchema.AddFKConstraint("FK_SiteMap_Database", table5, new string[1] { "DatabaseId" }, "Objects", new string[1] { "Id" }, ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sPConfigDBSqlSchema.AddTVF("TVF_SiteMap_Visible_EvalSites", idx7, new ParameterRestriction("ApplicationId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ConstantIsNotNullRestriction("SourceSiteId"));
		sPConfigDBSqlSchema.AddTVF("TVF_SiteMap_Id", idx6, new ParameterRestriction("Id"));
		Table tbl = sPConfigDBSqlSchema.AddTable("SiteCounts", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DatabaseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("NumSites", SqlDbType.Int, nullable: false));
		sPConfigDBSqlSchema.AddIndex("PK_DatabaseId", tbl, IndexType.ClusteredPrimaryKey, "DatabaseId");
		Table table6 = sPConfigDBSqlSchema.AddTable("SiteUrlMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("Scheme", SqlDbType.TinyInt, nullable: false), new Column("HostAndPath", SqlDbType.NVarChar, 128, nullable: false), new Column("UrlZone", SqlDbType.TinyInt, nullable: false), new Column("SubscriptionName", SqlDbType.NVarChar, 48, nullable: true), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: true));
		sPConfigDBSqlSchema.AddIndex("PK_SiteUrlMap", table6, IndexType.ClusteredPrimaryKey, "DeleteTransactionId", "HostAndPath", "Scheme");
		Index idx8 = sPConfigDBSqlSchema.AddIndex("IX_SiteUrlMap_SiteId", table6, IndexType.NonClusteredNonUnique, "SiteId", "DeleteTransactionId");
		sPConfigDBSqlSchema.AddIndex("IX_SiteUrlMap_AppSiteDomainPrefix", table6, IndexType.NonClusteredNonUnique, "SubscriptionName", "AppSiteDomainId");
		sPConfigDBSqlSchema.AddFKConstraint("FK_SiteUrlMap_Site", table6, new string[2] { "SiteId", "DeleteTransactionId" }, "SiteMap", new string[2] { "Id", "DeleteTransactionId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sPConfigDBSqlSchema.AddTVF("TVF_SiteUrlMap_SiteId", idx8, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"));
		Table table7 = sPConfigDBSqlSchema.AddTable("SiteAppMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DeleteTransactionId", SqlDbType.VarBinary, 16, nullable: false, "0x"), new Column("SubscriptionName", SqlDbType.NVarChar, 48, nullable: false), new Column("AppSiteDomainId", SqlDbType.VarChar, 6, nullable: false));
		Index idx9 = sPConfigDBSqlSchema.AddIndex("PK_SiteAppMap", table7, IndexType.ClusteredPrimaryKey, "SubscriptionName", "AppSiteDomainId");
		sPConfigDBSqlSchema.AddIndex("IX_SiteAppMap_SiteId", table7, IndexType.NonClusteredNonUnique, "SiteId", "DeleteTransactionId");
		sPConfigDBSqlSchema.AddFKConstraint("FK_SiteAppMap_SiteMap", table7, new string[2] { "SiteId", "DeleteTransactionId" }, "SiteMap", new string[2] { "Id", "DeleteTransactionId" }, ForeignKeyConstraint.FKOptions.OnUpdateCascade | ForeignKeyConstraint.FKOptions.OnDeleteCascade);
		sPConfigDBSqlSchema.AddTVF("TVF_SiteAppMap_AppSiteDomainPrefix", idx9, new ParameterRestriction("SubscriptionName"), new ParameterRestriction("AppSiteDomainId"));
		Table tbl2 = sPConfigDBSqlSchema.AddTable("Tombstones", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Id", SqlDbType.UniqueIdentifier, nullable: false), new Column("Version", SqlDbType.Timestamp, nullable: false));
		sPConfigDBSqlSchema.AddIndex("PK_Tombstones", tbl2, IndexType.NonClusteredPrimaryKey, "Id");
		sPConfigDBSqlSchema.AddIndex("IX_Tombstones_Version", tbl2, IndexType.ClusteredNonUnique, "Version");
		Table tbl3 = sPConfigDBSqlSchema.AddTable("LastUpdate", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Value", SqlDbType.Int, nullable: false), new Column("Version", SqlDbType.Timestamp, nullable: false));
		sPConfigDBSqlSchema.AddIndex("PK_LastUpdate", tbl3, IndexType.ClusteredPrimaryKey, "Value");
		Table tbl4 = sPConfigDBSqlSchema.AddTable("EmailEnabledLists", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Alias", SqlDbType.NVarChar, 128, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Deleted", SqlDbType.Bit, nullable: false, "0"));
		sPConfigDBSqlSchema.AddIndex("PK_EmailEnabledLists", tbl4, IndexType.ClusteredPrimaryKey, "Alias");
		sPConfigDBSqlSchema.AddIndex("IX_EmailEnabledLists_ListId", tbl4, IndexType.NonClusteredNonUnique, "SiteId", "WebId", "ListId");
		Table tbl5 = sPConfigDBSqlSchema.AddTable("ServerVersionInformation", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column("ServerId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Product", SqlDbType.NVarChar, 1023, nullable: false), new Column("Version", SqlDbType.NVarChar, 64, nullable: false), new Column("PatchableUnit", SqlDbType.NVarChar, 1023, nullable: true), new Column("PatchableUnitName", SqlDbType.NVarChar, 1023, nullable: true), new Column("PatchName", SqlDbType.NVarChar, 1023, nullable: true), new Column("PatchUrl", SqlDbType.NVarChar, 260, nullable: true), new Column("Flags", SqlDbType.Int, nullable: true), new Column("CustomData", SqlDbType.NVarChar, -1, nullable: true));
		sPConfigDBSqlSchema.AddIndex("IX_ServerVersionInformation_ServerId_Product_PatchableUnit_PatchName", tbl5, IndexType.ClusteredUnique, "ServerId", "Product", "PatchableUnit", "PatchName");
		Table tbl6 = sPConfigDBSqlSchema.AddTable("PendingDistributionLists", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("GroupName", SqlDbType.NVarChar, 255, nullable: false), new Column("ModifiedBy", SqlDbType.NVarChar, 255, nullable: false), new Column("Version", SqlDbType.Timestamp, nullable: false));
		sPConfigDBSqlSchema.AddIndex("PK_PendingDistributionLists", tbl6, IndexType.ClusteredPrimaryKey, "Version");
		Table tbl7 = sPConfigDBSqlSchema.AddTable("Locks", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column("LockId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Type", SqlDbType.Int, nullable: false), new Column("Server", SqlDbType.NVarChar, 1024, nullable: false), new Column("Object", SqlDbType.NVarChar, 1024, nullable: false), new Column("ProcessId", SqlDbType.Int, nullable: false), new Column("ThreadId", SqlDbType.Int, nullable: false), new Column("Created", SqlDbType.DateTime, nullable: false), new Column("Updated", SqlDbType.DateTime, nullable: false), new Column("Flags", SqlDbType.Int, nullable: true), new Column("CommandLine", SqlDbType.NVarChar, 1024, nullable: true), new Column("Resource", SqlDbType.VarBinary, -1, nullable: true));
		sPConfigDBSqlSchema.AddIndex("Locks_PK", tbl7, IndexType.ClusteredPrimaryKey, "LockId", "Type");
		Table tbl8 = sPConfigDBSqlSchema.AddTable("CacheClusterConfig", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column("EntryKey", SqlDbType.NVarChar, 320, nullable: false), new Column("EntryType", SqlDbType.NVarChar, 64, nullable: false), new Column("CurrentVersion", SqlDbType.BigInt, nullable: false), new Column("Value", SqlDbType.VarBinary, -1, nullable: false));
		Index idx10 = sPConfigDBSqlSchema.AddIndex("PK_CacheClusterConfig", tbl8, IndexType.ClusteredPrimaryKey, "EntryKey", "EntryType");
		Index idx11 = sPConfigDBSqlSchema.AddIndex("IX_CacheClusterConfig_Type", tbl8, IndexType.NonClusteredNonUnique, "EntryType");
		sPConfigDBSqlSchema.AddTVF("TVF_CacheClusterConfig_EntryKey", idx10, new ParameterRestriction("EntryKey"));
		sPConfigDBSqlSchema.AddTVF("TVF_CacheClusterConfig_EntryType", idx11, new ParameterRestriction("EntryType"));
		sPConfigDBSqlSchema.AddTVF("TVF_CacheClusterConfig_EntryKey_EntryType", idx10, new ParameterRestriction("EntryKey"), new ParameterRestriction("EntryType"));
		sPConfigDBSqlSchema.AddTVF("TVF_CacheClusterConfig_EntryKey_EntryType_Version", idx10, new ParameterRestriction("EntryKey"), new ParameterRestriction("EntryType"), new ParameterRestriction("CurrentVersion"));
		Table tbl9 = sPConfigDBSqlSchema.AddTable("CacheClusterConfigSchemaVersion", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Major", SqlDbType.Int, nullable: false), new Column("Minor", SqlDbType.Int, nullable: false), new Column("Build", SqlDbType.Int, nullable: false), new Column("Revision", SqlDbType.Int, nullable: false));
		Index idx12 = sPConfigDBSqlSchema.AddIndex("PK_CacheClusterConfigSchemaVersion", tbl9, IndexType.ClusteredPrimaryKey, "Major");
		sPConfigDBSqlSchema.AddTVF("TVF_CacheClusterConfigSchemaVersion_Major", idx12, new ParameterRestriction("Major"));
		Table tbl10 = sPConfigDBSqlSchema.AddTable("TimerTargetInstances", PartitionOptions.None, LargeValueTypesOffRowOption.Off, null, new Column("JobId", SqlDbType.UniqueIdentifier, nullable: false), new Column("TargetInstanceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("State", SqlDbType.VarBinary, -1, nullable: true));
		sPConfigDBSqlSchema.AddIndex("IX_TimerTargetInstances_JobId_TargetInstanceId", tbl10, IndexType.ClusteredNonUnique, "JobId", "TargetInstanceId");
		Table tbl11 = sPConfigDBSqlSchema.AddTable("TimerLocks", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("JobId", SqlDbType.UniqueIdentifier, nullable: true), new Column("LockedByServerId", SqlDbType.UniqueIdentifier, nullable: true), new Column("LockedTime", SqlDbType.DateTime, nullable: false));
		sPConfigDBSqlSchema.AddIndex("IX_TimerLocks_JobId", tbl11, IndexType.ClusteredUnique, "JobId");
		sPConfigDBSqlSchema.AddIndex("IX_TimerLocks_LockedByServerId", tbl11, IndexType.NonClusteredNonUnique, "LockedByServerId");
		Table tbl12 = sPConfigDBSqlSchema.AddTable("TimerRunningJobs", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ServiceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("VirtualServerId", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"), new Column("JobId", SqlDbType.UniqueIdentifier, nullable: false), new Column("JobTitle", SqlDbType.NVarChar, 255, nullable: true), new Column("ServerId", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"), new Column("Status", SqlDbType.Int, nullable: false), new Column("StartTime", SqlDbType.DateTime, nullable: false), new Column("CurrentTarget", SqlDbType.Int, nullable: false), new Column("TargetCount", SqlDbType.Int, nullable: false), new Column("CurrentTargetPercentDone", SqlDbType.Int, nullable: true));
		sPConfigDBSqlSchema.AddIndex("IX_TimerRunningJobs_ServiceId_VirtualServerId_JobId_ServerId", tbl12, IndexType.ClusteredUnique, "ServiceId", "VirtualServerId", "JobId", "ServerId");
		sPConfigDBSqlSchema.AddIndex("IX_TimerRunningJobs_ServerId_Status", tbl12, IndexType.NonClusteredNonUnique, "ServerId", "Status");
		Table tbl13 = sPConfigDBSqlSchema.AddTable("TimerJobHistory", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false), new Column("ServiceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebApplicationId", SqlDbType.UniqueIdentifier, nullable: true), new Column("JobId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ServerId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Status", SqlDbType.Int, nullable: false), new Column("StartTime", SqlDbType.DateTime, nullable: false), new Column("EndTime", SqlDbType.DateTime, nullable: false), new Column("WebApplicationName", SqlDbType.NVarChar, 255, nullable: true), new Column("JobTitle", SqlDbType.NVarChar, 255, nullable: true), new Column("ServerName", SqlDbType.NVarChar, 128, nullable: false), new Column("DatabaseName", SqlDbType.NVarChar, 128, nullable: true), new Column("ErrorMessage", SqlDbType.NVarChar, 1000, nullable: true));
		sPConfigDBSqlSchema.AddIndex("IX_TimerJobHistory_Id", tbl13, IndexType.ClusteredUnique, FillFactor.Full, "Id");
		sPConfigDBSqlSchema.AddIndex("IX_TimerJobHistory_JobId_Id", tbl13, IndexType.NonClusteredUnique, "JobId", "Id");
		sPConfigDBSqlSchema.AddIndex("IX_TimerJobHistory_ServerId_Id", tbl13, IndexType.NonClusteredUnique, "ServerId", "Id");
		sPConfigDBSqlSchema.AddIndex("IX_TimerJobHistory_ServiceId_Id", tbl13, IndexType.NonClusteredUnique, "ServiceId", "Id");
		sPConfigDBSqlSchema.AddIndex("IX_TimerJobHistory_WebApplicationId_Id", tbl13, IndexType.NonClusteredUnique, "WebApplicationId", "Id");
		sPConfigDBSqlSchema.AddIndex("IX_TimerJobHistory_Status_Id", tbl13, IndexType.NonClusteredUnique, "Status", "Id");
		sPConfigDBSqlSchema.AddIndex("IX_TimerJobHistory_StartTime_Id", tbl13, IndexType.NonClusteredUnique, FillFactor.Full, "StartTime", "Id");
		Table tbl14 = sPConfigDBSqlSchema.AddTable("TimerScheduledJobs", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ServiceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebApplicationId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ServerId", SqlDbType.UniqueIdentifier, nullable: false), new Column("JobId", SqlDbType.UniqueIdentifier, nullable: false), new Column("StartTime", SqlDbType.DateTime, nullable: false));
		sPConfigDBSqlSchema.AddIndex("IX_TimerScheduledJobs_JobId_ServerId", tbl14, IndexType.ClusteredUnique, "JobId", "ServerId");
		Table tbl15 = sPConfigDBSqlSchema.AddTable("ExtensionMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("SiteSubscriptionId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DatabaseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("PartitionId", SqlDbType.NVarChar, 64, nullable: true), new Column("MapValue", SqlDbType.Int, nullable: false), new Column("Mode", SqlDbType.Int, nullable: true), new Column("Timestamp", SqlDbType.DateTime, nullable: true));
		sPConfigDBSqlSchema.AddIndex("PK_ExtensionMap", tbl15, IndexType.ClusteredPrimaryKey, "SiteSubscriptionId", "DatabaseId");
		sPConfigDBSqlSchema.AddDefaultRoles();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n-- Grant DELETE on TimerLocks table\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[TimerLocks]') AND TYPE_DESC=N'USER_TABLE')\r\nBEGIN\r\n    GRANT DELETE ON [dbo].[TimerLocks] TO [SPDataAccess]\r\nEND");
		stringBuilder.Append("\r\n-- Grant DELETE on TimerRunningJobs table\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[TimerRunningJobs]') AND TYPE_DESC=N'USER_TABLE')\r\nBEGIN\r\n    GRANT DELETE ON [dbo].[TimerRunningJobs] TO [SPDataAccess]\r\nEND");
		stringBuilder.Append("\r\n-- Grant DELETE on Locks table\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[Locks]') AND TYPE_DESC=N'USER_TABLE')\r\nBEGIN\r\n    GRANT DELETE ON [dbo].[Locks] TO [SPDataAccess]\r\nEND");
		sPConfigDBSqlSchema.Roles["SPDataAccess"].AddPermission(stringBuilder);
		return sPConfigDBSqlSchema;
	}

	private static SPConfigDBSqlSchema BuildSchemaLatest()
	{
		SPConfigDBSqlSchema sPConfigDBSqlSchema = (SPConfigDBSqlSchema)Schema.Copy();
		ApplyUpgradeActions(sPConfigDBSqlSchema, null);
		return sPConfigDBSqlSchema;
	}

	internal static SqlSchema ApplyUpgradeActions(SqlSchema schema, TextWriter tw)
	{
		SPConfigDBSqlSchemaUpgradeActions.AddVersionColumn().UpdateSchema(schema, tw);
		SPConfigDBSqlSchemaUpgradeActions.AddDependenciesDependantIdIndex().UpdateSchema(schema, tw);
		SPConfigDBSqlSchemaUpgradeActions.AddDependenciesDependantIdTVF().UpdateSchema(schema, tw);
		SPConfigDBSqlSchemaUpgradeActions.AddIndexOnVersionColumnSiteMapTable().UpdateSchema(schema, tw);
		SPConfigDBSqlSchemaUpgradeActions.AddMovedSitesTable().UpdateSchema(schema, tw);
		return schema;
	}

	public SPConfigDBSqlSchema(SqlDbType? partitionType)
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
		tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     SharePoint ConfigDB SQL Roles\r\n/// </summary>\r\n/// <owner alias='ximiyu' />\r\n///----------------------------------------------------------------------------\r\n");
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
