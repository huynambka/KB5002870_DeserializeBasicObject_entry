using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

internal static class SPSqlSchemaUpgradeActions
{
	private static EmptyUpgradeAction s_EmptyUpgradeAction = new EmptyUpgradeAction();

	internal static bool SkipSchemaUpgradeForWidenFullUrl400 => false;

	public static ISchemaUpgradeAction EmptyUpgradeAction => s_EmptyUpgradeAction;

	public static AddColumnsToTableUpgradeAction AddDocsHash()
	{
		Column[] columns = new Column[1]
		{
			new Column("StreamHash", SqlDbType.VarBinary, 1024, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllDocs", columns);
	}

	public static AddTableUpgradeAction AddSiteMastersTable()
	{
		Table table = CreateSiteMastersTable();
		return new AddTableUpgradeAction(table);
	}

	public static AddColumnsToTableUpgradeAction AddDenyPermMaskTenantSyncColumnToAllSites()
	{
		Column[] columns = new Column[1]
		{
			new Column("DenyPermMaskTenantSync", SqlDbType.DateTime, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddColumnsToTableUpgradeAction AddSubSettingsCacheColumnsToAllSites()
	{
		Column[] columns = new Column[2]
		{
			new Column("SubSettingsCacheFlags", SqlDbType.BigInt, nullable: true),
			new Column("SubSettingsCacheRefresh", SqlDbType.DateTime, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_Sites_IdGEQ()
	{
		return new UpdateTVFLockHintsUpgradeAction("AllSites", "TVF_Sites_IdGEQ", TVF.LockHint.NoLock);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_Sites_IdGT()
	{
		return new UpdateTVFLockHintsUpgradeAction("AllSites", "TVF_Sites_IdGT", TVF.LockHint.NoLock);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_Sites_SubscriptionId()
	{
		return new UpdateTVFLockHintsUpgradeAction("AllSites", "TVF_Sites_SubscriptionId", TVF.LockHint.NoLock);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_Sites_SubscriptionIdNotNull()
	{
		return new UpdateTVFLockHintsUpgradeAction("AllSites", "TVF_Sites_SubscriptionIdNotNull", TVF.LockHint.NoLock);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_AllLinks_Site()
	{
		return new UpdateTVFLockHintsUpgradeAction("AllLinks", "TVF_AllLinks_Site", TVF.LockHint.NoLock);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_AllDocs_ALL()
	{
		return new UpdateTVFLockHintsUpgradeAction("AllDocs", "TVF_AllDocs_ALL", TVF.LockHint.NoLock);
	}

	public static AddTVFUpgradeAction AddTVF_AllDocVersions_ALL()
	{
		return new AddTVFUpgradeAction("AllDocVersions", "AllDocVersions_PK", "TVF_AllDocVersions_ALL", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantAllRestriction());
	}

	public static AddTVFUpgradeAction ADDTVF_Docs_PIdGTDocId()
	{
		return new AddTVFUpgradeAction("AllDocs", "AllDocs_ParentId", "TVF_Docs_PId_GTDId", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterRestriction("ParentId"), new ParameterGTRestriction("Id"));
	}

	public static AddTVFUpgradeAction ADDTVF_DocVersions_SiteDocVerGT()
	{
		return new AddTVFUpgradeAction("AllDocVersions", "AllDocVersions_PK", "TVF_DocVersions_SiteDocVerGT", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterGTRestriction("UIVersion"));
	}

	public static AddPagedTVFUpgradeAction ADDTVF_AllDocs_ParentIdPaged()
	{
		return new AddPagedTVFUpgradeAction("AllDocs", "AllDocs_ParentId", "TVF_AllDocs_ParentIdPaged_ForSite", new ParameterRestriction("SiteId"), new ParameterPagingRestriction("DeleteTransactionId"), new ParameterPagingRestriction("ParentId"), new ParameterPagingRestriction("Id"), new ParameterPagingRestriction("Level"));
	}

	public static AddPagedTVFUpgradeAction ADDTVF_AllDocVersions_PKPaged()
	{
		return new AddPagedTVFUpgradeAction("AllDocVersions", "AllDocVersions_PK", "TVF_AllDocVersions_PKPaged_ForSite", new ParameterRestriction("SiteId"), new ParameterPagingRestriction("Id"), new ParameterPagingRestriction("UIVersion"));
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_DocsToStreams_SiteDocHistVerLvlPart()
	{
		return new UpdateTVFLockHintsUpgradeAction("DocsToStreams", "TVF_DocsToStreams_SiteDocHistVerLvlPart", TVF.LockHint.NoLock);
	}

	public static AddTVFUpgradeAction AddTVF_AllSites_All()
	{
		return new AddTVFUpgradeAction("AllSites", "Sites_Id", "TVF_AllSites_ALL", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantAllRestriction());
	}

	public static AddTVFUpgradeAction AddTVF_AllWebParts_SiteIsCur()
	{
		return new AddTVFUpgradeAction("AllWebParts", "PageUrlID_FK", "TVF_AllWebParts_SiteIsCur", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("tp_SiteId"), new ParameterRestriction("tp_IsCurrentVersion"));
	}

	public static AddColumnsToTableUpgradeAction AddEventCacheCols()
	{
		Column[] columns = new Column[2]
		{
			new Column("Guid1", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("TinyInt0", SqlDbType.TinyInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("EventCache", columns);
	}

	public static AddColumnsToTableUpgradeAction AddDateRowAddedCol()
	{
		Column[] columns = new Column[1]
		{
			new Column("DateRowAdded", SqlDbType.DateTime, nullable: true, "GETUTCDATE()")
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddTableUpgradeAction AddEventCacheExTable()
	{
		Table table = new Table("EventCacheEx", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[6]
		{
			new Column("Id", SqlDbType.BigInt, nullable: false),
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("Guid0", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("Guid1", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("TinyInt0", SqlDbType.TinyInt, nullable: true),
			new Column("Int0", SqlDbType.Int, nullable: true)
		});
		Index index = new Index("EventCacheEx_CI", table, IndexType.ClusteredNonUnique, FillFactor.Full, new string[2] { "Id", "SiteId" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("EventCacheEx_SiteNCI", table, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "SiteId" });
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_EventCacheEx_ALL", new TVF("ALL", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ConstantAllRestriction()));
		table.TVFs.Add("TVF_EventCacheEx_EId", new TVF("EId", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("Id")));
		table.TVFs.Add("TVF_EventCacheEx_EIdLT", new TVF("EIdLT", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterLTRestriction("Id")));
		table.TVFs.Add("TVF_EventCacheEx_Site", new TVF("Site", index2, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId")));
		return new AddTableUpgradeAction(table);
	}

	public static AddColumnsToTableUpgradeAction AddPriorityColumnToSiteUpgradeSessions()
	{
		Column[] columns = new Column[1]
		{
			new Column("Priority", SqlDbType.TinyInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("SiteUpgradeSessions", columns);
	}

	public static AddColumnsToTableUpgradeAction AddDynamicClaimCacheToUserInfo()
	{
		Column[] columns = new Column[3]
		{
			new Column("tp_DynamicClaims", SqlDbType.VarBinary, -1, nullable: true),
			new Column("tp_DynamicClaimsLastUpdated", SqlDbType.DateTime, nullable: true),
			new Column("tp_ClaimMapVersionAtLastUpdate", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("UserInfo", columns);
	}

	private static Table CreateSiteMastersTable()
	{
		string name = "SiteMasters";
		Column[] columns = new Column[7]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("TemplateName", SqlDbType.NVarChar, 127, nullable: false),
			new Column("Language", SqlDbType.Int, nullable: false),
			new Column("CompatibilityLevel", SqlDbType.Int, nullable: false),
			new Column("FeatureDefHash", SqlDbType.Int, nullable: false),
			new Column("LastValidation", SqlDbType.DateTime, nullable: false),
			new Column("FeaturesToActivateOnCopy", SqlDbType.NVarChar, -1, nullable: true)
		};
		Table table = new Table(name, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", columns);
		string[] columns2 = new string[1] { "SiteId" };
		Index index = new Index("SiteMasters_PK", table, IndexType.ClusteredPrimaryKey, columns2);
		table.Indicies.Add(index.Name, index);
		string[] columns3 = new string[4] { "TemplateName", "Language", "CompatibilityLevel", "SiteId" };
		Index index2 = new Index("SiteMasters_NCI", table, IndexType.NonClusteredUnique, columns3);
		table.Indicies.Add(index2.Name, index2);
		Restriction[] restrictions = new Restriction[1]
		{
			new ConstantAllRestriction()
		};
		table.TVFs.Add("TVF_SiteMasters_ALL", new TVF("ALL", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, restrictions));
		Restriction[] restrictions2 = new Restriction[1]
		{
			new ParameterRestriction("SiteId")
		};
		table.TVFs.Add("TVF_SiteMasters_PK", new TVF("PK", index, TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restrictions2));
		Restriction[] restrictions3 = new Restriction[3]
		{
			new ParameterRestriction("TemplateName"),
			new ParameterRestriction("Language"),
			new ParameterRestriction("CompatibilityLevel")
		};
		table.TVFs.Add("TVF_SiteMasters_NCI", new TVF("NCI", index2, TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restrictions3));
		return table;
	}

	public static AddColumnsToTableUpgradeAction AddLastAccessedDateStorageStateCols()
	{
		Column[] columns = new Column[2]
		{
			new Column("LastAccessedDate", SqlDbType.Date, nullable: true, "GETUTCDATE()", "AppDatabaseMetadata_LastAccessedDate_Default"),
			new Column("StorageState", SqlDbType.Int, nullable: true, "2", "AppDatabaseMetadata_StorageState_Default")
		};
		return new AddColumnsToTableUpgradeAction("AppDatabaseMetadata", columns);
	}

	public static CompositeSchemaUpgradeAction AddABSSupportForDocStreamsAddColumn()
	{
		Column[] columns = new Column[2]
		{
			new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: true)
		};
		return new CompositeSchemaUpgradeAction(new UnregisterRBSColumnAction("dbo", "DocStreams", "RbsId"), new AddColumnsToTableUpgradeAction("DocStreams", columns), new RegisterRBSColumnAction("dbo", "DocStreams", "RbsId"));
	}

	public static AddIndexToTableUpgradeAction AddABSSupportForDocStreamsAddIndex()
	{
		return new AddIndexToTableUpgradeAction("DocStreams", "DocStreams_AbsId", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "ABSId" }, null, null, "ABSId IS NOT NULL");
	}

	public static AddTVFUpgradeAction AddTVF_DocStreams_SiteIdABSId()
	{
		return new AddTVFUpgradeAction("DocStreams", "DocStreams_AbsId", "TVF_DocStreams_ABSId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantIsNotNullRestriction("ABSId"), new ParameterRestriction("SiteId"), new ParameterRestriction("ABSId"));
	}

	public static AddTableUpgradeAction AddDeletedABSBlobTable()
	{
		Table table = new Table("DeletedABSBlob", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[6]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: true),
			new Column("DeletedDate", SqlDbType.DateTime, nullable: false),
			new Column("CorrelationId", SqlDbType.UniqueIdentifier, nullable: true)
		});
		Index index = new Index("DeletedABSBlob_NCI", table, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[2] { "SiteId", "ABSId" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("DeletedABSBlob_DeletedDateCI", table, IndexType.ClusteredNonUnique, FillFactor.Full, new string[2] { "DeletedDate", "SiteId" });
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_DeletedABSBlob_Site", new TVF("Site", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId")));
		table.TVFs.Add("TVF_DeletedABSBlob_SiteIdABSId", new TVF("SiteIdABSId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ABSId")));
		table.TVFs.Add("TVF_DeletedABSBlob_DeletedDateLT", new TVF("DeletedDateLT", index2, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterLTRestriction("DeletedDate")));
		return new AddTableUpgradeAction(table);
	}

	public static AddTableValuedTypeUpgradeAction AddDocStreamsContentTVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpABSStreamData", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("BSN", SqlDbType.BigInt, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: false));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableValuedTypeUpgradeAction AddTwoStringColumnsTVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpTwoStringColumnsTable", new Column("String1", SqlDbType.NVarChar, 4000, nullable: false), new Column("String2", SqlDbType.NVarChar, 4000, nullable: false));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddColumnsToTableUpgradeAction AddUserIdColumnToSiteUpgradeSessions()
	{
		Column[] columns = new Column[1]
		{
			new Column("UserId", SqlDbType.Int, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("SiteUpgradeSessions", columns);
	}

	public static AddColumnsToTableUpgradeAction AddDenyPermMaskGroupIdColumnToAllSites()
	{
		Column[] columns = new Column[1]
		{
			new Column("DenyPermMaskGroupId", SqlDbType.NVarChar, 32, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddColumnsToTableUpgradeAction AddFlags2ToAllLists()
	{
		Column[] columns = new Column[1]
		{
			new Column("tp_Flags2", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllLists", columns);
	}

	public static UpdateComputedColumnUpgradeAction ChangeDocsETagVersion()
	{
		return new UpdateComputedColumnUpgradeAction("AllDocs", "ETagVersion", string.Format(CultureInfo.InvariantCulture, "\r\nCASE\r\n    WHEN InternalVersion IS NULL\r\n        THEN {0}\r\n    ELSE\r\n        ((InternalVersion + (BumpVersion * {0})) / {0})\r\nEND", new object[1] { 256 }));
	}

	public static UpdateComputedColumnUpgradeAction ChangeDocsEffectiveVersion()
	{
		return new UpdateComputedColumnUpgradeAction("AllDocs", "EffectiveVersion", string.Format(CultureInfo.InvariantCulture, "\r\nCASE\r\n    WHEN InternalVersion IS NULL\r\n        THEN {0}\r\n    ELSE\r\n        InternalVersion + (BumpVersion * {0})\r\nEND", new object[1] { 256 }));
	}

	public static AddTVFUpgradeAction ADDTVFDocsIdGT()
	{
		return new AddTVFUpgradeAction("AllDocs", "Docs_IdLevelUnique", "TVF_Docs_IdGT", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ConstantRestriction("DeleteTransactionId", "0x"), new ParameterGTRestriction("Id"));
	}

	public static AddTVFUpgradeAction AddTVFScheduledWorkItemsOnTypeLEQDate()
	{
		return new AddTVFUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnDateType", "TVF_ScheduledWorkItems_OnTypeLEQDate", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("Type"), new ParameterLEQRestriction("DeliveryDate"));
	}

	public static AddPagedTVFUpgradeAction AddTVFDSPagedForDrain()
	{
		return new AddPagedTVFUpgradeAction("DocStreams", "DocStreams_CI", "TVF_DocStreams_CIPagedForDrain", TVF.LockHint.ReadPast, new ParameterPagingRestriction("SiteId"), new ParameterPagingRestriction("DocId"), new ParameterPagingRestriction("Partition"), new ParameterPagingRestriction("BSN"));
	}

	public static AddColumnsToTableUpgradeAction AddSizeColumnToDeletedABSBlob()
	{
		Column[] columns = new Column[1]
		{
			new Column("Size", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("DeletedABSBlob", columns);
	}

	public static AddTableUpgradeAction AddDocVersionEventsTable()
	{
		List<Column> list = new List<Column>();
		list.Add(new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("UIVersion", SqlDbType.Int, nullable: false));
		list.Add(new Column("Id", SqlDbType.Int, nullable: false));
		list.Add(new Column("Type", SqlDbType.SmallInt, nullable: false));
		list.Add(new Column("Time", SqlDbType.DateTime, nullable: false));
		list.Add(new Column("UserId", SqlDbType.Int, nullable: false));
		Table table = new Table("DocVersionEvents", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", list.ToArray());
		Index index = new Index("DocVersionEvents_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[4] { "SiteId", "DocId", "UIVersion", "Id" });
		table.Indicies.Add(index.Name, index);
		Restriction restriction = new ParameterRestriction("SiteId");
		Restriction restriction2 = new ParameterRestriction("DocId");
		Restriction restriction3 = new ParameterRestriction("UIVersion");
		table.TVFs.Add("TVF_DocVersionEvents_SiteDocId", new TVF("SiteDocId", index, TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2));
		table.TVFs.Add("TVF_DocVersionEvents_SiteDocIdUIVersion", new TVF("SiteDocIdUIVersion", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2, restriction3));
		return new AddTableUpgradeAction(table);
	}

	public static AddColumnsToTableUpgradeAction AddDocVersionsSizeWrite()
	{
		Column[] columns = new Column[2]
		{
			new Column("SizeWrite", SqlDbType.BigInt, nullable: true),
			new ComputedColumn("SizeRead", "COALESCE([SizeWrite], CAST([Size] AS bigint))")
		};
		return new AddColumnsToTableUpgradeAction("AllDocVersions", columns);
	}

	public static AddColumnsToTableUpgradeAction AddDocsSizeWrite()
	{
		Column[] columns = new Column[2]
		{
			new Column("SizeWrite", SqlDbType.BigInt, nullable: true),
			new ComputedColumn("SizeRead", "COALESCE([SizeWrite], CAST([Size] AS bigint))")
		};
		return new AddColumnsToTableUpgradeAction("AllDocs", columns);
	}

	public static UpdateColumnSizeUpgradeAction WidenAllDocsLeafName256()
	{
		return new UpdateColumnSizeUpgradeAction("AllDocs", "LeafName", 260);
	}

	public static UpdateColumnSizeUpgradeAction WidenBuildDependenciesLeafName256()
	{
		return new UpdateColumnSizeUpgradeAction("BuildDependencies", "LeafName", 260);
	}

	public static UpdateColumnSizeUpgradeAction WidenBuildDependenciesTargetLeafName256()
	{
		return new UpdateColumnSizeUpgradeAction("BuildDependencies", "TargetLeafName", 260);
	}

	public static UpdateColumnSizeUpgradeAction WidenAllLinksTargetLeafName256()
	{
		return new UpdateColumnSizeUpgradeAction("AllLinks", "TargetLeafName", 260);
	}

	public static UpdateColumnSizeUpgradeAction WidenRecycleBinLeafName256()
	{
		return new UpdateColumnSizeUpgradeAction("RecycleBin", "LeafName", 260);
	}

	public static AddTableValuedTypeUpgradeAction AddLinkData256LeafTVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpLinkData256Leaf", new Column("LinkNumber", SqlDbType.Int, nullable: true), new Column("TargetDirName", SqlDbType.NVarChar, 256, nullable: true), new Column("TargetLeafName", SqlDbType.NVarChar, 260, nullable: true), new Column("Type", SqlDbType.TinyInt, nullable: true), new Column("Security", SqlDbType.TinyInt, nullable: true), new Column("Dynamic", SqlDbType.TinyInt, nullable: true), new Column("ServerRel", SqlDbType.Bit, nullable: true), new Column("Search", SqlDbType.NVarChar, -1, nullable: true), new Column("WebPartId", SqlDbType.UniqueIdentifier, nullable: true), new Column("FieldId", SqlDbType.UniqueIdentifier, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableValuedTypeUpgradeAction AddLastItemModified256LeafTVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpLastItemModified256Leaf", new Column("ArrayIndex", SqlDbType.Int, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DirName", SqlDbType.NVarChar, 256, nullable: false), new Column("LeafName", SqlDbType.NVarChar, 260, nullable: false));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static UpdateColumnSizeUpgradeAction WidenDatabaseInformationName260()
	{
		return new UpdateColumnSizeUpgradeAction("DatabaseInformation", "Name", 260);
	}

	public static AddTableValuedTypeUpgradeAction AddLinkData400TVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpLinkData400", new Column("LinkNumber", SqlDbType.Int, nullable: true), new Column("TargetDirName", SqlDbType.NVarChar, 400, nullable: true), new Column("TargetLeafName", SqlDbType.NVarChar, 400, nullable: true), new Column("Type", SqlDbType.TinyInt, nullable: true), new Column("Security", SqlDbType.TinyInt, nullable: true), new Column("Dynamic", SqlDbType.TinyInt, nullable: true), new Column("ServerRel", SqlDbType.Bit, nullable: true), new Column("Search", SqlDbType.NVarChar, -1, nullable: true), new Column("WebPartId", SqlDbType.UniqueIdentifier, nullable: true), new Column("FieldId", SqlDbType.UniqueIdentifier, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableValuedTypeUpgradeAction AddLastItemModified400TVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpLastItemModified400", new Column("ArrayIndex", SqlDbType.Int, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DirName", SqlDbType.NVarChar, 400, nullable: false), new Column("LeafName", SqlDbType.NVarChar, 400, nullable: false));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static ISchemaUpgradeAction WidenActivitiesItemFullUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("Activities", "ItemFullUrl", 400);
	}

	public static ISchemaUpgradeAction WidenAllDocsDirName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllDocs", "DirName", 400);
	}

	public static ISchemaUpgradeAction WidenAllDocsLeafName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllDocs", "LeafName", 400);
	}

	public static ISchemaUpgradeAction WidenAllDocsWelcomePageUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllDocs", "WelcomePageUrl", 400);
	}

	public static ISchemaUpgradeAction WidenAllUserDataCopySource400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllUserData", "tp_CopySource", 400);
	}

	public static ISchemaUpgradeAction WidenSchedSubscriptionsListUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("SchedSubscriptions", "ListUrl", 400);
	}

	public static ISchemaUpgradeAction WidenImmedSubscriptionsListUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("ImmedSubscriptions", "ListUrl", 400);
	}

	public static ISchemaUpgradeAction WidenEventCacheItemFullUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("EventCache", "ItemFullUrl", 400);
	}

	public static ISchemaUpgradeAction WidenNavNodesUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("NavNodes", "Url", 400);
	}

	public static ISchemaUpgradeAction WidenEventReceiversDirName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("EventReceivers", "DirName", 400);
	}

	public static ISchemaUpgradeAction WidenEventReceiversLeafName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("EventReceivers", "LeafName", 400);
	}

	public static ISchemaUpgradeAction WidenDepsFullUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("Deps", "FullUrl", 400);
	}

	public static ISchemaUpgradeAction WidenDepsDepDesc400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("Deps", "DepDesc", 410);
	}

	public static ISchemaUpgradeAction WidenPermsScopeUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("Perms", "ScopeUrl", 400);
	}

	public static ISchemaUpgradeAction WidenBuildDependenciesDirName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("BuildDependencies", "DirName", 400);
	}

	public static ISchemaUpgradeAction WidenBuildDependenciesLeafName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("BuildDependencies", "LeafName", 400);
	}

	public static ISchemaUpgradeAction WidenBuildDependenciesTargetDirName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("BuildDependencies", "TargetDirName", 400);
	}

	public static ISchemaUpgradeAction WidenBuildDependenciesTargetLeafName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("BuildDependencies", "TargetLeafName", 400);
	}

	public static ISchemaUpgradeAction WidenAllLinksTargetDirName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllLinks", "TargetDirName", 400);
	}

	public static ISchemaUpgradeAction WidenAllLinksTargetLeafName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllLinks", "TargetLeafName", 400);
	}

	public static ISchemaUpgradeAction WidenAllWebsAlternateCSSUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllWebs", "AlternateCSSUrl", 400);
	}

	public static ISchemaUpgradeAction WidenAllWebsCustomizedCss400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllWebs", "CustomizedCss", 400);
	}

	public static ISchemaUpgradeAction WidenAllWebsCustomJSUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllWebs", "CustomJSUrl", 400);
	}

	public static ISchemaUpgradeAction WidenAllWebsAlternateHeaderUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllWebs", "AlternateHeaderUrl", 400);
	}

	public static ISchemaUpgradeAction WidenAllWebsMasterUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllWebs", "MasterUrl", 400);
	}

	public static ISchemaUpgradeAction WidenAllWebsCustomMasterUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllWebs", "CustomMasterUrl", 400);
	}

	public static ISchemaUpgradeAction WidenAllWebsSiteLogoUrl400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllWebs", "SiteLogoUrl", 400);
	}

	public static ISchemaUpgradeAction WidenRecycleBinTitle400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("RecycleBin", "Title", 400);
	}

	public static ISchemaUpgradeAction WidenRecycleBinDirName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("RecycleBin", "DirName", 400);
	}

	public static ISchemaUpgradeAction WidenRecycleBinLeafName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("RecycleBin", "LeafName", 400);
	}

	public static ISchemaUpgradeAction WidenRecycleBinListDirName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("RecycleBin", "ListDirName", 400);
	}

	public static ISchemaUpgradeAction WidenAuditDataDocLocation400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AuditData", "DocLocation", 400);
	}

	public static ISchemaUpgradeAction WidenAllDocsParentLeafName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("AllDocs", "ParentLeafName", 400);
	}

	public static ISchemaUpgradeAction WidenWelcomeNamesLeafName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("WelcomeNames", "LeafName", 400);
	}

	public static ISchemaUpgradeAction WidenContentTypesResourceDir400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("ContentTypes", "ResourceDir", 400);
	}

	public static ISchemaUpgradeAction WidenSolutionsName400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("Solutions", "Name", 400);
	}

	public static ISchemaUpgradeAction WidenSiteUpgradeSessionsLogFileLocation400()
	{
		if (SkipSchemaUpgradeForWidenFullUrl400)
		{
			return EmptyUpgradeAction;
		}
		return new UpdateColumnSizeUpgradeAction("SiteUpgradeSessions", "LogFileLocation", 400);
	}

	public static AddPagedTVFUpgradeAction AddTVF_AllWebs_SiteIdPaged()
	{
		return new AddPagedTVFUpgradeAction("AllWebs", "Webs_PK", "TVF_AllWebs_SiteIdPaged", TVF.LockHint.NoLock, new ParameterPagingRestriction("SiteId"), new ParameterPagingRestriction("Id"));
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_WebsPlus_WebId()
	{
		return new UpdateTVFLockHintsUpgradeAction("WebsPlus", "TVF_WebsPlus_WebId", TVF.LockHint.NoLock | TVF.LockHint.UpdLock);
	}

	public static AddColumnsToTableUpgradeAction AddNextBSNAllocated()
	{
		Column[] columns = new Column[1]
		{
			new Column("NextBSNAllocated", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllDocs", columns);
	}

	public static AddColumnsToTableUpgradeAction AddAllDocsRestrictedColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("Restricted", SqlDbType.Bit, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllDocs", columns);
	}

	public static AddColumnsToTableUpgradeAction AddAllDocsAccessControlFlagsColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("AccessControlFlags", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllDocs", columns);
	}

	public static AddTableValuedTypeUpgradeAction AddDirectWriteToAzureStreamData()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpStreamData2", new Column("BSN", SqlDbType.BigInt, nullable: true), new Column("Data", SqlDbType.VarBinary, -1, nullable: true), new Column("Offset", SqlDbType.BigInt, nullable: true), new Column("Length", SqlDbType.BigInt, nullable: true), new Column("RbsId", SqlDbType.VarBinary, 64, nullable: true), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddColumnsToTableUpgradeAction AddAllSitesFlags2Column()
	{
		Column[] columns = new Column[1]
		{
			new Column("Flags2", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddColumnsToTableUpgradeAction AddEventCacheCols2()
	{
		Column[] columns = new Column[2]
		{
			new Column("Text0", SqlDbType.NVarChar, 255, nullable: true),
			new Column("OriginatorId", SqlDbType.UniqueIdentifier, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("EventCache", columns);
	}

	public static AddColumnsToTableUpgradeAction AddEventCacheExCols()
	{
		Column[] columns = new Column[1]
		{
			new Column("Text0", SqlDbType.NVarChar, 255, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("EventCacheEx", columns);
	}

	public static AddColumnsToTableUpgradeAction AddSiteDeletionDeferSiteDeleteEventCol()
	{
		Column[] columns = new Column[1]
		{
			new Column("DeferSiteDeleteEvent", SqlDbType.Bit, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("SiteDeletion", columns);
	}

	public static AddIndexToTableUpgradeAction AddDocStreamsAddNonDrainedIndex()
	{
		return new AddIndexToTableUpgradeAction("DocStreams", "DocStreams_NotDrainedCI", IndexType.NonClusteredUnique, FillFactor.Full, new string[4] { "SiteId", "DocId", "Partition", "BSN" }, null, null, "ABSId IS NULL");
	}

	public static AddPagedTVFUpgradeAction AddTVF_DocStreams_NotDrainedCIForDrain()
	{
		return new AddPagedTVFUpgradeAction("DocStreams", "DocStreams_NotDrainedCI", "TVF_DocStreams_NotDrainedCIForDrain", TVF.LockHint.ReadPast, new ParameterPagingRestriction("SiteId"), new ParameterPagingRestriction("DocId"), new ParameterPagingRestriction("Partition"), new ParameterPagingRestriction("BSN"));
	}

	public static AddTVFUpgradeAction AddTVF_EventCache_ListGEQIdLTId()
	{
		return new AddTVFUpgradeAction("EventCache", "EventCache_ListId", "TVF_EventCache_ListGEQIdLTId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterGEQRestriction("Id"), new ParameterLTRestriction("Id"));
	}

	public static AddTVFUpgradeAction AddTVF_EventCache_SiteGEQIdLTId()
	{
		return new AddTVFUpgradeAction("EventCache", "EventCache_SiteId", "TVF_EventCache_SiteGEQIdLTId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterGEQRestriction("Id"), new ParameterLTRestriction("Id"));
	}

	public static AddColumnsToTableUpgradeAction AddAllSitesAadPassThroughPolicyIdColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("AadPassThroughPolicyId", SqlDbType.UniqueIdentifier, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddTableUpgradeAction AddDeferredPermUpdatesTable()
	{
		Table table = new Table("DeferredPermUpdates", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[4]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("ScopeId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("UpdateTime", SqlDbType.DateTime, nullable: false),
			new Column("UpdateCount", SqlDbType.SmallInt, nullable: false)
		});
		Index index = new Index("DeferredPermUpdates_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[2] { "SiteId", "ScopeId" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("DeferredPermUpdates_UpdateTime", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[3] { "UpdateTime", "SiteId", "ScopeId" });
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_DeferredPermUpdates_CI", new TVF("CI", index, TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ScopeId")));
		table.TVFs.Add("TVF_DeferredPermUpdates_ByUpdateTime", new TVF("ByUpdateTime", index2, TVF.LockHint.ReadPast, ForceSeekOptions.IndexAndColumnHint, new ConstantAllRestriction()));
		return new AddTableUpgradeAction(table);
	}

	public static AddColumnsToTableUpgradeAction AddEventUrlUse()
	{
		Column[] columns = new Column[1]
		{
			new Column("UrlUse", SqlDbType.Int, nullable: true, "0")
		};
		return new AddColumnsToTableUpgradeAction("EventReceivers", columns);
	}

	public static AddPagedTVFUpgradeAction AddTVF_StorageMetricsChanges_GT_SiteIdDocId()
	{
		return new AddPagedTVFUpgradeAction("StorageMetricsChanges", "StorageMetricsChanges_DocId", "TVF_StorageMetricsChanges_GT_SiteIdDocId", TVF.LockHint.None, new ParameterPagingRestriction("SiteId"), new ParameterPagingRestriction("DocId"));
	}

	public static AddTVFUpgradeAction AddTVF_StorageMetricsChanges_SiteIdGTDocIdNull()
	{
		return new AddTVFUpgradeAction("StorageMetricsChanges", "StorageMetricsChanges_DocId", "TVF_StorageMetricsChanges_SiteIdGTDocIdNull", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterGTRestriction("SiteId"), new ConstantRestriction("DocId", string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { Guid.Empty.ToString() })));
	}

	public static AddColumnsToTableUpgradeAction AddOriginatorIdColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("OriginatorId", SqlDbType.UniqueIdentifier, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllDocs", columns);
	}

	public static CompositeSchemaUpgradeAction UpdateRecycleBin3TVFs()
	{
		List<Restriction> list = new List<Restriction>();
		list.Add(new ParameterRestriction("SiteId"));
		ConstantOrConstantRestriction constantOrConstantRestriction = new ConstantOrConstantRestriction("BinId", "1", "2", "3");
		constantOrConstantRestriction.ShouldUseInIndexSeek = true;
		list.Add(constantOrConstantRestriction);
		list.Add(new ParameterRestriction("WebId"));
		UpdateTVFRestrictionsUpgradeAction updateTVFRestrictionsUpgradeAction = new UpdateTVFRestrictionsUpgradeAction("RecycleBin", "TVF_RecycleBin_SiteWeb", list);
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("RecycleBin", "RecycleBin_SiteBinWebUser", "TVF_RecycleBin_RestorableBinsSite", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ConstantOrConstantRestriction("BinId", "1", "2")
		{
			ShouldUseInIndexSeek = true
		});
		AddTVFUpgradeAction addTVFUpgradeAction2 = new AddTVFUpgradeAction("RecycleBin", "RecycleBin_SiteBinWebUser", "TVF_RecycleBin_RestorableBinsSiteWeb", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ConstantOrConstantRestriction("BinId", "1", "2")
		{
			ShouldUseInIndexSeek = true
		}, new ParameterRestriction("WebId"));
		return new CompositeSchemaUpgradeAction(updateTVFRestrictionsUpgradeAction, addTVFUpgradeAction, addTVFUpgradeAction2);
	}

	public static AddTableValuedTypeUpgradeAction AddSizeForQuotaTVP(bool updateIfExisting = false)
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpSizeForQuota", new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("Size", SqlDbType.BigInt, nullable: false), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: true));
		AddTableValuedTypeUpgradeAction addTableValuedTypeUpgradeAction = new AddTableValuedTypeUpgradeAction(tvp);
		addTableValuedTypeUpgradeAction.UpdateIfExisting = updateIfExisting;
		return addTableValuedTypeUpgradeAction;
	}

	public static CompositeSchemaUpgradeAction AddNewStorageMetricsColumns()
	{
		Column[] columns = new Column[2]
		{
			new Column("DocSize", SqlDbType.BigInt, nullable: true),
			new Column("DocCount", SqlDbType.BigInt, nullable: true)
		};
		return new CompositeSchemaUpgradeAction(new AddColumnsToTableUpgradeAction("StorageMetrics", columns), new AddColumnsToTableUpgradeAction("StorageMetricsChanges", columns), new AddColumnsToTableUpgradeAction("SiteQuota", columns));
	}

	public static CompositeSchemaUpgradeAction AddImmedSubsListWnsChannelIndex()
	{
		AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("ImmedSubscriptions", "ImmedSubscriptions_SiteIdListIdWnsChannel", IndexType.NonClusteredNonUnique, FillFactor.Default, new string[3] { "SiteId", "ListId", "DeliveryChannel" }, null, null, "DeliveryChannel = 3");
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("ImmedSubscriptions", "ImmedSubscriptions_SiteIdListIdWnsChannel", "TVF_ImmedSubscriptions_SiteIdListIdWnsChannel", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ConstantRestriction("DeliveryChannel", "3"));
		Column[] columns = new Column[1]
		{
			new Column("LastWnsMessageSentTime", SqlDbType.DateTime, nullable: true)
		};
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("AllListsAux", columns);
		return new CompositeSchemaUpgradeAction(addIndexToTableUpgradeAction, addTVFUpgradeAction, addColumnsToTableUpgradeAction);
	}

	public static UpdateTVFLockHintsUpgradeAction BulkOperationDetectionSchema()
	{
		return new UpdateTVFLockHintsUpgradeAction("EventCacheEx", "TVF_EventCacheEx_EId", TVF.LockHint.NoLock);
	}

	public static CompositeSchemaUpgradeAction AddGroupsPagingTVFs()
	{
		return new CompositeSchemaUpgradeAction(new AddPagedTVFUpgradeAction("Groups", "Groups_PK", "TVF_Groups_PKPaged_ForSite", new ParameterRestriction("SiteId"), new ParameterPagingRestriction("ID")), new AddPagedTVFUpgradeAction("GroupMembership", "GroupMembership_GroupId", "TVF_GroupMembership_GroupIdPaged_ForSite", new ParameterRestriction("SiteId"), new ParameterPagingRestriction("GroupId"), new ParameterPagingRestriction("MemberId")));
	}

	public static CompositeSchemaUpgradeAction AddListDataCorruptionCheckerLockHints()
	{
		UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction = new UpdateTVFLockHintsUpgradeAction("AllLists", "TVF_AllLists_SiteId", TVF.LockHint.NoLock);
		UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction2 = new UpdateTVFLockHintsUpgradeAction("RecycleBin", "TVF_RecycleBin_EffDelId", TVF.LockHint.NoLock);
		UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction3 = new UpdateTVFLockHintsUpgradeAction("AllUserData", "TVF_AllUserData_Site", TVF.LockHint.NoLock);
		UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction4 = new UpdateTVFLockHintsUpgradeAction("AllUserData", "TVF_AllUserData_ListDelVerItemCal", TVF.LockHint.NoLock);
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("AllDocs", "AllDocs_ParentId", "TVF_AllDocs_Recycled_Site", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ConstantGTRestriction("DeleteTransactionId", "0x"));
		AddTVFUpgradeAction addTVFUpgradeAction2 = new AddTVFUpgradeAction("AllUserData", "AllUserData_ParentId", "TVF_AllUserData_Recycled_Site", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("tp_SiteId"), new ConstantGTRestriction("tp_DeleteTransactionId", "0x"));
		return new CompositeSchemaUpgradeAction(updateTVFLockHintsUpgradeAction, updateTVFLockHintsUpgradeAction2, updateTVFLockHintsUpgradeAction3, updateTVFLockHintsUpgradeAction4, addTVFUpgradeAction, addTVFUpgradeAction2);
	}

	public static AddColumnsToTableUpgradeAction AddFeaturesToActivateAsyncColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("FeaturesToActivateAsync", SqlDbType.NVarChar, -1, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("SiteMasters", columns);
	}

	public static AddColumnsToTableUpgradeAction AddSiteRefreshTimestampColumnToAllSites()
	{
		Column[] columns = new Column[1]
		{
			new Column("RefreshActionTime", SqlDbType.DateTime, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddColumnsToTableUpgradeAction AddUserModifiedColumnToAllListsAux()
	{
		Column[] columns = new Column[1]
		{
			new Column("UserModified", SqlDbType.DateTime, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllListsAux", columns);
	}

	public static AddTableUpgradeAction AddFeatureLockTable()
	{
		Table table = CreateFeatureLockTable();
		return new AddTableUpgradeAction(table);
	}

	private static Table CreateFeatureLockTable()
	{
		string name = "FeatureLock";
		Column[] columns = new Column[4]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"),
			new Column("FeatureId", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"),
			new Column("LockedBy", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"),
			new Column("LockedTime", SqlDbType.DateTime, nullable: false)
		};
		Table table = new Table(name, PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, columns);
		string[] columns2 = new string[1] { "SiteId" };
		Index index = new Index("FeatureLock_PK", table, IndexType.ClusteredPrimaryKey, columns2);
		table.Indicies.Add(index.Name, index);
		table.TVFs.Add("TVF_FeatureLock_PK", new TVF("PK", index, TVF.LockHint.None, ForceSeekOptions.IndexHint, new ParameterRestriction("SiteId")));
		return table;
	}

	public static AddTableUpgradeAction AddFeatureActivationQueueTable()
	{
		Table table = CreateFeatureActivationQueueTable();
		return new AddTableUpgradeAction(table);
	}

	private static Table CreateFeatureActivationQueueTable()
	{
		string name = "FeatureActivationQueue";
		Column[] columns = new Column[2]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'"),
			new Column("FeatureId", SqlDbType.UniqueIdentifier, nullable: false, "'00000000-0000-0000-0000-000000000000'")
		};
		Table table = new Table(name, PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, columns);
		string[] columns2 = new string[1] { "SiteId" };
		Index index = new Index("FeatureActivationQueue_PK", table, IndexType.ClusteredNonUnique, columns2);
		table.Indicies.Add(index.Name, index);
		table.TVFs.Add("TVF_FeatureActivationQueue_PK", new TVF("PK", index, TVF.LockHint.None, ForceSeekOptions.IndexHint, new ParameterRestriction("SiteId")));
		return table;
	}

	public static AddTableUpgradeAction AddSubscriptionSettingsCacheTable()
	{
		Table table = CreateSubscriptionSettingsCacheTable();
		return new AddTableUpgradeAction(table);
	}

	private static Table CreateSubscriptionSettingsCacheTable()
	{
		Table table = new Table("SubscriptionSettingsCache", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[3]
		{
			new Column("SubscriptionId", SqlDbType.VarBinary, 16, nullable: false),
			new Column("Flags", SqlDbType.BigInt, nullable: false),
			new Column("RefreshTime", SqlDbType.DateTime, nullable: false)
		});
		Index index = new Index("SubscriptionSettingsCache_CI", table, IndexType.ClusteredUnique, new string[1] { "SubscriptionId" });
		table.Indicies.Add(index.Name, index);
		table.TVFs.Add("TVF_SubscriptionSettingsCache_SubId", new TVF("SubId", index, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SubscriptionId")));
		return table;
	}

	public static AddColumnsToTableUpgradeAction AddLastWnsMessageSentTimeColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("LastWnsMessageSentTime", SqlDbType.DateTime, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("ImmedSubscriptions", columns);
	}

	public static AddColumnsToTableUpgradeAction AddComplianceTagColumns()
	{
		Column[] columns = new Column[4]
		{
			new Column("ComplianceFlags", SqlDbType.Int, nullable: true),
			new Column("ComplianceTag", SqlDbType.NVarChar, 500, nullable: true),
			new Column("ComplianceTagWrittenTime", SqlDbType.DateTime, nullable: true),
			new Column("ComplianceTagUserId", SqlDbType.Int, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllDocs", columns);
	}

	public static AddIndexToTableUpgradeAction AddComplianceTagIndexes()
	{
		return new AddIndexToTableUpgradeAction("AllDocs", "Docs_SiteIdComplianceTag", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[2] { "SiteId", "ComplianceTag" }, null, null, "ComplianceTag IS NOT NULL");
	}

	public static AddTVFUpgradeAction AddComplianceTagForRemoveTVF()
	{
		return new AddTVFUpgradeAction("AllDocs", "Docs_SiteIdComplianceTag", "TVF_Docs_SiteIdComplianceTag", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantIsNotNullRestriction("ComplianceTag"), new ParameterRestriction("SiteId"), new ParameterRestriction("ComplianceTag"));
	}

	public static AddTableUpgradeAction AddSiteComplianceTagTable()
	{
		Table table = CreateSiteComplianceTagTable();
		return new AddTableUpgradeAction(table);
	}

	private static Table CreateSiteComplianceTagTable()
	{
		Table table = new Table("SiteComplianceTag", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[4]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("ComplianceTag", SqlDbType.NVarChar, 500, nullable: false),
			new Column("IsComplianceTagDeleted", SqlDbType.Bit, nullable: false),
			new Column("IsComplianceTagBlockDeletion", SqlDbType.Bit, nullable: false)
		});
		Index index = new Index("SiteComplianceTag_CI", table, IndexType.ClusteredUnique, new string[2] { "SiteId", "ComplianceTag" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("SiteComplianceTag_NCI", table, IndexType.NonClusteredNonUnique, new string[3] { "IsComplianceTagDeleted", "SiteId", "IsComplianceTagBlockDeletion" });
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_SiteComplianceTag_CI", new TVF("CI", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ComplianceTag")));
		table.TVFs.Add("TVF_SiteComplianceTag_Deleted", new TVF("Deleted", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantRestriction("IsComplianceTagDeleted", "CONVERT(bit, 1)")));
		table.TVFs.Add("TVF_SiteComplianceTag_SiteId_BlockDeletion", new TVF("SiteId_BlockDeletion", index2, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ConstantRestriction("IsComplianceTagDeleted", "CONVERT(bit, 0)"), new ParameterRestriction("SiteId"), new ConstantRestriction("IsComplianceTagBlockDeletion", "CONVERT(bit, 1)")));
		return table;
	}

	public static CompositeSchemaUpgradeAction AddLockHintsForWns()
	{
		return new CompositeSchemaUpgradeAction(new UpdateTVFLockHintsUpgradeAction("RoleAssignment", "TVF_RoleAssignment_NCI", TVF.LockHint.NoLock), new UpdateTVFLockHintsUpgradeAction("RoleAssignment", "TVF_RoleAssignment_RoleId", TVF.LockHint.NoLock), new UpdateTVFLockHintsUpgradeAction("ImmedSubscriptions", "TVF_ImmedSubscriptions_SiteId", TVF.LockHint.NoLock), new UpdateTVFLockHintsUpgradeAction("Perms", "TVF_Perms_ScopeUrlEqLike", TVF.LockHint.NoLock | TVF.LockHint.XLock), new UpdateTVFLockHintsUpgradeAction("ImmedSubscriptions", "TVF_ImmedSubscriptions_SiteIdListIdWnsChannel", TVF.LockHint.NoLock));
	}

	public static CompositeSchemaUpgradeAction AddLockHintsForPermsCleanup()
	{
		return new CompositeSchemaUpgradeAction(new UpdateTVFLockHintsUpgradeAction("RoleAssignment", "TVF_RoleAssignment_SiteId", TVF.LockHint.NoLock), new UpdateTVFLockHintsUpgradeAction("RoleAssignment", "TVF_RoleAssignment_SiteId_ScopeId", TVF.LockHint.NoLock | TVF.LockHint.XLock));
	}

	public static UpdateTVFLockHintsUpgradeAction AddLockHintsForPermsCleanup2()
	{
		return new UpdateTVFLockHintsUpgradeAction("Perms", "TVF_Perms_SiteDelTransId", TVF.LockHint.NoLock);
	}

	public static CompositeSchemaUpgradeAction AddABSLoctorIdToTables()
	{
		Column[] columns = new Column[1]
		{
			new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true, "''")
		};
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("DocStreams", columns);
		Column[] columns2 = new Column[4]
		{
			new Column("Partition", SqlDbType.TinyInt, nullable: true),
			new Column("BSN", SqlDbType.BigInt, nullable: true),
			new Column("Type", SqlDbType.TinyInt, nullable: true),
			new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true)
		};
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction2 = new AddColumnsToTableUpgradeAction("DeletedABSBlob", columns2);
		return new CompositeSchemaUpgradeAction(addColumnsToTableUpgradeAction, addColumnsToTableUpgradeAction2);
	}

	public static CompositeSchemaUpgradeAction AddABSLocatorIdToTVFandIndex()
	{
		return new CompositeSchemaUpgradeAction(AddAbsLocatorToDocStreamsUpgradeAction(), AddAbsLocatorToDeletedAbsUpgradeAction());
	}

	public static CompositeSchemaUpgradeAction AddAbsLocatorToDocStreamsUpgradeAction()
	{
		AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("DocStreams", "DocStreams_ABSLocatorIdABSId", IndexType.NonClusteredNonUnique, FillFactor.Default, new string[2] { "ABSLocatorId", "ABSId" }, null, null, "ABSLocatorId is not null");
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("DocStreams", "DocStreams_ABSLocatorIdAbsId", "TVF_DocStreams_ABSLocatorId_ABSId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantIsNotNullRestriction("ABSLocatorId"), new ConstantIsNotNullRestriction("ABSId"), new ParameterRestriction("ABSLocatorId"), new ParameterRestriction("ABSId"));
		AddTableValuedTypeUpgradeAction addTableValuedTypeUpgradeAction = new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpABSStreamDataWithLocator", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("BSN", SqlDbType.BigInt, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: false), new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true)));
		AddTableValuedTypeUpgradeAction addTableValuedTypeUpgradeAction2 = new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpDeletedDocStreamsInfo", new Column("Size", SqlDbType.Int, nullable: true), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: false), new Column("BSN", SqlDbType.BigInt, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("Type", SqlDbType.Int, nullable: false), new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true)));
		AddTVFUpgradeAction addTVFUpgradeAction2 = new AddTVFUpgradeAction("DocStreams", "DocStreams_ABSLocatorIdAbsId", "TVF_DocStreams_ReadPast_LocatorIdPaging", TVF.LockHint.ReadPast, ForceSeekOptions.IndexAndColumnHint, new ConstantIsNotNullRestriction("ABSLocatorId"), new ConstantIsNotNullRestriction("ABSId"), new ParameterGEQRestriction("ABSLocatorId"), new ParameterGTRestriction("ABSId"));
		return new CompositeSchemaUpgradeAction(addIndexToTableUpgradeAction, addTVFUpgradeAction, addTableValuedTypeUpgradeAction, addTableValuedTypeUpgradeAction2, addTVFUpgradeAction2);
	}

	public static CompositeSchemaUpgradeAction AddAbsLocatorToDeletedAbsUpgradeAction()
	{
		AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("DeletedABSBlob", "DeletedABSBlob_ABSLocatorIdABSId", IndexType.NonClusteredNonUnique, FillFactor.Default, new string[2] { "ABSLocatorId", "ABSId" }, null, null, "ABSLocatorId is not null");
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("DeletedABSBlob", "DeletedABSBlob_ABSLocatorIdAbsId", "TVF_DeletedABSBlob_ABSLocatorId_ABSId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantIsNotNullRestriction("ABSLocatorId"), new ConstantIsNotNullRestriction("ABSId"), new ParameterRestriction("ABSLocatorId"), new ParameterRestriction("ABSId"));
		return new CompositeSchemaUpgradeAction(addIndexToTableUpgradeAction, addTVFUpgradeAction);
	}

	public static AddTVFUpgradeAction AddTVFScheduledWorkItemsOnId()
	{
		return new AddTVFUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnId", "TVF_ScheduledWorkItems_OnId", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("Id"));
	}

	public static AddColumnsToTableUpgradeAction AddAllSitesAllowDenyListColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("AllowDenyList", SqlDbType.NVarChar, -1, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddColumnsToTableUpgradeAction AddAllSitesGroupIdAndClassificationColumns()
	{
		Column[] columns = new Column[2]
		{
			new Column("GroupId", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("SiteClassification", SqlDbType.NVarChar, 256, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static CompositeSchemaUpgradeAction AddLockHintsForProcessStorageMetricsChangesV4()
	{
		return new CompositeSchemaUpgradeAction(new UpdateTVFLockHintsUpgradeAction("StorageMetricsChanges", "TVF_StorageMetricsChanges_GT_SiteIdDocId", TVF.LockHint.ReadPast), new UpdateTVFLockHintsUpgradeAction("StorageMetricsChanges", "TVF_StorageMetricsChanges_DocId", TVF.LockHint.UpdHoldLock | TVF.LockHint.ReadPastXLock));
	}

	public static CompositeSchemaUpgradeAction AddLastPropertiesChangeColumnAndIndexToAllSites()
	{
		Column[] columns = new Column[1]
		{
			new Column("LastPropertiesChange", SqlDbType.DateTime, nullable: true)
		};
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("AllSites", columns);
		string[] columns2 = new string[2] { "LastPropertiesChange", "Id" };
		bool[] sortAsc = new bool[2];
		AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("AllSites", "AllSites_LastPropertiesChange", IndexType.NonClusteredNonUnique, FillFactor.Full, columns2, sortAsc, new string[2] { "SubscriptionId", "RootWebId" }, "LastPropertiesChange IS NOT NULL AND SubscriptionId IS NOT NULL AND RootWebId IS NOT NULL AND Deleted = 0");
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("AllSites", "AllSites_LastPropertiesChange", "TVF_AllSites_LastPropertiesChange", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantIsNotNullRestriction("LastPropertiesChange"), new ConstantIsNotNullRestriction("SubscriptionId"), new ConstantIsNotNullRestriction("RootWebId"), new ConstantRestriction("Deleted", "CONVERT(bit, 0)"), new ParameterGTRestriction("LastPropertiesChange"));
		return new CompositeSchemaUpgradeAction(addColumnsToTableUpgradeAction, addIndexToTableUpgradeAction, addTVFUpgradeAction);
	}

	public static AddTableValuedTypeUpgradeAction CreateTvpForPreBlobDrain()
	{
		return new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpABSPreDrainStreamData", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("BSN", SqlDbType.BigInt, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("Size", SqlDbType.Int, nullable: false), new Column("Type", SqlDbType.TinyInt, nullable: false), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: false), new Column("Hash", SqlDbType.VarBinary, 16, nullable: true)));
	}

	public static AddColumnsToTableUpgradeAction AddEventCacheModifiedByIdColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("ModifiedById", SqlDbType.Int, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("EventCache", columns);
	}

	public static AddColumnsToTableUpgradeAction AddAbsSiteKeyConfigLocatorToAllSites()
	{
		return new AddColumnsToTableUpgradeAction("AllSites", new Column[1]
		{
			new Column("AbsSiteKeyConfigLocator", SqlDbType.VarBinary, 400, nullable: true)
		});
	}

	public static AddColumnsToTableUpgradeAction AddListTemplateTypeToNavNodes()
	{
		return new AddColumnsToTableUpgradeAction("NavNodes", new Column[1]
		{
			new Column("ListTemplateType", SqlDbType.Int, nullable: true)
		});
	}

	public static AddColumnsToTableUpgradeAction AddNavigationIdColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("NavigationId", SqlDbType.NVarChar, 2048, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("Activities", columns);
	}

	public static CompositeSchemaUpgradeAction AddActivitiesTables()
	{
		List<Column> list = new List<Column>();
		list.Add(new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false));
		list.Add(new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("WebId", SqlDbType.UniqueIdentifier, nullable: true));
		list.Add(new Column("ListId", SqlDbType.UniqueIdentifier, nullable: true));
		list.Add(new Column("ItemId", SqlDbType.Int, nullable: true));
		list.Add(new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true));
		list.Add(new Column("UIVersion", SqlDbType.Int, nullable: true));
		list.Add(new Column("Level", SqlDbType.TinyInt, nullable: true));
		list.Add(new Column("UserId", SqlDbType.Int, nullable: true));
		list.Add(new Column("Type", SqlDbType.BigInt, nullable: false));
		list.Add(new Column("ObjectType", SqlDbType.Int, nullable: false));
		list.Add(new Column("Time", SqlDbType.DateTime, nullable: false));
		list.Add(new Column("ItemFullUrl", SqlDbType.NVarChar, 260, nullable: true));
		list.Add(new Column("ActivityProperties", SqlDbType.VarBinary, -1, nullable: true));
		list.Add(new Column("Int0", SqlDbType.Int, nullable: true));
		list.Add(new Column("Text0", SqlDbType.NVarChar, 255, nullable: true));
		list.Add(new Column("ContentText0", SqlDbType.NVarChar, -1, nullable: true));
		list.Add(new Column("ContentBin0", SqlDbType.VarBinary, -1, nullable: true));
		list.Add(new Column("ACL", SqlDbType.VarBinary, -1, nullable: true));
		list.Add(new Column("Time1", SqlDbType.DateTime, nullable: true));
		list.Add(new Column("ClientContentId", SqlDbType.NVarChar, 2048, nullable: true));
		list.Add(new Column("AppId", SqlDbType.Int, nullable: true));
		list.Add(new Column("People", SqlDbType.NVarChar, -1, nullable: true));
		list.Add(new Column("ParentTime", SqlDbType.DateTime, nullable: true));
		list.Add(new Column("ParentId", SqlDbType.BigInt, nullable: true));
		list.Add(new Column("Size", SqlDbType.BigInt, nullable: true));
		Table table = new Table("Activities", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.On, "SiteId", list.ToArray());
		Index index = new Index("Activities_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[4] { "SiteId", "DocId", "Time", "Id" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("Activities_SiteDocVersion", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[5] { "SiteId", "DocId", "UIVersion", "Time", "Id" });
		table.Indicies.Add(index2.Name, index2);
		Index index3 = new Index("Activities_TimeId", table, IndexType.NonClusteredPrimaryKey, FillFactor.Full, new string[3] { "SiteId", "Time", "Id" });
		table.Indicies.Add(index3.Name, index3);
		Index index4 = new Index("Activities_ListId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[4] { "SiteId", "ListId", "Time", "Id" });
		table.Indicies.Add(index4.Name, index4);
		Restriction restriction = new ParameterRestriction("Id");
		Restriction restriction2 = new ParameterRestriction("SiteId");
		Restriction restriction3 = new ParameterRestriction("ListId");
		new ParameterRestriction("ItemId");
		Restriction restriction4 = new ParameterRestriction("DocId");
		Restriction restriction5 = new ParameterRestriction("UIVersion");
		new ParameterRestriction("UserId");
		Restriction restriction6 = new ParameterRestriction("Time");
		table.TVFs.Add("TVF_Activities_SiteDoc", new TVF("SiteDoc", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction4));
		table.TVFs.Add("TVF_Activities_SiteDocTimeId", new TVF("SiteDocTimeId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction4, restriction6, restriction));
		table.TVFs.Add("TVF_Activities_SiteDocLEQTime", new TVF("SiteDocLEQTime", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction4, new ParameterLEQRestriction("Time")));
		table.TVFs.Add("TVF_Activities_SiteDocLEQTimeLTId", new TVF("SiteDocLEQTimeLTId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction4, new ParameterLEQRestriction("Time"), new ParameterLTRestriction("Id")));
		table.TVFs.Add("TVF_Activities_SiteDocVersionGTTime", new TVF("SiteDocVersionGTTime", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction4, restriction5, new ParameterGTRestriction("Time")));
		table.TVFs.Add("TVF_Activities_SiteDocLEQVersionLEQTimeLTId", new TVF("SiteDocLEQVersionLEQTimeLTId", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction4, new ParameterLEQRestriction("UIVersion"), new ParameterLEQRestriction("Time"), new ParameterLTRestriction("Id")));
		table.TVFs.Add("TVF_Activities_SiteListLEQTime", new TVF("SiteListLEQTime", index4, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, new ParameterLEQRestriction("Time")));
		table.TVFs.Add("TVF_Activities_SiteListLEQTimeLTId", new TVF("SiteListLEQTimeLTId", index4, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, new ParameterLEQRestriction("Time"), new ParameterLTRestriction("Id")));
		table.TVFs.Add("TVF_Activities_SiteLTTime", new TVF("SiteLTTime", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, new ParameterLTRestriction("Time")));
		table.TVFs.Add("TVF_Activities_SiteLEQTime", new TVF("SiteLEQTime", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, new ParameterLEQRestriction("Time")));
		table.TVFs.Add("TVF_Activities_SiteTimeId", new TVF("SiteTimeId", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction6, restriction));
		table.TVFs.Add("TVF_Activities_SiteLEQTimeLTId", new TVF("SiteLEQTimeLTId", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, new ParameterLEQRestriction("Time"), new ParameterLTRestriction("Id")));
		List<Column> list2 = new List<Column>();
		list2.Add(new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list2.Add(new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false));
		list2.Add(new Column("ClientDeliveryId", SqlDbType.UniqueIdentifier, nullable: false));
		Table table2 = new Table("ActivitiesClientDeliveryId", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", list2.ToArray());
		Index index5 = new Index("ActivitiesClientDeliveryId_CI", table2, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[3] { "SiteId", "DocId", "ClientDeliveryId" });
		table2.Indicies.Add(index5.Name, index5);
		new ParameterRestriction("ClientDeliveryId");
		table2.TVFs.Add("TVF_ActivitiesClientDeliveryId_SiteDoc", new TVF("SiteDoc", index5, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction4));
		TableValuedParameter tvp = new TableValuedParameter("tvpArrayOfDocVersions", new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("UIVersion", SqlDbType.Int, nullable: true));
		return new CompositeSchemaUpgradeAction(new AddTableUpgradeAction(table), new AddTableUpgradeAction(table2), new AddTableValuedTypeUpgradeAction(tvp));
	}

	public static AddTableValuedTypeUpgradeAction CreateWebArrayTvpForAllWebs()
	{
		return new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpArrayOfWebs", new Column("WebId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false)));
	}

	public static CompositeSchemaUpgradeAction AddSidMappingTable()
	{
		Table table = CreateSidMappingTable();
		TableValuedParameter tvp = new TableValuedParameter("tvpArrayOfSidMappings", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SourceLogin", SqlDbType.NVarChar, 255, nullable: false), new Column("TargetLogin", SqlDbType.NVarChar, 255, nullable: false));
		return new CompositeSchemaUpgradeAction(new AddTableUpgradeAction(table), new AddTableValuedTypeUpgradeAction(tvp));
	}

	public static CompositeSchemaUpgradeAction AddUniquePayloadIdColumnAndIndexToScheduledWorkItems()
	{
		Column[] columns = new Column[1]
		{
			new Column("UniquePayloadId", SqlDbType.NVarChar, 400, nullable: true)
		};
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("ScheduledWorkItems", columns);
		string[] columns2 = new string[3] { "SiteId", "ProcessMachineId", "UniquePayloadId" };
		bool[] sortAsc = new bool[3];
		AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_UniquePayloadId", IndexType.NonClusteredUnique, FillFactor.Default, columns2, sortAsc, new string[3] { "Id", "UserId", "Type" }, "(UniquePayloadId IS NOT NULL) AND (ProcessMachineId IS NOT NULL)");
		return new CompositeSchemaUpgradeAction(addColumnsToTableUpgradeAction, addIndexToTableUpgradeAction);
	}

	private static Table CreateSidMappingTable()
	{
		Table table = new Table("SidMapping", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[5]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("SourceLogin", SqlDbType.NVarChar, 255, nullable: false),
			new Column("TargetLogin", SqlDbType.NVarChar, 255, nullable: false),
			new Column("Created", SqlDbType.DateTime, nullable: false),
			new Column("Modified", SqlDbType.DateTime, nullable: false)
		});
		Index index = new Index("SidMapping_CI", table, IndexType.ClusteredUnique, new string[2] { "SiteId", "SourceLogin" });
		table.Indicies.Add(index.Name, index);
		Restriction restriction = new ParameterRestriction("SiteId");
		Restriction restriction2 = new ParameterRestriction("SourceLogin");
		table.TVFs.Add("TVF_SidMapping_SiteSource", new TVF("SiteSource", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2));
		return table;
	}

	public static AddColumnsToTableUpgradeAction AddWebDesignPackageId()
	{
		Column[] columns = new Column[1]
		{
			new Column("DesignPackageId", SqlDbType.UniqueIdentifier, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllWebs", columns);
	}

	public static AddColumnsToTableUpgradeAction AddRedirectUrlColumnToAllSites()
	{
		Column[] columns = new Column[1]
		{
			new Column("RedirectUrl", SqlDbType.NVarChar, 400, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddColumnsToTableUpgradeAction AddComplianceAttributeColumnToAllSites()
	{
		Column[] columns = new Column[1]
		{
			new Column("ComplianceAttribute", SqlDbType.NVarChar, 255, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddPagedTVFUpgradeAction AddTVFPermsUniquePermissionsPaged()
	{
		return new AddPagedTVFUpgradeAction("Perms", "Perms_PK", "TVF_Perms_ScopeUrlPaged", TVF.LockHint.NoLock, new ParameterRestriction("SiteId"), new ConstantRestriction("DelTransId", "0x"), new ParameterPagingRestriction("ScopeUrl"));
	}

	public static AddTableValuedTypeUpgradeAction AddDirectWriteAbsWithLocator()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpStreamData_WithAbsLocator", new Column("BSN", SqlDbType.BigInt, nullable: true), new Column("Data", SqlDbType.VarBinary, -1, nullable: true), new Column("Offset", SqlDbType.BigInt, nullable: true), new Column("Length", SqlDbType.BigInt, nullable: true), new Column("RbsId", SqlDbType.VarBinary, 64, nullable: true), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: true), new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddColumnsToTableUpgradeAction AddTenantKeyIdColumnToAllSites()
	{
		Column[] columns = new Column[1]
		{
			new Column("TenantKeyId", SqlDbType.UniqueIdentifier, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static CompositeSchemaUpgradeAction AddActivitiesPeopleTable()
	{
		List<Column> list = new List<Column>();
		list.Add(new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("ActivityTime", SqlDbType.DateTime, nullable: false));
		list.Add(new Column("ActivityId", SqlDbType.BigInt, nullable: false));
		list.Add(new Column("PeopleType", SqlDbType.Int, nullable: false));
		list.Add(new Column("IdType", SqlDbType.Int, nullable: false));
		list.Add(new Column("UserId", SqlDbType.Int, nullable: false));
		list.Add(new Column("IdText", SqlDbType.NVarChar, 2048, nullable: true));
		Table table = new Table("ActivitiesPeople", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", list.ToArray());
		Index index = new Index("ActivitiesPeople_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[6] { "SiteId", "ActivityTime", "ActivityId", "PeopleType", "IdType", "UserId" });
		table.Indicies.Add(index.Name, index);
		Restriction restriction = new ParameterRestriction("ActivityId");
		Restriction restriction2 = new ParameterRestriction("SiteId");
		Restriction restriction3 = new ParameterRestriction("ActivityTime");
		table.TVFs.Add("TVF_ActivitiesPeople_SiteTimeId", new TVF("SiteTimeId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, restriction));
		table.TVFs.Add("TVF_ActivitiesPeople_SiteLEQTimeLTId", new TVF("SiteLEQTimeLTId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, new ParameterLEQRestriction("ActivityTime"), new ParameterLTRestriction("ActivityId")));
		TableValuedParameter tvp = new TableValuedParameter("tvpArrayOfActivitiesPeople", new Column("PeopleType", SqlDbType.Int, nullable: false), new Column("IdType", SqlDbType.Int, nullable: false), new Column("UserId", SqlDbType.Int, nullable: false), new Column("IdText", SqlDbType.NVarChar, 2048, nullable: true));
		return new CompositeSchemaUpgradeAction(new AddTableUpgradeAction(table), new AddTableValuedTypeUpgradeAction(tvp));
	}

	public static AddTableValuedTypeUpgradeAction AddTVPForSiteKeyUpdate()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpStreamDataForSiteKeyUpdate", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: true), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("Partition", SqlDbType.TinyInt, nullable: true), new Column("BSN", SqlDbType.BigInt, nullable: true), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: true), new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true), new Column("PreviousABSInfo", SqlDbType.VarBinary, 1000, nullable: true), new Column("PreviousABSLocatorId", SqlDbType.VarChar, 64, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableUpgradeAction AddBSNAllocatorsTable()
	{
		List<Column> list = new List<Column>();
		list.Add(new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("PartitionId", SqlDbType.TinyInt, nullable: false));
		list.Add(new Column("BSNAllocator", SqlDbType.BigInt, nullable: true));
		Table table = new Table("BSNAllocators", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", list.ToArray());
		Index index = new Index("BSNAllocators_CI", table, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[3] { "SiteId", "DocId", "PartitionId" });
		table.Indicies.Add(index.Name, index);
		Restriction restriction = new ParameterRestriction("SiteId");
		Restriction restriction2 = new ParameterRestriction("DocId");
		Restriction restriction3 = new ParameterRestriction("PartitionId");
		table.TVFs.Add("TVF_BSNAllocators_SiteIdDocId", new TVF("SiteIdDocId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2));
		table.TVFs.Add("TVF_BSNAllocators_CI", new TVF("CI", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2, restriction3));
		return new AddTableUpgradeAction(table);
	}

	public static CompositeSchemaUpgradeAction QueryActivities()
	{
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("Activities", "Activities_TimeId", "TVF_Activities_SiteGEQTimeLEQTimeGEQIdLEQId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterGEQRestriction("Time"), new ParameterLEQRestriction("Time"), new ParameterGEQRestriction("Id"), new ParameterLEQRestriction("Id"));
		AddTVFUpgradeAction addTVFUpgradeAction2 = new AddTVFUpgradeAction("Activities", "Activities_ListId", "TVF_Activities_SiteListGEQTimeLEQTimeGEQIdLEQId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterGEQRestriction("Time"), new ParameterLEQRestriction("Time"), new ParameterGEQRestriction("Id"), new ParameterLEQRestriction("Id"));
		AddTVFUpgradeAction addTVFUpgradeAction3 = new AddTVFUpgradeAction("Activities", "Activities_CI", "TVF_Activities_SiteDocGEQTimeLEQTimeGEQIdLEQId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterGEQRestriction("Time"), new ParameterLEQRestriction("Time"), new ParameterGEQRestriction("Id"), new ParameterLEQRestriction("Id"));
		AddTVFUpgradeAction addTVFUpgradeAction4 = new AddTVFUpgradeAction("Activities", "Activities_SiteDocVersion", "TVF_Activities_SiteDocLEQVersionGEQTimeLEQTimeGEQIdLEQId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterLEQRestriction("UIVersion"), new ParameterGEQRestriction("Time"), new ParameterLEQRestriction("Time"), new ParameterGEQRestriction("Id"), new ParameterLEQRestriction("Id"));
		AddTVFUpgradeAction addTVFUpgradeAction5 = new AddTVFUpgradeAction("Activities", "Activities_TimeId", "TVF_Activities_SiteGEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterGEQRestriction("Time"));
		AddTVFUpgradeAction addTVFUpgradeAction6 = new AddTVFUpgradeAction("Activities", "Activities_ListId", "TVF_Activities_SiteListGEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterGEQRestriction("Time"));
		AddTVFUpgradeAction addTVFUpgradeAction7 = new AddTVFUpgradeAction("Activities", "Activities_TimeId", "TVF_Activities_SiteGEQTimeLEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterGEQRestriction("Time"), new ParameterLEQRestriction("Time"));
		AddTVFUpgradeAction addTVFUpgradeAction8 = new AddTVFUpgradeAction("Activities", "Activities_ListId", "TVF_Activities_SiteListGEQTimeLEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ListId"), new ParameterGEQRestriction("Time"), new ParameterLEQRestriction("Time"));
		return new CompositeSchemaUpgradeAction(addTVFUpgradeAction, addTVFUpgradeAction2, addTVFUpgradeAction3, addTVFUpgradeAction4, addTVFUpgradeAction5, addTVFUpgradeAction6, addTVFUpgradeAction7, addTVFUpgradeAction8);
	}

	public static ISchemaUpgradeAction WidenActivitiesText0Column()
	{
		return new UpdateColumnSizeUpgradeAction("Activities", "Text0", 400);
	}

	public static AddColumnsToTableUpgradeAction AddUrlColumnToActivities()
	{
		return new AddColumnsToTableUpgradeAction("Activities", new Column[1]
		{
			new Column("Url0", SqlDbType.NVarChar, 400, nullable: true)
		});
	}

	public static CompositeSchemaUpgradeAction AddSiteSessionsTable()
	{
		List<Column> list = new List<Column>();
		list.Add(new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("SessionId", SqlDbType.NVarChar, 100, nullable: false));
		list.Add(new Column("SessionDataId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("Created", SqlDbType.DateTime, nullable: true));
		list.Add(new Column("RecentActiveTime", SqlDbType.DateTime, nullable: true));
		list.Add(new Column("Expiration", SqlDbType.DateTime, nullable: false));
		Table table = new Table("SiteSessions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", list.ToArray());
		Index index = new Index("SiteSessions_SessionId", table, IndexType.ClusteredUnique, FillFactor.Full, new string[2] { "SiteId", "SessionId" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("SiteSessions_Expiration", table, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "Expiration" });
		table.Indicies.Add(index2.Name, index2);
		Restriction restriction = new ParameterRestriction("SiteId");
		Restriction restriction2 = new ParameterRestriction("SessionId");
		table.TVFs.Add("TVF_SiteSessions_SessionId", new TVF("SessionId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2));
		table.TVFs.Add("TVF_SiteSessions_ExpirationLT", new TVF("ExpirationLT", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterLTRestriction("Expiration")));
		List<Column> list2 = new List<Column>();
		list2.Add(new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list2.Add(new Column("SessionDataId", SqlDbType.UniqueIdentifier, nullable: false));
		list2.Add(new Column("Category", SqlDbType.TinyInt, nullable: false));
		list2.Add(new Column("Name", SqlDbType.UniqueIdentifier, nullable: false));
		list2.Add(new Column("IntValue", SqlDbType.Int, nullable: true));
		list2.Add(new Column("Expiration", SqlDbType.DateTime, nullable: true));
		Table table2 = new Table("SiteSessionsData", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", list2.ToArray());
		Index index3 = new Index("SiteSessionsData_CI", table2, IndexType.ClusteredUnique, FillFactor.Full, new string[4] { "SiteId", "SessionDataId", "Category", "Name" });
		table2.Indicies.Add(index3.Name, index3);
		Index index4 = new Index("SiteSessionsData_CategoryName", table2, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[3] { "SiteId", "Category", "Name" });
		table2.Indicies.Add(index4.Name, index4);
		Restriction restriction3 = new ParameterRestriction("Category");
		Restriction restriction4 = new ParameterRestriction("SessionDataId");
		Restriction restriction5 = new ParameterRestriction("Name");
		table2.TVFs.Add("TVF_SiteSessionsData_DataId", new TVF("DataId", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction4));
		table2.TVFs.Add("TVF_SiteSessionsData_DataIdCategory", new TVF("DataIdCategory", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction4, restriction3));
		table2.TVFs.Add("TVF_SiteSessionsData_CategoryName", new TVF("CategoryName", index4, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction3, restriction5));
		TableValuedParameter tvp = new TableValuedParameter("tvpArrayOfSessionItems", new Column("Category", SqlDbType.TinyInt, nullable: false), new Column("Name", SqlDbType.UniqueIdentifier, nullable: false), new Column("IntValue", SqlDbType.Int, nullable: true), new Column("Expiration", SqlDbType.DateTime, nullable: true));
		return new CompositeSchemaUpgradeAction(new AddTableUpgradeAction(table), new AddTableUpgradeAction(table2), new AddTableValuedTypeUpgradeAction(tvp));
	}

	public static AddTableValuedTypeUpgradeAction AddAbsStreamDataWithValidation()
	{
		return new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpABSStreamDataWithValidation", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("BSN", SqlDbType.BigInt, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: false), new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true), new Column("Size", SqlDbType.Int, nullable: false)));
	}

	public static AddColumnsToTableUpgradeAction AddWebFlags2()
	{
		Column[] columns = new Column[1]
		{
			new Column("Flags2", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllWebs", columns);
	}

	public static AddColumnsToTableUpgradeAction AddSiteDepartmentId()
	{
		Column[] columns = new Column[1]
		{
			new Column("DepartmentId", SqlDbType.UniqueIdentifier, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddColumnsToTableUpgradeAction AddSiteSharingProperties()
	{
		Column[] columns = new Column[1]
		{
			new Column("SharingProperties", SqlDbType.NVarChar, -1, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddTableUpgradeAction AddMovedSitesTable()
	{
		List<Column> list = new List<Column>();
		list.Add(new Column("OriginalSiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("RedirectSiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Table table = new Table("MovedSites", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, list.ToArray());
		Index index = new Index("PK_MovedSites_OriginalSiteId", table, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[1] { "OriginalSiteId" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("IX_MovedSites_RedirectSiteId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[1] { "RedirectSiteId" });
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_MovedSites_OriginalSiteId", new TVF("OriginalSiteId", index, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("OriginalSiteId")));
		table.TVFs.Add("TVF_MovedSites_RedirectSiteId", new TVF("RedirectSiteId", index2, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("RedirectSiteId")));
		return new AddTableUpgradeAction(table);
	}

	public static CompositeSchemaUpgradeAction AddAclCacheTable()
	{
		Table table = new Table("AclCache", PartitionOptions.None, LargeValueTypesOffRowOption.On, "SiteId", new Column[5]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("ScopeId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("Version", SqlDbType.Int, nullable: false),
			new Column("Acl", SqlDbType.VarBinary, -1, nullable: false),
			new Column("TimeLastUsed", SqlDbType.DateTime, nullable: false)
		});
		Index index = new Index("AclCache_SiteId", table, IndexType.ClusteredPrimaryKey, new string[3] { "SiteId", "ScopeId", "Version" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("AclCache_Time", table, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "TimeLastUsed" });
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_AclCache_ScopeIdVersion", new TVF("ScopeIdVersion", index, TVF.LockHint.None, new ParameterRestriction("SiteId"), new ParameterRestriction("ScopeId"), new ParameterRestriction("Version")));
		table.TVFs.Add("TVF_AclCache_LTTime", new TVF("LTTime", index2, TVF.LockHint.None, new ParameterLTRestriction("TimeLastUsed")));
		return new CompositeSchemaUpgradeAction(new AddTableUpgradeAction(table), new AddColumnsToTableUpgradeAction("Perms", new Column[1]
		{
			new Column("AclVersion", SqlDbType.Int, nullable: true)
		}), new AddColumnsToTableUpgradeAction("EventCache", new Column[2]
		{
			new Column("AclScopeId", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("AclVersion", SqlDbType.Int, nullable: true)
		}));
	}

	public static CompositeSchemaUpgradeAction AddDeadAbsBlobsTable()
	{
		Table table = new Table("DeadAbsBlobs", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[11]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: true),
			new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true),
			new Column("Size", SqlDbType.Int, nullable: false),
			new Column("Partition", SqlDbType.TinyInt, nullable: false),
			new Column("BSN", SqlDbType.BigInt, nullable: false),
			new Column("Type", SqlDbType.TinyInt, nullable: false),
			new Column("RowCreatedDateUtc", SqlDbType.DateTime, nullable: false),
			new Column("EvalProcessState", SqlDbType.TinyInt, nullable: false)
		});
		Index index = new Index("DeadAbsBlobs_CI", table, IndexType.ClusteredUnique, new string[4] { "EvalProcessState", "RowCreatedDateUtc", "SiteId", "ABSId" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("DeadAbsBlobs_SiteIdABSIdNCI", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[2] { "SiteId", "ABSId" });
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_DeadAbsBlobs_SiteIdABSId", new TVF("SiteIdABSId", index2, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ABSId")));
		table.TVFs.Add("TVF_DeadAbsBlobs_EvalProcessState", new TVF("EvalProcessState", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("EvalProcessState")));
		table.TVFs.Add("TVF_DeadAbsBlobs_EvalProcessStateRowCreatedDateUtcLT", new TVF("EvalProcessStateRowCreatedDateUtcLT", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("EvalProcessState"), new ParameterLTRestriction("RowCreatedDateUtc")));
		AddTableValuedTypeUpgradeAction addTableValuedTypeUpgradeAction = new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpDeadAbsBlobs", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: false)));
		return new CompositeSchemaUpgradeAction(new AddTableUpgradeAction(table), addTableValuedTypeUpgradeAction);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_DocStreams_All()
	{
		return new UpdateTVFLockHintsUpgradeAction("DocStreams", "TVF_DocStreams_ALL", TVF.LockHint.NoLock);
	}

	public static AddColumnsToTableUpgradeAction AddEventCacheInt2Column()
	{
		Column[] columns = new Column[1]
		{
			new Column("Int2", SqlDbType.Int, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("EventCache", columns);
	}

	public static CompositeSchemaUpgradeAction AddCommentsTableAndDependencies()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpDocUserActionIds", new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("EntityType", SqlDbType.SmallInt, nullable: false), new Column("EntityId", SqlDbType.Int, nullable: false), new Column("Type", SqlDbType.SmallInt, nullable: false), new Column("UserId", SqlDbType.Int, nullable: false));
		return new CompositeSchemaUpgradeAction(new AddTableUpgradeAction(CreateDocCommentsTable()), new AddTableUpgradeAction(CreateDocCommentsAuxTable()), new AddTableUpgradeAction(CreateDocUserActionsTable()), AddCommentsColumnsToAllDocs(), AddCommentsColumnsToActivities(), new AddTableValuedTypeUpgradeAction(tvp));
	}

	private static Table CreateDocCommentsTable()
	{
		Column[] columns = new Column[15]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("ParentId", SqlDbType.Int, nullable: false),
			new Column("Id", SqlDbType.Int, nullable: false),
			new Column("Text", SqlDbType.VarBinary, -1, nullable: false),
			new Column("UserId", SqlDbType.Int, nullable: false),
			new Column("Created", SqlDbType.DateTime, nullable: false),
			new Column("LatestReplyDate", SqlDbType.DateTime, nullable: false),
			new Column("UIVersion", SqlDbType.Int, nullable: false),
			new Column("ReplyCount", SqlDbType.Int, nullable: false),
			new Column("LikeCount", SqlDbType.Int, nullable: false),
			new Column("ModifiedBy", SqlDbType.Int, nullable: true),
			new Column("ModifiedDate", SqlDbType.DateTime, nullable: true),
			new Column("Location", SqlDbType.NVarChar, -1, nullable: true),
			new Column("Size", SqlDbType.BigInt, nullable: false)
		};
		Table table = new Table("DocComments", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", columns);
		Index index = new Index("DocComments_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[4] { "SiteId", "DocId", "ParentId", "Id" });
		Index index2 = new Index("DocComments_ParentIdLatestReplyId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[5] { "SiteId", "DocId", "ParentId", "LatestReplyDate", "Id" });
		Index index3 = new Index("DocComments_ParentIdCreatedId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[5] { "SiteId", "DocId", "ParentId", "Created", "Id" });
		Index index4 = new Index("DocComments_Id", table, IndexType.NonClusteredPrimaryKey, FillFactor.Full, new string[3] { "SiteId", "DocId", "Id" });
		table.Indicies.Add(index.Name, index);
		table.Indicies.Add(index2.Name, index2);
		table.Indicies.Add(index3.Name, index3);
		table.Indicies.Add(index4.Name, index4);
		Restriction restriction = new ParameterRestriction("Id");
		Restriction restriction2 = new ParameterRestriction("SiteId");
		Restriction restriction3 = new ParameterRestriction("DocId");
		Restriction restriction4 = new ParameterRestriction("ParentId");
		TVF value = new TVF("ParentIdLEQLatestReply", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, restriction4, new ParameterLEQRestriction("LatestReplyDate"));
		table.TVFs.Add("TVF_DocComments_ParentIdLEQLatestReply", value);
		TVF value2 = new TVF("ParentIdGEQLatestReply", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, restriction4, new ParameterGEQRestriction("LatestReplyDate"));
		table.TVFs.Add("TVF_DocComments_ParentIdGEQLatestReply", value2);
		TVF value3 = new TVF("ParentIdLEQCreated", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, restriction4, new ParameterLEQRestriction("Created"));
		table.TVFs.Add("TVF_DocComments_ParentIdLEQCreated", value3);
		TVF value4 = new TVF("ParentIdGEQCreated", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, restriction4, new ParameterGEQRestriction("Created"));
		table.TVFs.Add("TVF_DocComments_ParentIdGEQCreated", value4);
		TVF value5 = new TVF("ParentId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, restriction4);
		table.TVFs.Add("TVF_DocComments_ParentId", value5);
		TVF value6 = new TVF("Id", index4, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3, restriction);
		table.TVFs.Add("TVF_DocComments_Id", value6);
		TVF value7 = new TVF("SiteIdDocId", index, TVF.LockHint.NoLock | TVF.LockHint.XLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction2, restriction3);
		table.TVFs.Add("TVF_DocComments_SiteIdDocId", value7);
		TVF value8 = new TVF("SiteId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction2);
		table.TVFs.Add("TVF_DocComments_SiteId", value8);
		return table;
	}

	private static Table CreateDocCommentsAuxTable()
	{
		Column[] columns = new Column[4]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("NextCommentId", SqlDbType.Int, nullable: false),
			new Column("CommentsTotalSize", SqlDbType.BigInt, nullable: false)
		};
		Table table = new Table("DocCommentsAux", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", columns);
		Index index = new Index("DocCommentsAux_CI", table, IndexType.ClusteredPrimaryKey, new string[2] { "SiteId", "DocId" });
		table.Indicies.Add(index.Name, index);
		Restriction restriction = new ParameterRestriction("SiteId");
		Restriction restriction2 = new ParameterRestriction("DocId");
		TVF value = new TVF("SiteIdDocId", index, TVF.LockHint.NoLock | TVF.LockHint.XLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2);
		table.TVFs.Add("TVF_DocCommentsAux_SiteIdDocId", value);
		TVF value2 = new TVF("SiteId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction);
		table.TVFs.Add("TVF_DocCommentsAux_SiteId", value2);
		return table;
	}

	private static Table CreateDocUserActionsTable()
	{
		Column[] columns = new Column[7]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("EntityType", SqlDbType.SmallInt, nullable: false),
			new Column("EntityId", SqlDbType.Int, nullable: false),
			new Column("Type", SqlDbType.SmallInt, nullable: false),
			new Column("UserId", SqlDbType.Int, nullable: false),
			new Column("Time", SqlDbType.DateTime, nullable: false)
		};
		Table table = new Table("DocUserActions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", columns);
		Index index = new Index("DocUserActions_CI", table, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[6] { "SiteId", "DocId", "EntityType", "EntityId", "Type", "UserId" });
		Index index2 = new Index("DocUserActions_TimeId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[7] { "SiteId", "DocId", "EntityType", "EntityId", "Type", "Time", "UserId" });
		table.Indicies.Add(index.Name, index);
		table.Indicies.Add(index2.Name, index2);
		Restriction restriction = new ParameterRestriction("SiteId");
		Restriction restriction2 = new ParameterRestriction("DocId");
		Restriction restriction3 = new ParameterRestriction("EntityType");
		Restriction restriction4 = new ParameterRestriction("EntityId");
		Restriction restriction5 = new ParameterRestriction("Type");
		Restriction restriction6 = new ParameterRestriction("UserId");
		Restriction restriction7 = new ConstantRestriction("EntityType", "1");
		TVF value = new TVF("CommentId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2, restriction7, restriction4);
		table.TVFs.Add("TVF_DocUserActions_CommentId", value);
		TVF value2 = new TVF("EntityIdType", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2, restriction3, restriction4, restriction5);
		table.TVFs.Add("TVF_DocUserActions_EntityIdType", value2);
		TVF value3 = new TVF("EntityIdTypeGTUserId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2, restriction3, restriction4, restriction5, new ParameterGTRestriction("UserId"));
		table.TVFs.Add("TVF_DocUserActions_EntityIdTypeGTUserId", value3);
		TVF value4 = new TVF("UserId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2, restriction3, restriction4, restriction5, restriction6);
		table.TVFs.Add("TVF_DocUserActions_UserId", value4);
		TVF value5 = new TVF("EntityId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2, restriction3, restriction4);
		table.TVFs.Add("TVF_DocUserActions_EntityId", value5);
		TVF value6 = new TVF("SiteIdDocId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2);
		table.TVFs.Add("TVF_DocUserActions_SiteIdDocId", value6);
		TVF value7 = new TVF("TypeGEQTime", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, restriction, restriction2, restriction3, restriction4, restriction5, new ParameterGEQRestriction("Time"));
		table.TVFs.Add("TVF_DocUserActions_TypeGEQTime", value7);
		return table;
	}

	private static AddColumnsToTableUpgradeAction AddCommentsColumnsToAllDocs()
	{
		Column[] columns = new Column[3]
		{
			new Column("CommentFlags", SqlDbType.Int, nullable: true),
			new Column("CommentCount", SqlDbType.Int, nullable: true),
			new Column("LikeCount", SqlDbType.Int, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("AllDocs", columns);
	}

	private static AddColumnsToTableUpgradeAction AddCommentsColumnsToActivities()
	{
		Column[] columns = new Column[1]
		{
			new Column("CommentId", SqlDbType.Int, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("Activities", columns);
	}

	public static CompositeSchemaUpgradeAction AddSiteSessionsLimits()
	{
		Column[] columns = new Column[4]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("CDate", SqlDbType.Date, nullable: false),
			new Column("CHour", SqlDbType.SmallInt, nullable: false),
			new Column("SessionsCount", SqlDbType.Int, nullable: false, "0")
		};
		Table table = new Table("SiteSessionsCount", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", columns);
		Index index = new Index("SiteSessionsCount_CI", table, IndexType.ClusteredUnique, new string[3] { "SiteId", "CDate", "CHour" });
		table.Indicies.Add(index.Name, index);
		table.TVFs.Add("TVF_SiteSessionsCount_SiteId", new TVF("SiteId", index, TVF.LockHint.HoldLock, new ParameterRestriction("SiteId")));
		UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction = new UpdateTVFLockHintsUpgradeAction("SiteSessions", "TVF_SiteSessions_SessionId", TVF.LockHint.NoLock | TVF.LockHint.XLock);
		AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("SiteSessions", "SiteSessions_SiteIdExpiration", IndexType.NonClusteredNonUnique, FillFactor.Default, new string[2] { "SiteId", "Expiration" }, null, null, "");
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("SiteSessions", "SiteSessions_SiteIdExpiration", "TVF_SiteSessions_SiteIdExpirationLT", TVF.LockHint.XLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterLTRestriction("Expiration"));
		return new CompositeSchemaUpgradeAction(new AddTableUpgradeAction(table), addIndexToTableUpgradeAction, updateTVFLockHintsUpgradeAction, addTVFUpgradeAction);
	}

	internal static AddColumnsToTableUpgradeAction AddAbsLocatorIdToSitesForSiteKeyLocator()
	{
		Column[] columns = new Column[1]
		{
			new Column("AbsSiteKeyLocatorLocationId", SqlDbType.VarChar, 64, nullable: true, "''")
		};
		return new AddColumnsToTableUpgradeAction("AllSites", columns);
	}

	public static AddColumnsToTableUpgradeAction AddUpdatedComplianceTagColumns()
	{
		Column[] columns = new Column[3]
		{
			new Column("IsComplianceTagUpdated", SqlDbType.Bit, nullable: true),
			new Column("ComplianceTagUpdateBits", SqlDbType.Int, nullable: true),
			new Column("ComplianceTagUpdateTime", SqlDbType.DateTime, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("SiteComplianceTag", columns);
	}

	public static AddIndexToTableUpgradeAction AddUpdatedComplianceTagIndex()
	{
		return new AddIndexToTableUpgradeAction("SiteComplianceTag", "SiteComplianceTag_NCUI", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[2] { "IsComplianceTagUpdated", "SiteId" }, null, null, null);
	}

	public static AddTVFUpgradeAction AddTVF_SiteComplianceTag_TagUpdated()
	{
		return new AddTVFUpgradeAction("SiteComplianceTag", "SiteComplianceTag_NCUI", "TVF_SiteComplianceTag_Updated", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ConstantIsNotNullRestriction("IsComplianceTagUpdated"), new ParameterRestriction("IsComplianceTagUpdated"));
	}

	public static CompositeSchemaUpgradeAction AddBlobCompressedSizeToTables()
	{
		Column[] columns = new Column[1]
		{
			new Column("CompressedSize", SqlDbType.Int, nullable: true)
		};
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("DocStreams", columns);
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction2 = new AddColumnsToTableUpgradeAction("DeletedABSBlob", columns);
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction3 = new AddColumnsToTableUpgradeAction("DeadAbsBlobs", columns);
		return new CompositeSchemaUpgradeAction(addColumnsToTableUpgradeAction, addColumnsToTableUpgradeAction2, addColumnsToTableUpgradeAction3);
	}

	internal static AddTableValuedTypeUpgradeAction AddDocStreamsContentTVPForCompression()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpABSStreamDataCompressedUpdate", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("BSN", SqlDbType.BigInt, nullable: false), new Column("Partition", SqlDbType.TinyInt, nullable: false), new Column("ABSId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ABSInfo", SqlDbType.VarBinary, 1000, nullable: false), new Column("ABSLocatorId", SqlDbType.VarChar, 64, nullable: true), new Column("OldABSId", SqlDbType.UniqueIdentifier, nullable: false), new Column("CompressedSize", SqlDbType.Int, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableValuedTypeUpgradeAction AddCopyFileMetadataTVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpCopyFileMetadata", new Column("SrcLevel", SqlDbType.TinyInt, nullable: true), new Column("SrcHistVersion", SqlDbType.Int, nullable: true), new Column("DestLevel", SqlDbType.TinyInt, nullable: true), new Column("DestHistVersion", SqlDbType.Int, nullable: true), new Column("DestUIVersion", SqlDbType.Int, nullable: true), new Column("DestAUDVersion", SqlDbType.Int, nullable: true), new Column("DestEditor", SqlDbType.Int, nullable: true), new Column("DestModified", SqlDbType.DateTime, nullable: true), new Column("DestDraftOwnerId", SqlDbType.Int, nullable: true), new Column("DestCheckoutUserId", SqlDbType.Int, nullable: true), new Column("DestDocFlags", SqlDbType.Int, nullable: true), new Column("DestMetaInfoVersion", SqlDbType.Int, nullable: true), new Column("DestInternalVersion", SqlDbType.Int, nullable: true), new Column("DestTimeLastModified", SqlDbType.DateTime, nullable: true), new Column("DestMetaInfoTimeLastModified", SqlDbType.DateTime, nullable: true), new Column("DestTimeLastWritten", SqlDbType.DateTime, nullable: true), new Column("DestNextBSNAllocated", SqlDbType.BigInt, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTVFUpgradeAction SupportFileExtendedActivitiesInDocUserActions()
	{
		return new AddTVFUpgradeAction("Activities", "Activities_CI", "TVF_Activities_SiteDocGEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterGEQRestriction("Time"));
	}

	public static CompositeSchemaUpgradeAction AddScheduledWorkItemsItemGuidIndex()
	{
		Column[] columns = new Column[1]
		{
			new Column("ItemGuidIndex", SqlDbType.Bit, nullable: true)
		};
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("ScheduledWorkItems", columns);
		AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnItemGuid", IndexType.NonClusteredUnique, FillFactor.Full, new string[4] { "SiteId", "ParentId", "Type", "ItemGuid" }, null, null, "ItemGuidIndex IS NOT NULL");
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnItemGuid", "TVF_ScheduledWorkItems_SiteIdPIdTypeItemGuid", TVF.LockHint.NoLock, ForceSeekOptions.IndexHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ParentId"), new ParameterRestriction("Type"), new ParameterRestriction("ItemGuid"), new ConstantIsNotNullRestriction("ItemGuidIndex"));
		return new CompositeSchemaUpgradeAction(addColumnsToTableUpgradeAction, addIndexToTableUpgradeAction, addTVFUpgradeAction);
	}

	internal static CompositeSchemaUpgradeAction AddTVPDocComments()
	{
		TableValuedParameter tvp = new TableValuedParameter("tvpDocComments", new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ParentId", SqlDbType.Int, nullable: false), new Column("Id", SqlDbType.Int, nullable: false), new Column("Text", SqlDbType.VarBinary, -1, nullable: false), new Column("UserId", SqlDbType.Int, nullable: false), new Column("Created", SqlDbType.DateTime, nullable: false), new Column("LatestReplyDate", SqlDbType.DateTime, nullable: false), new Column("UIVersion", SqlDbType.Int, nullable: false), new Column("ReplyCount", SqlDbType.Int, nullable: false), new Column("LikeCount", SqlDbType.Int, nullable: false), new Column("ModifiedBy", SqlDbType.Int, nullable: true), new Column("ModifiedDate", SqlDbType.DateTime, nullable: true), new Column("Location", SqlDbType.NVarChar, -1, nullable: true));
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("DocComments", "DocComments_CI", "TVF_DocComments_GEQParentIdGTId", TVF.LockHint.NoLock, ForceSeekOptions.IndexHint, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterGEQRestriction("ParentId"), new ParameterGTRestriction("Id"));
		return new CompositeSchemaUpgradeAction(new AddTableValuedTypeUpgradeAction(tvp), addTVFUpgradeAction);
	}

	internal static CompositeSchemaUpgradeAction AddSupportForActivitiesImportExport()
	{
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("Activities", "Activities_CI", "TVF_Activities_SiteDocGEQTimeGTId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterGEQRestriction("Time"), new ParameterGTRestriction("Id"));
		TableValuedParameter tvp = new TableValuedParameter("tvpImportActivities", new Column("SourceActivityId", SqlDbType.BigInt, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ListId", SqlDbType.UniqueIdentifier, nullable: true), new Column("ItemId", SqlDbType.Int, nullable: true), new Column("DocId", SqlDbType.UniqueIdentifier, nullable: true), new Column("UIVersion", SqlDbType.Int, nullable: true), new Column("Level", SqlDbType.TinyInt, nullable: true), new Column("UserId", SqlDbType.Int, nullable: true), new Column("Type", SqlDbType.BigInt, nullable: false), new Column("ObjectType", SqlDbType.Int, nullable: false), new Column("Time", SqlDbType.DateTime, nullable: false), new Column("ItemFullUrl", SqlDbType.NVarChar, -1, nullable: true), new Column("ActivityProperties", SqlDbType.VarBinary, -1, nullable: true), new Column("Int0", SqlDbType.Int, nullable: true), new Column("Text0", SqlDbType.NVarChar, -1, nullable: true), new Column("ContentText0", SqlDbType.NVarChar, -1, nullable: true), new Column("ContentBin0", SqlDbType.VarBinary, -1, nullable: true), new Column("Time1", SqlDbType.DateTime, nullable: true), new Column("ParentTime", SqlDbType.DateTime, nullable: true), new Column("ParentId", SqlDbType.BigInt, nullable: true), new Column("AppId", SqlDbType.Int, nullable: true), new Column("People", SqlDbType.NVarChar, -1, nullable: true), new Column("NavigationId", SqlDbType.NVarChar, -1, nullable: true), new Column("Url0", SqlDbType.NVarChar, -1, nullable: true), new Column("CommentId", SqlDbType.Int, nullable: true));
		TableValuedParameter tvp2 = new TableValuedParameter("tvpImportActivitiesPeople", new Column("SourceActivityId", SqlDbType.BigInt, nullable: false), new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ActivityTime", SqlDbType.DateTime, nullable: false), new Column("PeopleType", SqlDbType.Int, nullable: false), new Column("IdType", SqlDbType.Int, nullable: false), new Column("UserId", SqlDbType.Int, nullable: false), new Column("IdText", SqlDbType.NVarChar, -1, nullable: true));
		return new CompositeSchemaUpgradeAction(addTVFUpgradeAction, new AddTableValuedTypeUpgradeAction(tvp), new AddTableValuedTypeUpgradeAction(tvp2));
	}

	public static CompositeSchemaUpgradeAction AddScheduledWorkItemsItemGuidUserIdIndex()
	{
		Column[] columns = new Column[1]
		{
			new Column("ItemGuidUserIdIndex", SqlDbType.Bit, nullable: true)
		};
		AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("ScheduledWorkItems", columns);
		AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnItemGuidUserId", IndexType.NonClusteredUnique, FillFactor.Full, new string[5] { "SiteId", "ParentId", "Type", "ItemGuid", "UserId" }, null, null, "ItemGuidUserIdIndex IS NOT NULL");
		AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnItemGuidUserId", "TVF_ScheduledWorkItems_SiteIdPIdTypeItemGuidUserId", TVF.LockHint.NoLock, ForceSeekOptions.IndexHint, new ParameterRestriction("SiteId"), new ParameterRestriction("ParentId"), new ParameterRestriction("Type"), new ParameterRestriction("ItemGuid"), new ParameterRestriction("UserId"), new ConstantIsNotNullRestriction("ItemGuidUserIdIndex"));
		return new CompositeSchemaUpgradeAction(addColumnsToTableUpgradeAction, addIndexToTableUpgradeAction, addTVFUpgradeAction);
	}

	public static AddTVFUpgradeAction UpdateActivitiesTVFsForCoalescing()
	{
		return new AddTVFUpgradeAction("Activities", "Activities_SiteDocVersion", "TVF_Activities_SiteDocVersionGEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("SiteId"), new ParameterRestriction("DocId"), new ParameterRestriction("UIVersion"), new ParameterGEQRestriction("Time"));
	}
}
