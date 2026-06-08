using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034AD RID: 13485
	internal static class SPSqlSchemaUpgradeActions
	{
		// Token: 0x1700A20E RID: 41486
		// (get) Token: 0x0601F715 RID: 128789 RVA: 0x00AE9CC6 File Offset: 0x00AE7EC6
		internal static bool SkipSchemaUpgradeForWidenFullUrl400
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700A20F RID: 41487
		// (get) Token: 0x0601F716 RID: 128790 RVA: 0x00AE9CC9 File Offset: 0x00AE7EC9
		public static ISchemaUpgradeAction EmptyUpgradeAction
		{
			get
			{
				return SPSqlSchemaUpgradeActions.s_EmptyUpgradeAction;
			}
		}

		// Token: 0x0601F717 RID: 128791 RVA: 0x00AE9CD0 File Offset: 0x00AE7ED0
		public static AddColumnsToTableUpgradeAction AddDocsHash()
		{
			Column[] array = new Column[]
			{
				new Column("StreamHash", SqlDbType.VarBinary, 1024, true)
			};
			return new AddColumnsToTableUpgradeAction("AllDocs", array);
		}

		// Token: 0x0601F718 RID: 128792 RVA: 0x00AE9D08 File Offset: 0x00AE7F08
		public static AddTableUpgradeAction AddSiteMastersTable()
		{
			Table table = SPSqlSchemaUpgradeActions.CreateSiteMastersTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F719 RID: 128793 RVA: 0x00AE9D24 File Offset: 0x00AE7F24
		public static AddColumnsToTableUpgradeAction AddDenyPermMaskTenantSyncColumnToAllSites()
		{
			Column[] array = new Column[]
			{
				new Column("DenyPermMaskTenantSync", SqlDbType.DateTime, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F71A RID: 128794 RVA: 0x00AE9D54 File Offset: 0x00AE7F54
		public static AddColumnsToTableUpgradeAction AddSubSettingsCacheColumnsToAllSites()
		{
			Column[] array = new Column[]
			{
				new Column("SubSettingsCacheFlags", SqlDbType.BigInt, true),
				new Column("SubSettingsCacheRefresh", SqlDbType.DateTime, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F71B RID: 128795 RVA: 0x00AE9D93 File Offset: 0x00AE7F93
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_Sites_IdGEQ()
		{
			return new UpdateTVFLockHintsUpgradeAction("AllSites", "TVF_Sites_IdGEQ", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F71C RID: 128796 RVA: 0x00AE9DA5 File Offset: 0x00AE7FA5
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_Sites_IdGT()
		{
			return new UpdateTVFLockHintsUpgradeAction("AllSites", "TVF_Sites_IdGT", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F71D RID: 128797 RVA: 0x00AE9DB7 File Offset: 0x00AE7FB7
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_Sites_SubscriptionId()
		{
			return new UpdateTVFLockHintsUpgradeAction("AllSites", "TVF_Sites_SubscriptionId", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F71E RID: 128798 RVA: 0x00AE9DC9 File Offset: 0x00AE7FC9
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_Sites_SubscriptionIdNotNull()
		{
			return new UpdateTVFLockHintsUpgradeAction("AllSites", "TVF_Sites_SubscriptionIdNotNull", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F71F RID: 128799 RVA: 0x00AE9DDB File Offset: 0x00AE7FDB
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_AllLinks_Site()
		{
			return new UpdateTVFLockHintsUpgradeAction("AllLinks", "TVF_AllLinks_Site", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F720 RID: 128800 RVA: 0x00AE9DED File Offset: 0x00AE7FED
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_AllDocs_ALL()
		{
			return new UpdateTVFLockHintsUpgradeAction("AllDocs", "TVF_AllDocs_ALL", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F721 RID: 128801 RVA: 0x00AE9E00 File Offset: 0x00AE8000
		public static AddTVFUpgradeAction AddTVF_AllDocVersions_ALL()
		{
			return new AddTVFUpgradeAction("AllDocVersions", "AllDocVersions_PK", "TVF_AllDocVersions_ALL", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantAllRestriction()
			});
		}

		// Token: 0x0601F722 RID: 128802 RVA: 0x00AE9E34 File Offset: 0x00AE8034
		public static AddTVFUpgradeAction ADDTVF_Docs_PIdGTDocId()
		{
			return new AddTVFUpgradeAction("AllDocs", "AllDocs_ParentId", "TVF_Docs_PId_GTDId", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterRestriction("ParentId"),
				new ParameterGTRestriction("Id")
			});
		}

		// Token: 0x0601F723 RID: 128803 RVA: 0x00AE9E98 File Offset: 0x00AE8098
		public static AddTVFUpgradeAction ADDTVF_DocVersions_SiteDocVerGT()
		{
			return new AddTVFUpgradeAction("AllDocVersions", "AllDocVersions_PK", "TVF_DocVersions_SiteDocVerGT", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterGTRestriction("UIVersion")
			});
		}

		// Token: 0x0601F724 RID: 128804 RVA: 0x00AE9EFC File Offset: 0x00AE80FC
		public static AddPagedTVFUpgradeAction ADDTVF_AllDocs_ParentIdPaged()
		{
			return new AddPagedTVFUpgradeAction("AllDocs", "AllDocs_ParentId", "TVF_AllDocs_ParentIdPaged_ForSite", new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterPagingRestriction("DeleteTransactionId"),
				new ParameterPagingRestriction("ParentId"),
				new ParameterPagingRestriction("Id"),
				new ParameterPagingRestriction("Level")
			});
		}

		// Token: 0x0601F725 RID: 128805 RVA: 0x00AE9F68 File Offset: 0x00AE8168
		public static AddPagedTVFUpgradeAction ADDTVF_AllDocVersions_PKPaged()
		{
			return new AddPagedTVFUpgradeAction("AllDocVersions", "AllDocVersions_PK", "TVF_AllDocVersions_PKPaged_ForSite", new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterPagingRestriction("Id"),
				new ParameterPagingRestriction("UIVersion")
			});
		}

		// Token: 0x0601F726 RID: 128806 RVA: 0x00AE9FB8 File Offset: 0x00AE81B8
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_DocsToStreams_SiteDocHistVerLvlPart()
		{
			return new UpdateTVFLockHintsUpgradeAction("DocsToStreams", "TVF_DocsToStreams_SiteDocHistVerLvlPart", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F727 RID: 128807 RVA: 0x00AE9FCC File Offset: 0x00AE81CC
		public static AddTVFUpgradeAction AddTVF_AllSites_All()
		{
			return new AddTVFUpgradeAction("AllSites", "Sites_Id", "TVF_AllSites_ALL", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantAllRestriction()
			});
		}

		// Token: 0x0601F728 RID: 128808 RVA: 0x00AEA000 File Offset: 0x00AE8200
		public static AddTVFUpgradeAction AddTVF_AllWebParts_SiteIsCur()
		{
			return new AddTVFUpgradeAction("AllWebParts", "PageUrlID_FK", "TVF_AllWebParts_SiteIsCur", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ParameterRestriction("tp_IsCurrentVersion")
			});
		}

		// Token: 0x0601F729 RID: 128809 RVA: 0x00AEA048 File Offset: 0x00AE8248
		public static AddColumnsToTableUpgradeAction AddEventCacheCols()
		{
			Column[] array = new Column[]
			{
				new Column("Guid1", SqlDbType.UniqueIdentifier, true),
				new Column("TinyInt0", SqlDbType.TinyInt, true)
			};
			return new AddColumnsToTableUpgradeAction("EventCache", array);
		}

		// Token: 0x0601F72A RID: 128810 RVA: 0x00AEA08C File Offset: 0x00AE828C
		public static AddColumnsToTableUpgradeAction AddDateRowAddedCol()
		{
			Column[] array = new Column[]
			{
				new Column("DateRowAdded", SqlDbType.DateTime, true, "GETUTCDATE()")
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F72B RID: 128811 RVA: 0x00AEA0C4 File Offset: 0x00AE82C4
		public static AddTableUpgradeAction AddEventCacheExTable()
		{
			Table table = new Table("EventCacheEx", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("Id", SqlDbType.BigInt, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("Guid0", SqlDbType.UniqueIdentifier, true),
				new Column("Guid1", SqlDbType.UniqueIdentifier, true),
				new Column("TinyInt0", SqlDbType.TinyInt, true),
				new Column("Int0", SqlDbType.Int, true)
			});
			Index index = new Index("EventCacheEx_CI", table, IndexType.ClusteredNonUnique, FillFactor.Full, new string[] { "Id", "SiteId" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("EventCacheEx_SiteNCI", table, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "SiteId" });
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_EventCacheEx_ALL", new TVF("ALL", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantAllRestriction()
			}));
			table.TVFs.Add("TVF_EventCacheEx_EId", new TVF("EId", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("Id")
			}));
			table.TVFs.Add("TVF_EventCacheEx_EIdLT", new TVF("EIdLT", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterLTRestriction("Id")
			}));
			table.TVFs.Add("TVF_EventCacheEx_Site", new TVF("Site", index2, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			}));
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F72C RID: 128812 RVA: 0x00AEA290 File Offset: 0x00AE8490
		public static AddColumnsToTableUpgradeAction AddPriorityColumnToSiteUpgradeSessions()
		{
			Column[] array = new Column[]
			{
				new Column("Priority", SqlDbType.TinyInt, true)
			};
			return new AddColumnsToTableUpgradeAction("SiteUpgradeSessions", array);
		}

		// Token: 0x0601F72D RID: 128813 RVA: 0x00AEA2C4 File Offset: 0x00AE84C4
		public static AddColumnsToTableUpgradeAction AddDynamicClaimCacheToUserInfo()
		{
			Column[] array = new Column[]
			{
				new Column("tp_DynamicClaims", SqlDbType.VarBinary, -1, true),
				new Column("tp_DynamicClaimsLastUpdated", SqlDbType.DateTime, true),
				new Column("tp_ClaimMapVersionAtLastUpdate", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("UserInfo", array);
		}

		// Token: 0x0601F72E RID: 128814 RVA: 0x00AEA314 File Offset: 0x00AE8514
		private static Table CreateSiteMastersTable()
		{
			string text = "SiteMasters";
			Column[] array = new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("TemplateName", SqlDbType.NVarChar, 127, false),
				new Column("Language", SqlDbType.Int, false),
				new Column("CompatibilityLevel", SqlDbType.Int, false),
				new Column("FeatureDefHash", SqlDbType.Int, false),
				new Column("LastValidation", SqlDbType.DateTime, false),
				new Column("FeaturesToActivateOnCopy", SqlDbType.NVarChar, -1, true)
			};
			Table table = new Table(text, PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.Off, "SiteId", array);
			string[] array2 = new string[] { "SiteId" };
			Index index = new Index("SiteMasters_PK", table, IndexType.ClusteredPrimaryKey, array2);
			table.Indicies.Add(index.Name, index);
			string[] array3 = new string[] { "TemplateName", "Language", "CompatibilityLevel", "SiteId" };
			Index index2 = new Index("SiteMasters_NCI", table, IndexType.NonClusteredUnique, array3);
			table.Indicies.Add(index2.Name, index2);
			Restriction[] array4 = new Restriction[]
			{
				new ConstantAllRestriction()
			};
			table.TVFs.Add("TVF_SiteMasters_ALL", new TVF("ALL", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, array4));
			Restriction[] array5 = new Restriction[]
			{
				new ParameterRestriction("SiteId")
			};
			table.TVFs.Add("TVF_SiteMasters_PK", new TVF("PK", index, TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, array5));
			Restriction[] array6 = new Restriction[]
			{
				new ParameterRestriction("TemplateName"),
				new ParameterRestriction("Language"),
				new ParameterRestriction("CompatibilityLevel")
			};
			table.TVFs.Add("TVF_SiteMasters_NCI", new TVF("NCI", index2, TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, array6));
			return table;
		}

		// Token: 0x0601F72F RID: 128815 RVA: 0x00AEA514 File Offset: 0x00AE8714
		public static AddColumnsToTableUpgradeAction AddLastAccessedDateStorageStateCols()
		{
			Column[] array = new Column[]
			{
				new Column("LastAccessedDate", SqlDbType.Date, true, "GETUTCDATE()", "AppDatabaseMetadata_LastAccessedDate_Default"),
				new Column("StorageState", SqlDbType.Int, true, "2", "AppDatabaseMetadata_StorageState_Default")
			};
			return new AddColumnsToTableUpgradeAction("AppDatabaseMetadata", array);
		}

		// Token: 0x0601F730 RID: 128816 RVA: 0x00AEA568 File Offset: 0x00AE8768
		public static CompositeSchemaUpgradeAction AddABSSupportForDocStreamsAddColumn()
		{
			Column[] array = new Column[]
			{
				new Column("ABSId", SqlDbType.UniqueIdentifier, true),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, true)
			};
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new UnregisterRBSColumnAction("dbo", "DocStreams", "RbsId"),
				new AddColumnsToTableUpgradeAction("DocStreams", array),
				new RegisterRBSColumnAction("dbo", "DocStreams", "RbsId")
			});
		}

		// Token: 0x0601F731 RID: 128817 RVA: 0x00AEA5EC File Offset: 0x00AE87EC
		public static AddIndexToTableUpgradeAction AddABSSupportForDocStreamsAddIndex()
		{
			return new AddIndexToTableUpgradeAction("DocStreams", "DocStreams_AbsId", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "ABSId" }, null, null, "ABSId IS NOT NULL");
		}

		// Token: 0x0601F732 RID: 128818 RVA: 0x00AEA624 File Offset: 0x00AE8824
		public static AddTVFUpgradeAction AddTVF_DocStreams_SiteIdABSId()
		{
			return new AddTVFUpgradeAction("DocStreams", "DocStreams_AbsId", "TVF_DocStreams_ABSId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantIsNotNullRestriction("ABSId"),
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ABSId")
			});
		}

		// Token: 0x0601F733 RID: 128819 RVA: 0x00AEA678 File Offset: 0x00AE8878
		public static AddTableUpgradeAction AddDeletedABSBlobTable()
		{
			Table table = new Table("DeletedABSBlob", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("ABSId", SqlDbType.UniqueIdentifier, true),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, true),
				new Column("DeletedDate", SqlDbType.DateTime, false),
				new Column("CorrelationId", SqlDbType.UniqueIdentifier, true)
			});
			Index index = new Index("DeletedABSBlob_NCI", table, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "SiteId", "ABSId" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("DeletedABSBlob_DeletedDateCI", table, IndexType.ClusteredNonUnique, FillFactor.Full, new string[] { "DeletedDate", "SiteId" });
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_DeletedABSBlob_Site", new TVF("Site", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			}));
			table.TVFs.Add("TVF_DeletedABSBlob_SiteIdABSId", new TVF("SiteIdABSId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ABSId")
			}));
			table.TVFs.Add("TVF_DeletedABSBlob_DeletedDateLT", new TVF("DeletedDateLT", index2, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterLTRestriction("DeletedDate")
			}));
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F734 RID: 128820 RVA: 0x00AEA830 File Offset: 0x00AE8A30
		public static AddTableValuedTypeUpgradeAction AddDocStreamsContentTVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpABSStreamData", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, false)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F735 RID: 128821 RVA: 0x00AEA8BC File Offset: 0x00AE8ABC
		public static AddTableValuedTypeUpgradeAction AddTwoStringColumnsTVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpTwoStringColumnsTable", new Column[]
			{
				new Column("String1", SqlDbType.NVarChar, 4000, false),
				new Column("String2", SqlDbType.NVarChar, 4000, false)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F736 RID: 128822 RVA: 0x00AEA90C File Offset: 0x00AE8B0C
		public static AddColumnsToTableUpgradeAction AddUserIdColumnToSiteUpgradeSessions()
		{
			Column[] array = new Column[]
			{
				new Column("UserId", SqlDbType.Int, true)
			};
			return new AddColumnsToTableUpgradeAction("SiteUpgradeSessions", array);
		}

		// Token: 0x0601F737 RID: 128823 RVA: 0x00AEA93C File Offset: 0x00AE8B3C
		public static AddColumnsToTableUpgradeAction AddDenyPermMaskGroupIdColumnToAllSites()
		{
			Column[] array = new Column[]
			{
				new Column("DenyPermMaskGroupId", SqlDbType.NVarChar, 32, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F738 RID: 128824 RVA: 0x00AEA970 File Offset: 0x00AE8B70
		public static AddColumnsToTableUpgradeAction AddFlags2ToAllLists()
		{
			Column[] array = new Column[]
			{
				new Column("tp_Flags2", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("AllLists", array);
		}

		// Token: 0x0601F739 RID: 128825 RVA: 0x00AEA9A0 File Offset: 0x00AE8BA0
		public static UpdateComputedColumnUpgradeAction ChangeDocsETagVersion()
		{
			return new UpdateComputedColumnUpgradeAction("AllDocs", "ETagVersion", string.Format(CultureInfo.InvariantCulture, "\r\nCASE\r\n    WHEN InternalVersion IS NULL\r\n        THEN {0}\r\n    ELSE\r\n        ((InternalVersion + (BumpVersion * {0})) / {0})\r\nEND", new object[] { 256 }));
		}

		// Token: 0x0601F73A RID: 128826 RVA: 0x00AEA9E0 File Offset: 0x00AE8BE0
		public static UpdateComputedColumnUpgradeAction ChangeDocsEffectiveVersion()
		{
			return new UpdateComputedColumnUpgradeAction("AllDocs", "EffectiveVersion", string.Format(CultureInfo.InvariantCulture, "\r\nCASE\r\n    WHEN InternalVersion IS NULL\r\n        THEN {0}\r\n    ELSE\r\n        InternalVersion + (BumpVersion * {0})\r\nEND", new object[] { 256 }));
		}

		// Token: 0x0601F73B RID: 128827 RVA: 0x00AEAA20 File Offset: 0x00AE8C20
		public static AddTVFUpgradeAction ADDTVFDocsIdGT()
		{
			return new AddTVFUpgradeAction("AllDocs", "Docs_IdLevelUnique", "TVF_Docs_IdGT", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DeleteTransactionId", "0x"),
				new ParameterGTRestriction("Id")
			});
		}

		// Token: 0x0601F73C RID: 128828 RVA: 0x00AEAA78 File Offset: 0x00AE8C78
		public static AddTVFUpgradeAction AddTVFScheduledWorkItemsOnTypeLEQDate()
		{
			return new AddTVFUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnDateType", "TVF_ScheduledWorkItems_OnTypeLEQDate", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("Type"),
				new ParameterLEQRestriction("DeliveryDate")
			});
		}

		// Token: 0x0601F73D RID: 128829 RVA: 0x00AEAAC0 File Offset: 0x00AE8CC0
		public static AddPagedTVFUpgradeAction AddTVFDSPagedForDrain()
		{
			return new AddPagedTVFUpgradeAction("DocStreams", "DocStreams_CI", "TVF_DocStreams_CIPagedForDrain", TVF.LockHint.ReadPast, new Restriction[]
			{
				new ParameterPagingRestriction("SiteId"),
				new ParameterPagingRestriction("DocId"),
				new ParameterPagingRestriction("Partition"),
				new ParameterPagingRestriction("BSN")
			});
		}

		// Token: 0x0601F73E RID: 128830 RVA: 0x00AEAB20 File Offset: 0x00AE8D20
		public static AddColumnsToTableUpgradeAction AddSizeColumnToDeletedABSBlob()
		{
			Column[] array = new Column[]
			{
				new Column("Size", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("DeletedABSBlob", array);
		}

		// Token: 0x0601F73F RID: 128831 RVA: 0x00AEAB50 File Offset: 0x00AE8D50
		public static AddTableUpgradeAction AddDocVersionEventsTable()
		{
			Table table = new Table("DocVersionEvents", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new List<Column>
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("UIVersion", SqlDbType.Int, false),
				new Column("Id", SqlDbType.Int, false),
				new Column("Type", SqlDbType.SmallInt, false),
				new Column("Time", SqlDbType.DateTime, false),
				new Column("UserId", SqlDbType.Int, false)
			}.ToArray());
			Index index = new Index("DocVersionEvents_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SiteId", "DocId", "UIVersion", "Id" });
			table.Indicies.Add(index.Name, index);
			Restriction restriction = new ParameterRestriction("SiteId");
			Restriction restriction2 = new ParameterRestriction("DocId");
			Restriction restriction3 = new ParameterRestriction("UIVersion");
			table.TVFs.Add("TVF_DocVersionEvents_SiteDocId", new TVF("SiteDocId", index, TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2 }));
			table.TVFs.Add("TVF_DocVersionEvents_SiteDocIdUIVersion", new TVF("SiteDocIdUIVersion", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2, restriction3 }));
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F740 RID: 128832 RVA: 0x00AEACE4 File Offset: 0x00AE8EE4
		public static AddColumnsToTableUpgradeAction AddDocVersionsSizeWrite()
		{
			Column[] array = new Column[]
			{
				new Column("SizeWrite", SqlDbType.BigInt, true),
				new ComputedColumn("SizeRead", "COALESCE([SizeWrite], CAST([Size] AS bigint))")
			};
			return new AddColumnsToTableUpgradeAction("AllDocVersions", array);
		}

		// Token: 0x0601F741 RID: 128833 RVA: 0x00AEAD28 File Offset: 0x00AE8F28
		public static AddColumnsToTableUpgradeAction AddDocsSizeWrite()
		{
			Column[] array = new Column[]
			{
				new Column("SizeWrite", SqlDbType.BigInt, true),
				new ComputedColumn("SizeRead", "COALESCE([SizeWrite], CAST([Size] AS bigint))")
			};
			return new AddColumnsToTableUpgradeAction("AllDocs", array);
		}

		// Token: 0x0601F742 RID: 128834 RVA: 0x00AEAD6A File Offset: 0x00AE8F6A
		public static UpdateColumnSizeUpgradeAction WidenAllDocsLeafName256()
		{
			return new UpdateColumnSizeUpgradeAction("AllDocs", "LeafName", 260);
		}

		// Token: 0x0601F743 RID: 128835 RVA: 0x00AEAD80 File Offset: 0x00AE8F80
		public static UpdateColumnSizeUpgradeAction WidenBuildDependenciesLeafName256()
		{
			return new UpdateColumnSizeUpgradeAction("BuildDependencies", "LeafName", 260);
		}

		// Token: 0x0601F744 RID: 128836 RVA: 0x00AEAD96 File Offset: 0x00AE8F96
		public static UpdateColumnSizeUpgradeAction WidenBuildDependenciesTargetLeafName256()
		{
			return new UpdateColumnSizeUpgradeAction("BuildDependencies", "TargetLeafName", 260);
		}

		// Token: 0x0601F745 RID: 128837 RVA: 0x00AEADAC File Offset: 0x00AE8FAC
		public static UpdateColumnSizeUpgradeAction WidenAllLinksTargetLeafName256()
		{
			return new UpdateColumnSizeUpgradeAction("AllLinks", "TargetLeafName", 260);
		}

		// Token: 0x0601F746 RID: 128838 RVA: 0x00AEADC2 File Offset: 0x00AE8FC2
		public static UpdateColumnSizeUpgradeAction WidenRecycleBinLeafName256()
		{
			return new UpdateColumnSizeUpgradeAction("RecycleBin", "LeafName", 260);
		}

		// Token: 0x0601F747 RID: 128839 RVA: 0x00AEADD8 File Offset: 0x00AE8FD8
		public static AddTableValuedTypeUpgradeAction AddLinkData256LeafTVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpLinkData256Leaf", new Column[]
			{
				new Column("LinkNumber", SqlDbType.Int, true),
				new Column("TargetDirName", SqlDbType.NVarChar, 256, true),
				new Column("TargetLeafName", SqlDbType.NVarChar, 260, true),
				new Column("Type", SqlDbType.TinyInt, true),
				new Column("Security", SqlDbType.TinyInt, true),
				new Column("Dynamic", SqlDbType.TinyInt, true),
				new Column("ServerRel", SqlDbType.Bit, true),
				new Column("Search", SqlDbType.NVarChar, -1, true),
				new Column("WebPartId", SqlDbType.UniqueIdentifier, true),
				new Column("FieldId", SqlDbType.UniqueIdentifier, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F748 RID: 128840 RVA: 0x00AEAEAC File Offset: 0x00AE90AC
		public static AddTableValuedTypeUpgradeAction AddLastItemModified256LeafTVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpLastItemModified256Leaf", new Column[]
			{
				new Column("ArrayIndex", SqlDbType.Int, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DirName", SqlDbType.NVarChar, 256, false),
				new Column("LeafName", SqlDbType.NVarChar, 260, false)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F749 RID: 128841 RVA: 0x00AEAF1B File Offset: 0x00AE911B
		public static UpdateColumnSizeUpgradeAction WidenDatabaseInformationName260()
		{
			return new UpdateColumnSizeUpgradeAction("DatabaseInformation", "Name", 260);
		}

		// Token: 0x0601F74A RID: 128842 RVA: 0x00AEAF34 File Offset: 0x00AE9134
		public static AddTableValuedTypeUpgradeAction AddLinkData400TVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpLinkData400", new Column[]
			{
				new Column("LinkNumber", SqlDbType.Int, true),
				new Column("TargetDirName", SqlDbType.NVarChar, 400, true),
				new Column("TargetLeafName", SqlDbType.NVarChar, 400, true),
				new Column("Type", SqlDbType.TinyInt, true),
				new Column("Security", SqlDbType.TinyInt, true),
				new Column("Dynamic", SqlDbType.TinyInt, true),
				new Column("ServerRel", SqlDbType.Bit, true),
				new Column("Search", SqlDbType.NVarChar, -1, true),
				new Column("WebPartId", SqlDbType.UniqueIdentifier, true),
				new Column("FieldId", SqlDbType.UniqueIdentifier, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F74B RID: 128843 RVA: 0x00AEB008 File Offset: 0x00AE9208
		public static AddTableValuedTypeUpgradeAction AddLastItemModified400TVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpLastItemModified400", new Column[]
			{
				new Column("ArrayIndex", SqlDbType.Int, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DirName", SqlDbType.NVarChar, 400, false),
				new Column("LeafName", SqlDbType.NVarChar, 400, false)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F74C RID: 128844 RVA: 0x00AEB077 File Offset: 0x00AE9277
		public static ISchemaUpgradeAction WidenActivitiesItemFullUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("Activities", "ItemFullUrl", 400);
		}

		// Token: 0x0601F74D RID: 128845 RVA: 0x00AEB09A File Offset: 0x00AE929A
		public static ISchemaUpgradeAction WidenAllDocsDirName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllDocs", "DirName", 400);
		}

		// Token: 0x0601F74E RID: 128846 RVA: 0x00AEB0BD File Offset: 0x00AE92BD
		public static ISchemaUpgradeAction WidenAllDocsLeafName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllDocs", "LeafName", 400);
		}

		// Token: 0x0601F74F RID: 128847 RVA: 0x00AEB0E0 File Offset: 0x00AE92E0
		public static ISchemaUpgradeAction WidenAllDocsWelcomePageUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllDocs", "WelcomePageUrl", 400);
		}

		// Token: 0x0601F750 RID: 128848 RVA: 0x00AEB103 File Offset: 0x00AE9303
		public static ISchemaUpgradeAction WidenAllUserDataCopySource400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllUserData", "tp_CopySource", 400);
		}

		// Token: 0x0601F751 RID: 128849 RVA: 0x00AEB126 File Offset: 0x00AE9326
		public static ISchemaUpgradeAction WidenSchedSubscriptionsListUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("SchedSubscriptions", "ListUrl", 400);
		}

		// Token: 0x0601F752 RID: 128850 RVA: 0x00AEB149 File Offset: 0x00AE9349
		public static ISchemaUpgradeAction WidenImmedSubscriptionsListUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("ImmedSubscriptions", "ListUrl", 400);
		}

		// Token: 0x0601F753 RID: 128851 RVA: 0x00AEB16C File Offset: 0x00AE936C
		public static ISchemaUpgradeAction WidenEventCacheItemFullUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("EventCache", "ItemFullUrl", 400);
		}

		// Token: 0x0601F754 RID: 128852 RVA: 0x00AEB18F File Offset: 0x00AE938F
		public static ISchemaUpgradeAction WidenNavNodesUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("NavNodes", "Url", 400);
		}

		// Token: 0x0601F755 RID: 128853 RVA: 0x00AEB1B2 File Offset: 0x00AE93B2
		public static ISchemaUpgradeAction WidenEventReceiversDirName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("EventReceivers", "DirName", 400);
		}

		// Token: 0x0601F756 RID: 128854 RVA: 0x00AEB1D5 File Offset: 0x00AE93D5
		public static ISchemaUpgradeAction WidenEventReceiversLeafName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("EventReceivers", "LeafName", 400);
		}

		// Token: 0x0601F757 RID: 128855 RVA: 0x00AEB1F8 File Offset: 0x00AE93F8
		public static ISchemaUpgradeAction WidenDepsFullUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("Deps", "FullUrl", 400);
		}

		// Token: 0x0601F758 RID: 128856 RVA: 0x00AEB21B File Offset: 0x00AE941B
		public static ISchemaUpgradeAction WidenDepsDepDesc400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("Deps", "DepDesc", 410);
		}

		// Token: 0x0601F759 RID: 128857 RVA: 0x00AEB23E File Offset: 0x00AE943E
		public static ISchemaUpgradeAction WidenPermsScopeUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("Perms", "ScopeUrl", 400);
		}

		// Token: 0x0601F75A RID: 128858 RVA: 0x00AEB261 File Offset: 0x00AE9461
		public static ISchemaUpgradeAction WidenBuildDependenciesDirName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("BuildDependencies", "DirName", 400);
		}

		// Token: 0x0601F75B RID: 128859 RVA: 0x00AEB284 File Offset: 0x00AE9484
		public static ISchemaUpgradeAction WidenBuildDependenciesLeafName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("BuildDependencies", "LeafName", 400);
		}

		// Token: 0x0601F75C RID: 128860 RVA: 0x00AEB2A7 File Offset: 0x00AE94A7
		public static ISchemaUpgradeAction WidenBuildDependenciesTargetDirName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("BuildDependencies", "TargetDirName", 400);
		}

		// Token: 0x0601F75D RID: 128861 RVA: 0x00AEB2CA File Offset: 0x00AE94CA
		public static ISchemaUpgradeAction WidenBuildDependenciesTargetLeafName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("BuildDependencies", "TargetLeafName", 400);
		}

		// Token: 0x0601F75E RID: 128862 RVA: 0x00AEB2ED File Offset: 0x00AE94ED
		public static ISchemaUpgradeAction WidenAllLinksTargetDirName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllLinks", "TargetDirName", 400);
		}

		// Token: 0x0601F75F RID: 128863 RVA: 0x00AEB310 File Offset: 0x00AE9510
		public static ISchemaUpgradeAction WidenAllLinksTargetLeafName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllLinks", "TargetLeafName", 400);
		}

		// Token: 0x0601F760 RID: 128864 RVA: 0x00AEB333 File Offset: 0x00AE9533
		public static ISchemaUpgradeAction WidenAllWebsAlternateCSSUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllWebs", "AlternateCSSUrl", 400);
		}

		// Token: 0x0601F761 RID: 128865 RVA: 0x00AEB356 File Offset: 0x00AE9556
		public static ISchemaUpgradeAction WidenAllWebsCustomizedCss400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllWebs", "CustomizedCss", 400);
		}

		// Token: 0x0601F762 RID: 128866 RVA: 0x00AEB379 File Offset: 0x00AE9579
		public static ISchemaUpgradeAction WidenAllWebsCustomJSUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllWebs", "CustomJSUrl", 400);
		}

		// Token: 0x0601F763 RID: 128867 RVA: 0x00AEB39C File Offset: 0x00AE959C
		public static ISchemaUpgradeAction WidenAllWebsAlternateHeaderUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllWebs", "AlternateHeaderUrl", 400);
		}

		// Token: 0x0601F764 RID: 128868 RVA: 0x00AEB3BF File Offset: 0x00AE95BF
		public static ISchemaUpgradeAction WidenAllWebsMasterUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllWebs", "MasterUrl", 400);
		}

		// Token: 0x0601F765 RID: 128869 RVA: 0x00AEB3E2 File Offset: 0x00AE95E2
		public static ISchemaUpgradeAction WidenAllWebsCustomMasterUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllWebs", "CustomMasterUrl", 400);
		}

		// Token: 0x0601F766 RID: 128870 RVA: 0x00AEB405 File Offset: 0x00AE9605
		public static ISchemaUpgradeAction WidenAllWebsSiteLogoUrl400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllWebs", "SiteLogoUrl", 400);
		}

		// Token: 0x0601F767 RID: 128871 RVA: 0x00AEB428 File Offset: 0x00AE9628
		public static ISchemaUpgradeAction WidenRecycleBinTitle400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("RecycleBin", "Title", 400);
		}

		// Token: 0x0601F768 RID: 128872 RVA: 0x00AEB44B File Offset: 0x00AE964B
		public static ISchemaUpgradeAction WidenRecycleBinDirName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("RecycleBin", "DirName", 400);
		}

		// Token: 0x0601F769 RID: 128873 RVA: 0x00AEB46E File Offset: 0x00AE966E
		public static ISchemaUpgradeAction WidenRecycleBinLeafName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("RecycleBin", "LeafName", 400);
		}

		// Token: 0x0601F76A RID: 128874 RVA: 0x00AEB491 File Offset: 0x00AE9691
		public static ISchemaUpgradeAction WidenRecycleBinListDirName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("RecycleBin", "ListDirName", 400);
		}

		// Token: 0x0601F76B RID: 128875 RVA: 0x00AEB4B4 File Offset: 0x00AE96B4
		public static ISchemaUpgradeAction WidenAuditDataDocLocation400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AuditData", "DocLocation", 400);
		}

		// Token: 0x0601F76C RID: 128876 RVA: 0x00AEB4D7 File Offset: 0x00AE96D7
		public static ISchemaUpgradeAction WidenAllDocsParentLeafName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("AllDocs", "ParentLeafName", 400);
		}

		// Token: 0x0601F76D RID: 128877 RVA: 0x00AEB4FA File Offset: 0x00AE96FA
		public static ISchemaUpgradeAction WidenWelcomeNamesLeafName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("WelcomeNames", "LeafName", 400);
		}

		// Token: 0x0601F76E RID: 128878 RVA: 0x00AEB51D File Offset: 0x00AE971D
		public static ISchemaUpgradeAction WidenContentTypesResourceDir400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("ContentTypes", "ResourceDir", 400);
		}

		// Token: 0x0601F76F RID: 128879 RVA: 0x00AEB540 File Offset: 0x00AE9740
		public static ISchemaUpgradeAction WidenSolutionsName400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("Solutions", "Name", 400);
		}

		// Token: 0x0601F770 RID: 128880 RVA: 0x00AEB563 File Offset: 0x00AE9763
		public static ISchemaUpgradeAction WidenSiteUpgradeSessionsLogFileLocation400()
		{
			if (SPSqlSchemaUpgradeActions.SkipSchemaUpgradeForWidenFullUrl400)
			{
				return SPSqlSchemaUpgradeActions.EmptyUpgradeAction;
			}
			return new UpdateColumnSizeUpgradeAction("SiteUpgradeSessions", "LogFileLocation", 400);
		}

		// Token: 0x0601F771 RID: 128881 RVA: 0x00AEB588 File Offset: 0x00AE9788
		public static AddPagedTVFUpgradeAction AddTVF_AllWebs_SiteIdPaged()
		{
			return new AddPagedTVFUpgradeAction("AllWebs", "Webs_PK", "TVF_AllWebs_SiteIdPaged", TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterPagingRestriction("SiteId"),
				new ParameterPagingRestriction("Id")
			});
		}

		// Token: 0x0601F772 RID: 128882 RVA: 0x00AEB5CC File Offset: 0x00AE97CC
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_WebsPlus_WebId()
		{
			return new UpdateTVFLockHintsUpgradeAction("WebsPlus", "TVF_WebsPlus_WebId", TVF.LockHint.NoLock | TVF.LockHint.UpdLock);
		}

		// Token: 0x0601F773 RID: 128883 RVA: 0x00AEB5E0 File Offset: 0x00AE97E0
		public static AddColumnsToTableUpgradeAction AddNextBSNAllocated()
		{
			Column[] array = new Column[]
			{
				new Column("NextBSNAllocated", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("AllDocs", array);
		}

		// Token: 0x0601F774 RID: 128884 RVA: 0x00AEB610 File Offset: 0x00AE9810
		public static AddColumnsToTableUpgradeAction AddAllDocsRestrictedColumn()
		{
			Column[] array = new Column[]
			{
				new Column("Restricted", SqlDbType.Bit, true)
			};
			return new AddColumnsToTableUpgradeAction("AllDocs", array);
		}

		// Token: 0x0601F775 RID: 128885 RVA: 0x00AEB640 File Offset: 0x00AE9840
		public static AddColumnsToTableUpgradeAction AddAllDocsAccessControlFlagsColumn()
		{
			Column[] array = new Column[]
			{
				new Column("AccessControlFlags", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("AllDocs", array);
		}

		// Token: 0x0601F776 RID: 128886 RVA: 0x00AEB670 File Offset: 0x00AE9870
		public static AddTableValuedTypeUpgradeAction AddDirectWriteToAzureStreamData()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpStreamData2", new Column[]
			{
				new Column("BSN", SqlDbType.BigInt, true),
				new Column("Data", SqlDbType.VarBinary, -1, true),
				new Column("Offset", SqlDbType.BigInt, true),
				new Column("Length", SqlDbType.BigInt, true),
				new Column("RbsId", SqlDbType.VarBinary, 64, true),
				new Column("ABSId", SqlDbType.UniqueIdentifier, true),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F777 RID: 128887 RVA: 0x00AEB70C File Offset: 0x00AE990C
		public static AddColumnsToTableUpgradeAction AddAllSitesFlags2Column()
		{
			Column[] array = new Column[]
			{
				new Column("Flags2", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F778 RID: 128888 RVA: 0x00AEB73C File Offset: 0x00AE993C
		public static AddColumnsToTableUpgradeAction AddEventCacheCols2()
		{
			Column[] array = new Column[]
			{
				new Column("Text0", SqlDbType.NVarChar, 255, true),
				new Column("OriginatorId", SqlDbType.UniqueIdentifier, true)
			};
			return new AddColumnsToTableUpgradeAction("EventCache", array);
		}

		// Token: 0x0601F779 RID: 128889 RVA: 0x00AEB784 File Offset: 0x00AE9984
		public static AddColumnsToTableUpgradeAction AddEventCacheExCols()
		{
			Column[] array = new Column[]
			{
				new Column("Text0", SqlDbType.NVarChar, 255, true)
			};
			return new AddColumnsToTableUpgradeAction("EventCacheEx", array);
		}

		// Token: 0x0601F77A RID: 128890 RVA: 0x00AEB7BC File Offset: 0x00AE99BC
		public static AddColumnsToTableUpgradeAction AddSiteDeletionDeferSiteDeleteEventCol()
		{
			Column[] array = new Column[]
			{
				new Column("DeferSiteDeleteEvent", SqlDbType.Bit, true)
			};
			return new AddColumnsToTableUpgradeAction("SiteDeletion", array);
		}

		// Token: 0x0601F77B RID: 128891 RVA: 0x00AEB7EC File Offset: 0x00AE99EC
		public static AddIndexToTableUpgradeAction AddDocStreamsAddNonDrainedIndex()
		{
			return new AddIndexToTableUpgradeAction("DocStreams", "DocStreams_NotDrainedCI", IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "DocId", "Partition", "BSN" }, null, null, "ABSId IS NULL");
		}

		// Token: 0x0601F77C RID: 128892 RVA: 0x00AEB83C File Offset: 0x00AE9A3C
		public static AddPagedTVFUpgradeAction AddTVF_DocStreams_NotDrainedCIForDrain()
		{
			return new AddPagedTVFUpgradeAction("DocStreams", "DocStreams_NotDrainedCI", "TVF_DocStreams_NotDrainedCIForDrain", TVF.LockHint.ReadPast, new Restriction[]
			{
				new ParameterPagingRestriction("SiteId"),
				new ParameterPagingRestriction("DocId"),
				new ParameterPagingRestriction("Partition"),
				new ParameterPagingRestriction("BSN")
			});
		}

		// Token: 0x0601F77D RID: 128893 RVA: 0x00AEB89C File Offset: 0x00AE9A9C
		public static AddTVFUpgradeAction AddTVF_EventCache_ListGEQIdLTId()
		{
			return new AddTVFUpgradeAction("EventCache", "EventCache_ListId", "TVF_EventCache_ListGEQIdLTId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterGEQRestriction("Id"),
				new ParameterLTRestriction("Id")
			});
		}

		// Token: 0x0601F77E RID: 128894 RVA: 0x00AEB8FC File Offset: 0x00AE9AFC
		public static AddTVFUpgradeAction AddTVF_EventCache_SiteGEQIdLTId()
		{
			return new AddTVFUpgradeAction("EventCache", "EventCache_SiteId", "TVF_EventCache_SiteGEQIdLTId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterGEQRestriction("Id"),
				new ParameterLTRestriction("Id")
			});
		}

		// Token: 0x0601F77F RID: 128895 RVA: 0x00AEB950 File Offset: 0x00AE9B50
		public static AddColumnsToTableUpgradeAction AddAllSitesAadPassThroughPolicyIdColumn()
		{
			Column[] array = new Column[]
			{
				new Column("AadPassThroughPolicyId", SqlDbType.UniqueIdentifier, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F780 RID: 128896 RVA: 0x00AEB984 File Offset: 0x00AE9B84
		public static AddTableUpgradeAction AddDeferredPermUpdatesTable()
		{
			Table table = new Table("DeferredPermUpdates", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ScopeId", SqlDbType.UniqueIdentifier, false),
				new Column("UpdateTime", SqlDbType.DateTime, false),
				new Column("UpdateCount", SqlDbType.SmallInt, false)
			});
			Index index = new Index("DeferredPermUpdates_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SiteId", "ScopeId" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("DeferredPermUpdates_UpdateTime", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "UpdateTime", "SiteId", "ScopeId" });
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_DeferredPermUpdates_CI", new TVF("CI", index, TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ScopeId")
			}));
			table.TVFs.Add("TVF_DeferredPermUpdates_ByUpdateTime", new TVF("ByUpdateTime", index2, TVF.LockHint.ReadPast, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantAllRestriction()
			}));
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F781 RID: 128897 RVA: 0x00AEBAEC File Offset: 0x00AE9CEC
		public static AddColumnsToTableUpgradeAction AddEventUrlUse()
		{
			Column[] array = new Column[]
			{
				new Column("UrlUse", SqlDbType.Int, true, "0")
			};
			return new AddColumnsToTableUpgradeAction("EventReceivers", array);
		}

		// Token: 0x0601F782 RID: 128898 RVA: 0x00AEBB24 File Offset: 0x00AE9D24
		public static AddPagedTVFUpgradeAction AddTVF_StorageMetricsChanges_GT_SiteIdDocId()
		{
			return new AddPagedTVFUpgradeAction("StorageMetricsChanges", "StorageMetricsChanges_DocId", "TVF_StorageMetricsChanges_GT_SiteIdDocId", TVF.LockHint.None, new Restriction[]
			{
				new ParameterPagingRestriction("SiteId"),
				new ParameterPagingRestriction("DocId")
			});
		}

		// Token: 0x0601F783 RID: 128899 RVA: 0x00AEBB68 File Offset: 0x00AE9D68
		public static AddTVFUpgradeAction AddTVF_StorageMetricsChanges_SiteIdGTDocIdNull()
		{
			return new AddTVFUpgradeAction("StorageMetricsChanges", "StorageMetricsChanges_DocId", "TVF_StorageMetricsChanges_SiteIdGTDocIdNull", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterGTRestriction("SiteId"),
				new ConstantRestriction("DocId", string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[] { Guid.Empty.ToString() }))
			});
		}

		// Token: 0x0601F784 RID: 128900 RVA: 0x00AEBBDC File Offset: 0x00AE9DDC
		public static AddColumnsToTableUpgradeAction AddOriginatorIdColumn()
		{
			Column[] array = new Column[]
			{
				new Column("OriginatorId", SqlDbType.UniqueIdentifier, true)
			};
			return new AddColumnsToTableUpgradeAction("AllDocs", array);
		}

		// Token: 0x0601F785 RID: 128901 RVA: 0x00AEBC10 File Offset: 0x00AE9E10
		public static CompositeSchemaUpgradeAction UpdateRecycleBin3TVFs()
		{
			UpdateTVFRestrictionsUpgradeAction updateTVFRestrictionsUpgradeAction = new UpdateTVFRestrictionsUpgradeAction("RecycleBin", "TVF_RecycleBin_SiteWeb", new List<Restriction>
			{
				new ParameterRestriction("SiteId"),
				new ConstantOrConstantRestriction("BinId", "1", new string[] { "2", "3" })
				{
					ShouldUseInIndexSeek = true
				},
				new ParameterRestriction("WebId")
			});
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("RecycleBin", "RecycleBin_SiteBinWebUser", "TVF_RecycleBin_RestorableBinsSite", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantOrConstantRestriction("BinId", "1", new string[] { "2" })
				{
					ShouldUseInIndexSeek = true
				}
			});
			AddTVFUpgradeAction addTVFUpgradeAction2 = new AddTVFUpgradeAction("RecycleBin", "RecycleBin_SiteBinWebUser", "TVF_RecycleBin_RestorableBinsSiteWeb", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantOrConstantRestriction("BinId", "1", new string[] { "2" })
				{
					ShouldUseInIndexSeek = true
				},
				new ParameterRestriction("WebId")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { updateTVFRestrictionsUpgradeAction, addTVFUpgradeAction, addTVFUpgradeAction2 });
		}

		// Token: 0x0601F786 RID: 128902 RVA: 0x00AEBD80 File Offset: 0x00AE9F80
		public static AddTableValuedTypeUpgradeAction AddSizeForQuotaTVP(bool updateIfExisting = false)
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpSizeForQuota", new Column[]
			{
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("Size", SqlDbType.BigInt, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, true),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter)
			{
				UpdateIfExisting = updateIfExisting
			};
		}

		// Token: 0x0601F787 RID: 128903 RVA: 0x00AEBE04 File Offset: 0x00AEA004
		public static CompositeSchemaUpgradeAction AddNewStorageMetricsColumns()
		{
			Column[] array = new Column[]
			{
				new Column("DocSize", SqlDbType.BigInt, true),
				new Column("DocCount", SqlDbType.BigInt, true)
			};
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddColumnsToTableUpgradeAction("StorageMetrics", array),
				new AddColumnsToTableUpgradeAction("StorageMetricsChanges", array),
				new AddColumnsToTableUpgradeAction("SiteQuota", array)
			});
		}

		// Token: 0x0601F788 RID: 128904 RVA: 0x00AEBE70 File Offset: 0x00AEA070
		public static CompositeSchemaUpgradeAction AddImmedSubsListWnsChannelIndex()
		{
			AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("ImmedSubscriptions", "ImmedSubscriptions_SiteIdListIdWnsChannel", IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "SiteId", "ListId", "DeliveryChannel" }, null, null, "DeliveryChannel = 3");
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("ImmedSubscriptions", "ImmedSubscriptions_SiteIdListIdWnsChannel", "TVF_ImmedSubscriptions_SiteIdListIdWnsChannel", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ConstantRestriction("DeliveryChannel", "3")
			});
			Column[] array = new Column[]
			{
				new Column("LastWnsMessageSentTime", SqlDbType.DateTime, true)
			};
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("AllListsAux", array);
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addIndexToTableUpgradeAction, addTVFUpgradeAction, addColumnsToTableUpgradeAction });
		}

		// Token: 0x0601F789 RID: 128905 RVA: 0x00AEBF50 File Offset: 0x00AEA150
		public static UpdateTVFLockHintsUpgradeAction BulkOperationDetectionSchema()
		{
			return new UpdateTVFLockHintsUpgradeAction("EventCacheEx", "TVF_EventCacheEx_EId", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F78A RID: 128906 RVA: 0x00AEBF64 File Offset: 0x00AEA164
		public static CompositeSchemaUpgradeAction AddGroupsPagingTVFs()
		{
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddPagedTVFUpgradeAction("Groups", "Groups_PK", "TVF_Groups_PKPaged_ForSite", new Restriction[]
				{
					new ParameterRestriction("SiteId"),
					new ParameterPagingRestriction("ID")
				}),
				new AddPagedTVFUpgradeAction("GroupMembership", "GroupMembership_GroupId", "TVF_GroupMembership_GroupIdPaged_ForSite", new Restriction[]
				{
					new ParameterRestriction("SiteId"),
					new ParameterPagingRestriction("GroupId"),
					new ParameterPagingRestriction("MemberId")
				})
			});
		}

		// Token: 0x0601F78B RID: 128907 RVA: 0x00AEC000 File Offset: 0x00AEA200
		public static CompositeSchemaUpgradeAction AddListDataCorruptionCheckerLockHints()
		{
			UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction = new UpdateTVFLockHintsUpgradeAction("AllLists", "TVF_AllLists_SiteId", TVF.LockHint.NoLock);
			UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction2 = new UpdateTVFLockHintsUpgradeAction("RecycleBin", "TVF_RecycleBin_EffDelId", TVF.LockHint.NoLock);
			UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction3 = new UpdateTVFLockHintsUpgradeAction("AllUserData", "TVF_AllUserData_Site", TVF.LockHint.NoLock);
			UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction4 = new UpdateTVFLockHintsUpgradeAction("AllUserData", "TVF_AllUserData_ListDelVerItemCal", TVF.LockHint.NoLock);
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("AllDocs", "AllDocs_ParentId", "TVF_AllDocs_Recycled_Site", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantGTRestriction("DeleteTransactionId", "0x")
			});
			AddTVFUpgradeAction addTVFUpgradeAction2 = new AddTVFUpgradeAction("AllUserData", "AllUserData_ParentId", "TVF_AllUserData_Recycled_Site", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("tp_SiteId"),
				new ConstantGTRestriction("tp_DeleteTransactionId", "0x")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { updateTVFLockHintsUpgradeAction, updateTVFLockHintsUpgradeAction2, updateTVFLockHintsUpgradeAction3, updateTVFLockHintsUpgradeAction4, addTVFUpgradeAction, addTVFUpgradeAction2 });
		}

		// Token: 0x0601F78C RID: 128908 RVA: 0x00AEC108 File Offset: 0x00AEA308
		public static AddColumnsToTableUpgradeAction AddFeaturesToActivateAsyncColumn()
		{
			Column[] array = new Column[]
			{
				new Column("FeaturesToActivateAsync", SqlDbType.NVarChar, -1, true)
			};
			return new AddColumnsToTableUpgradeAction("SiteMasters", array);
		}

		// Token: 0x0601F78D RID: 128909 RVA: 0x00AEC13C File Offset: 0x00AEA33C
		public static AddColumnsToTableUpgradeAction AddSiteRefreshTimestampColumnToAllSites()
		{
			Column[] array = new Column[]
			{
				new Column("RefreshActionTime", SqlDbType.DateTime, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F78E RID: 128910 RVA: 0x00AEC16C File Offset: 0x00AEA36C
		public static AddColumnsToTableUpgradeAction AddUserModifiedColumnToAllListsAux()
		{
			Column[] array = new Column[]
			{
				new Column("UserModified", SqlDbType.DateTime, true)
			};
			return new AddColumnsToTableUpgradeAction("AllListsAux", array);
		}

		// Token: 0x0601F78F RID: 128911 RVA: 0x00AEC19C File Offset: 0x00AEA39C
		public static AddTableUpgradeAction AddFeatureLockTable()
		{
			Table table = SPSqlSchemaUpgradeActions.CreateFeatureLockTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F790 RID: 128912 RVA: 0x00AEC1B8 File Offset: 0x00AEA3B8
		private static Table CreateFeatureLockTable()
		{
			string text = "FeatureLock";
			Column[] array = new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("FeatureId", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("LockedBy", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("LockedTime", SqlDbType.DateTime, false)
			};
			Table table = new Table(text, PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, array);
			string[] array2 = new string[] { "SiteId" };
			Index index = new Index("FeatureLock_PK", table, IndexType.ClusteredPrimaryKey, array2);
			table.Indicies.Add(index.Name, index);
			table.TVFs.Add("TVF_FeatureLock_PK", new TVF("PK", index, TVF.LockHint.None, ForceSeekOptions.IndexHint, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			}));
			return table;
		}

		// Token: 0x0601F791 RID: 128913 RVA: 0x00AEC2A4 File Offset: 0x00AEA4A4
		public static AddTableUpgradeAction AddFeatureActivationQueueTable()
		{
			Table table = SPSqlSchemaUpgradeActions.CreateFeatureActivationQueueTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F792 RID: 128914 RVA: 0x00AEC2C0 File Offset: 0x00AEA4C0
		private static Table CreateFeatureActivationQueueTable()
		{
			string text = "FeatureActivationQueue";
			Column[] array = new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'"),
				new Column("FeatureId", SqlDbType.UniqueIdentifier, false, "'00000000-0000-0000-0000-000000000000'")
			};
			Table table = new Table(text, PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, array);
			string[] array2 = new string[] { "SiteId" };
			Index index = new Index("FeatureActivationQueue_PK", table, IndexType.ClusteredNonUnique, array2);
			table.Indicies.Add(index.Name, index);
			table.TVFs.Add("TVF_FeatureActivationQueue_PK", new TVF("PK", index, TVF.LockHint.None, ForceSeekOptions.IndexHint, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			}));
			return table;
		}

		// Token: 0x0601F793 RID: 128915 RVA: 0x00AEC384 File Offset: 0x00AEA584
		public static AddTableUpgradeAction AddSubscriptionSettingsCacheTable()
		{
			Table table = SPSqlSchemaUpgradeActions.CreateSubscriptionSettingsCacheTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F794 RID: 128916 RVA: 0x00AEC3A0 File Offset: 0x00AEA5A0
		private static Table CreateSubscriptionSettingsCacheTable()
		{
			Table table = new Table("SubscriptionSettingsCache", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SubscriptionId", SqlDbType.VarBinary, 16, false),
				new Column("Flags", SqlDbType.BigInt, false),
				new Column("RefreshTime", SqlDbType.DateTime, false)
			});
			Index index = new Index("SubscriptionSettingsCache_CI", table, IndexType.ClusteredUnique, new string[] { "SubscriptionId" });
			table.Indicies.Add(index.Name, index);
			table.TVFs.Add("TVF_SubscriptionSettingsCache_SubId", new TVF("SubId", index, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SubscriptionId")
			}));
			return table;
		}

		// Token: 0x0601F795 RID: 128917 RVA: 0x00AEC45C File Offset: 0x00AEA65C
		public static AddColumnsToTableUpgradeAction AddLastWnsMessageSentTimeColumn()
		{
			Column[] array = new Column[]
			{
				new Column("LastWnsMessageSentTime", SqlDbType.DateTime, true)
			};
			return new AddColumnsToTableUpgradeAction("ImmedSubscriptions", array);
		}

		// Token: 0x0601F796 RID: 128918 RVA: 0x00AEC48C File Offset: 0x00AEA68C
		public static AddColumnsToTableUpgradeAction AddComplianceTagColumns()
		{
			Column[] array = new Column[]
			{
				new Column("ComplianceFlags", SqlDbType.Int, true),
				new Column("ComplianceTag", SqlDbType.NVarChar, 500, true),
				new Column("ComplianceTagWrittenTime", SqlDbType.DateTime, true),
				new Column("ComplianceTagUserId", SqlDbType.Int, true)
			};
			return new AddColumnsToTableUpgradeAction("AllDocs", array);
		}

		// Token: 0x0601F797 RID: 128919 RVA: 0x00AEC4F0 File Offset: 0x00AEA6F0
		public static AddIndexToTableUpgradeAction AddComplianceTagIndexes()
		{
			return new AddIndexToTableUpgradeAction("AllDocs", "Docs_SiteIdComplianceTag", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "SiteId", "ComplianceTag" }, null, null, "ComplianceTag IS NOT NULL");
		}

		// Token: 0x0601F798 RID: 128920 RVA: 0x00AEC530 File Offset: 0x00AEA730
		public static AddTVFUpgradeAction AddComplianceTagForRemoveTVF()
		{
			return new AddTVFUpgradeAction("AllDocs", "Docs_SiteIdComplianceTag", "TVF_Docs_SiteIdComplianceTag", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantIsNotNullRestriction("ComplianceTag"),
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ComplianceTag")
			});
		}

		// Token: 0x0601F799 RID: 128921 RVA: 0x00AEC584 File Offset: 0x00AEA784
		public static AddTableUpgradeAction AddSiteComplianceTagTable()
		{
			Table table = SPSqlSchemaUpgradeActions.CreateSiteComplianceTagTable();
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F79A RID: 128922 RVA: 0x00AEC5A0 File Offset: 0x00AEA7A0
		private static Table CreateSiteComplianceTagTable()
		{
			Table table = new Table("SiteComplianceTag", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ComplianceTag", SqlDbType.NVarChar, 500, false),
				new Column("IsComplianceTagDeleted", SqlDbType.Bit, false),
				new Column("IsComplianceTagBlockDeletion", SqlDbType.Bit, false)
			});
			Index index = new Index("SiteComplianceTag_CI", table, IndexType.ClusteredUnique, new string[] { "SiteId", "ComplianceTag" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("SiteComplianceTag_NCI", table, IndexType.NonClusteredNonUnique, new string[] { "IsComplianceTagDeleted", "SiteId", "IsComplianceTagBlockDeletion" });
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_SiteComplianceTag_CI", new TVF("CI", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ComplianceTag")
			}));
			table.TVFs.Add("TVF_SiteComplianceTag_Deleted", new TVF("Deleted", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantRestriction("IsComplianceTagDeleted", "CONVERT(bit, 1)")
			}));
			table.TVFs.Add("TVF_SiteComplianceTag_SiteId_BlockDeletion", new TVF("SiteId_BlockDeletion", index2, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantRestriction("IsComplianceTagDeleted", "CONVERT(bit, 0)"),
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("IsComplianceTagBlockDeletion", "CONVERT(bit, 1)")
			}));
			return table;
		}

		// Token: 0x0601F79B RID: 128923 RVA: 0x00AEC768 File Offset: 0x00AEA968
		public static CompositeSchemaUpgradeAction AddLockHintsForWns()
		{
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new UpdateTVFLockHintsUpgradeAction("RoleAssignment", "TVF_RoleAssignment_NCI", TVF.LockHint.NoLock),
				new UpdateTVFLockHintsUpgradeAction("RoleAssignment", "TVF_RoleAssignment_RoleId", TVF.LockHint.NoLock),
				new UpdateTVFLockHintsUpgradeAction("ImmedSubscriptions", "TVF_ImmedSubscriptions_SiteId", TVF.LockHint.NoLock),
				new UpdateTVFLockHintsUpgradeAction("Perms", "TVF_Perms_ScopeUrlEqLike", TVF.LockHint.NoLock | TVF.LockHint.XLock),
				new UpdateTVFLockHintsUpgradeAction("ImmedSubscriptions", "TVF_ImmedSubscriptions_SiteIdListIdWnsChannel", TVF.LockHint.NoLock)
			});
		}

		// Token: 0x0601F79C RID: 128924 RVA: 0x00AEC7E4 File Offset: 0x00AEA9E4
		public static CompositeSchemaUpgradeAction AddLockHintsForPermsCleanup()
		{
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new UpdateTVFLockHintsUpgradeAction("RoleAssignment", "TVF_RoleAssignment_SiteId", TVF.LockHint.NoLock),
				new UpdateTVFLockHintsUpgradeAction("RoleAssignment", "TVF_RoleAssignment_SiteId_ScopeId", TVF.LockHint.NoLock | TVF.LockHint.XLock)
			});
		}

		// Token: 0x0601F79D RID: 128925 RVA: 0x00AEC824 File Offset: 0x00AEAA24
		public static UpdateTVFLockHintsUpgradeAction AddLockHintsForPermsCleanup2()
		{
			return new UpdateTVFLockHintsUpgradeAction("Perms", "TVF_Perms_SiteDelTransId", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F79E RID: 128926 RVA: 0x00AEC838 File Offset: 0x00AEAA38
		public static CompositeSchemaUpgradeAction AddABSLoctorIdToTables()
		{
			Column[] array = new Column[]
			{
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true, "''")
			};
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("DocStreams", array);
			Column[] array2 = new Column[]
			{
				new Column("Partition", SqlDbType.TinyInt, true),
				new Column("BSN", SqlDbType.BigInt, true),
				new Column("Type", SqlDbType.TinyInt, true),
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true)
			};
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction2 = new AddColumnsToTableUpgradeAction("DeletedABSBlob", array2);
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addColumnsToTableUpgradeAction, addColumnsToTableUpgradeAction2 });
		}

		// Token: 0x0601F79F RID: 128927 RVA: 0x00AEC8EC File Offset: 0x00AEAAEC
		public static CompositeSchemaUpgradeAction AddABSLocatorIdToTVFandIndex()
		{
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				SPSqlSchemaUpgradeActions.AddAbsLocatorToDocStreamsUpgradeAction(),
				SPSqlSchemaUpgradeActions.AddAbsLocatorToDeletedAbsUpgradeAction()
			});
		}

		// Token: 0x0601F7A0 RID: 128928 RVA: 0x00AEC918 File Offset: 0x00AEAB18
		public static CompositeSchemaUpgradeAction AddAbsLocatorToDocStreamsUpgradeAction()
		{
			AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("DocStreams", "DocStreams_ABSLocatorIdABSId", IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "ABSLocatorId", "ABSId" }, null, null, "ABSLocatorId is not null");
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("DocStreams", "DocStreams_ABSLocatorIdAbsId", "TVF_DocStreams_ABSLocatorId_ABSId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantIsNotNullRestriction("ABSLocatorId"),
				new ConstantIsNotNullRestriction("ABSId"),
				new ParameterRestriction("ABSLocatorId"),
				new ParameterRestriction("ABSId")
			});
			AddTableValuedTypeUpgradeAction addTableValuedTypeUpgradeAction = new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpABSStreamDataWithLocator", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, false),
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true)
			}));
			AddTableValuedTypeUpgradeAction addTableValuedTypeUpgradeAction2 = new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpDeletedDocStreamsInfo", new Column[]
			{
				new Column("Size", SqlDbType.Int, true),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("Type", SqlDbType.Int, false),
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true)
			}));
			AddTVFUpgradeAction addTVFUpgradeAction2 = new AddTVFUpgradeAction("DocStreams", "DocStreams_ABSLocatorIdAbsId", "TVF_DocStreams_ReadPast_LocatorIdPaging", TVF.LockHint.ReadPast, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantIsNotNullRestriction("ABSLocatorId"),
				new ConstantIsNotNullRestriction("ABSId"),
				new ParameterGEQRestriction("ABSLocatorId"),
				new ParameterGTRestriction("ABSId")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addIndexToTableUpgradeAction, addTVFUpgradeAction, addTableValuedTypeUpgradeAction, addTableValuedTypeUpgradeAction2, addTVFUpgradeAction2 });
		}

		// Token: 0x0601F7A1 RID: 128929 RVA: 0x00AECB88 File Offset: 0x00AEAD88
		public static CompositeSchemaUpgradeAction AddAbsLocatorToDeletedAbsUpgradeAction()
		{
			AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("DeletedABSBlob", "DeletedABSBlob_ABSLocatorIdABSId", IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "ABSLocatorId", "ABSId" }, null, null, "ABSLocatorId is not null");
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("DeletedABSBlob", "DeletedABSBlob_ABSLocatorIdAbsId", "TVF_DeletedABSBlob_ABSLocatorId_ABSId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantIsNotNullRestriction("ABSLocatorId"),
				new ConstantIsNotNullRestriction("ABSId"),
				new ParameterRestriction("ABSLocatorId"),
				new ParameterRestriction("ABSId")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addIndexToTableUpgradeAction, addTVFUpgradeAction });
		}

		// Token: 0x0601F7A2 RID: 128930 RVA: 0x00AECC34 File Offset: 0x00AEAE34
		public static AddTVFUpgradeAction AddTVFScheduledWorkItemsOnId()
		{
			return new AddTVFUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnId", "TVF_ScheduledWorkItems_OnId", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("Id")
			});
		}

		// Token: 0x0601F7A3 RID: 128931 RVA: 0x00AECC7C File Offset: 0x00AEAE7C
		public static AddColumnsToTableUpgradeAction AddAllSitesAllowDenyListColumn()
		{
			Column[] array = new Column[]
			{
				new Column("AllowDenyList", SqlDbType.NVarChar, -1, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F7A4 RID: 128932 RVA: 0x00AECCB0 File Offset: 0x00AEAEB0
		public static AddColumnsToTableUpgradeAction AddAllSitesGroupIdAndClassificationColumns()
		{
			Column[] array = new Column[]
			{
				new Column("GroupId", SqlDbType.UniqueIdentifier, true),
				new Column("SiteClassification", SqlDbType.NVarChar, 256, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F7A5 RID: 128933 RVA: 0x00AECCF8 File Offset: 0x00AEAEF8
		public static CompositeSchemaUpgradeAction AddLockHintsForProcessStorageMetricsChangesV4()
		{
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new UpdateTVFLockHintsUpgradeAction("StorageMetricsChanges", "TVF_StorageMetricsChanges_GT_SiteIdDocId", TVF.LockHint.ReadPast),
				new UpdateTVFLockHintsUpgradeAction("StorageMetricsChanges", "TVF_StorageMetricsChanges_DocId", TVF.LockHint.UpdHoldLock | TVF.LockHint.ReadPastXLock)
			});
		}

		// Token: 0x0601F7A6 RID: 128934 RVA: 0x00AECD40 File Offset: 0x00AEAF40
		public static CompositeSchemaUpgradeAction AddLastPropertiesChangeColumnAndIndexToAllSites()
		{
			Column[] array = new Column[]
			{
				new Column("LastPropertiesChange", SqlDbType.DateTime, true)
			};
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("AllSites", array);
			string text = "AllSites";
			string text2 = "AllSites_LastPropertiesChange";
			IndexType indexType = IndexType.NonClusteredNonUnique;
			FillFactor fillFactor = FillFactor.Full;
			string[] array2 = new string[] { "LastPropertiesChange", "Id" };
			bool[] array3 = new bool[2];
			AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction(text, text2, indexType, fillFactor, array2, array3, new string[] { "SubscriptionId", "RootWebId" }, "LastPropertiesChange IS NOT NULL AND SubscriptionId IS NOT NULL AND RootWebId IS NOT NULL AND Deleted = 0");
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("AllSites", "AllSites_LastPropertiesChange", "TVF_AllSites_LastPropertiesChange", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantIsNotNullRestriction("LastPropertiesChange"),
				new ConstantIsNotNullRestriction("SubscriptionId"),
				new ConstantIsNotNullRestriction("RootWebId"),
				new ConstantRestriction("Deleted", "CONVERT(bit, 0)"),
				new ParameterGTRestriction("LastPropertiesChange")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addColumnsToTableUpgradeAction, addIndexToTableUpgradeAction, addTVFUpgradeAction });
		}

		// Token: 0x0601F7A7 RID: 128935 RVA: 0x00AECE58 File Offset: 0x00AEB058
		public static AddTableValuedTypeUpgradeAction CreateTvpForPreBlobDrain()
		{
			return new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpABSPreDrainStreamData", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("Size", SqlDbType.Int, false),
				new Column("Type", SqlDbType.TinyInt, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, false),
				new Column("Hash", SqlDbType.VarBinary, 16, true)
			}));
		}

		// Token: 0x0601F7A8 RID: 128936 RVA: 0x00AECF14 File Offset: 0x00AEB114
		public static AddColumnsToTableUpgradeAction AddEventCacheModifiedByIdColumn()
		{
			Column[] array = new Column[]
			{
				new Column("ModifiedById", SqlDbType.Int, true)
			};
			return new AddColumnsToTableUpgradeAction("EventCache", array);
		}

		// Token: 0x0601F7A9 RID: 128937 RVA: 0x00AECF44 File Offset: 0x00AEB144
		public static AddColumnsToTableUpgradeAction AddAbsSiteKeyConfigLocatorToAllSites()
		{
			return new AddColumnsToTableUpgradeAction("AllSites", new Column[]
			{
				new Column("AbsSiteKeyConfigLocator", SqlDbType.VarBinary, 400, true)
			});
		}

		// Token: 0x0601F7AA RID: 128938 RVA: 0x00AECF78 File Offset: 0x00AEB178
		public static AddColumnsToTableUpgradeAction AddListTemplateTypeToNavNodes()
		{
			return new AddColumnsToTableUpgradeAction("NavNodes", new Column[]
			{
				new Column("ListTemplateType", SqlDbType.Int, true)
			});
		}

		// Token: 0x0601F7AB RID: 128939 RVA: 0x00AECFA8 File Offset: 0x00AEB1A8
		public static AddColumnsToTableUpgradeAction AddNavigationIdColumn()
		{
			Column[] array = new Column[]
			{
				new Column("NavigationId", SqlDbType.NVarChar, 2048, true)
			};
			return new AddColumnsToTableUpgradeAction("Activities", array);
		}

		// Token: 0x0601F7AC RID: 128940 RVA: 0x00AECFE0 File Offset: 0x00AEB1E0
		public static CompositeSchemaUpgradeAction AddActivitiesTables()
		{
			Table table = new Table("Activities", PartitionOptions.AlwaysBRAndMWithIdentity, LargeValueTypesOffRowOption.On, "SiteId", new List<Column>
			{
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, true),
				new Column("ListId", SqlDbType.UniqueIdentifier, true),
				new Column("ItemId", SqlDbType.Int, true),
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("UIVersion", SqlDbType.Int, true),
				new Column("Level", SqlDbType.TinyInt, true),
				new Column("UserId", SqlDbType.Int, true),
				new Column("Type", SqlDbType.BigInt, false),
				new Column("ObjectType", SqlDbType.Int, false),
				new Column("Time", SqlDbType.DateTime, false),
				new Column("ItemFullUrl", SqlDbType.NVarChar, 260, true),
				new Column("ActivityProperties", SqlDbType.VarBinary, -1, true),
				new Column("Int0", SqlDbType.Int, true),
				new Column("Text0", SqlDbType.NVarChar, 255, true),
				new Column("ContentText0", SqlDbType.NVarChar, -1, true),
				new Column("ContentBin0", SqlDbType.VarBinary, -1, true),
				new Column("ACL", SqlDbType.VarBinary, -1, true),
				new Column("Time1", SqlDbType.DateTime, true),
				new Column("ClientContentId", SqlDbType.NVarChar, 2048, true),
				new Column("AppId", SqlDbType.Int, true),
				new Column("People", SqlDbType.NVarChar, -1, true),
				new Column("ParentTime", SqlDbType.DateTime, true),
				new Column("ParentId", SqlDbType.BigInt, true),
				new Column("Size", SqlDbType.BigInt, true)
			}.ToArray());
			Index index = new Index("Activities_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SiteId", "DocId", "Time", "Id" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("Activities_SiteDocVersion", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "DocId", "UIVersion", "Time", "Id" });
			table.Indicies.Add(index2.Name, index2);
			Index index3 = new Index("Activities_TimeId", table, IndexType.NonClusteredPrimaryKey, FillFactor.Full, new string[] { "SiteId", "Time", "Id" });
			table.Indicies.Add(index3.Name, index3);
			Index index4 = new Index("Activities_ListId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "ListId", "Time", "Id" });
			table.Indicies.Add(index4.Name, index4);
			Restriction restriction = new ParameterRestriction("Id");
			Restriction restriction2 = new ParameterRestriction("SiteId");
			Restriction restriction3 = new ParameterRestriction("ListId");
			new ParameterRestriction("ItemId");
			Restriction restriction4 = new ParameterRestriction("DocId");
			Restriction restriction5 = new ParameterRestriction("UIVersion");
			new ParameterRestriction("UserId");
			Restriction restriction6 = new ParameterRestriction("Time");
			table.TVFs.Add("TVF_Activities_SiteDoc", new TVF("SiteDoc", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2, restriction4 }));
			table.TVFs.Add("TVF_Activities_SiteDocTimeId", new TVF("SiteDocTimeId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2, restriction4, restriction6, restriction }));
			table.TVFs.Add("TVF_Activities_SiteDocLEQTime", new TVF("SiteDocLEQTime", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction4,
				new ParameterLEQRestriction("Time")
			}));
			table.TVFs.Add("TVF_Activities_SiteDocLEQTimeLTId", new TVF("SiteDocLEQTimeLTId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction4,
				new ParameterLEQRestriction("Time"),
				new ParameterLTRestriction("Id")
			}));
			table.TVFs.Add("TVF_Activities_SiteDocVersionGTTime", new TVF("SiteDocVersionGTTime", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction4,
				restriction5,
				new ParameterGTRestriction("Time")
			}));
			table.TVFs.Add("TVF_Activities_SiteDocLEQVersionLEQTimeLTId", new TVF("SiteDocLEQVersionLEQTimeLTId", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction4,
				new ParameterLEQRestriction("UIVersion"),
				new ParameterLEQRestriction("Time"),
				new ParameterLTRestriction("Id")
			}));
			table.TVFs.Add("TVF_Activities_SiteListLEQTime", new TVF("SiteListLEQTime", index4, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction3,
				new ParameterLEQRestriction("Time")
			}));
			table.TVFs.Add("TVF_Activities_SiteListLEQTimeLTId", new TVF("SiteListLEQTimeLTId", index4, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction3,
				new ParameterLEQRestriction("Time"),
				new ParameterLTRestriction("Id")
			}));
			table.TVFs.Add("TVF_Activities_SiteLTTime", new TVF("SiteLTTime", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				new ParameterLTRestriction("Time")
			}));
			table.TVFs.Add("TVF_Activities_SiteLEQTime", new TVF("SiteLEQTime", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				new ParameterLEQRestriction("Time")
			}));
			table.TVFs.Add("TVF_Activities_SiteTimeId", new TVF("SiteTimeId", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2, restriction6, restriction }));
			table.TVFs.Add("TVF_Activities_SiteLEQTimeLTId", new TVF("SiteLEQTimeLTId", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				new ParameterLEQRestriction("Time"),
				new ParameterLTRestriction("Id")
			}));
			Table table2 = new Table("ActivitiesClientDeliveryId", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new List<Column>
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("ClientDeliveryId", SqlDbType.UniqueIdentifier, false)
			}.ToArray());
			Index index5 = new Index("ActivitiesClientDeliveryId_CI", table2, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "SiteId", "DocId", "ClientDeliveryId" });
			table2.Indicies.Add(index5.Name, index5);
			new ParameterRestriction("ClientDeliveryId");
			table2.TVFs.Add("TVF_ActivitiesClientDeliveryId_SiteDoc", new TVF("SiteDoc", index5, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2, restriction4 }));
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpArrayOfDocVersions", new Column[]
			{
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("UIVersion", SqlDbType.Int, true)
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableUpgradeAction(table),
				new AddTableUpgradeAction(table2),
				new AddTableValuedTypeUpgradeAction(tableValuedParameter)
			});
		}

		// Token: 0x0601F7AD RID: 128941 RVA: 0x00AED824 File Offset: 0x00AEBA24
		public static AddTableValuedTypeUpgradeAction CreateWebArrayTvpForAllWebs()
		{
			return new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpArrayOfWebs", new Column[]
			{
				new Column("WebId", SqlDbType.UniqueIdentifier, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false)
			}));
		}

		// Token: 0x0601F7AE RID: 128942 RVA: 0x00AED868 File Offset: 0x00AEBA68
		public static CompositeSchemaUpgradeAction AddSidMappingTable()
		{
			Table table = SPSqlSchemaUpgradeActions.CreateSidMappingTable();
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpArrayOfSidMappings", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SourceLogin", SqlDbType.NVarChar, 255, false),
				new Column("TargetLogin", SqlDbType.NVarChar, 255, false)
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableUpgradeAction(table),
				new AddTableValuedTypeUpgradeAction(tableValuedParameter)
			});
		}

		// Token: 0x0601F7AF RID: 128943 RVA: 0x00AED8E8 File Offset: 0x00AEBAE8
		public static CompositeSchemaUpgradeAction AddUniquePayloadIdColumnAndIndexToScheduledWorkItems()
		{
			Column[] array = new Column[]
			{
				new Column("UniquePayloadId", SqlDbType.NVarChar, 400, true)
			};
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("ScheduledWorkItems", array);
			string text = "ScheduledWorkItems";
			string text2 = "ScheduledWorkItems_UniquePayloadId";
			IndexType indexType = IndexType.NonClusteredUnique;
			FillFactor fillFactor = FillFactor.Default;
			string[] array2 = new string[] { "SiteId", "ProcessMachineId", "UniquePayloadId" };
			bool[] array3 = new bool[3];
			AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction(text, text2, indexType, fillFactor, array2, array3, new string[] { "Id", "UserId", "Type" }, "(UniquePayloadId IS NOT NULL) AND (ProcessMachineId IS NOT NULL)");
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addColumnsToTableUpgradeAction, addIndexToTableUpgradeAction });
		}

		// Token: 0x0601F7B0 RID: 128944 RVA: 0x00AED9A4 File Offset: 0x00AEBBA4
		private static Table CreateSidMappingTable()
		{
			Table table = new Table("SidMapping", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SourceLogin", SqlDbType.NVarChar, 255, false),
				new Column("TargetLogin", SqlDbType.NVarChar, 255, false),
				new Column("Created", SqlDbType.DateTime, false),
				new Column("Modified", SqlDbType.DateTime, false)
			});
			Index index = new Index("SidMapping_CI", table, IndexType.ClusteredUnique, new string[] { "SiteId", "SourceLogin" });
			table.Indicies.Add(index.Name, index);
			Restriction restriction = new ParameterRestriction("SiteId");
			Restriction restriction2 = new ParameterRestriction("SourceLogin");
			table.TVFs.Add("TVF_SidMapping_SiteSource", new TVF("SiteSource", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2 }));
			return table;
		}

		// Token: 0x0601F7B1 RID: 128945 RVA: 0x00AEDAB0 File Offset: 0x00AEBCB0
		public static AddColumnsToTableUpgradeAction AddWebDesignPackageId()
		{
			Column[] array = new Column[]
			{
				new Column("DesignPackageId", SqlDbType.UniqueIdentifier, true)
			};
			return new AddColumnsToTableUpgradeAction("AllWebs", array);
		}

		// Token: 0x0601F7B2 RID: 128946 RVA: 0x00AEDAE4 File Offset: 0x00AEBCE4
		public static AddColumnsToTableUpgradeAction AddRedirectUrlColumnToAllSites()
		{
			Column[] array = new Column[]
			{
				new Column("RedirectUrl", SqlDbType.NVarChar, 400, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F7B3 RID: 128947 RVA: 0x00AEDB1C File Offset: 0x00AEBD1C
		public static AddColumnsToTableUpgradeAction AddComplianceAttributeColumnToAllSites()
		{
			Column[] array = new Column[]
			{
				new Column("ComplianceAttribute", SqlDbType.NVarChar, 255, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F7B4 RID: 128948 RVA: 0x00AEDB54 File Offset: 0x00AEBD54
		public static AddPagedTVFUpgradeAction AddTVFPermsUniquePermissionsPaged()
		{
			return new AddPagedTVFUpgradeAction("Perms", "Perms_PK", "TVF_Perms_ScopeUrlPaged", TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ConstantRestriction("DelTransId", "0x"),
				new ParameterPagingRestriction("ScopeUrl")
			});
		}

		// Token: 0x0601F7B5 RID: 128949 RVA: 0x00AEDBAC File Offset: 0x00AEBDAC
		public static AddTableValuedTypeUpgradeAction AddDirectWriteAbsWithLocator()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpStreamData_WithAbsLocator", new Column[]
			{
				new Column("BSN", SqlDbType.BigInt, true),
				new Column("Data", SqlDbType.VarBinary, -1, true),
				new Column("Offset", SqlDbType.BigInt, true),
				new Column("Length", SqlDbType.BigInt, true),
				new Column("RbsId", SqlDbType.VarBinary, 64, true),
				new Column("ABSId", SqlDbType.UniqueIdentifier, true),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, true),
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F7B6 RID: 128950 RVA: 0x00AEDC5C File Offset: 0x00AEBE5C
		public static AddColumnsToTableUpgradeAction AddTenantKeyIdColumnToAllSites()
		{
			Column[] array = new Column[]
			{
				new Column("TenantKeyId", SqlDbType.UniqueIdentifier, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F7B7 RID: 128951 RVA: 0x00AEDC90 File Offset: 0x00AEBE90
		public static CompositeSchemaUpgradeAction AddActivitiesPeopleTable()
		{
			Table table = new Table("ActivitiesPeople", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new List<Column>
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ActivityTime", SqlDbType.DateTime, false),
				new Column("ActivityId", SqlDbType.BigInt, false),
				new Column("PeopleType", SqlDbType.Int, false),
				new Column("IdType", SqlDbType.Int, false),
				new Column("UserId", SqlDbType.Int, false),
				new Column("IdText", SqlDbType.NVarChar, 2048, true)
			}.ToArray());
			Index index = new Index("ActivitiesPeople_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SiteId", "ActivityTime", "ActivityId", "PeopleType", "IdType", "UserId" });
			table.Indicies.Add(index.Name, index);
			Restriction restriction = new ParameterRestriction("ActivityId");
			Restriction restriction2 = new ParameterRestriction("SiteId");
			Restriction restriction3 = new ParameterRestriction("ActivityTime");
			table.TVFs.Add("TVF_ActivitiesPeople_SiteTimeId", new TVF("SiteTimeId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2, restriction3, restriction }));
			table.TVFs.Add("TVF_ActivitiesPeople_SiteLEQTimeLTId", new TVF("SiteLEQTimeLTId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				new ParameterLEQRestriction("ActivityTime"),
				new ParameterLTRestriction("ActivityId")
			}));
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpArrayOfActivitiesPeople", new Column[]
			{
				new Column("PeopleType", SqlDbType.Int, false),
				new Column("IdType", SqlDbType.Int, false),
				new Column("UserId", SqlDbType.Int, false),
				new Column("IdText", SqlDbType.NVarChar, 2048, true)
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableUpgradeAction(table),
				new AddTableValuedTypeUpgradeAction(tableValuedParameter)
			});
		}

		// Token: 0x0601F7B8 RID: 128952 RVA: 0x00AEDEC8 File Offset: 0x00AEC0C8
		public static AddTableValuedTypeUpgradeAction AddTVPForSiteKeyUpdate()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpStreamDataForSiteKeyUpdate", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, true),
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("Partition", SqlDbType.TinyInt, true),
				new Column("BSN", SqlDbType.BigInt, true),
				new Column("ABSId", SqlDbType.UniqueIdentifier, true),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, true),
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true),
				new Column("PreviousABSInfo", SqlDbType.VarBinary, 1000, true),
				new Column("PreviousABSLocatorId", SqlDbType.VarChar, 64, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F7B9 RID: 128953 RVA: 0x00AEDF8C File Offset: 0x00AEC18C
		public static AddTableUpgradeAction AddBSNAllocatorsTable()
		{
			Table table = new Table("BSNAllocators", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new List<Column>
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("PartitionId", SqlDbType.TinyInt, false),
				new Column("BSNAllocator", SqlDbType.BigInt, true)
			}.ToArray());
			Index index = new Index("BSNAllocators_CI", table, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "SiteId", "DocId", "PartitionId" });
			table.Indicies.Add(index.Name, index);
			Restriction restriction = new ParameterRestriction("SiteId");
			Restriction restriction2 = new ParameterRestriction("DocId");
			Restriction restriction3 = new ParameterRestriction("PartitionId");
			table.TVFs.Add("TVF_BSNAllocators_SiteIdDocId", new TVF("SiteIdDocId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2 }));
			table.TVFs.Add("TVF_BSNAllocators_CI", new TVF("CI", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2, restriction3 }));
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F7BA RID: 128954 RVA: 0x00AEE0DC File Offset: 0x00AEC2DC
		public static CompositeSchemaUpgradeAction QueryActivities()
		{
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("Activities", "Activities_TimeId", "TVF_Activities_SiteGEQTimeLEQTimeGEQIdLEQId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterGEQRestriction("Time"),
				new ParameterLEQRestriction("Time"),
				new ParameterGEQRestriction("Id"),
				new ParameterLEQRestriction("Id")
			});
			AddTVFUpgradeAction addTVFUpgradeAction2 = new AddTVFUpgradeAction("Activities", "Activities_ListId", "TVF_Activities_SiteListGEQTimeLEQTimeGEQIdLEQId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterGEQRestriction("Time"),
				new ParameterLEQRestriction("Time"),
				new ParameterGEQRestriction("Id"),
				new ParameterLEQRestriction("Id")
			});
			AddTVFUpgradeAction addTVFUpgradeAction3 = new AddTVFUpgradeAction("Activities", "Activities_CI", "TVF_Activities_SiteDocGEQTimeLEQTimeGEQIdLEQId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterGEQRestriction("Time"),
				new ParameterLEQRestriction("Time"),
				new ParameterGEQRestriction("Id"),
				new ParameterLEQRestriction("Id")
			});
			AddTVFUpgradeAction addTVFUpgradeAction4 = new AddTVFUpgradeAction("Activities", "Activities_SiteDocVersion", "TVF_Activities_SiteDocLEQVersionGEQTimeLEQTimeGEQIdLEQId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterLEQRestriction("UIVersion"),
				new ParameterGEQRestriction("Time"),
				new ParameterLEQRestriction("Time"),
				new ParameterGEQRestriction("Id"),
				new ParameterLEQRestriction("Id")
			});
			AddTVFUpgradeAction addTVFUpgradeAction5 = new AddTVFUpgradeAction("Activities", "Activities_TimeId", "TVF_Activities_SiteGEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterGEQRestriction("Time")
			});
			AddTVFUpgradeAction addTVFUpgradeAction6 = new AddTVFUpgradeAction("Activities", "Activities_ListId", "TVF_Activities_SiteListGEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterGEQRestriction("Time")
			});
			AddTVFUpgradeAction addTVFUpgradeAction7 = new AddTVFUpgradeAction("Activities", "Activities_TimeId", "TVF_Activities_SiteGEQTimeLEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterGEQRestriction("Time"),
				new ParameterLEQRestriction("Time")
			});
			AddTVFUpgradeAction addTVFUpgradeAction8 = new AddTVFUpgradeAction("Activities", "Activities_ListId", "TVF_Activities_SiteListGEQTimeLEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ListId"),
				new ParameterGEQRestriction("Time"),
				new ParameterLEQRestriction("Time")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addTVFUpgradeAction, addTVFUpgradeAction2, addTVFUpgradeAction3, addTVFUpgradeAction4, addTVFUpgradeAction5, addTVFUpgradeAction6, addTVFUpgradeAction7, addTVFUpgradeAction8 });
		}

		// Token: 0x0601F7BB RID: 128955 RVA: 0x00AEE428 File Offset: 0x00AEC628
		public static ISchemaUpgradeAction WidenActivitiesText0Column()
		{
			return new UpdateColumnSizeUpgradeAction("Activities", "Text0", 400);
		}

		// Token: 0x0601F7BC RID: 128956 RVA: 0x00AEE440 File Offset: 0x00AEC640
		public static AddColumnsToTableUpgradeAction AddUrlColumnToActivities()
		{
			return new AddColumnsToTableUpgradeAction("Activities", new Column[]
			{
				new Column("Url0", SqlDbType.NVarChar, 400, true)
			});
		}

		// Token: 0x0601F7BD RID: 128957 RVA: 0x00AEE474 File Offset: 0x00AEC674
		public static CompositeSchemaUpgradeAction AddSiteSessionsTable()
		{
			Table table = new Table("SiteSessions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new List<Column>
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SessionId", SqlDbType.NVarChar, 100, false),
				new Column("SessionDataId", SqlDbType.UniqueIdentifier, false),
				new Column("Created", SqlDbType.DateTime, true),
				new Column("RecentActiveTime", SqlDbType.DateTime, true),
				new Column("Expiration", SqlDbType.DateTime, false)
			}.ToArray());
			Index index = new Index("SiteSessions_SessionId", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SiteId", "SessionId" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("SiteSessions_Expiration", table, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "Expiration" });
			table.Indicies.Add(index2.Name, index2);
			Restriction restriction = new ParameterRestriction("SiteId");
			Restriction restriction2 = new ParameterRestriction("SessionId");
			table.TVFs.Add("TVF_SiteSessions_SessionId", new TVF("SessionId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2 }));
			table.TVFs.Add("TVF_SiteSessions_ExpirationLT", new TVF("ExpirationLT", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterLTRestriction("Expiration")
			}));
			Table table2 = new Table("SiteSessionsData", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new List<Column>
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("SessionDataId", SqlDbType.UniqueIdentifier, false),
				new Column("Category", SqlDbType.TinyInt, false),
				new Column("Name", SqlDbType.UniqueIdentifier, false),
				new Column("IntValue", SqlDbType.Int, true),
				new Column("Expiration", SqlDbType.DateTime, true)
			}.ToArray());
			Index index3 = new Index("SiteSessionsData_CI", table2, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SiteId", "SessionDataId", "Category", "Name" });
			table2.Indicies.Add(index3.Name, index3);
			Index index4 = new Index("SiteSessionsData_CategoryName", table2, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "SiteId", "Category", "Name" });
			table2.Indicies.Add(index4.Name, index4);
			Restriction restriction3 = new ParameterRestriction("Category");
			Restriction restriction4 = new ParameterRestriction("SessionDataId");
			Restriction restriction5 = new ParameterRestriction("Name");
			table2.TVFs.Add("TVF_SiteSessionsData_DataId", new TVF("DataId", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction4 }));
			table2.TVFs.Add("TVF_SiteSessionsData_DataIdCategory", new TVF("DataIdCategory", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction4, restriction3 }));
			table2.TVFs.Add("TVF_SiteSessionsData_CategoryName", new TVF("CategoryName", index4, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction3, restriction5 }));
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpArrayOfSessionItems", new Column[]
			{
				new Column("Category", SqlDbType.TinyInt, false),
				new Column("Name", SqlDbType.UniqueIdentifier, false),
				new Column("IntValue", SqlDbType.Int, true),
				new Column("Expiration", SqlDbType.DateTime, true)
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableUpgradeAction(table),
				new AddTableUpgradeAction(table2),
				new AddTableValuedTypeUpgradeAction(tableValuedParameter)
			});
		}

		// Token: 0x0601F7BE RID: 128958 RVA: 0x00AEE88C File Offset: 0x00AECA8C
		public static AddTableValuedTypeUpgradeAction AddAbsStreamDataWithValidation()
		{
			return new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpABSStreamDataWithValidation", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, false),
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true),
				new Column("Size", SqlDbType.Int, false)
			}));
		}

		// Token: 0x0601F7BF RID: 128959 RVA: 0x00AEE938 File Offset: 0x00AECB38
		public static AddColumnsToTableUpgradeAction AddWebFlags2()
		{
			Column[] array = new Column[]
			{
				new Column("Flags2", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("AllWebs", array);
		}

		// Token: 0x0601F7C0 RID: 128960 RVA: 0x00AEE968 File Offset: 0x00AECB68
		public static AddColumnsToTableUpgradeAction AddSiteDepartmentId()
		{
			Column[] array = new Column[]
			{
				new Column("DepartmentId", SqlDbType.UniqueIdentifier, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F7C1 RID: 128961 RVA: 0x00AEE99C File Offset: 0x00AECB9C
		public static AddColumnsToTableUpgradeAction AddSiteSharingProperties()
		{
			Column[] array = new Column[]
			{
				new Column("SharingProperties", SqlDbType.NVarChar, -1, true)
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F7C2 RID: 128962 RVA: 0x00AEE9D0 File Offset: 0x00AECBD0
		public static AddTableUpgradeAction AddMovedSitesTable()
		{
			Table table = new Table("MovedSites", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new List<Column>
			{
				new Column("OriginalSiteId", SqlDbType.UniqueIdentifier, false),
				new Column("RedirectSiteId", SqlDbType.UniqueIdentifier, false)
			}.ToArray());
			Index index = new Index("PK_MovedSites_OriginalSiteId", table, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "OriginalSiteId" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("IX_MovedSites_RedirectSiteId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "RedirectSiteId" });
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_MovedSites_OriginalSiteId", new TVF("OriginalSiteId", index, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("OriginalSiteId")
			}));
			table.TVFs.Add("TVF_MovedSites_RedirectSiteId", new TVF("RedirectSiteId", index2, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("RedirectSiteId")
			}));
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F7C3 RID: 128963 RVA: 0x00AEEAF8 File Offset: 0x00AECCF8
		public static CompositeSchemaUpgradeAction AddAclCacheTable()
		{
			Table table = new Table("AclCache", PartitionOptions.None, LargeValueTypesOffRowOption.On, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ScopeId", SqlDbType.UniqueIdentifier, false),
				new Column("Version", SqlDbType.Int, false),
				new Column("Acl", SqlDbType.VarBinary, -1, false),
				new Column("TimeLastUsed", SqlDbType.DateTime, false)
			});
			Index index = new Index("AclCache_SiteId", table, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "ScopeId", "Version" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("AclCache_Time", table, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "TimeLastUsed" });
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_AclCache_ScopeIdVersion", new TVF("ScopeIdVersion", index, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ScopeId"),
				new ParameterRestriction("Version")
			}));
			table.TVFs.Add("TVF_AclCache_LTTime", new TVF("LTTime", index2, TVF.LockHint.None, new Restriction[]
			{
				new ParameterLTRestriction("TimeLastUsed")
			}));
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableUpgradeAction(table),
				new AddColumnsToTableUpgradeAction("Perms", new Column[]
				{
					new Column("AclVersion", SqlDbType.Int, true)
				}),
				new AddColumnsToTableUpgradeAction("EventCache", new Column[]
				{
					new Column("AclScopeId", SqlDbType.UniqueIdentifier, true),
					new Column("AclVersion", SqlDbType.Int, true)
				})
			});
		}

		// Token: 0x0601F7C4 RID: 128964 RVA: 0x00AEECE4 File Offset: 0x00AECEE4
		public static CompositeSchemaUpgradeAction AddDeadAbsBlobsTable()
		{
			Table table = new Table("DeadAbsBlobs", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, true),
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true),
				new Column("Size", SqlDbType.Int, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("Type", SqlDbType.TinyInt, false),
				new Column("RowCreatedDateUtc", SqlDbType.DateTime, false),
				new Column("EvalProcessState", SqlDbType.TinyInt, false)
			});
			Index index = new Index("DeadAbsBlobs_CI", table, IndexType.ClusteredUnique, new string[] { "EvalProcessState", "RowCreatedDateUtc", "SiteId", "ABSId" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("DeadAbsBlobs_SiteIdABSIdNCI", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "ABSId" });
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_DeadAbsBlobs_SiteIdABSId", new TVF("SiteIdABSId", index2, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ABSId")
			}));
			table.TVFs.Add("TVF_DeadAbsBlobs_EvalProcessState", new TVF("EvalProcessState", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("EvalProcessState")
			}));
			table.TVFs.Add("TVF_DeadAbsBlobs_EvalProcessStateRowCreatedDateUtcLT", new TVF("EvalProcessStateRowCreatedDateUtcLT", index, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("EvalProcessState"),
				new ParameterLTRestriction("RowCreatedDateUtc")
			}));
			AddTableValuedTypeUpgradeAction addTableValuedTypeUpgradeAction = new AddTableValuedTypeUpgradeAction(new TableValuedParameter("tvpDeadAbsBlobs", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, false)
			}));
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableUpgradeAction(table),
				addTableValuedTypeUpgradeAction
			});
		}

		// Token: 0x0601F7C5 RID: 128965 RVA: 0x00AEEF6D File Offset: 0x00AED16D
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_DocStreams_All()
		{
			return new UpdateTVFLockHintsUpgradeAction("DocStreams", "TVF_DocStreams_ALL", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F7C6 RID: 128966 RVA: 0x00AEEF80 File Offset: 0x00AED180
		public static AddColumnsToTableUpgradeAction AddEventCacheInt2Column()
		{
			Column[] array = new Column[]
			{
				new Column("Int2", SqlDbType.Int, true)
			};
			return new AddColumnsToTableUpgradeAction("EventCache", array);
		}

		// Token: 0x0601F7C7 RID: 128967 RVA: 0x00AEEFB0 File Offset: 0x00AED1B0
		public static CompositeSchemaUpgradeAction AddCommentsTableAndDependencies()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpDocUserActionIds", new Column[]
			{
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("EntityType", SqlDbType.SmallInt, false),
				new Column("EntityId", SqlDbType.Int, false),
				new Column("Type", SqlDbType.SmallInt, false),
				new Column("UserId", SqlDbType.Int, false)
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableUpgradeAction(SPSqlSchemaUpgradeActions.CreateDocCommentsTable()),
				new AddTableUpgradeAction(SPSqlSchemaUpgradeActions.CreateDocCommentsAuxTable()),
				new AddTableUpgradeAction(SPSqlSchemaUpgradeActions.CreateDocUserActionsTable()),
				SPSqlSchemaUpgradeActions.AddCommentsColumnsToAllDocs(),
				SPSqlSchemaUpgradeActions.AddCommentsColumnsToActivities(),
				new AddTableValuedTypeUpgradeAction(tableValuedParameter)
			});
		}

		// Token: 0x0601F7C8 RID: 128968 RVA: 0x00AEF06C File Offset: 0x00AED26C
		private static Table CreateDocCommentsTable()
		{
			Column[] array = new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("ParentId", SqlDbType.Int, false),
				new Column("Id", SqlDbType.Int, false),
				new Column("Text", SqlDbType.VarBinary, -1, false),
				new Column("UserId", SqlDbType.Int, false),
				new Column("Created", SqlDbType.DateTime, false),
				new Column("LatestReplyDate", SqlDbType.DateTime, false),
				new Column("UIVersion", SqlDbType.Int, false),
				new Column("ReplyCount", SqlDbType.Int, false),
				new Column("LikeCount", SqlDbType.Int, false),
				new Column("ModifiedBy", SqlDbType.Int, true),
				new Column("ModifiedDate", SqlDbType.DateTime, true),
				new Column("Location", SqlDbType.NVarChar, -1, true),
				new Column("Size", SqlDbType.BigInt, false)
			};
			Table table = new Table("DocComments", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.On, "SiteId", array);
			Index index = new Index("DocComments_CI", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SiteId", "DocId", "ParentId", "Id" });
			Index index2 = new Index("DocComments_ParentIdLatestReplyId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "DocId", "ParentId", "LatestReplyDate", "Id" });
			Index index3 = new Index("DocComments_ParentIdCreatedId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "DocId", "ParentId", "Created", "Id" });
			Index index4 = new Index("DocComments_Id", table, IndexType.NonClusteredPrimaryKey, FillFactor.Full, new string[] { "SiteId", "DocId", "Id" });
			table.Indicies.Add(index.Name, index);
			table.Indicies.Add(index2.Name, index2);
			table.Indicies.Add(index3.Name, index3);
			table.Indicies.Add(index4.Name, index4);
			Restriction restriction = new ParameterRestriction("Id");
			Restriction restriction2 = new ParameterRestriction("SiteId");
			Restriction restriction3 = new ParameterRestriction("DocId");
			Restriction restriction4 = new ParameterRestriction("ParentId");
			TVF tvf = new TVF("ParentIdLEQLatestReply", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction3,
				restriction4,
				new ParameterLEQRestriction("LatestReplyDate")
			});
			table.TVFs.Add("TVF_DocComments_ParentIdLEQLatestReply", tvf);
			TVF tvf2 = new TVF("ParentIdGEQLatestReply", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction3,
				restriction4,
				new ParameterGEQRestriction("LatestReplyDate")
			});
			table.TVFs.Add("TVF_DocComments_ParentIdGEQLatestReply", tvf2);
			TVF tvf3 = new TVF("ParentIdLEQCreated", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction3,
				restriction4,
				new ParameterLEQRestriction("Created")
			});
			table.TVFs.Add("TVF_DocComments_ParentIdLEQCreated", tvf3);
			TVF tvf4 = new TVF("ParentIdGEQCreated", index3, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction2,
				restriction3,
				restriction4,
				new ParameterGEQRestriction("Created")
			});
			table.TVFs.Add("TVF_DocComments_ParentIdGEQCreated", tvf4);
			TVF tvf5 = new TVF("ParentId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2, restriction3, restriction4 });
			table.TVFs.Add("TVF_DocComments_ParentId", tvf5);
			TVF tvf6 = new TVF("Id", index4, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2, restriction3, restriction });
			table.TVFs.Add("TVF_DocComments_Id", tvf6);
			TVF tvf7 = new TVF("SiteIdDocId", index, TVF.LockHint.NoLock | TVF.LockHint.XLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2, restriction3 });
			table.TVFs.Add("TVF_DocComments_SiteIdDocId", tvf7);
			TVF tvf8 = new TVF("SiteId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction2 });
			table.TVFs.Add("TVF_DocComments_SiteId", tvf8);
			return table;
		}

		// Token: 0x0601F7C9 RID: 128969 RVA: 0x00AEF530 File Offset: 0x00AED730
		private static Table CreateDocCommentsAuxTable()
		{
			Column[] array = new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("NextCommentId", SqlDbType.Int, false),
				new Column("CommentsTotalSize", SqlDbType.BigInt, false)
			};
			Table table = new Table("DocCommentsAux", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", array);
			Index index = new Index("DocCommentsAux_CI", table, IndexType.ClusteredPrimaryKey, new string[] { "SiteId", "DocId" });
			table.Indicies.Add(index.Name, index);
			Restriction restriction = new ParameterRestriction("SiteId");
			Restriction restriction2 = new ParameterRestriction("DocId");
			TVF tvf = new TVF("SiteIdDocId", index, TVF.LockHint.NoLock | TVF.LockHint.XLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2 });
			table.TVFs.Add("TVF_DocCommentsAux_SiteIdDocId", tvf);
			TVF tvf2 = new TVF("SiteId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction });
			table.TVFs.Add("TVF_DocCommentsAux_SiteId", tvf2);
			return table;
		}

		// Token: 0x0601F7CA RID: 128970 RVA: 0x00AEF660 File Offset: 0x00AED860
		private static Table CreateDocUserActionsTable()
		{
			Column[] array = new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("EntityType", SqlDbType.SmallInt, false),
				new Column("EntityId", SqlDbType.Int, false),
				new Column("Type", SqlDbType.SmallInt, false),
				new Column("UserId", SqlDbType.Int, false),
				new Column("Time", SqlDbType.DateTime, false)
			};
			Table table = new Table("DocUserActions", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", array);
			Index index = new Index("DocUserActions_CI", table, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "SiteId", "DocId", "EntityType", "EntityId", "Type", "UserId" });
			Index index2 = new Index("DocUserActions_TimeId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "DocId", "EntityType", "EntityId", "Type", "Time", "UserId" });
			table.Indicies.Add(index.Name, index);
			table.Indicies.Add(index2.Name, index2);
			Restriction restriction = new ParameterRestriction("SiteId");
			Restriction restriction2 = new ParameterRestriction("DocId");
			Restriction restriction3 = new ParameterRestriction("EntityType");
			Restriction restriction4 = new ParameterRestriction("EntityId");
			Restriction restriction5 = new ParameterRestriction("Type");
			Restriction restriction6 = new ParameterRestriction("UserId");
			Restriction restriction7 = new ConstantRestriction("EntityType", "1");
			TVF tvf = new TVF("CommentId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2, restriction7, restriction4 });
			table.TVFs.Add("TVF_DocUserActions_CommentId", tvf);
			TVF tvf2 = new TVF("EntityIdType", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2, restriction3, restriction4, restriction5 });
			table.TVFs.Add("TVF_DocUserActions_EntityIdType", tvf2);
			TVF tvf3 = new TVF("EntityIdTypeGTUserId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction,
				restriction2,
				restriction3,
				restriction4,
				restriction5,
				new ParameterGTRestriction("UserId")
			});
			table.TVFs.Add("TVF_DocUserActions_EntityIdTypeGTUserId", tvf3);
			TVF tvf4 = new TVF("UserId", index, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2, restriction3, restriction4, restriction5, restriction6 });
			table.TVFs.Add("TVF_DocUserActions_UserId", tvf4);
			TVF tvf5 = new TVF("EntityId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2, restriction3, restriction4 });
			table.TVFs.Add("TVF_DocUserActions_EntityId", tvf5);
			TVF tvf6 = new TVF("SiteIdDocId", index, TVF.LockHint.NoLock | TVF.LockHint.UpdHoldLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[] { restriction, restriction2 });
			table.TVFs.Add("TVF_DocUserActions_SiteIdDocId", tvf6);
			TVF tvf7 = new TVF("TypeGEQTime", index2, TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				restriction,
				restriction2,
				restriction3,
				restriction4,
				restriction5,
				new ParameterGEQRestriction("Time")
			});
			table.TVFs.Add("TVF_DocUserActions_TypeGEQTime", tvf7);
			return table;
		}

		// Token: 0x0601F7CB RID: 128971 RVA: 0x00AEFA34 File Offset: 0x00AEDC34
		private static AddColumnsToTableUpgradeAction AddCommentsColumnsToAllDocs()
		{
			Column[] array = new Column[]
			{
				new Column("CommentFlags", SqlDbType.Int, true),
				new Column("CommentCount", SqlDbType.Int, true),
				new Column("LikeCount", SqlDbType.Int, true)
			};
			return new AddColumnsToTableUpgradeAction("AllDocs", array);
		}

		// Token: 0x0601F7CC RID: 128972 RVA: 0x00AEFA84 File Offset: 0x00AEDC84
		private static AddColumnsToTableUpgradeAction AddCommentsColumnsToActivities()
		{
			Column[] array = new Column[]
			{
				new Column("CommentId", SqlDbType.Int, true)
			};
			return new AddColumnsToTableUpgradeAction("Activities", array);
		}

		// Token: 0x0601F7CD RID: 128973 RVA: 0x00AEFAB4 File Offset: 0x00AEDCB4
		public static CompositeSchemaUpgradeAction AddSiteSessionsLimits()
		{
			Column[] array = new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("CDate", SqlDbType.Date, false),
				new Column("CHour", SqlDbType.SmallInt, false),
				new Column("SessionsCount", SqlDbType.Int, false, "0")
			};
			Table table = new Table("SiteSessionsCount", PartitionOptions.AlwaysBackupRestoreAndMigrate, LargeValueTypesOffRowOption.NotApplicable, "SiteId", array);
			Index index = new Index("SiteSessionsCount_CI", table, IndexType.ClusteredUnique, new string[] { "SiteId", "CDate", "CHour" });
			table.Indicies.Add(index.Name, index);
			table.TVFs.Add("TVF_SiteSessionsCount_SiteId", new TVF("SiteId", index, TVF.LockHint.HoldLock, new Restriction[]
			{
				new ParameterRestriction("SiteId")
			}));
			UpdateTVFLockHintsUpgradeAction updateTVFLockHintsUpgradeAction = new UpdateTVFLockHintsUpgradeAction("SiteSessions", "TVF_SiteSessions_SessionId", TVF.LockHint.NoLock | TVF.LockHint.XLock);
			AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("SiteSessions", "SiteSessions_SiteIdExpiration", IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "SiteId", "Expiration" }, null, null, "");
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("SiteSessions", "SiteSessions_SiteIdExpiration", "TVF_SiteSessions_SiteIdExpirationLT", TVF.LockHint.XLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterLTRestriction("Expiration")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableUpgradeAction(table),
				addIndexToTableUpgradeAction,
				updateTVFLockHintsUpgradeAction,
				addTVFUpgradeAction
			});
		}

		// Token: 0x0601F7CE RID: 128974 RVA: 0x00AEFC50 File Offset: 0x00AEDE50
		internal static AddColumnsToTableUpgradeAction AddAbsLocatorIdToSitesForSiteKeyLocator()
		{
			Column[] array = new Column[]
			{
				new Column("AbsSiteKeyLocatorLocationId", SqlDbType.VarChar, 64, true, "''")
			};
			return new AddColumnsToTableUpgradeAction("AllSites", array);
		}

		// Token: 0x0601F7CF RID: 128975 RVA: 0x00AEFC88 File Offset: 0x00AEDE88
		public static AddColumnsToTableUpgradeAction AddUpdatedComplianceTagColumns()
		{
			Column[] array = new Column[]
			{
				new Column("IsComplianceTagUpdated", SqlDbType.Bit, true),
				new Column("ComplianceTagUpdateBits", SqlDbType.Int, true),
				new Column("ComplianceTagUpdateTime", SqlDbType.DateTime, true)
			};
			return new AddColumnsToTableUpgradeAction("SiteComplianceTag", array);
		}

		// Token: 0x0601F7D0 RID: 128976 RVA: 0x00AEFCD8 File Offset: 0x00AEDED8
		public static AddIndexToTableUpgradeAction AddUpdatedComplianceTagIndex()
		{
			return new AddIndexToTableUpgradeAction("SiteComplianceTag", "SiteComplianceTag_NCUI", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "IsComplianceTagUpdated", "SiteId" }, null, null, null);
		}

		// Token: 0x0601F7D1 RID: 128977 RVA: 0x00AEFD14 File Offset: 0x00AEDF14
		public static AddTVFUpgradeAction AddTVF_SiteComplianceTag_TagUpdated()
		{
			return new AddTVFUpgradeAction("SiteComplianceTag", "SiteComplianceTag_NCUI", "TVF_SiteComplianceTag_Updated", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ConstantIsNotNullRestriction("IsComplianceTagUpdated"),
				new ParameterRestriction("IsComplianceTagUpdated")
			});
		}

		// Token: 0x0601F7D2 RID: 128978 RVA: 0x00AEFD5C File Offset: 0x00AEDF5C
		public static CompositeSchemaUpgradeAction AddBlobCompressedSizeToTables()
		{
			Column[] array = new Column[]
			{
				new Column("CompressedSize", SqlDbType.Int, true)
			};
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("DocStreams", array);
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction2 = new AddColumnsToTableUpgradeAction("DeletedABSBlob", array);
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction3 = new AddColumnsToTableUpgradeAction("DeadAbsBlobs", array);
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addColumnsToTableUpgradeAction, addColumnsToTableUpgradeAction2, addColumnsToTableUpgradeAction3 });
		}

		// Token: 0x0601F7D3 RID: 128979 RVA: 0x00AEFDC8 File Offset: 0x00AEDFC8
		internal static AddTableValuedTypeUpgradeAction AddDocStreamsContentTVPForCompression()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpABSStreamDataCompressedUpdate", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("BSN", SqlDbType.BigInt, false),
				new Column("Partition", SqlDbType.TinyInt, false),
				new Column("ABSId", SqlDbType.UniqueIdentifier, false),
				new Column("ABSInfo", SqlDbType.VarBinary, 1000, false),
				new Column("ABSLocatorId", SqlDbType.VarChar, 64, true),
				new Column("OldABSId", SqlDbType.UniqueIdentifier, false),
				new Column("CompressedSize", SqlDbType.Int, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F7D4 RID: 128980 RVA: 0x00AEFE84 File Offset: 0x00AEE084
		public static AddTableValuedTypeUpgradeAction AddCopyFileMetadataTVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpCopyFileMetadata", new Column[]
			{
				new Column("SrcLevel", SqlDbType.TinyInt, true),
				new Column("SrcHistVersion", SqlDbType.Int, true),
				new Column("DestLevel", SqlDbType.TinyInt, true),
				new Column("DestHistVersion", SqlDbType.Int, true),
				new Column("DestUIVersion", SqlDbType.Int, true),
				new Column("DestAUDVersion", SqlDbType.Int, true),
				new Column("DestEditor", SqlDbType.Int, true),
				new Column("DestModified", SqlDbType.DateTime, true),
				new Column("DestDraftOwnerId", SqlDbType.Int, true),
				new Column("DestCheckoutUserId", SqlDbType.Int, true),
				new Column("DestDocFlags", SqlDbType.Int, true),
				new Column("DestMetaInfoVersion", SqlDbType.Int, true),
				new Column("DestInternalVersion", SqlDbType.Int, true),
				new Column("DestTimeLastModified", SqlDbType.DateTime, true),
				new Column("DestMetaInfoTimeLastModified", SqlDbType.DateTime, true),
				new Column("DestTimeLastWritten", SqlDbType.DateTime, true),
				new Column("DestNextBSNAllocated", SqlDbType.BigInt, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F7D5 RID: 128981 RVA: 0x00AEFFB4 File Offset: 0x00AEE1B4
		public static AddTVFUpgradeAction SupportFileExtendedActivitiesInDocUserActions()
		{
			return new AddTVFUpgradeAction("Activities", "Activities_CI", "TVF_Activities_SiteDocGEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterGEQRestriction("Time")
			});
		}

		// Token: 0x0601F7D6 RID: 128982 RVA: 0x00AF0008 File Offset: 0x00AEE208
		public static CompositeSchemaUpgradeAction AddScheduledWorkItemsItemGuidIndex()
		{
			Column[] array = new Column[]
			{
				new Column("ItemGuidIndex", SqlDbType.Bit, true)
			};
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("ScheduledWorkItems", array);
			AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnItemGuid", IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "ParentId", "Type", "ItemGuid" }, null, null, "ItemGuidIndex IS NOT NULL");
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnItemGuid", "TVF_ScheduledWorkItems_SiteIdPIdTypeItemGuid", TVF.LockHint.NoLock, ForceSeekOptions.IndexHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("Type"),
				new ParameterRestriction("ItemGuid"),
				new ConstantIsNotNullRestriction("ItemGuidIndex")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addColumnsToTableUpgradeAction, addIndexToTableUpgradeAction, addTVFUpgradeAction });
		}

		// Token: 0x0601F7D7 RID: 128983 RVA: 0x00AF0108 File Offset: 0x00AEE308
		internal static CompositeSchemaUpgradeAction AddTVPDocComments()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpDocComments", new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("DocId", SqlDbType.UniqueIdentifier, false),
				new Column("ParentId", SqlDbType.Int, false),
				new Column("Id", SqlDbType.Int, false),
				new Column("Text", SqlDbType.VarBinary, -1, false),
				new Column("UserId", SqlDbType.Int, false),
				new Column("Created", SqlDbType.DateTime, false),
				new Column("LatestReplyDate", SqlDbType.DateTime, false),
				new Column("UIVersion", SqlDbType.Int, false),
				new Column("ReplyCount", SqlDbType.Int, false),
				new Column("LikeCount", SqlDbType.Int, false),
				new Column("ModifiedBy", SqlDbType.Int, true),
				new Column("ModifiedDate", SqlDbType.DateTime, true),
				new Column("Location", SqlDbType.NVarChar, -1, true)
			});
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("DocComments", "DocComments_CI", "TVF_DocComments_GEQParentIdGTId", TVF.LockHint.NoLock, ForceSeekOptions.IndexHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterGEQRestriction("ParentId"),
				new ParameterGTRestriction("Id")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				new AddTableValuedTypeUpgradeAction(tableValuedParameter),
				addTVFUpgradeAction
			});
		}

		// Token: 0x0601F7D8 RID: 128984 RVA: 0x00AF0278 File Offset: 0x00AEE478
		internal static CompositeSchemaUpgradeAction AddSupportForActivitiesImportExport()
		{
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("Activities", "Activities_CI", "TVF_Activities_SiteDocGEQTimeGTId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterGEQRestriction("Time"),
				new ParameterGTRestriction("Id")
			});
			TableValuedParameter tableValuedParameter = new TableValuedParameter("tvpImportActivities", new Column[]
			{
				new Column("SourceActivityId", SqlDbType.BigInt, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("WebId", SqlDbType.UniqueIdentifier, true),
				new Column("ListId", SqlDbType.UniqueIdentifier, true),
				new Column("ItemId", SqlDbType.Int, true),
				new Column("DocId", SqlDbType.UniqueIdentifier, true),
				new Column("UIVersion", SqlDbType.Int, true),
				new Column("Level", SqlDbType.TinyInt, true),
				new Column("UserId", SqlDbType.Int, true),
				new Column("Type", SqlDbType.BigInt, false),
				new Column("ObjectType", SqlDbType.Int, false),
				new Column("Time", SqlDbType.DateTime, false),
				new Column("ItemFullUrl", SqlDbType.NVarChar, -1, true),
				new Column("ActivityProperties", SqlDbType.VarBinary, -1, true),
				new Column("Int0", SqlDbType.Int, true),
				new Column("Text0", SqlDbType.NVarChar, -1, true),
				new Column("ContentText0", SqlDbType.NVarChar, -1, true),
				new Column("ContentBin0", SqlDbType.VarBinary, -1, true),
				new Column("Time1", SqlDbType.DateTime, true),
				new Column("ParentTime", SqlDbType.DateTime, true),
				new Column("ParentId", SqlDbType.BigInt, true),
				new Column("AppId", SqlDbType.Int, true),
				new Column("People", SqlDbType.NVarChar, -1, true),
				new Column("NavigationId", SqlDbType.NVarChar, -1, true),
				new Column("Url0", SqlDbType.NVarChar, -1, true),
				new Column("CommentId", SqlDbType.Int, true)
			});
			TableValuedParameter tableValuedParameter2 = new TableValuedParameter("tvpImportActivitiesPeople", new Column[]
			{
				new Column("SourceActivityId", SqlDbType.BigInt, false),
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("ActivityTime", SqlDbType.DateTime, false),
				new Column("PeopleType", SqlDbType.Int, false),
				new Column("IdType", SqlDbType.Int, false),
				new Column("UserId", SqlDbType.Int, false),
				new Column("IdText", SqlDbType.NVarChar, -1, true)
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[]
			{
				addTVFUpgradeAction,
				new AddTableValuedTypeUpgradeAction(tableValuedParameter),
				new AddTableValuedTypeUpgradeAction(tableValuedParameter2)
			});
		}

		// Token: 0x0601F7D9 RID: 128985 RVA: 0x00AF0564 File Offset: 0x00AEE764
		public static CompositeSchemaUpgradeAction AddScheduledWorkItemsItemGuidUserIdIndex()
		{
			Column[] array = new Column[]
			{
				new Column("ItemGuidUserIdIndex", SqlDbType.Bit, true)
			};
			AddColumnsToTableUpgradeAction addColumnsToTableUpgradeAction = new AddColumnsToTableUpgradeAction("ScheduledWorkItems", array);
			AddIndexToTableUpgradeAction addIndexToTableUpgradeAction = new AddIndexToTableUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnItemGuidUserId", IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "SiteId", "ParentId", "Type", "ItemGuid", "UserId" }, null, null, "ItemGuidUserIdIndex IS NOT NULL");
			AddTVFUpgradeAction addTVFUpgradeAction = new AddTVFUpgradeAction("ScheduledWorkItems", "ScheduledWorkItems_OnItemGuidUserId", "TVF_ScheduledWorkItems_SiteIdPIdTypeItemGuidUserId", TVF.LockHint.NoLock, ForceSeekOptions.IndexHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("ParentId"),
				new ParameterRestriction("Type"),
				new ParameterRestriction("ItemGuid"),
				new ParameterRestriction("UserId"),
				new ConstantIsNotNullRestriction("ItemGuidUserIdIndex")
			});
			return new CompositeSchemaUpgradeAction(new ISchemaUpgradeAction[] { addColumnsToTableUpgradeAction, addIndexToTableUpgradeAction, addTVFUpgradeAction });
		}

		// Token: 0x0601F7DA RID: 128986 RVA: 0x00AF067C File Offset: 0x00AEE87C
		public static AddTVFUpgradeAction UpdateActivitiesTVFsForCoalescing()
		{
			return new AddTVFUpgradeAction("Activities", "Activities_SiteDocVersion", "TVF_Activities_SiteDocVersionGEQTime", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("SiteId"),
				new ParameterRestriction("DocId"),
				new ParameterRestriction("UIVersion"),
				new ParameterGEQRestriction("Time")
			});
		}

		// Token: 0x04019CF6 RID: 105718
		private static EmptyUpgradeAction s_EmptyUpgradeAction = new EmptyUpgradeAction();
	}
}
