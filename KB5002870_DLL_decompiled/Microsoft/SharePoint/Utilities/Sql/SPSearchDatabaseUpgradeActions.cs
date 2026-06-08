using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class SPSearchDatabaseUpgradeActions
{
	public static AddIndexToTableUpgradeAction AddMSSCrawlURLReportErrorCodeIndex()
	{
		return new AddIndexToTableUpgradeAction("MSSCrawlURLReport", "IX_MSSCrawlURLReport_ErrorCode", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "ErrorCode" }, null, new string[2] { "IsDeleted", "ErrorCode_SecurityOnly" }, null);
	}

	public static AddColumnsToTableUpgradeAction AddReferenceDocIDColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("ReferenceDocID", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSCrawlURL", columns);
	}

	public static AddIndexToTableUpgradeAction AddMSSCrawlURLReferenceDocIdIndex()
	{
		return new AddIndexToTableUpgradeAction("MSSCrawlURL", "IX_MSSCrawlURL_ReferenceDocID", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "ReferenceDocID" }, null, null, null);
	}

	public static AddTVFUpgradeAction AddTVFMSSCrawlURLReferenceDocID()
	{
		return new AddTVFUpgradeAction("MSSCrawlURL", "IX_MSSCrawlURL_ReferenceDocID", "TVF_MSSCrawlURL_ReferenceDocID", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("ReferenceDocID"));
	}

	public static AddTableValuedTypeUpgradeAction AddDocToCommitTVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("DocsToCommit2", new Column("SeqID", SqlDbType.BigInt, nullable: false), new Column("DocId", SqlDbType.BigInt, nullable: false), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("LoadTime", SqlDbType.DateTime, nullable: false), new Column("DocumentFlags", SqlDbType.Int, nullable: false), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: true), new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, nullable: true), new Column("PropMD5", SqlDbType.Int, nullable: true), new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, nullable: true), new Column("ScsClientId", SqlDbType.NVarChar, 4000, nullable: true), new Column("ErrorCode", SqlDbType.Int, nullable: false), new Column("ErrorCount", SqlDbType.SmallInt, nullable: false), new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, nullable: false), new Column("SecurityID", SqlDbType.UniqueIdentifier, nullable: true), new Column("SDHash", SqlDbType.VarBinary, 32, nullable: true), new Column("ChildrenCount", SqlDbType.Int, nullable: false), new Column("DisplayURL", SqlDbType.NVarChar, 4000, nullable: false), new Column("ErrorDesc", SqlDbType.NVarChar, 512, nullable: true), new Column("CorrelationID", SqlDbType.UniqueIdentifier, nullable: false), new Column("SPItemModifiedTime", SqlDbType.DateTime, nullable: true), new Column("LastFetchTime", SqlDbType.DateTime, nullable: false), new Column("CrawlRequestTime", SqlDbType.DateTime, nullable: false), new Column("NoIndex", SqlDbType.Bit, nullable: false), new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddIndexToTableUpgradeAction AddMSSCrawlURLReportTimeStampIsDeletedIndex()
	{
		return new AddIndexToTableUpgradeAction("MSSCrawlURLReport", "IX_MSSCrawlURLReport_TimeStamp_IsDeleted", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[2] { "TimeStamp", "IsDeleted" }, null, null, null);
	}

	public static AddIndexToTableUpgradeAction AddMSSChangeLogCookiesLogLogTimeIndex()
	{
		return new AddIndexToTableUpgradeAction("MSSChangeLogCookiesLog", "IX_MSSChangeLogCookiesLog_LogTime", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "LogTime" }, null, null, null);
	}

	public static AddIndexToTableUpgradeAction AddMSSCrawlURLLogLogTimeIndex()
	{
		return new AddIndexToTableUpgradeAction("MSSCrawlURLLog", "IX_MSSCrawlURLLog_LogTime", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "LogTime" }, null, null, null);
	}

	public static AddIndexToTableUpgradeAction AddMSSCrawlQueueDocIDIndex()
	{
		return new AddIndexToTableUpgradeAction("MSSCrawlQueue", "IX_MSSCrawlQueue_DocID", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "DocID" }, null, null, null);
	}

	public static UpdateColumnSizeUpgradeAction ResizeObjectIDColMSSCrawlUrl()
	{
		return new UpdateColumnSizeUpgradeAction("MSSCrawlURL", "ObjectID", 125);
	}

	public static UpdateColumnSizeUpgradeAction ResizeObjectIDColMSSCrawlLinks()
	{
		return new UpdateColumnSizeUpgradeAction("MSSCrawlLinks", "ObjectID", 125);
	}

	public static AddTableValuedTypeUpgradeAction AddCrawlLinksTVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("CrawlLinks2", new Column("Protocol", SqlDbType.NVarChar, 10, nullable: false), new Column("TenantID", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteID", SqlDbType.UniqueIdentifier, nullable: false), new Column("ObjectID", SqlDbType.NVarChar, 125, nullable: false), new Column("ParentObjectID", SqlDbType.NVarChar, 125, nullable: true), new Column("AccessData", SqlDbType.NVarChar, 4000, nullable: true), new Column("RemoteModeHost", SqlDbType.NVarChar, 256, nullable: true), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: true), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("CachedBlob", SqlDbType.VarBinary, -1, nullable: true), new Column("DeleteReason", SqlDbType.TinyInt, nullable: false), new Column("ChangeTime", SqlDbType.DateTime, nullable: true), new Column("ChangeRetrievedTime", SqlDbType.DateTime, nullable: true), new Column("CrawlRequestTime", SqlDbType.DateTime, nullable: false), new CollatedColumn("DisplayURL", SqlDbType.NVarChar, 450, "Latin1_General_CI_AS_KS_WS", nullable: false));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddColumnsToTableUpgradeAction AddHadWarningColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("HadWarning", SqlDbType.Bit, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSCrawlURLReport", columns);
	}

	public static AddTableValuedTypeUpgradeAction AddBigIntArrayType()
	{
		TableValuedParameter tvp = new TableValuedParameter("BigIntArray", new Column("ID", SqlDbType.BigInt, nullable: false));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddColumnsToTableUpgradeAction AddEventIDToMSSCrawlQueue()
	{
		Column[] columns = new Column[1]
		{
			new Column("EventID", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSCrawlQueue", columns);
	}

	public static AddColumnsToTableUpgradeAction AddEventIDToMSSCrawlURLLog()
	{
		Column[] columns = new Column[1]
		{
			new Column("EventID", SqlDbType.BigInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSCrawlURLLog", columns);
	}

	public static AddTableValuedTypeUpgradeAction AddCrawlLinks3TVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("CrawlLinks3", new Column("Protocol", SqlDbType.NVarChar, 10, nullable: false), new Column("TenantID", SqlDbType.UniqueIdentifier, nullable: false), new Column("SiteID", SqlDbType.UniqueIdentifier, nullable: false), new Column("ObjectID", SqlDbType.NVarChar, 125, nullable: false), new Column("ParentObjectID", SqlDbType.NVarChar, 125, nullable: true), new Column("AccessData", SqlDbType.NVarChar, 4000, nullable: true), new Column("RemoteModeHost", SqlDbType.NVarChar, 256, nullable: true), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: true), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("CachedBlob", SqlDbType.VarBinary, -1, nullable: true), new Column("DeleteReason", SqlDbType.TinyInt, nullable: false), new Column("ChangeTime", SqlDbType.DateTime, nullable: true), new Column("ChangeRetrievedTime", SqlDbType.DateTime, nullable: true), new Column("CrawlRequestTime", SqlDbType.DateTime, nullable: false), new CollatedColumn("DisplayURL", SqlDbType.NVarChar, 450, "Latin1_General_CI_AS_KS_WS", nullable: false), new Column("EventID", SqlDbType.BigInt, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableValuedTypeUpgradeAction AddDocsToCommit3TVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("DocsToCommit3", new Column("SeqID", SqlDbType.BigInt, nullable: false), new Column("DocId", SqlDbType.BigInt, nullable: false), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("LoadTime", SqlDbType.DateTime, nullable: false), new Column("DocumentFlags", SqlDbType.Int, nullable: false), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: true), new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, nullable: true), new Column("PropMD5", SqlDbType.Int, nullable: true), new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, nullable: true), new Column("ScsClientId", SqlDbType.NVarChar, 4000, nullable: true), new Column("ErrorCode", SqlDbType.Int, nullable: false), new Column("ErrorCount", SqlDbType.SmallInt, nullable: false), new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, nullable: false), new Column("SecurityID", SqlDbType.UniqueIdentifier, nullable: true), new Column("SDHash", SqlDbType.VarBinary, 32, nullable: true), new Column("ChildrenCount", SqlDbType.Int, nullable: false), new Column("DisplayURL", SqlDbType.NVarChar, 4000, nullable: false), new Column("ErrorDesc", SqlDbType.NVarChar, 512, nullable: true), new Column("CorrelationID", SqlDbType.UniqueIdentifier, nullable: false), new Column("SPItemModifiedTime", SqlDbType.DateTime, nullable: true), new Column("LastFetchTime", SqlDbType.DateTime, nullable: false), new Column("CrawlRequestTime", SqlDbType.DateTime, nullable: false), new Column("NoIndex", SqlDbType.Bit, nullable: false), new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, nullable: true), new Column("EventID", SqlDbType.BigInt, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddColumnsToTableUpgradeAction AddIgnoreLinksToMSSCrawlURL()
	{
		Column[] columns = new Column[1]
		{
			new Column("IgnoreLinks", SqlDbType.Bit, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSCrawlURL", columns);
	}

	public static AddIndexToTableUpgradeAction AddMSSCrawlQueueBatchIDDuplicatesIndex()
	{
		return new AddIndexToTableUpgradeAction("MSSCrawlQueue", "IX_MSSCrawlQueue_BatchIDDuplicates", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "BatchID" }, null, new string[3] { "SeqID", "DocID", "TransactionFlags" }, null);
	}

	public static AddColumnsToTableUpgradeAction AddMssCrawlURLPropertiesForVroomIDs()
	{
		Column[] columns = new Column[3]
		{
			new Column("WebID", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("ListID", SqlDbType.UniqueIdentifier, nullable: true),
			new Column("UniqueID", SqlDbType.UniqueIdentifier, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSCrawlURL", columns);
	}

	public static AddTableValuedTypeUpgradeAction AddDocsToCommit4TVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("DocsToCommit4", new Column("SeqID", SqlDbType.BigInt, nullable: false), new Column("DocId", SqlDbType.BigInt, nullable: false), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("LoadTime", SqlDbType.DateTime, nullable: false), new Column("DocumentFlags", SqlDbType.Int, nullable: false), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: true), new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, nullable: true), new Column("PropMD5", SqlDbType.Int, nullable: true), new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, nullable: true), new Column("ScsClientId", SqlDbType.NVarChar, 4000, nullable: true), new Column("ErrorCode", SqlDbType.Int, nullable: false), new Column("ErrorCount", SqlDbType.SmallInt, nullable: false), new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, nullable: false), new Column("SecurityID", SqlDbType.UniqueIdentifier, nullable: true), new Column("SDHash", SqlDbType.VarBinary, 32, nullable: true), new Column("ChildrenCount", SqlDbType.Int, nullable: false), new Column("DisplayURL", SqlDbType.NVarChar, 4000, nullable: false), new Column("ErrorDesc", SqlDbType.NVarChar, 512, nullable: true), new Column("CorrelationID", SqlDbType.UniqueIdentifier, nullable: false), new Column("SPItemModifiedTime", SqlDbType.DateTime, nullable: true), new Column("LastFetchTime", SqlDbType.DateTime, nullable: false), new Column("CrawlRequestTime", SqlDbType.DateTime, nullable: false), new Column("NoIndex", SqlDbType.Bit, nullable: false), new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, nullable: true), new Column("EventID", SqlDbType.BigInt, nullable: true), new Column("WebID", SqlDbType.UniqueIdentifier, nullable: true), new Column("ListID", SqlDbType.UniqueIdentifier, nullable: true), new Column("UniqueID", SqlDbType.UniqueIdentifier, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableValuedTypeUpgradeAction AddDocsToCommit5TVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("DocsToCommit5", new Column("SeqID", SqlDbType.BigInt, nullable: false), new Column("DocId", SqlDbType.BigInt, nullable: false), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("LoadTime", SqlDbType.DateTime, nullable: false), new Column("DocumentFlags", SqlDbType.Int, nullable: false), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: true), new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, nullable: true), new Column("PropMD5", SqlDbType.Int, nullable: true), new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, nullable: true), new Column("ScsClientId", SqlDbType.NVarChar, 4000, nullable: true), new Column("ErrorCode", SqlDbType.Int, nullable: false), new Column("ErrorCount", SqlDbType.SmallInt, nullable: false), new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, nullable: false), new Column("SecurityID", SqlDbType.UniqueIdentifier, nullable: true), new Column("SDHash", SqlDbType.VarBinary, 32, nullable: true), new Column("ChildrenCount", SqlDbType.Int, nullable: false), new Column("DisplayURL", SqlDbType.NVarChar, 4000, nullable: false), new Column("ErrorDesc", SqlDbType.NVarChar, 512, nullable: true), new Column("CorrelationID", SqlDbType.UniqueIdentifier, nullable: false), new Column("SPItemModifiedTime", SqlDbType.DateTime, nullable: true), new Column("LastFetchTime", SqlDbType.DateTime, nullable: false), new Column("CrawlRequestTime", SqlDbType.DateTime, nullable: false), new Column("NoIndex", SqlDbType.Bit, nullable: false), new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, nullable: true), new Column("EventID", SqlDbType.BigInt, nullable: true), new Column("WebID", SqlDbType.UniqueIdentifier, nullable: true), new Column("ListID", SqlDbType.UniqueIdentifier, nullable: true), new Column("UniqueID", SqlDbType.UniqueIdentifier, nullable: true), new Column("ChangeTime", SqlDbType.DateTime, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddColumnsToTableUpgradeAction AddChangeTimeToMssPostponedQueue()
	{
		Column[] columns = new Column[1]
		{
			new Column("ChangeTime", SqlDbType.DateTime, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSPostponedQueue", columns);
	}

	public static AddColumnsToTableUpgradeAction AddPriorityToMssCrawlQueue()
	{
		Column[] columns = new Column[1]
		{
			new Column("Priority", SqlDbType.TinyInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSCrawlQueue", columns);
	}

	public static AddColumnsToTableUpgradeAction AddPriorityToMssPostponedQueue()
	{
		Column[] columns = new Column[1]
		{
			new Column("Priority", SqlDbType.TinyInt, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("MSSPostponedQueue", columns);
	}

	public static AddTableValuedTypeUpgradeAction AddDocsToCommit6TVP()
	{
		TableValuedParameter tvp = new TableValuedParameter("DocsToCommit6", new Column("SeqID", SqlDbType.BigInt, nullable: false), new Column("DocId", SqlDbType.BigInt, nullable: false), new Column("TransactionFlags", SqlDbType.Int, nullable: false), new Column("LoadTime", SqlDbType.DateTime, nullable: false), new Column("DocumentFlags", SqlDbType.Int, nullable: false), new Column("LastModifiedTime", SqlDbType.DateTime, nullable: true), new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, nullable: true), new Column("PropMD5", SqlDbType.Int, nullable: true), new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, nullable: true), new Column("ScsClientId", SqlDbType.NVarChar, 4000, nullable: true), new Column("ErrorCode", SqlDbType.Int, nullable: false), new Column("ErrorCount", SqlDbType.SmallInt, nullable: false), new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, nullable: false), new Column("SecurityID", SqlDbType.UniqueIdentifier, nullable: true), new Column("SDHash", SqlDbType.VarBinary, 32, nullable: true), new Column("ChildrenCount", SqlDbType.Int, nullable: false), new Column("DisplayURL", SqlDbType.NVarChar, 4000, nullable: false), new Column("ErrorDesc", SqlDbType.NVarChar, 512, nullable: true), new Column("CorrelationID", SqlDbType.UniqueIdentifier, nullable: false), new Column("SPItemModifiedTime", SqlDbType.DateTime, nullable: true), new Column("LastFetchTime", SqlDbType.DateTime, nullable: false), new Column("CrawlRequestTime", SqlDbType.DateTime, nullable: false), new Column("NoIndex", SqlDbType.Bit, nullable: false), new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, nullable: true), new Column("EventID", SqlDbType.BigInt, nullable: true), new Column("WebID", SqlDbType.UniqueIdentifier, nullable: true), new Column("ListID", SqlDbType.UniqueIdentifier, nullable: true), new Column("UniqueID", SqlDbType.UniqueIdentifier, nullable: true), new Column("ChangeTime", SqlDbType.DateTime, nullable: true), new Column("Priority", SqlDbType.TinyInt, nullable: true));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableValuedTypeUpgradeAction AddGuidArrayType()
	{
		TableValuedParameter tvp = new TableValuedParameter("GuidArray", new Column("TenantID", SqlDbType.UniqueIdentifier, nullable: false));
		return new AddTableValuedTypeUpgradeAction(tvp);
	}

	public static AddTableUpgradeAction AddMssFastChangingDocumentsTable()
	{
		Table table = new Table("MSSFastChangingDocuments", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[5]
		{
			new Column("SiteId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("TypeOfChange", SqlDbType.TinyInt, nullable: false),
			new Column("ObjectID", SqlDbType.NVarChar, 125, nullable: false),
			new Column("AccessData", SqlDbType.NVarChar, 4000, nullable: true),
			new Column("CreatedTime", SqlDbType.DateTime, nullable: false, "GETUTCDATE()")
		});
		Index index = new Index("IX_MSSFastChangingDocuments", table, IndexType.ClusteredUnique, FillFactor.Full, new string[2] { "ObjectID", "CreatedTime" });
		table.Indicies.Add(index.Name, index);
		return new AddTableUpgradeAction(table);
	}
}
