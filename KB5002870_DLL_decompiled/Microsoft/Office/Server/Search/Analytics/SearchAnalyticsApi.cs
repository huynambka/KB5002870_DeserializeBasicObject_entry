using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.ContentPushStore;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SearchAnalyticsApi
{
	private sealed class LinksStoreComparer : IComparer<LinksStore>
	{
		public int Compare(LinksStore x, LinksStore y)
		{
			return string.Compare(x.Id.ToString(), y.Id.ToString());
		}
	}

	internal const int BucketCount = 4096;

	private SearchServiceApplication searchApp;

	private SearchAnalyticsSettings settings;

	private DateTime lastGetDBInstanceCall;

	private readonly TimeSpan maxInactiveWithoutRefreshing = TimeSpan.FromMinutes(1.0);

	internal Microsoft.Office.Server.Search.Analytics.SignalStore.SignalStore SignalStore { get; private set; }

	internal Microsoft.Office.Server.Search.Analytics.ContentPushStore.ContentPushStore ContentPushStore { get; private set; }

	public SearchAnalyticsApi(SearchServiceApplication searchApplication)
	{
		searchApp = searchApplication;
		settings = new SearchAnalyticsSettings(searchApp);
		lastGetDBInstanceCall = DateTime.UtcNow;
		SignalStoreDbCollection signalStoreDbColl = new SignalStoreDbCollection(new List<AbstractSignalStorePartitionCollection>
		{
			new AnalyticsReportingStoreCollectionWrapper(searchApp.AnalyticsReportingStores)
		});
		SignalStore = new Microsoft.Office.Server.Search.Analytics.SignalStore.SignalStore(signalStoreDbColl);
		LinksStoreCollection linksStores = searchApp.LinksStores;
		Func<ushort, SearchLinksDatabase> getDbInstance = (ushort x) => GetDBInstance(x);
		ContentPushStore = new Microsoft.Office.Server.Search.Analytics.ContentPushStore.ContentPushStore(linksStores, getDbInstance);
	}

	private SearchLinksDatabase GetDBInstance(ushort partitionBucket, bool refreshIfNeeded = true)
	{
		SearchLinksDatabase searchLinksDatabase = null;
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow - lastGetDBInstanceCall > maxInactiveWithoutRefreshing)
		{
			settings.Refresh();
		}
		lastGetDBInstanceCall = utcNow;
		Guid partition;
		try
		{
			partition = settings.GetPartition(partitionBucket);
		}
		catch (IndexOutOfRangeException)
		{
			throw new ArgumentException("Unable to find Link Store: invalid partition bucket");
		}
		try
		{
			return searchApp.LinksStores[partition].Database;
		}
		catch (KeyNotFoundException)
		{
			if (refreshIfNeeded)
			{
				ULS.SendTraceTag(2159964u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchAnalyticsApi: Link DB for partition {0} is not found. Refreshing partition map.", partition);
				searchApp = (SearchServiceApplication)((SPPersistedObject)searchApp).Clone();
				return GetDBInstance(partitionBucket, refreshIfNeeded: false);
			}
			throw new ArgumentException("Unable to find Link Store: invalid partition mapping");
		}
	}

	internal static ushort GetPartitionBucket(long id)
	{
		return Convert.ToUInt16((ulong)id % 4096uL);
	}

	internal static bool IsSearchAnalyticsPartitionInUse(SearchServiceApplication searchApp, Guid linksStoreId)
	{
		ULS.SendTraceTag(2230482u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchAnalyticsApi::IsSearchAnalyticsPartitionInUse linkStoreId {0}", linksStoreId);
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SearchAnalytics_IsPartitionInUse"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@linksStoreId", SqlDbType.UniqueIdentifier).Value = linksStoreId;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlSession.ExecuteNonQuery(sqlCommand);
			if ((int)sqlCommand.Parameters["@ReturnValue"].Value != 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<LinksStore> GetActiveLinksStores()
	{
		List<Guid> linksStoreIds = new List<Guid>();
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetActiveLinksStores"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				linksStoreIds.Add((Guid)sqlDataReader[0]);
			}
		}
		List<LinksStore> list = searchApp.LinksStores.Where((LinksStore linkDB) => linksStoreIds.Contains(linkDB.Id)).ToList();
		list.Sort(new LinksStoreComparer());
		return list;
	}

	public List<SearchLinksDatabase> GetDatabasePartitions()
	{
		List<SearchLinksDatabase> list = new List<SearchLinksDatabase>();
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			list.Add(item.Database);
		}
		return list;
	}

	internal void UpdateIncrementalTimestampsAfterRepartitioning()
	{
		DateTime? dateTime = DateTime.MaxValue;
		DateTime? dateTime2 = null;
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			if (!GetPartitionTimeStamps(item.Database, out var incrementalStart, out var incrementalStop))
			{
				continue;
			}
			if (!incrementalStop.HasValue)
			{
				dateTime2 = null;
				break;
			}
			if (dateTime2.HasValue)
			{
				if (incrementalStop < dateTime2)
				{
					dateTime2 = incrementalStop;
				}
			}
			else
			{
				dateTime2 = incrementalStop;
			}
			if (!incrementalStart.HasValue)
			{
				dateTime = null;
			}
			else if (dateTime.HasValue && incrementalStart < dateTime)
			{
				dateTime = incrementalStart;
			}
		}
		if (dateTime == DateTime.MaxValue)
		{
			dateTime = null;
		}
		if (!dateTime2.HasValue)
		{
			ResetIncrementalTimestamps();
			return;
		}
		foreach (LinksStore item2 in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetIncrementalTimestamps");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (dateTime.HasValue)
			{
				sqlCommand.Parameters.Add("@Start", SqlDbType.DateTime2).Value = dateTime.Value;
			}
			else
			{
				sqlCommand.Parameters.Add("@Start", SqlDbType.DateTime).Value = DBNull.Value;
			}
			sqlCommand.Parameters.Add("@Stop", SqlDbType.DateTime2).Value = dateTime2.Value;
			item2.Database.SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public void DeleteSearchAnalyticsDocument(long id)
	{
		ushort partitionBucket = GetPartitionBucket(id);
		SearchLinksDatabase dBInstance = GetDBInstance(partitionBucket);
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteSearchAnalyticsDocument");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = id;
		dBInstance.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	public void UpsertSearchAnalyticsDocument(string fromURL, Guid tenantId, ushort pid, long id, byte[] payload)
	{
		ushort partitionBucket = GetPartitionBucket(id);
		SearchLinksDatabase dBInstance = GetDBInstance(partitionBucket);
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpsertSearchAnalyticsDocument");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@FromURL", SqlDbType.NVarChar, 4000).Value = fromURL;
		sqlCommand.Parameters.Add("@TenantID", SqlDbType.UniqueIdentifier).Value = tenantId;
		sqlCommand.Parameters.Add("@Pid", SqlDbType.SmallInt).Value = pid;
		sqlCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = id;
		sqlCommand.Parameters.Add("@Payload", SqlDbType.VarBinary, -1).Value = payload;
		sqlCommand.Parameters.Add("@PartitionBucket", SqlDbType.SmallInt).Value = partitionBucket;
		dBInstance.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	public SearchAlertDocumentInfo UpsertAndRetrieveDocumentAlertInfo(long id, byte[] contentSignature, byte[] schemaSignature)
	{
		SearchAlertDocumentInfo searchAlertDocumentInfo = null;
		ushort partitionBucket = GetPartitionBucket(id);
		SearchLinksDatabase dBInstance = GetDBInstance(partitionBucket);
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpsertAndRetrieveDocumentAlertInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = id;
		sqlCommand.Parameters.Add("@ContentSignature", SqlDbType.Binary, 32).Value = contentSignature;
		sqlCommand.Parameters.Add("@SchemaSignature", SqlDbType.Binary, 32).Value = schemaSignature;
		sqlCommand.Parameters.Add("@PartitionBucket", SqlDbType.SmallInt).Value = partitionBucket;
		using SqlDataReader sqlDataReader = dBInstance.SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			searchAlertDocumentInfo = new SearchAlertDocumentInfo();
			searchAlertDocumentInfo.Discovered = (DateTime)sqlDataReader.GetValue(0);
			searchAlertDocumentInfo.Modified = (DateTime)sqlDataReader.GetValue(1);
		}
		return searchAlertDocumentInfo;
	}

	public void UpdateSearchAnalyticsChecksums(IEnumerable<SearchAnalyticsChecksum> items, int maxBatchSize)
	{
		Dictionary<SearchLinksDatabase, List<SearchAnalyticsChecksum>> dictionary = new Dictionary<SearchLinksDatabase, List<SearchAnalyticsChecksum>>();
		foreach (SearchAnalyticsChecksum item in items)
		{
			SearchLinksDatabase dBInstance = GetDBInstance(GetPartitionBucket(item.Id));
			if (!dictionary.TryGetValue(dBInstance, out var value))
			{
				value = (dictionary[dBInstance] = new List<SearchAnalyticsChecksum>());
			}
			value.Add(item);
		}
		foreach (KeyValuePair<SearchLinksDatabase, List<SearchAnalyticsChecksum>> item2 in dictionary)
		{
			DataTable dataTable = WriteIndexedChecksums.IndexedChecksumTable.CreateDataTable();
			int num = 0;
			SqlSession session = SqlSession.GetSession(((SPDatabase)item2.Key).DatabaseConnectionString);
			foreach (SearchAnalyticsChecksum item3 in item2.Value)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Id"] = item3.Id;
				dataRow["IndexedChecksum"] = item3.IndexedChecksum;
				dataTable.Rows.Add(dataRow);
				if (++num == maxBatchSize)
				{
					using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpdateSearchAnalyticsChecksums"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@IndexedChecksums", dataTable);
						sqlParameter.SqlDbType = SqlDbType.Structured;
						session.ExecuteNonQuery(sqlCommand);
					}
					dataTable.Clear();
					num = 0;
				}
			}
			if (num > 0)
			{
				using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_UpdateSearchAnalyticsChecksums");
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter2 = sqlCommand2.Parameters.AddWithValue("@IndexedChecksums", dataTable);
				sqlParameter2.SqlDbType = SqlDbType.Structured;
				session.ExecuteNonQuery(sqlCommand2);
			}
		}
	}

	public Task ReadSearchAnalyticsDocuments(SearchLinksDatabase db, IncrementalDumpMode mode, BlockingCollection<SearchAnalyticsDocument> collection, CancellationToken cancellationToken, long rowIdMin, long rowIdMax, int timeout = 600)
	{
		return Task.Factory.StartNew(delegate
		{
			try
			{
				ULS.SendTraceTag(2396372u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchAnalyticsApi::ReadSearchAnalyticsDocuments started for database {0}", ((SPPersistedObject)db).Name);
				int boundedCapacity = collection.BoundedCapacity;
				int num = 50;
				bool flag = false;
				SqlSession session = SqlSession.GetSession(((SPDatabase)db).DatabaseConnectionString);
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_ReadSearchAnalyticsDocuments"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = timeout;
					sqlCommand.Parameters.Add("@Mode", SqlDbType.SmallInt).Value = (ushort)mode;
					sqlCommand.Parameters.Add("@RowIdMin", SqlDbType.BigInt).Value = rowIdMin;
					sqlCommand.Parameters.Add("@RowIdMax", SqlDbType.BigInt).Value = rowIdMax;
					using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
					object[] array = new object[sqlDataReader.FieldCount];
					while (!cancellationToken.IsCancellationRequested && sqlDataReader.Read())
					{
						sqlDataReader.GetValues(array);
						SearchAnalyticsDocument searchAnalyticsDocument = new SearchAnalyticsDocument
						{
							FromUrl = (string)array[0],
							Id = (long)array[1],
							Payload = (byte[])array[2],
							Pid = (short)array[3],
							TenantId = (Guid)array[4],
							Deleted = (bool)array[5]
						};
						if (!(array[6] is DBNull))
						{
							searchAnalyticsDocument.IndexedChecksum = (int)array[6];
						}
						if (array.Length == 8)
						{
							searchAnalyticsDocument.TimeStamp = (DateTime)array[7];
						}
						try
						{
							int num2 = 600000 / num;
							while (collection.Count == boundedCapacity)
							{
								if (cancellationToken.IsCancellationRequested)
								{
									throw new TimeoutException();
								}
								if (num2-- == 0)
								{
									flag = true;
									throw new TimeoutException();
								}
								Thread.Sleep(num);
							}
							collection.Add(searchAnalyticsDocument);
						}
						catch (TimeoutException)
						{
							break;
						}
						catch (ObjectDisposedException)
						{
							break;
						}
					}
				}
				string text = (cancellationToken.IsCancellationRequested ? "cancelled" : ((!flag) ? "completed" : "timeout"));
				ULS.SendTraceTag(2396373u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchAnalyticsApi::ReadSearchAnalyticsDocuments exited with status {0} for database {1}", text, ((SPPersistedObject)db).Name);
			}
			finally
			{
				try
				{
					collection.CompleteAdding();
				}
				catch (ObjectDisposedException)
				{
				}
			}
		}, cancellationToken);
	}

	public void TruncateDatabase(SearchLinksDatabase db)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_Reset_LinksDB");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		db.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	public static int PurgeDeletedSearchAnalyticsDocuments(SearchLinksDatabase db)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_PurgeDeletedSearchAnalyticsDocuments");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		object obj = db.SqlSession.ExecuteScalar(sqlCommand);
		if (obj != null)
		{
			return (int)obj;
		}
		return 0;
	}

	public void UpdateIncrementalTimestamps()
	{
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateIncrementalTimestamps");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			item.Database.SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public void ResetIncrementalTimestamps()
	{
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_ResetIncrementalTimestamps");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			item.Database.SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public void IncrementIncrementalTimestamps()
	{
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_IncrementIncrementalTimestamps");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			item.Database.SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public static bool GetLinksDbRowIdRangeForTaskType(SqlSession lnkStore, LinksStoreMoveTaskExecutor.MoveTaskType taskType, ref long rowIdFirst, ref long rowIdLast, bool isShortIdField)
	{
		bool flag = false;
		try
		{
			string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT TOP 1 {0} FROM dbo.{1} ORDER BY {2}", new object[3]
			{
				LinksStoreRefactoringUtil.IdColumnNames[taskType],
				LinksStoreRefactoringUtil.TableNames[taskType],
				LinksStoreRefactoringUtil.IdColumnNames[taskType]
			});
			string commandText2 = string.Format(CultureInfo.InvariantCulture, "\r\n                    SELECT TOP 1 {0} FROM dbo.{1} ORDER BY {2} DESC", new object[3]
			{
				LinksStoreRefactoringUtil.IdColumnNames[taskType],
				LinksStoreRefactoringUtil.TableNames[taskType],
				LinksStoreRefactoringUtil.IdColumnNames[taskType]
			});
			if (isShortIdField)
			{
				short returnValue = 0;
				flag = LinksStoreRefactoringUtil.GetSingleValueFromQuery(lnkStore, commandText, 10, ref returnValue);
				rowIdFirst = returnValue;
			}
			else
			{
				flag = LinksStoreRefactoringUtil.GetSingleValueFromQuery(lnkStore, commandText, 10, ref rowIdFirst);
			}
			if (!flag)
			{
				return false;
			}
			if (isShortIdField)
			{
				short returnValue2 = 0;
				flag = LinksStoreRefactoringUtil.GetSingleValueFromQuery(lnkStore, commandText2, 10, ref returnValue2);
				rowIdLast = returnValue2;
			}
			else
			{
				flag = LinksStoreRefactoringUtil.GetSingleValueFromQuery(lnkStore, commandText2, 10, ref rowIdLast);
			}
			if (!flag)
			{
				return false;
			}
			return true;
		}
		finally
		{
			string text = (flag ? "successful" : "not succesful");
			ULS.SendTraceTag(8255523u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Getting Links DB Row ID Range for {0} {1}, rowIdFirst: {2}, rowIdLast: {3}", taskType, text, rowIdFirst, rowIdLast);
		}
	}

	private static bool GetPartitionTimeStamps(SearchLinksDatabase db, out DateTime? incrementalStart, out DateTime? incrementalStop)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetIncrementalTimestamps");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand);
		if (!sqlDataReader.Read())
		{
			incrementalStart = null;
			incrementalStop = null;
			return false;
		}
		if (sqlDataReader["IncrementalStart"] == DBNull.Value)
		{
			incrementalStart = null;
		}
		else
		{
			incrementalStart = (DateTime)sqlDataReader["IncrementalStart"];
		}
		if (sqlDataReader["IncrementalStop"] == DBNull.Value)
		{
			incrementalStop = null;
		}
		else
		{
			incrementalStop = (DateTime)sqlDataReader["IncrementalStop"];
		}
		return true;
	}

	public void UpsertBuzzCountItems(IEnumerable<BuzzCountItem> items, int maxBatchSize)
	{
		Dictionary<SearchLinksDatabase, List<BuzzCountItem>> dictionary = new Dictionary<SearchLinksDatabase, List<BuzzCountItem>>();
		foreach (BuzzCountItem item in items)
		{
			item.PartitionBucket = GetPartitionBucket(item.Id);
			SearchLinksDatabase dBInstance = GetDBInstance(0);
			if (!dictionary.TryGetValue(dBInstance, out var value))
			{
				value = (dictionary[dBInstance] = new List<BuzzCountItem>());
			}
			value.Add(item);
		}
		foreach (KeyValuePair<SearchLinksDatabase, List<BuzzCountItem>> item2 in dictionary)
		{
			DataTable dataTable = WriteBuzzCountItems.BuzzCountItemTable.CreateDataTable();
			int num = 0;
			SqlSession session = SqlSession.GetSession(((SPDatabase)item2.Key).DatabaseConnectionString);
			foreach (BuzzCountItem item3 in item2.Value)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Id"] = item3.Id;
				dataRow["Url"] = item3.Url;
				dataRow["TenantId"] = item3.TenantId;
				dataRow["Views"] = item3.Views;
				dataRow["Likes"] = item3.Likes;
				dataRow["Comments"] = item3.Comments;
				dataRow["Timestamp"] = item3.Timestamp;
				dataRow["Tags"] = item3.Tags;
				dataRow["PartialUpdateHash"] = item3.PartialUpdateHash;
				dataRow["PartitionBucket"] = item3.PartitionBucket;
				dataTable.Rows.Add(dataRow);
				if (++num == maxBatchSize)
				{
					using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpsertBuzzCountsItems"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@BuzzCountsItems", dataTable);
						sqlParameter.SqlDbType = SqlDbType.Structured;
						session.ExecuteNonQuery(sqlCommand);
					}
					dataTable.Clear();
					num = 0;
				}
			}
			if (num > 0)
			{
				using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_UpsertBuzzCountsItems");
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter2 = sqlCommand2.Parameters.AddWithValue("@BuzzCountsItems", dataTable);
				sqlParameter2.SqlDbType = SqlDbType.Structured;
				session.ExecuteNonQuery(sqlCommand2);
			}
		}
	}

	public void UpsertInfeedBackupEntries(IEnumerable<InfeedEntry> entries, int maxBatchSize)
	{
		Dictionary<SearchLinksDatabase, List<InfeedEntry>> dictionary = new Dictionary<SearchLinksDatabase, List<InfeedEntry>>();
		foreach (InfeedEntry entry in entries)
		{
			entry.PartitionBucket = GetPartitionBucket(entry.Id);
			SearchLinksDatabase dBInstance = GetDBInstance(0);
			if (!dictionary.TryGetValue(dBInstance, out var value))
			{
				value = (dictionary[dBInstance] = new List<InfeedEntry>());
			}
			value.Add(entry);
		}
		DataTable dataTable = WriteInfeedEntries.InfeedEntryTable.CreateDataTable();
		foreach (KeyValuePair<SearchLinksDatabase, List<InfeedEntry>> item in dictionary)
		{
			dataTable.Clear();
			int num = 0;
			SqlSession session = SqlSession.GetSession(((SPDatabase)item.Key).DatabaseConnectionString);
			foreach (InfeedEntry item2 in item.Value)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Id"] = item2.Id;
				dataRow["TenantId"] = item2.TenantId;
				dataRow["Actor"] = item2.Actor;
				dataRow["Timestamp"] = item2.Timestamp;
				dataRow["PartitionBucket"] = item2.PartitionBucket;
				dataRow["Data"] = item2.Data;
				dataTable.Rows.Add(dataRow);
				if (++num == maxBatchSize)
				{
					using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpsertInfeedEntries"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@InfeedEntries", dataTable);
						sqlParameter.SqlDbType = SqlDbType.Structured;
						session.ExecuteNonQuery(sqlCommand);
					}
					dataTable.Clear();
					num = 0;
				}
			}
			if (num > 0)
			{
				using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_UpsertInfeedEntries");
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter2 = sqlCommand2.Parameters.AddWithValue("@InfeedEntries", dataTable);
				sqlParameter2.SqlDbType = SqlDbType.Structured;
				session.ExecuteNonQuery(sqlCommand2);
			}
		}
	}

	public long[] GetDocIds(long fromDocId, long toDocId)
	{
		if (toDocId < fromDocId)
		{
			throw new ArgumentException("The argument toDocId can not be lower than fromDocId.");
		}
		List<long> list = new List<long>();
		using (SqlCommand sqlCommand = new SqlCommand("\r\n                                        SELECT \r\n                                            ID\r\n                                        FROM \r\n                                            [dbo].[MSSSearchAnalytics]\r\n                                        WHERE\r\n                                        (ID  BETWEEN @FromDocId AND @ToDocId)  AND\r\n                                        DeleteFlag = 0"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@FromDocId", fromDocId);
			sqlCommand.Parameters.AddWithValue("@ToDocId", toDocId);
			foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				using SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					list.Add((long)sqlDataReader[0]);
				}
			}
		}
		list.Sort();
		return list.ToArray();
	}

	public bool RemoveDocId(long docId)
	{
		using (SqlCommand sqlCommand = new SqlCommand("\r\n                                        UPDATE \r\n                                            [dbo].[MSSSearchAnalytics]\r\n                                        SET \r\n                                            [DeleteFlag] = 1,\r\n                                            [Timestamp] = GETUTCDATE()\r\n                                        WHERE \r\n                                            ID = @DocId"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@DocId", docId);
			foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				item.Database.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
		return true;
	}

	public void UpsertTagsItems(IEnumerable<TagsItem> items, int maxBatchSize)
	{
		Dictionary<SearchLinksDatabase, List<TagsItem>> dictionary = new Dictionary<SearchLinksDatabase, List<TagsItem>>();
		foreach (TagsItem item in items)
		{
			item.PartitionBucket = GetPartitionBucket(item.Id);
			SearchLinksDatabase dBInstance = GetDBInstance(0);
			if (!dictionary.TryGetValue(dBInstance, out var value))
			{
				value = (dictionary[dBInstance] = new List<TagsItem>());
			}
			value.Add(item);
		}
		DataTable dataTable = WriteTagsItems.TagsTable.CreateDataTable();
		foreach (KeyValuePair<SearchLinksDatabase, List<TagsItem>> item2 in dictionary)
		{
			dataTable.Clear();
			int num = 0;
			SqlSession session = SqlSession.GetSession(((SPDatabase)item2.Key).DatabaseConnectionString);
			foreach (TagsItem item3 in item2.Value)
			{
				WriteTagsItems.TagsTable.AddToDataTable(dataTable, item3);
				if (++num == maxBatchSize)
				{
					using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpsertTagsItems_v2"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@Items", dataTable);
						sqlParameter.SqlDbType = SqlDbType.Structured;
						session.ExecuteNonQuery(sqlCommand);
					}
					dataTable.Clear();
					num = 0;
				}
			}
			if (num > 0)
			{
				using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_UpsertTagsItems_v2");
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter2 = sqlCommand2.Parameters.AddWithValue("@Items", dataTable);
				sqlParameter2.SqlDbType = SqlDbType.Structured;
				session.ExecuteNonQuery(sqlCommand2);
			}
		}
	}

	public long LookupContentId(string fromUrl, string tenantId)
	{
		if (!string.IsNullOrEmpty(fromUrl) && !string.IsNullOrEmpty(tenantId))
		{
			using SqlCommand sqlCommand = new SqlCommand("\r\n                                        SELECT \r\n                                            ID\r\n                                        FROM \r\n                                            [dbo].[MSSSearchAnalytics]\r\n                                        WHERE\r\n                                            UrlTenantIdHash = CAST(HASHBYTES('SHA1', @FromURL + @TenantID) AS BIGINT) AND\r\n                                            TenantId = @TenantID AND\r\n                                            FromURL = @FromURL");
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@TenantID", tenantId);
			sqlCommand.Parameters.AddWithValue("@FromURL", fromUrl);
			foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				List<long> list = new List<long>();
				using (SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add((long)sqlDataReader[0]);
					}
				}
				if (list.Count == 1)
				{
					return list[0];
				}
			}
		}
		return -1L;
	}

	public Dictionary<Tuple<string, string>, long> LookupContentIds(Tuple<string, string>[] tenantItemTuples)
	{
		Dictionary<Tuple<string, string>, long> dictionary = new Dictionary<Tuple<string, string>, long>();
		using DataTable dataTable = LinksStoreLookupItems.LinksStoreLookupTable.CreateDataTable();
		LinksStoreLookupItems.LinksStoreLookupTable.AddToDataTable(dataTable, tenantItemTuples);
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetTenantItem2IDBatch_v2");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@TenantIdLookupBatch", dataTable);
			sqlParameter.SqlDbType = SqlDbType.Structured;
			using SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				Tuple<string, string> key = Tuple.Create(sqlDataReader[1].ToString().ToUpperInvariant(), (string)sqlDataReader[2]);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = (long)sqlDataReader[0];
				}
			}
		}
		return dictionary;
	}

	public void UpsertFollowsItems(IEnumerable<FollowsItem> items, int maxBatchSize)
	{
		Dictionary<SearchLinksDatabase, List<FollowsItem>> dictionary = new Dictionary<SearchLinksDatabase, List<FollowsItem>>();
		foreach (FollowsItem item in items)
		{
			item.PartitionBucket = GetPartitionBucket(item.Id);
			SearchLinksDatabase dBInstance = GetDBInstance(0);
			if (!dictionary.TryGetValue(dBInstance, out var value))
			{
				value = (dictionary[dBInstance] = new List<FollowsItem>());
			}
			value.Add(item);
		}
		DataTable dataTable = WriteFollowsItems.FollowsTable.CreateDataTable();
		foreach (KeyValuePair<SearchLinksDatabase, List<FollowsItem>> item2 in dictionary)
		{
			dataTable.Clear();
			int num = 0;
			SqlSession session = SqlSession.GetSession(((SPDatabase)item2.Key).DatabaseConnectionString);
			foreach (FollowsItem item3 in item2.Value)
			{
				WriteFollowsItems.FollowsTable.AddToDataTable(dataTable, item3);
				if (++num == maxBatchSize)
				{
					using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpsertFollowsItems_v2"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@Items", dataTable);
						sqlParameter.SqlDbType = SqlDbType.Structured;
						session.ExecuteNonQuery(sqlCommand);
					}
					dataTable.Clear();
					num = 0;
				}
			}
			if (num > 0)
			{
				using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_UpsertFollowsItems_v2");
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter2 = sqlCommand2.Parameters.AddWithValue("@Items", dataTable);
				sqlParameter2.SqlDbType = SqlDbType.Structured;
				session.ExecuteNonQuery(sqlCommand2);
			}
		}
	}
}
