using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034B0 RID: 13488
	[Serializable]
	internal class SPSearchDatabaseSchema : SqlSchema
	{
		// Token: 0x1700A213 RID: 41491
		// (get) Token: 0x0601F7E7 RID: 128999 RVA: 0x00AF0BF5 File Offset: 0x00AEEDF5
		internal override bool UseSchemaNameInTypeAndTvpDropScript
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601F7E8 RID: 129000 RVA: 0x00AF0BF8 File Offset: 0x00AEEDF8
		public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
		{
			return copyType == SqlPartitionType.SiteId;
		}

		// Token: 0x0601F7E9 RID: 129001 RVA: 0x00AF0BFE File Offset: 0x00AEEDFE
		public SPSearchDatabaseSchema()
			: base("spsearch", "dbo", false)
		{
		}

		// Token: 0x0601F7EA RID: 129002 RVA: 0x00AF0C1C File Offset: 0x00AEEE1C
		private static SqlSchema ApplyUpgradeActions(SqlSchema schema, TextWriter tw)
		{
			SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReportErrorCodeIndex().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddReferenceDocIDColumn().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReferenceDocIdIndex().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddTVFMSSCrawlURLReferenceDocID().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddDocToCommitTVP().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReportTimeStampIsDeletedIndex().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddMSSChangeLogCookiesLogLogTimeIndex().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddMSSCrawlURLLogLogTimeIndex().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddMSSCrawlQueueDocIDIndex().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.ResizeObjectIDColMSSCrawlUrl().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.ResizeObjectIDColMSSCrawlLinks().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddCrawlLinksTVP().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddHadWarningColumn().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddBigIntArrayType().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddEventIDToMSSCrawlQueue().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddEventIDToMSSCrawlURLLog().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddCrawlLinks3TVP().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddDocsToCommit3TVP().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddIgnoreLinksToMSSCrawlURL().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddMSSCrawlQueueBatchIDDuplicatesIndex().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddMssCrawlURLPropertiesForVroomIDs().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddDocsToCommit4TVP().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddChangeTimeToMssPostponedQueue().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddDocsToCommit5TVP().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddPriorityToMssCrawlQueue().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddPriorityToMssPostponedQueue().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddDocsToCommit6TVP().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddGuidArrayType().UpdateSchema(schema, tw);
			SPSearchDatabaseUpgradeActions.AddMssFastChangingDocumentsTable().UpdateSchema(schema, tw);
			return schema;
		}

		// Token: 0x0601F7EB RID: 129003 RVA: 0x00AF0D88 File Offset: 0x00AEEF88
		private static SPSearchDatabaseSchema BuildSchemaUpgraded()
		{
			SPSearchDatabaseSchema spsearchDatabaseSchema = (SPSearchDatabaseSchema)SPSearchDatabaseSchema.Schema15.Copy();
			SPSearchDatabaseSchema.ApplyUpgradeActions(spsearchDatabaseSchema, null);
			return spsearchDatabaseSchema;
		}

		// Token: 0x0601F7EC RID: 129004 RVA: 0x00AF0DB0 File Offset: 0x00AEEFB0
		private static SPSearchDatabaseSchema BuildSchemaLatest()
		{
			SPSearchDatabaseSchema spsearchDatabaseSchema = SPSearchDatabaseSchema.BuildSchemaUpgraded();
			spsearchDatabaseSchema.AddDefaultRoles();
			return spsearchDatabaseSchema;
		}

		// Token: 0x1700A214 RID: 41492
		// (get) Token: 0x0601F7ED RID: 129005 RVA: 0x00AF0DCA File Offset: 0x00AEEFCA
		public static SPSearchDatabaseSchema Schema15
		{
			get
			{
				return SPSearchDatabaseSchema.s_schema15;
			}
		}

		// Token: 0x1700A215 RID: 41493
		// (get) Token: 0x0601F7EE RID: 129006 RVA: 0x00AF0DD1 File Offset: 0x00AEEFD1
		public static SPSearchDatabaseSchema SchemaUpgraded
		{
			get
			{
				return SPSearchDatabaseSchema.s_schemaUpgraded;
			}
		}

		// Token: 0x1700A216 RID: 41494
		// (get) Token: 0x0601F7EF RID: 129007 RVA: 0x00AF0DD8 File Offset: 0x00AEEFD8
		public static SPSearchDatabaseSchema SchemaLatest
		{
			get
			{
				return SPSearchDatabaseSchema.s_schemaLatest;
			}
		}

		// Token: 0x0601F7F0 RID: 129008 RVA: 0x00AF0DE0 File Offset: 0x00AEEFE0
		internal override void GenerateSchemaForClean(TextWriter sw)
		{
			base.GenerateSchemaForClean(sw);
			this.GenerateCustomTypes(sw, true);
			foreach (Table table in base.Tables.Values)
			{
				this.GenerateNewTable(table, sw, null, true);
			}
			this.GenerateTVFs(sw, true);
		}

		// Token: 0x0601F7F1 RID: 129009 RVA: 0x00AF0E54 File Offset: 0x00AEF054
		private static SPSearchDatabaseSchema BuildSchema15()
		{
			SPSearchDatabaseSchema spsearchDatabaseSchema = new SPSearchDatabaseSchema();
			Table table = spsearchDatabaseSchema.AddTable("MSSSites", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column[]
			{
				new Column("TenantID", SqlDbType.UniqueIdentifier, false),
				new Column("SiteID", SqlDbType.UniqueIdentifier, false)
			});
			Index index = spsearchDatabaseSchema.AddIndex("IX_MSSSites_SiteID", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SiteID" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSSites_SiteID", index, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SiteID")
			});
			Table table2 = spsearchDatabaseSchema.AddTable("MSSBatchHistory", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new IdentityColumn("BatchID", SqlDbType.BigInt, "1,1", false),
				new Column("Stamp", SqlDbType.DateTime, false, "GETUTCDate()", "DF_MSSBatchHistory_Stamp")
			});
			Index index2 = spsearchDatabaseSchema.AddIndex("IX_MSSBatchHistory", table2, IndexType.ClusteredNonUnique, FillFactor.Full, new string[] { "Stamp" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSBatchHistory_Stamp", index2, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("Stamp")
			});
			Table table3 = spsearchDatabaseSchema.AddTable("MSSCrawlLinks", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("ParentTransactionID", SqlDbType.NVarChar, 256, false),
				new Column("ObjectID", SqlDbType.NVarChar, 100, false),
				new Column("InsertTime", SqlDbType.DateTime, false, "GETUTCDate()", "DF_MSSCrawlLinks_InsertTime")
			});
			Index index3 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlLinks_ParentTransactionID_ObjectID", table3, IndexType.ClusteredUnique, new string[] { "ParentTransactionID", "ObjectID" });
			Index index4 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlLinks_InsertTime", table3, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "InsertTime" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlLinks_ParentTransactionID_ObjectID", index3, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("ParentTransactionID"),
				new ParameterRestriction("ObjectID")
			});
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlLinks_InsertTime", index4, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("InsertTime")
			});
			Table table4 = spsearchDatabaseSchema.AddTable("MSSCrawlQueue", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new Column[]
			{
				new IdentityColumn("SeqID", SqlDbType.BigInt, "1,1", false),
				new Column("DocID", SqlDbType.BigInt, false),
				new Column("SiteID", SqlDbType.UniqueIdentifier, false),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("BatchID", SqlDbType.BigInt, false, "0", "DF_MSSCrawlQueue_BatchID"),
				new Column("DeleteReason", SqlDbType.TinyInt, false, "0", "DF_MSSCrawlQueue_DeleteReason"),
				new Column("CachedBlob", SqlDbType.VarBinary, -1, true),
				new Column("Recovered", SqlDbType.Bit, false, "0", "DF_MSSCrawlLinks_Recovered"),
				new Column("ChangeTime", SqlDbType.DateTime, true),
				new Column("ChangeRetrievedTime", SqlDbType.DateTime, true),
				new Column("InsertInQueueTime", SqlDbType.DateTime, false, "GetUTCDate()", "DF_MSSCrawlQueue_InsertInQueueTime"),
				new Column("CrawlRequestTime", SqlDbType.DateTime, false)
			});
			Index index5 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlQueue_SeqID", table4, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "SeqID" });
			Index index6 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlQueue_BatchID", table4, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "BatchID" }, null, new string[] { "SiteID" });
			Index index7 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlQueue_TransactionFlags", table4, IndexType.NonClusteredNonUnique, new string[] { "TransactionFlags" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlQueue_SeqID", index5, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("SeqID")
			});
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlQueue_BatchID", index6, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("BatchID")
			});
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlQueue_TransactionFlags", index7, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("TransactionFlags")
			});
			Table table5 = spsearchDatabaseSchema.AddTable("MSSPostponedQueue", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DocID", SqlDbType.BigInt, false),
				new Column("SiteID", SqlDbType.UniqueIdentifier, false),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("ProcessTime", SqlDbType.DateTime, false),
				new Column("InsertTime", SqlDbType.DateTime, false, "GetUTCDate()", "DF_MSSPostponedQueue_InsertTime")
			});
			Index index8 = spsearchDatabaseSchema.AddIndex("IX_MSSPostponedQueue_DocID", table5, IndexType.ClusteredNonUnique, new string[] { "DocID" });
			Index index9 = spsearchDatabaseSchema.AddIndex("IX_MSSPostponedQueue_ProcessTime", table5, IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "ProcessTime" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSPostponedQueue_DocID", index8, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("DocID")
			});
			spsearchDatabaseSchema.AddTVF("TVF_MSSPostponedQueue_ProcessTime", index9, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("ProcessTime")
			});
			Table table6 = spsearchDatabaseSchema.AddTable("MSSCrawlURL", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new IdentityColumn("DocID", SqlDbType.BigInt, "1,1", false),
				new Column("Protocol", SqlDbType.NVarChar, 10, false),
				new Column("SiteID", SqlDbType.UniqueIdentifier, false),
				new Column("ObjectID", SqlDbType.NVarChar, 100, false),
				new Column("ParentDocID", SqlDbType.BigInt, false),
				new Column("AccessData", SqlDbType.NVarChar, 4000, true),
				new Column("RemoteModeHost", SqlDbType.NVarChar, 256, true),
				new Column("DeletePending", SqlDbType.TinyInt, false, "0", "DF_MSSCrawlURL_DeletePending"),
				new Column("LastTouchedTime", SqlDbType.DateTime, false, "GetUTCDate()", "DF_MSSCrawlURL_LastTouchedTime"),
				new Column("DocumentFlags", SqlDbType.Int, false, "0", "DF_MSSCrawlURL_DocumentFlags"),
				new Column("LastModifiedTime", SqlDbType.DateTime, true),
				new Column("PropMD5", SqlDbType.Int, true),
				new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, true),
				new Column("ScsClientId", SqlDbType.NVarChar, 4000, true),
				new Column("ErrorCode", SqlDbType.Int, false, "0", "DF_MSSCrawlURL_ErrorCode"),
				new Column("ErrorCount", SqlDbType.SmallInt, false, "0", "DF_MSSCrawlURL_ErrorCount"),
				new Column("ErrorCode_SecurityOnly", SqlDbType.Int, false, "0", "DF_MSSCrawlURL_ErrorCode_SecurityOnly"),
				new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, false, "0", "DF_MSSCrawlURL_ErrorCount_SecurityOnly"),
				new Column("SecurityID", SqlDbType.UniqueIdentifier, true),
				new Column("SDHash", SqlDbType.VarBinary, 32, true),
				new Column("ChildrenCount", SqlDbType.Int, false, "0", "DF_MSSCrawlURL_ChildrenCount"),
				new Column("LastFetchTime", SqlDbType.DateTime, false, "1900-01-01", "DF_MSSCrawlURL_LastFetchTime"),
				new Column("NoIndex", SqlDbType.Bit, false, "0", "DF_MSSCrawlURL_NoIndex")
			});
			Index index10 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlURL_DocID", table6, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "DocID" });
			Index index11 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlURL_ObjectID", table6, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "ObjectID" }, null, new string[] { "DeletePending" });
			Index index12 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlURL_ParentDocID", table6, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[] { "ParentDocID" }, null, new string[] { "DeletePending" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlURL_DocID", index10, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("DocID")
			});
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlURL_ObjectID", index11, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("ObjectID"),
				new ParameterRestriction("DeletePending")
			});
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlURL_ParentDocID", index12, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("ParentDocID"),
				new ParameterRestriction("DeletePending")
			});
			Table table7 = spsearchDatabaseSchema.AddTable("MSSCrawlURLReport", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DocID", SqlDbType.BigInt, false),
				new CollatedColumn("DisplayURL", SqlDbType.NVarChar, 450, "Latin1_General_CI_AS_KS_WS", false),
				new CollatedColumn("DisplayURLTail", SqlDbType.NVarChar, 3550, "Latin1_General_CI_AS_KS_WS", true),
				new Column("IsDeleted", SqlDbType.Bit, false, "0", "DF_MSSCrawlURLReport_IsDeleted"),
				new Column("DeleteReason", SqlDbType.TinyInt, false, "0", "DF_MSSCrawlURLReport_DeleteReason"),
				new Column("ErrorCode", SqlDbType.Int, false, "0", "DF_MSSCrawlURLReport_ErrorCode"),
				new Column("ErrorCode_SecurityOnly", SqlDbType.Int, false, "0", "DF_MSSCrawlURLReport_ErrorCode_SecurityOnly"),
				new Column("ErrorDesc", SqlDbType.NVarChar, 512, true),
				new Column("CorrelationID", SqlDbType.UniqueIdentifier, true),
				new Column("SPItemModifiedTime", SqlDbType.DateTime, true),
				new Column("TimeStamp", SqlDbType.DateTime, true),
				new Column("TimeStamp_SecurityOnly", SqlDbType.DateTime, true)
			});
			Index index13 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlURLReport_DocID", table7, IndexType.ClusteredUnique, new string[] { "DocID" });
			Index index14 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlURLReport_DisplayURL", table7, IndexType.NonClusteredNonUnique, new string[] { "DisplayURL" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlURLReport_DocID", index13, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("DocID")
			});
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlURLReport_DisplayURL_Nolock", index14, TVF.LockHint.NoLock, new Restriction[]
			{
				new ParameterRestriction("DisplayURL")
			});
			Table table8 = spsearchDatabaseSchema.AddTable("MSSCrawlURLLog", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DocID", SqlDbType.BigInt, false),
				new Column("SiteID", SqlDbType.UniqueIdentifier, false),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("ErrorCode", SqlDbType.Int, false),
				new Column("ErrorCount", SqlDbType.SmallInt, false),
				new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, false),
				new Column("ErrorDesc", SqlDbType.NVarChar, 512, true),
				new Column("CorrelationID", SqlDbType.UniqueIdentifier, false),
				new Column("LogTime", SqlDbType.DateTime, false, "GetUTCDate()", "DF_MSSCrawlURLLog_LogTime")
			});
			Index index15 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlURLLog_DocID", table8, IndexType.ClusteredNonUnique, new string[] { "DocID" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlURLLog_DocID", index15, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("DocID")
			});
			Table table9 = spsearchDatabaseSchema.AddTable("MSSChangeLogCookies", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DocID", SqlDbType.BigInt, false),
				new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, false)
			});
			Index index16 = spsearchDatabaseSchema.AddIndex("IX_MSSChangeLogCookies_DocID", table9, IndexType.ClusteredUnique, new string[] { "DocID" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSChangeLogCookies_DocID", index16, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("DocID")
			});
			Table table10 = spsearchDatabaseSchema.AddTable("MSSChangeLogCookiesLog", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("DocID", SqlDbType.BigInt, false),
				new Column("ChangeLogCookieOld", SqlDbType.NVarChar, 256, true),
				new Column("ChangeLogCookieNew", SqlDbType.NVarChar, 256, true),
				new Column("LogTime", SqlDbType.DateTime, true, "GetUTCDate()", "DF_MSSChangeLogCookiesLog_LogTime"),
				new Column("ErrorCode", SqlDbType.Int, false, "0", "DF_MSSChangeLogCookiesLog_ErrorCode"),
				new Column("Incremental", SqlDbType.Bit, false, "0", "DF_MSSChangeLogCookiesLog_UseChangeLogCookie")
			});
			Index index17 = spsearchDatabaseSchema.AddIndex("IX_MSSChangeLogCookiesLog_DocID", table10, IndexType.ClusteredNonUnique, new string[] { "DocID" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSChangeLogCookiesLog_DocID", index17, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("DocID")
			});
			Table table11 = spsearchDatabaseSchema.AddTable("MSSCrawlTrace", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Message", SqlDbType.NVarChar, 256, false),
				new Column("LogTime", SqlDbType.DateTime, false, "GetUTCDate()", "DF_MSSCrawlTrace_LogTime")
			});
			Index index18 = spsearchDatabaseSchema.AddIndex("IX_MSSCrawlTrace", table11, IndexType.ClusteredNonUnique, FillFactor.Full, new string[] { "LogTime" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSCrawlTrace_LogTime", index18, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("LogTime")
			});
			Table table12 = spsearchDatabaseSchema.AddTable("MSSConfiguration", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Server", SqlDbType.VarChar, 50, true),
				new Column("AssignmentTime", SqlDbType.DateTime, true),
				new Column("LastUpdateTime", SqlDbType.DateTime, true),
				new Column("ManualAssignment", SqlDbType.Bit, false, "0", "DF_MSSConfiguration_ManualServerAssignment"),
				new Column("ContinuousCrawlEnabled", SqlDbType.Bit, false, "0", "DF_MSSConfiguration_ContinuousCrawlEnabled")
			});
			Index index19 = spsearchDatabaseSchema.AddIndex("IX_MSSConfiguration_Server", table12, IndexType.ClusteredNonUnique, new string[] { "Server" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSConfiguration_Server", index19, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("Server")
			});
			Table table13 = spsearchDatabaseSchema.AddTable("MSSConfiguration2", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("Name", SqlDbType.NVarChar, 300, false),
				new Column("Value", SqlDbType.Variant, true),
				new Column("LastModified", SqlDbType.DateTime, false)
			});
			Index index20 = spsearchDatabaseSchema.AddIndex("IX_MSSConfiguration2", table13, IndexType.ClusteredNonUnique, new string[] { "Name" });
			spsearchDatabaseSchema.AddTVF("TVF_MSSConfiguration2_Name", index20, TVF.LockHint.None, new Restriction[]
			{
				new ParameterRestriction("Name")
			});
			return spsearchDatabaseSchema;
		}

		// Token: 0x04019CFC RID: 105724
		internal string SPSearchSchema = "spsearch";

		// Token: 0x04019CFD RID: 105725
		private static SPSearchDatabaseSchema s_schema15 = SPSearchDatabaseSchema.BuildSchema15();

		// Token: 0x04019CFE RID: 105726
		private static SPSearchDatabaseSchema s_schemaUpgraded = SPSearchDatabaseSchema.BuildSchemaUpgraded();

		// Token: 0x04019CFF RID: 105727
		private static SPSearchDatabaseSchema s_schemaLatest = SPSearchDatabaseSchema.BuildSchemaLatest();
	}
}
