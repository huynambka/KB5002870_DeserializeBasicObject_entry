using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SPSearchDatabaseSchema : SqlSchema
{
	internal string SPSearchSchema = "spsearch";

	private static SPSearchDatabaseSchema s_schema15 = BuildSchema15();

	private static SPSearchDatabaseSchema s_schemaUpgraded = BuildSchemaUpgraded();

	private static SPSearchDatabaseSchema s_schemaLatest = BuildSchemaLatest();

	internal override bool UseSchemaNameInTypeAndTvpDropScript => true;

	public static SPSearchDatabaseSchema Schema15 => s_schema15;

	public static SPSearchDatabaseSchema SchemaUpgraded => s_schemaUpgraded;

	public static SPSearchDatabaseSchema SchemaLatest => s_schemaLatest;

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		return copyType == SqlPartitionType.SiteId;
	}

	public SPSearchDatabaseSchema()
		: base("spsearch", "dbo", foreignKeysEnforced: false)
	{
	}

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

	private static SPSearchDatabaseSchema BuildSchemaUpgraded()
	{
		SPSearchDatabaseSchema sPSearchDatabaseSchema = (SPSearchDatabaseSchema)Schema15.Copy();
		ApplyUpgradeActions(sPSearchDatabaseSchema, null);
		return sPSearchDatabaseSchema;
	}

	private static SPSearchDatabaseSchema BuildSchemaLatest()
	{
		SPSearchDatabaseSchema sPSearchDatabaseSchema = BuildSchemaUpgraded();
		sPSearchDatabaseSchema.AddDefaultRoles();
		return sPSearchDatabaseSchema;
	}

	internal override void GenerateSchemaForClean(TextWriter sw)
	{
		base.GenerateSchemaForClean(sw);
		GenerateCustomTypes(sw, dropExisting: true);
		foreach (Table value in base.Tables.Values)
		{
			GenerateNewTable(value, sw, null, upgrade: true);
		}
		GenerateTVFs(sw, dropExisting: true);
	}

	private static SPSearchDatabaseSchema BuildSchema15()
	{
		SPSearchDatabaseSchema sPSearchDatabaseSchema = new SPSearchDatabaseSchema();
		Table tbl = sPSearchDatabaseSchema.AddTable("MSSSites", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, "SiteId", new Column("TenantID", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteID", SqlDbType.UniqueIdentifier, nullable: false));
		Index idx = sPSearchDatabaseSchema.AddIndex("IX_MSSSites_SiteID", tbl, IndexType.ClusteredUnique, FillFactor.Full, "SiteID");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSSites_SiteID", idx, TVF.LockHint.None, new ParameterRestriction("SiteID"));
		Table tbl2 = sPSearchDatabaseSchema.AddTable("MSSBatchHistory", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new IdentityColumn("BatchID", SqlDbType.BigInt, "1,1", nullable: false), new Column("Stamp", SqlDbType.DateTime, nullable: false, "GETUTCDate()", "DF_MSSBatchHistory_Stamp"));
		Index idx2 = sPSearchDatabaseSchema.AddIndex("IX_MSSBatchHistory", tbl2, IndexType.ClusteredNonUnique, FillFactor.Full, "Stamp");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSBatchHistory_Stamp", idx2, TVF.LockHint.None, new ParameterRestriction("Stamp"));
		Table tbl3 = sPSearchDatabaseSchema.AddTable("MSSCrawlLinks", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ParentTransactionID", SqlDbType.NVarChar, 256, nullable: false), new Column("ObjectID", SqlDbType.NVarChar, 100, nullable: false), new Column("InsertTime", SqlDbType.DateTime, nullable: false, "GETUTCDate()", "DF_MSSCrawlLinks_InsertTime"));
		Index idx3 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlLinks_ParentTransactionID_ObjectID", tbl3, IndexType.ClusteredUnique, "ParentTransactionID", "ObjectID");
		Index idx4 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlLinks_InsertTime", tbl3, IndexType.NonClusteredNonUnique, FillFactor.Full, "InsertTime");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlLinks_ParentTransactionID_ObjectID", idx3, TVF.LockHint.None, new ParameterRestriction("ParentTransactionID"), new ParameterRestriction("ObjectID"));
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlLinks_InsertTime", idx4, TVF.LockHint.None, new ParameterRestriction("InsertTime"));
		Table table = sPSearchDatabaseSchema.AddTable("MSSCrawlQueue", PartitionOptions.None, LargeValueTypesOffRowOption.On, null, new IdentityColumn("SeqID", SqlDbType.BigInt, "1,1", nullable: false), new Column("DocID", SqlDbType.BigInt, nullable: false), new Column("SiteID", SqlDbType.UniqueIdentifier, nullable: false), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("BatchID", SqlDbType.BigInt, nullable: false, "0", "DF_MSSCrawlQueue_BatchID"), new Column("DeleteReason", SqlDbType.TinyInt, nullable: false, "0", "DF_MSSCrawlQueue_DeleteReason"), new Column("CachedBlob", SqlDbType.VarBinary, -1, nullable: true), new Column("Recovered", SqlDbType.Bit, nullable: false, "0", "DF_MSSCrawlLinks_Recovered"), new Column("ChangeTime", SqlDbType.DateTime, nullable: true), new Column("ChangeRetrievedTime", SqlDbType.DateTime, nullable: true), new Column("InsertInQueueTime", SqlDbType.DateTime, nullable: false, "GetUTCDate()", "DF_MSSCrawlQueue_InsertInQueueTime"), new Column("CrawlRequestTime", SqlDbType.DateTime, nullable: false));
		Index idx5 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlQueue_SeqID", table, IndexType.ClusteredUnique, FillFactor.Full, "SeqID");
		Index idx6 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlQueue_BatchID", table, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[1] { "BatchID" }, null, new string[1] { "SiteID" });
		Index idx7 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlQueue_TransactionFlags", table, IndexType.NonClusteredNonUnique, "TransactionFlags");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlQueue_SeqID", idx5, TVF.LockHint.None, new ParameterRestriction("SeqID"));
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlQueue_BatchID", idx6, TVF.LockHint.None, new ParameterRestriction("BatchID"));
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlQueue_TransactionFlags", idx7, TVF.LockHint.None, new ParameterRestriction("TransactionFlags"));
		Table tbl4 = sPSearchDatabaseSchema.AddTable("MSSPostponedQueue", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DocID", SqlDbType.BigInt, nullable: false), new Column("SiteID", SqlDbType.UniqueIdentifier, nullable: false), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("ProcessTime", SqlDbType.DateTime, nullable: false), new Column("InsertTime", SqlDbType.DateTime, nullable: false, "GetUTCDate()", "DF_MSSPostponedQueue_InsertTime"));
		Index idx8 = sPSearchDatabaseSchema.AddIndex("IX_MSSPostponedQueue_DocID", tbl4, IndexType.ClusteredNonUnique, "DocID");
		Index idx9 = sPSearchDatabaseSchema.AddIndex("IX_MSSPostponedQueue_ProcessTime", tbl4, IndexType.NonClusteredNonUnique, FillFactor.Full, "ProcessTime");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSPostponedQueue_DocID", idx8, TVF.LockHint.None, new ParameterRestriction("DocID"));
		sPSearchDatabaseSchema.AddTVF("TVF_MSSPostponedQueue_ProcessTime", idx9, TVF.LockHint.None, new ParameterRestriction("ProcessTime"));
		Table table2 = sPSearchDatabaseSchema.AddTable("MSSCrawlURL", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new IdentityColumn("DocID", SqlDbType.BigInt, "1,1", nullable: false), new Column("Protocol", SqlDbType.NVarChar, 10, nullable: false), new Column("SiteID", SqlDbType.UniqueIdentifier, nullable: false), new Column("ObjectID", SqlDbType.NVarChar, 100, nullable: false), new Column("ParentDocID", SqlDbType.BigInt, nullable: false), new Column("AccessData", SqlDbType.NVarChar, 4000, nullable: true), new Column("RemoteModeHost", SqlDbType.NVarChar, 256, nullable: true), new Column("DeletePending", SqlDbType.TinyInt, nullable: false, "0", "DF_MSSCrawlURL_DeletePending"), new Column("LastTouchedTime", SqlDbType.DateTime, nullable: false, "GetUTCDate()", "DF_MSSCrawlURL_LastTouchedTime"), new Column("DocumentFlags", SqlDbType.Int, nullable: false, "0", "DF_MSSCrawlURL_DocumentFlags"), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: true), new Column("PropMD5", SqlDbType.Int, nullable: true), new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, nullable: true), new Column("ScsClientId", SqlDbType.NVarChar, 4000, nullable: true), new Column("ErrorCode", SqlDbType.Int, nullable: false, "0", "DF_MSSCrawlURL_ErrorCode"), new Column("ErrorCount", SqlDbType.SmallInt, nullable: false, "0", "DF_MSSCrawlURL_ErrorCount"), new Column("ErrorCode_SecurityOnly", SqlDbType.Int, nullable: false, "0", "DF_MSSCrawlURL_ErrorCode_SecurityOnly"), new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, nullable: false, "0", "DF_MSSCrawlURL_ErrorCount_SecurityOnly"), new Column("SecurityID", SqlDbType.UniqueIdentifier, nullable: true), new Column("SDHash", SqlDbType.VarBinary, 32, nullable: true), new Column("ChildrenCount", SqlDbType.Int, nullable: false, "0", "DF_MSSCrawlURL_ChildrenCount"), new Column("LastFetchTime", SqlDbType.DateTime, nullable: false, "1900-01-01", "DF_MSSCrawlURL_LastFetchTime"), new Column("NoIndex", SqlDbType.Bit, nullable: false, "0", "DF_MSSCrawlURL_NoIndex"));
		Index idx10 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlURL_DocID", table2, IndexType.ClusteredUnique, FillFactor.Full, "DocID");
		Index idx11 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlURL_ObjectID", table2, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[1] { "ObjectID" }, null, new string[1] { "DeletePending" });
		Index idx12 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlURL_ParentDocID", table2, IndexType.NonClusteredNonUnique, FillFactor.Default, new string[1] { "ParentDocID" }, null, new string[1] { "DeletePending" });
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlURL_DocID", idx10, TVF.LockHint.None, new ParameterRestriction("DocID"));
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlURL_ObjectID", idx11, TVF.LockHint.None, new ParameterRestriction("ObjectID"), new ParameterRestriction("DeletePending"));
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlURL_ParentDocID", idx12, TVF.LockHint.None, new ParameterRestriction("ParentDocID"), new ParameterRestriction("DeletePending"));
		Table tbl5 = sPSearchDatabaseSchema.AddTable("MSSCrawlURLReport", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DocID", SqlDbType.BigInt, nullable: false), new CollatedColumn("DisplayURL", SqlDbType.NVarChar, 450, "Latin1_General_CI_AS_KS_WS", nullable: false), new CollatedColumn("DisplayURLTail", SqlDbType.NVarChar, 3550, "Latin1_General_CI_AS_KS_WS", nullable: true), new Column("IsDeleted", SqlDbType.Bit, nullable: false, "0", "DF_MSSCrawlURLReport_IsDeleted"), new Column("DeleteReason", SqlDbType.TinyInt, nullable: false, "0", "DF_MSSCrawlURLReport_DeleteReason"), new Column("ErrorCode", SqlDbType.Int, nullable: false, "0", "DF_MSSCrawlURLReport_ErrorCode"), new Column("ErrorCode_SecurityOnly", SqlDbType.Int, nullable: false, "0", "DF_MSSCrawlURLReport_ErrorCode_SecurityOnly"), new Column("ErrorDesc", SqlDbType.NVarChar, 512, nullable: true), new Column("CorrelationID", SqlDbType.UniqueIdentifier, nullable: true), new Column("SPItemModifiedTime", SqlDbType.DateTime, nullable: true), new Column("TimeStamp", SqlDbType.DateTime, nullable: true), new Column("TimeStamp_SecurityOnly", SqlDbType.DateTime, nullable: true));
		Index idx13 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlURLReport_DocID", tbl5, IndexType.ClusteredUnique, "DocID");
		Index idx14 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlURLReport_DisplayURL", tbl5, IndexType.NonClusteredNonUnique, "DisplayURL");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlURLReport_DocID", idx13, TVF.LockHint.None, new ParameterRestriction("DocID"));
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlURLReport_DisplayURL_Nolock", idx14, TVF.LockHint.NoLock, new ParameterRestriction("DisplayURL"));
		Table tbl6 = sPSearchDatabaseSchema.AddTable("MSSCrawlURLLog", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DocID", SqlDbType.BigInt, nullable: false), new Column("SiteID", SqlDbType.UniqueIdentifier, nullable: false), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("ErrorCode", SqlDbType.Int, nullable: false), new Column("ErrorCount", SqlDbType.SmallInt, nullable: false), new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, nullable: false), new Column("ErrorDesc", SqlDbType.NVarChar, 512, nullable: true), new Column("CorrelationID", SqlDbType.UniqueIdentifier, nullable: false), new Column("LogTime", SqlDbType.DateTime, nullable: false, "GetUTCDate()", "DF_MSSCrawlURLLog_LogTime"));
		Index idx15 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlURLLog_DocID", tbl6, IndexType.ClusteredNonUnique, "DocID");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlURLLog_DocID", idx15, TVF.LockHint.None, new ParameterRestriction("DocID"));
		Table tbl7 = sPSearchDatabaseSchema.AddTable("MSSChangeLogCookies", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DocID", SqlDbType.BigInt, nullable: false), new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, nullable: false));
		Index idx16 = sPSearchDatabaseSchema.AddIndex("IX_MSSChangeLogCookies_DocID", tbl7, IndexType.ClusteredUnique, "DocID");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSChangeLogCookies_DocID", idx16, TVF.LockHint.None, new ParameterRestriction("DocID"));
		Table tbl8 = sPSearchDatabaseSchema.AddTable("MSSChangeLogCookiesLog", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("DocID", SqlDbType.BigInt, nullable: false), new Column("ChangeLogCookieOld", SqlDbType.NVarChar, 256, nullable: true), new Column("ChangeLogCookieNew", SqlDbType.NVarChar, 256, nullable: true), new Column("LogTime", SqlDbType.DateTime, nullable: true, "GetUTCDate()", "DF_MSSChangeLogCookiesLog_LogTime"), new Column("ErrorCode", SqlDbType.Int, nullable: false, "0", "DF_MSSChangeLogCookiesLog_ErrorCode"), new Column("Incremental", SqlDbType.Bit, nullable: false, "0", "DF_MSSChangeLogCookiesLog_UseChangeLogCookie"));
		Index idx17 = sPSearchDatabaseSchema.AddIndex("IX_MSSChangeLogCookiesLog_DocID", tbl8, IndexType.ClusteredNonUnique, "DocID");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSChangeLogCookiesLog_DocID", idx17, TVF.LockHint.None, new ParameterRestriction("DocID"));
		Table tbl9 = sPSearchDatabaseSchema.AddTable("MSSCrawlTrace", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Message", SqlDbType.NVarChar, 256, nullable: false), new Column("LogTime", SqlDbType.DateTime, nullable: false, "GetUTCDate()", "DF_MSSCrawlTrace_LogTime"));
		Index idx18 = sPSearchDatabaseSchema.AddIndex("IX_MSSCrawlTrace", tbl9, IndexType.ClusteredNonUnique, FillFactor.Full, "LogTime");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSCrawlTrace_LogTime", idx18, TVF.LockHint.None, new ParameterRestriction("LogTime"));
		Table tbl10 = sPSearchDatabaseSchema.AddTable("MSSConfiguration", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Server", SqlDbType.VarChar, 50, nullable: true), new Column("AssignmentTime", SqlDbType.DateTime, nullable: true), new Column("LastUpdateTime", SqlDbType.DateTime, nullable: true), new Column("ManualAssignment", SqlDbType.Bit, nullable: false, "0", "DF_MSSConfiguration_ManualServerAssignment"), new Column("ContinuousCrawlEnabled", SqlDbType.Bit, nullable: false, "0", "DF_MSSConfiguration_ContinuousCrawlEnabled"));
		Index idx19 = sPSearchDatabaseSchema.AddIndex("IX_MSSConfiguration_Server", tbl10, IndexType.ClusteredNonUnique, "Server");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSConfiguration_Server", idx19, TVF.LockHint.None, new ParameterRestriction("Server"));
		Table tbl11 = sPSearchDatabaseSchema.AddTable("MSSConfiguration2", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("Name", SqlDbType.NVarChar, 300, nullable: false), new Column("Value", SqlDbType.Variant, nullable: true), new Column("LastModified", SqlDbType.DateTime, nullable: false));
		Index idx20 = sPSearchDatabaseSchema.AddIndex("IX_MSSConfiguration2", tbl11, IndexType.ClusteredNonUnique, "Name");
		sPSearchDatabaseSchema.AddTVF("TVF_MSSConfiguration2_Name", idx20, TVF.LockHint.None, new ParameterRestriction("Name"));
		return sPSearchDatabaseSchema;
	}
}
