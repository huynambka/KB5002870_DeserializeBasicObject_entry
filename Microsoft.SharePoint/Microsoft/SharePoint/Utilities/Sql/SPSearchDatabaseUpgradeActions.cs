using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034B1 RID: 13489
	internal class SPSearchDatabaseUpgradeActions
	{
		// Token: 0x0601F7F3 RID: 129011 RVA: 0x00AF1D24 File Offset: 0x00AEFF24
		public static AddIndexToTableUpgradeAction AddMSSCrawlURLReportErrorCodeIndex()
		{
			return new AddIndexToTableUpgradeAction("MSSCrawlURLReport", "IX_MSSCrawlURLReport_ErrorCode", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "ErrorCode" }, null, new string[] { "IsDeleted", "ErrorCode_SecurityOnly" }, null);
		}

		// Token: 0x0601F7F4 RID: 129012 RVA: 0x00AF1D6C File Offset: 0x00AEFF6C
		public static AddColumnsToTableUpgradeAction AddReferenceDocIDColumn()
		{
			Column[] array = new Column[]
			{
				new Column("ReferenceDocID", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSCrawlURL", array);
		}

		// Token: 0x0601F7F5 RID: 129013 RVA: 0x00AF1D9C File Offset: 0x00AEFF9C
		public static AddIndexToTableUpgradeAction AddMSSCrawlURLReferenceDocIdIndex()
		{
			return new AddIndexToTableUpgradeAction("MSSCrawlURL", "IX_MSSCrawlURL_ReferenceDocID", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "ReferenceDocID" }, null, null, null);
		}

		// Token: 0x0601F7F6 RID: 129014 RVA: 0x00AF1DD0 File Offset: 0x00AEFFD0
		public static AddTVFUpgradeAction AddTVFMSSCrawlURLReferenceDocID()
		{
			return new AddTVFUpgradeAction("MSSCrawlURL", "IX_MSSCrawlURL_ReferenceDocID", "TVF_MSSCrawlURL_ReferenceDocID", TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("ReferenceDocID")
			});
		}

		// Token: 0x0601F7F7 RID: 129015 RVA: 0x00AF1E08 File Offset: 0x00AF0008
		public static AddTableValuedTypeUpgradeAction AddDocToCommitTVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("DocsToCommit2", new Column[]
			{
				new Column("SeqID", SqlDbType.BigInt, false),
				new Column("DocId", SqlDbType.BigInt, false),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("LoadTime", SqlDbType.DateTime, false),
				new Column("DocumentFlags", SqlDbType.Int, false),
				new Column("LastModifiedTime", SqlDbType.DateTime, true),
				new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, true),
				new Column("PropMD5", SqlDbType.Int, true),
				new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, true),
				new Column("ScsClientId", SqlDbType.NVarChar, 4000, true),
				new Column("ErrorCode", SqlDbType.Int, false),
				new Column("ErrorCount", SqlDbType.SmallInt, false),
				new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, false),
				new Column("SecurityID", SqlDbType.UniqueIdentifier, true),
				new Column("SDHash", SqlDbType.VarBinary, 32, true),
				new Column("ChildrenCount", SqlDbType.Int, false),
				new Column("DisplayURL", SqlDbType.NVarChar, 4000, false),
				new Column("ErrorDesc", SqlDbType.NVarChar, 512, true),
				new Column("CorrelationID", SqlDbType.UniqueIdentifier, false),
				new Column("SPItemModifiedTime", SqlDbType.DateTime, true),
				new Column("LastFetchTime", SqlDbType.DateTime, false),
				new Column("CrawlRequestTime", SqlDbType.DateTime, false),
				new Column("NoIndex", SqlDbType.Bit, false),
				new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F7F8 RID: 129016 RVA: 0x00AF1FD0 File Offset: 0x00AF01D0
		public static AddIndexToTableUpgradeAction AddMSSCrawlURLReportTimeStampIsDeletedIndex()
		{
			return new AddIndexToTableUpgradeAction("MSSCrawlURLReport", "IX_MSSCrawlURLReport_TimeStamp_IsDeleted", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "TimeStamp", "IsDeleted" }, null, null, null);
		}

		// Token: 0x0601F7F9 RID: 129017 RVA: 0x00AF200C File Offset: 0x00AF020C
		public static AddIndexToTableUpgradeAction AddMSSChangeLogCookiesLogLogTimeIndex()
		{
			return new AddIndexToTableUpgradeAction("MSSChangeLogCookiesLog", "IX_MSSChangeLogCookiesLog_LogTime", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "LogTime" }, null, null, null);
		}

		// Token: 0x0601F7FA RID: 129018 RVA: 0x00AF2040 File Offset: 0x00AF0240
		public static AddIndexToTableUpgradeAction AddMSSCrawlURLLogLogTimeIndex()
		{
			return new AddIndexToTableUpgradeAction("MSSCrawlURLLog", "IX_MSSCrawlURLLog_LogTime", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "LogTime" }, null, null, null);
		}

		// Token: 0x0601F7FB RID: 129019 RVA: 0x00AF2074 File Offset: 0x00AF0274
		public static AddIndexToTableUpgradeAction AddMSSCrawlQueueDocIDIndex()
		{
			return new AddIndexToTableUpgradeAction("MSSCrawlQueue", "IX_MSSCrawlQueue_DocID", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "DocID" }, null, null, null);
		}

		// Token: 0x0601F7FC RID: 129020 RVA: 0x00AF20A5 File Offset: 0x00AF02A5
		public static UpdateColumnSizeUpgradeAction ResizeObjectIDColMSSCrawlUrl()
		{
			return new UpdateColumnSizeUpgradeAction("MSSCrawlURL", "ObjectID", 125);
		}

		// Token: 0x0601F7FD RID: 129021 RVA: 0x00AF20B8 File Offset: 0x00AF02B8
		public static UpdateColumnSizeUpgradeAction ResizeObjectIDColMSSCrawlLinks()
		{
			return new UpdateColumnSizeUpgradeAction("MSSCrawlLinks", "ObjectID", 125);
		}

		// Token: 0x0601F7FE RID: 129022 RVA: 0x00AF20CC File Offset: 0x00AF02CC
		public static AddTableValuedTypeUpgradeAction AddCrawlLinksTVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("CrawlLinks2", new Column[]
			{
				new Column("Protocol", SqlDbType.NVarChar, 10, false),
				new Column("TenantID", SqlDbType.UniqueIdentifier, false),
				new Column("SiteID", SqlDbType.UniqueIdentifier, false),
				new Column("ObjectID", SqlDbType.NVarChar, 125, false),
				new Column("ParentObjectID", SqlDbType.NVarChar, 125, true),
				new Column("AccessData", SqlDbType.NVarChar, 4000, true),
				new Column("RemoteModeHost", SqlDbType.NVarChar, 256, true),
				new Column("LastModifiedTime", SqlDbType.DateTime, true),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("CachedBlob", SqlDbType.VarBinary, -1, true),
				new Column("DeleteReason", SqlDbType.TinyInt, false),
				new Column("ChangeTime", SqlDbType.DateTime, true),
				new Column("ChangeRetrievedTime", SqlDbType.DateTime, true),
				new Column("CrawlRequestTime", SqlDbType.DateTime, false),
				new CollatedColumn("DisplayURL", SqlDbType.NVarChar, 450, "Latin1_General_CI_AS_KS_WS", false)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F7FF RID: 129023 RVA: 0x00AF2200 File Offset: 0x00AF0400
		public static AddColumnsToTableUpgradeAction AddHadWarningColumn()
		{
			Column[] array = new Column[]
			{
				new Column("HadWarning", SqlDbType.Bit, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSCrawlURLReport", array);
		}

		// Token: 0x0601F800 RID: 129024 RVA: 0x00AF2230 File Offset: 0x00AF0430
		public static AddTableValuedTypeUpgradeAction AddBigIntArrayType()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("BigIntArray", new Column[]
			{
				new Column("ID", SqlDbType.BigInt, false)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F801 RID: 129025 RVA: 0x00AF2268 File Offset: 0x00AF0468
		public static AddColumnsToTableUpgradeAction AddEventIDToMSSCrawlQueue()
		{
			Column[] array = new Column[]
			{
				new Column("EventID", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSCrawlQueue", array);
		}

		// Token: 0x0601F802 RID: 129026 RVA: 0x00AF2298 File Offset: 0x00AF0498
		public static AddColumnsToTableUpgradeAction AddEventIDToMSSCrawlURLLog()
		{
			Column[] array = new Column[]
			{
				new Column("EventID", SqlDbType.BigInt, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSCrawlURLLog", array);
		}

		// Token: 0x0601F803 RID: 129027 RVA: 0x00AF22C8 File Offset: 0x00AF04C8
		public static AddTableValuedTypeUpgradeAction AddCrawlLinks3TVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("CrawlLinks3", new Column[]
			{
				new Column("Protocol", SqlDbType.NVarChar, 10, false),
				new Column("TenantID", SqlDbType.UniqueIdentifier, false),
				new Column("SiteID", SqlDbType.UniqueIdentifier, false),
				new Column("ObjectID", SqlDbType.NVarChar, 125, false),
				new Column("ParentObjectID", SqlDbType.NVarChar, 125, true),
				new Column("AccessData", SqlDbType.NVarChar, 4000, true),
				new Column("RemoteModeHost", SqlDbType.NVarChar, 256, true),
				new Column("LastModifiedTime", SqlDbType.DateTime, true),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("CachedBlob", SqlDbType.VarBinary, -1, true),
				new Column("DeleteReason", SqlDbType.TinyInt, false),
				new Column("ChangeTime", SqlDbType.DateTime, true),
				new Column("ChangeRetrievedTime", SqlDbType.DateTime, true),
				new Column("CrawlRequestTime", SqlDbType.DateTime, false),
				new CollatedColumn("DisplayURL", SqlDbType.NVarChar, 450, "Latin1_General_CI_AS_KS_WS", false),
				new Column("EventID", SqlDbType.BigInt, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F804 RID: 129028 RVA: 0x00AF240C File Offset: 0x00AF060C
		public static AddTableValuedTypeUpgradeAction AddDocsToCommit3TVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("DocsToCommit3", new Column[]
			{
				new Column("SeqID", SqlDbType.BigInt, false),
				new Column("DocId", SqlDbType.BigInt, false),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("LoadTime", SqlDbType.DateTime, false),
				new Column("DocumentFlags", SqlDbType.Int, false),
				new Column("LastModifiedTime", SqlDbType.DateTime, true),
				new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, true),
				new Column("PropMD5", SqlDbType.Int, true),
				new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, true),
				new Column("ScsClientId", SqlDbType.NVarChar, 4000, true),
				new Column("ErrorCode", SqlDbType.Int, false),
				new Column("ErrorCount", SqlDbType.SmallInt, false),
				new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, false),
				new Column("SecurityID", SqlDbType.UniqueIdentifier, true),
				new Column("SDHash", SqlDbType.VarBinary, 32, true),
				new Column("ChildrenCount", SqlDbType.Int, false),
				new Column("DisplayURL", SqlDbType.NVarChar, 4000, false),
				new Column("ErrorDesc", SqlDbType.NVarChar, 512, true),
				new Column("CorrelationID", SqlDbType.UniqueIdentifier, false),
				new Column("SPItemModifiedTime", SqlDbType.DateTime, true),
				new Column("LastFetchTime", SqlDbType.DateTime, false),
				new Column("CrawlRequestTime", SqlDbType.DateTime, false),
				new Column("NoIndex", SqlDbType.Bit, false),
				new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, true),
				new Column("EventID", SqlDbType.BigInt, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F805 RID: 129029 RVA: 0x00AF25E4 File Offset: 0x00AF07E4
		public static AddColumnsToTableUpgradeAction AddIgnoreLinksToMSSCrawlURL()
		{
			Column[] array = new Column[]
			{
				new Column("IgnoreLinks", SqlDbType.Bit, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSCrawlURL", array);
		}

		// Token: 0x0601F806 RID: 129030 RVA: 0x00AF2614 File Offset: 0x00AF0814
		public static AddIndexToTableUpgradeAction AddMSSCrawlQueueBatchIDDuplicatesIndex()
		{
			return new AddIndexToTableUpgradeAction("MSSCrawlQueue", "IX_MSSCrawlQueue_BatchIDDuplicates", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "BatchID" }, null, new string[] { "SeqID", "DocID", "TransactionFlags" }, null);
		}

		// Token: 0x0601F807 RID: 129031 RVA: 0x00AF2664 File Offset: 0x00AF0864
		public static AddColumnsToTableUpgradeAction AddMssCrawlURLPropertiesForVroomIDs()
		{
			Column[] array = new Column[]
			{
				new Column("WebID", SqlDbType.UniqueIdentifier, true),
				new Column("ListID", SqlDbType.UniqueIdentifier, true),
				new Column("UniqueID", SqlDbType.UniqueIdentifier, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSCrawlURL", array);
		}

		// Token: 0x0601F808 RID: 129032 RVA: 0x00AF26B8 File Offset: 0x00AF08B8
		public static AddTableValuedTypeUpgradeAction AddDocsToCommit4TVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("DocsToCommit4", new Column[]
			{
				new Column("SeqID", SqlDbType.BigInt, false),
				new Column("DocId", SqlDbType.BigInt, false),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("LoadTime", SqlDbType.DateTime, false),
				new Column("DocumentFlags", SqlDbType.Int, false),
				new Column("LastModifiedTime", SqlDbType.DateTime, true),
				new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, true),
				new Column("PropMD5", SqlDbType.Int, true),
				new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, true),
				new Column("ScsClientId", SqlDbType.NVarChar, 4000, true),
				new Column("ErrorCode", SqlDbType.Int, false),
				new Column("ErrorCount", SqlDbType.SmallInt, false),
				new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, false),
				new Column("SecurityID", SqlDbType.UniqueIdentifier, true),
				new Column("SDHash", SqlDbType.VarBinary, 32, true),
				new Column("ChildrenCount", SqlDbType.Int, false),
				new Column("DisplayURL", SqlDbType.NVarChar, 4000, false),
				new Column("ErrorDesc", SqlDbType.NVarChar, 512, true),
				new Column("CorrelationID", SqlDbType.UniqueIdentifier, false),
				new Column("SPItemModifiedTime", SqlDbType.DateTime, true),
				new Column("LastFetchTime", SqlDbType.DateTime, false),
				new Column("CrawlRequestTime", SqlDbType.DateTime, false),
				new Column("NoIndex", SqlDbType.Bit, false),
				new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, true),
				new Column("EventID", SqlDbType.BigInt, true),
				new Column("WebID", SqlDbType.UniqueIdentifier, true),
				new Column("ListID", SqlDbType.UniqueIdentifier, true),
				new Column("UniqueID", SqlDbType.UniqueIdentifier, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F809 RID: 129033 RVA: 0x00AF28C4 File Offset: 0x00AF0AC4
		public static AddTableValuedTypeUpgradeAction AddDocsToCommit5TVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("DocsToCommit5", new Column[]
			{
				new Column("SeqID", SqlDbType.BigInt, false),
				new Column("DocId", SqlDbType.BigInt, false),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("LoadTime", SqlDbType.DateTime, false),
				new Column("DocumentFlags", SqlDbType.Int, false),
				new Column("LastModifiedTime", SqlDbType.DateTime, true),
				new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, true),
				new Column("PropMD5", SqlDbType.Int, true),
				new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, true),
				new Column("ScsClientId", SqlDbType.NVarChar, 4000, true),
				new Column("ErrorCode", SqlDbType.Int, false),
				new Column("ErrorCount", SqlDbType.SmallInt, false),
				new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, false),
				new Column("SecurityID", SqlDbType.UniqueIdentifier, true),
				new Column("SDHash", SqlDbType.VarBinary, 32, true),
				new Column("ChildrenCount", SqlDbType.Int, false),
				new Column("DisplayURL", SqlDbType.NVarChar, 4000, false),
				new Column("ErrorDesc", SqlDbType.NVarChar, 512, true),
				new Column("CorrelationID", SqlDbType.UniqueIdentifier, false),
				new Column("SPItemModifiedTime", SqlDbType.DateTime, true),
				new Column("LastFetchTime", SqlDbType.DateTime, false),
				new Column("CrawlRequestTime", SqlDbType.DateTime, false),
				new Column("NoIndex", SqlDbType.Bit, false),
				new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, true),
				new Column("EventID", SqlDbType.BigInt, true),
				new Column("WebID", SqlDbType.UniqueIdentifier, true),
				new Column("ListID", SqlDbType.UniqueIdentifier, true),
				new Column("UniqueID", SqlDbType.UniqueIdentifier, true),
				new Column("ChangeTime", SqlDbType.DateTime, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F80A RID: 129034 RVA: 0x00AF2AE0 File Offset: 0x00AF0CE0
		public static AddColumnsToTableUpgradeAction AddChangeTimeToMssPostponedQueue()
		{
			Column[] array = new Column[]
			{
				new Column("ChangeTime", SqlDbType.DateTime, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSPostponedQueue", array);
		}

		// Token: 0x0601F80B RID: 129035 RVA: 0x00AF2B10 File Offset: 0x00AF0D10
		public static AddColumnsToTableUpgradeAction AddPriorityToMssCrawlQueue()
		{
			Column[] array = new Column[]
			{
				new Column("Priority", SqlDbType.TinyInt, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSCrawlQueue", array);
		}

		// Token: 0x0601F80C RID: 129036 RVA: 0x00AF2B44 File Offset: 0x00AF0D44
		public static AddColumnsToTableUpgradeAction AddPriorityToMssPostponedQueue()
		{
			Column[] array = new Column[]
			{
				new Column("Priority", SqlDbType.TinyInt, true)
			};
			return new AddColumnsToTableUpgradeAction("MSSPostponedQueue", array);
		}

		// Token: 0x0601F80D RID: 129037 RVA: 0x00AF2B78 File Offset: 0x00AF0D78
		public static AddTableValuedTypeUpgradeAction AddDocsToCommit6TVP()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("DocsToCommit6", new Column[]
			{
				new Column("SeqID", SqlDbType.BigInt, false),
				new Column("DocId", SqlDbType.BigInt, false),
				new Column("TransactionFlags", SqlDbType.Int, false),
				new Column("LoadTime", SqlDbType.DateTime, false),
				new Column("DocumentFlags", SqlDbType.Int, false),
				new Column("LastModifiedTime", SqlDbType.DateTime, true),
				new Column("ChangeLogCookie", SqlDbType.NVarChar, 256, true),
				new Column("PropMD5", SqlDbType.Int, true),
				new Column("ScsIndexTypeName", SqlDbType.NVarChar, 100, true),
				new Column("ScsClientId", SqlDbType.NVarChar, 4000, true),
				new Column("ErrorCode", SqlDbType.Int, false),
				new Column("ErrorCount", SqlDbType.SmallInt, false),
				new Column("ErrorCount_SecurityOnly", SqlDbType.SmallInt, false),
				new Column("SecurityID", SqlDbType.UniqueIdentifier, true),
				new Column("SDHash", SqlDbType.VarBinary, 32, true),
				new Column("ChildrenCount", SqlDbType.Int, false),
				new Column("DisplayURL", SqlDbType.NVarChar, 4000, false),
				new Column("ErrorDesc", SqlDbType.NVarChar, 512, true),
				new Column("CorrelationID", SqlDbType.UniqueIdentifier, false),
				new Column("SPItemModifiedTime", SqlDbType.DateTime, true),
				new Column("LastFetchTime", SqlDbType.DateTime, false),
				new Column("CrawlRequestTime", SqlDbType.DateTime, false),
				new Column("NoIndex", SqlDbType.Bit, false),
				new Column("ReferenceObjectID", SqlDbType.NVarChar, 4000, true),
				new Column("EventID", SqlDbType.BigInt, true),
				new Column("WebID", SqlDbType.UniqueIdentifier, true),
				new Column("ListID", SqlDbType.UniqueIdentifier, true),
				new Column("UniqueID", SqlDbType.UniqueIdentifier, true),
				new Column("ChangeTime", SqlDbType.DateTime, true),
				new Column("Priority", SqlDbType.TinyInt, true)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F80E RID: 129038 RVA: 0x00AF2DA4 File Offset: 0x00AF0FA4
		public static AddTableValuedTypeUpgradeAction AddGuidArrayType()
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter("GuidArray", new Column[]
			{
				new Column("TenantID", SqlDbType.UniqueIdentifier, false)
			});
			return new AddTableValuedTypeUpgradeAction(tableValuedParameter);
		}

		// Token: 0x0601F80F RID: 129039 RVA: 0x00AF2DDC File Offset: 0x00AF0FDC
		public static AddTableUpgradeAction AddMssFastChangingDocumentsTable()
		{
			Table table = new Table("MSSFastChangingDocuments", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SiteId", SqlDbType.UniqueIdentifier, false),
				new Column("TypeOfChange", SqlDbType.TinyInt, false),
				new Column("ObjectID", SqlDbType.NVarChar, 125, false),
				new Column("AccessData", SqlDbType.NVarChar, 4000, true),
				new Column("CreatedTime", SqlDbType.DateTime, false, "GETUTCDATE()")
			});
			Index index = new Index("IX_MSSFastChangingDocuments", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "ObjectID", "CreatedTime" });
			table.Indicies.Add(index.Name, index);
			return new AddTableUpgradeAction(table);
		}
	}
}
