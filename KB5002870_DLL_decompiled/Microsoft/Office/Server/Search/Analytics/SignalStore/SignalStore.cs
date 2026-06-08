using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStore
{
	private const string SignalStoreUlsPrefix = "[SignalStore]";

	private AnalyticsCrc crc;

	public ISignalStoreDbCollection SignalStoreDbCollection { get; private set; }

	public Action TryCreateSignalStoreTablesAndSprocsAction { get; set; }

	public Action<string> CreateWeekPartitionTableAction { get; set; }

	public IFlighted BlockMisbehavingUsersFlighted { get; set; }

	public SignalStore(ISignalStoreDbCollection signalStoreDbColl)
	{
		SignalStoreDbCollection = signalStoreDbColl;
		TryCreateSignalStoreTablesAndSprocsAction = TryCreateSignalStoreTablesAndSprocs;
		CreateWeekPartitionTableAction = CreateWeekPartitionTable;
		BlockMisbehavingUsersFlighted = new SignalStoreBlockMisbehavingUsersFlighted();
		crc = new AnalyticsCrc();
	}

	internal Tuple<DateTime?, DateTime?> GetSignalstoreTimestamps(ISignalStorePartition partition)
	{
		using (SqlCommand query = new SqlCommand(SignalStoreSqlScripts.SignalstoreTimestampsQuery))
		{
			using IDataReader dataReader = partition.ExecuteReader(query);
			if (dataReader.Read())
			{
				object[] values = new object[dataReader.FieldCount];
				dataReader.GetValues(values);
				DateTime? item = (dataReader.IsDBNull(0) ? ((DateTime?)null) : new DateTime?(dataReader.GetDateTime(0)));
				DateTime? item2 = (dataReader.IsDBNull(1) ? ((DateTime?)null) : new DateTime?(dataReader.GetDateTime(1)));
				return new Tuple<DateTime?, DateTime?>(item, item2);
			}
		}
		return new Tuple<DateTime?, DateTime?>(null, null);
	}

	public void ResetSignalstoreIncrementalTimestamps()
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			using (SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameResetSignalstoreIncrementalTimestamps))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				allPartition.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(4580118u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Successful reset of IncrementalTimestamps in partition {1}", "[SignalStore]", allPartition.GetDatabaseName());
		}
		ULS.SendTraceTag(4580119u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Successful reset of IncrementalTimestamps in all DB partition", "[SignalStore]");
	}

	public void IncrementSignalstoreIncrementalTimestamps()
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameIncrementSignalstoreIncrementalTimestamps);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			allPartition.ExecuteNonQuery(sqlCommand);
		}
	}

	public void UpdateSignalstoreIncrementalTimestamps()
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameUpdateSignalstoreIncrementalTimestamps);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			allPartition.ExecuteNonQuery(sqlCommand);
		}
	}

	public bool GetSignalstoreIncrementalTimestamps(out DateTime? incrementalStart, out DateTime? incrementalStop)
	{
		DateTime? dateTime = DateTime.MaxValue;
		DateTime? dateTime2 = DateTime.MinValue;
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			Tuple<DateTime?, DateTime?> signalstoreTimestamps = GetSignalstoreTimestamps(allPartition);
			if (signalstoreTimestamps.Item2.HasValue)
			{
				if (signalstoreTimestamps.Item2 > dateTime2)
				{
					dateTime2 = signalstoreTimestamps.Item2;
				}
				if (!signalstoreTimestamps.Item1.HasValue)
				{
					dateTime = DateTime.MinValue;
				}
				else if (signalstoreTimestamps.Item1 < dateTime)
				{
					dateTime = signalstoreTimestamps.Item1;
				}
			}
		}
		if (dateTime == DateTime.MaxValue || dateTime2 == DateTime.MinValue)
		{
			incrementalStart = null;
			incrementalStop = null;
			return false;
		}
		incrementalStart = dateTime;
		incrementalStop = dateTime2;
		return true;
	}

	internal static DataTable CreateEmptySignalsDataTable()
	{
		using DataTable dataTable = new DataTable(SignalStoreSqlScripts.TypeNameSignals_tbltype);
		dataTable.Columns.Add("TenantID", typeof(Guid));
		dataTable.Columns.Add("FromNodeExternalId", typeof(string));
		dataTable.Columns.Add("FromNodeHash", typeof(int));
		dataTable.Columns.Add("ToNodeExternalId", typeof(string));
		dataTable.Columns.Add("ToNodeHash", typeof(int));
		dataTable.Columns.Add("EdgeType", typeof(string));
		dataTable.Columns.Add("Source", typeof(string));
		dataTable.Columns.Add("ExternalTime", typeof(DateTime));
		dataTable.Columns.Add("Expires", typeof(DateTime));
		dataTable.Columns.Add("FromNodeProperties", typeof(string));
		dataTable.Columns.Add("EdgeProperties", typeof(string));
		dataTable.Columns.Add("ToNodeProperties", typeof(string));
		dataTable.Columns.Add("PartitionBucket", typeof(int));
		return dataTable;
	}

	internal void AddSignalToDataTable(AnalyticsSignal analyticsSignal, Dictionary<string, DataTable> dtDict)
	{
		ULS.SendTraceTag(4580120u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx, "{0} Row to be added to DataTable: <name>{1}</name>", "[SignalStore]", analyticsSignal);
		int hash = crc.GetHash(analyticsSignal.Actor.Id);
		int hash2 = crc.GetHash(analyticsSignal.Item.Id);
		int partitionBucket = SearchAnalyticsApi.GetPartitionBucket(hash);
		string signalStoreTableName = GetSignalStoreTableName(analyticsSignal.Action.ExpireTime);
		if (!dtDict.ContainsKey(signalStoreTableName))
		{
			dtDict.Add(signalStoreTableName, CreateEmptySignalsDataTable());
		}
		dtDict[signalStoreTableName].Rows.Add(analyticsSignal.Actor.TenantId, analyticsSignal.Actor.Id, hash, analyticsSignal.Item.Id, hash2, analyticsSignal.Action.ActionType, analyticsSignal.Source, analyticsSignal.Action.UserTime, analyticsSignal.Action.ExpireTime, JsonSerializer.ToJson(analyticsSignal.Actor.Properties), JsonSerializer.ToJson(analyticsSignal.Action.Properties), JsonSerializer.ToJson(analyticsSignal.Item.Properties), partitionBucket);
	}

	internal SignalStoreResult BatchAppendSignals(IList<AnalyticsSignal> signals)
	{
		Dictionary<string, DataTable> dictionary = new Dictionary<string, DataTable>();
		foreach (AnalyticsSignal signal in signals)
		{
			AddSignalToDataTable(signal, dictionary);
		}
		SignalStoreResult signalStoreResult = new SignalStoreResult();
		foreach (ISignalStorePartition item in SignalStoreDbCollection.GetPartitionsForSignal(signals.FirstOrDefault()))
		{
			SignalStoreCountResult signalStoreCountResult = new SignalStoreCountResult();
			signalStoreCountResult.DatabaseName = item.GetDatabaseName();
			SignalStoreCountResult signalStoreCountResult2 = signalStoreCountResult;
			foreach (KeyValuePair<string, DataTable> item2 in dictionary)
			{
				int num = 0;
				try
				{
					num = ExecuteSprocBatchAppendSignals(item, item2.Value, item2.Key);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(4580121u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Exception thrown when using sproc ({1}): {2}", "[SignalStore]", SignalStoreSqlScripts.SprocNameBatchAppendSignals, ex);
					throw;
				}
				finally
				{
					signalStoreCountResult2.Count += num;
				}
				signalStoreResult.NumberOfInsertedSignals.Add(signalStoreCountResult2);
			}
		}
		return signalStoreResult;
	}

	private int ExecuteSprocBatchAppendSignals(ISignalStorePartition db, DataTable dt, string tableName)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameBatchAppendSignals);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Signals", SqlDbType.Structured);
		sqlParameter.Value = dt;
		sqlParameter.TypeName = "dbo." + SignalStoreSqlScripts.TypeNameSignals_tbltype;
		sqlCommand.Parameters.Add("@TableName", SqlDbType.NVarChar).Value = tableName;
		sqlCommand.Parameters.Add("@CheckIfUserBlocked", SqlDbType.Bit).Value = BlockMisbehavingUsersFlighted.IsFlighted();
		SqlParameter sqlParameter2 = new SqlParameter("returnVal", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.ReturnValue;
		SqlParameter sqlParameter3 = sqlParameter2;
		sqlCommand.Parameters.Add(sqlParameter3);
		int num = db.ExecuteNonQueryWithTimeout(sqlCommand, 30);
		if (num == -1)
		{
			ULS.SendTraceTag(4580125u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "{0} Not able to add signal(s)", "[SignalStore]");
			throw new Exception("Not able to add signal(s) (no rows affected returned by sproc)");
		}
		int num2 = Convert.ToInt32(sqlParameter3.Value);
		int count = dt.Rows.Count;
		if (num2 != count)
		{
			ULS.SendTraceTag(4580124u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "{0} Not able to add {1} of {2} signal(s), likely because one or more users in batch was blocked", "[SignalStore]", count - num2, count);
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(6383774u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx, "{0} Successfully added the {1} signal(s)", "[SignalStore]", num);
		}
		return num2;
	}

	public virtual void CreateSignalStoreAndSetPermissions()
	{
		TryCreateSignalStoreTablesAndSprocsAction();
		CreateWeekTablesForFourMonths(DateTime.UtcNow);
		SignalStorePermissions permissionsForSignalStore = GetPermissionsForSignalStore();
		if (!permissionsForSignalStore.PermissionsCorrect())
		{
			ULS.SendTraceTag(6877327u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "{0} SignalStore permissions was not correct, reason {1}. Trying to fix it", "[SignalStore]", permissionsForSignalStore.Reason());
			SetPermissionsForSearchDbAdminRole();
		}
	}

	internal void SetPermissionsForSearchDbAdminRole()
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = SignalStoreSqlScripts.SetSignalStorePermissions;
			try
			{
				allPartition.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException arg)
			{
				ULS.SendTraceTag(6877328u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, $"Unable to set set permissions for SPSearchDBAdmin reason {arg}"));
				throw;
			}
		}
	}

	internal SignalStorePermissions GetPermissionsForSignalStore()
	{
		SignalStorePermissions signalStorePermissions = new SignalStorePermissions();
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			try
			{
				using SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = SignalStoreSqlScripts.GetSignalStorePermissions;
				using IDataReader dataReader = allPartition.ExecuteReader(sqlCommand);
				while (dataReader.Read())
				{
					object[] array = new object[4];
					dataReader.GetValues(array);
					signalStorePermissions.Add(new SignalStorePermissionElement(array[0] as string, array[1] as string, array[2] as string, array[3] as string));
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(6877329u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to get database permissions, reason {0}", new object[1] { ex }));
				throw;
			}
		}
		return signalStorePermissions;
	}

	internal void CreateWeekTablesForFourMonths(DateTime startTime)
	{
		List<string> weektablesForDates = GetWeektablesForDates(startTime.AddMonths(4), startTime);
		foreach (string item in weektablesForDates)
		{
			CreateWeekPartitionTable(item);
		}
	}

	internal List<string> GetWeektablesForDates(DateTime end, DateTime start)
	{
		int year = end.Year;
		int year2 = start.Year;
		if (year2 != year)
		{
			return GetWeekTablesForCrossingYearTime(end, start);
		}
		return GetWeekTablesForNonCrossingYearTime(end, start);
	}

	private static List<string> GetWeekTablesForCrossingYearTime(DateTime end, DateTime start)
	{
		int year = end.Year;
		int num = end.DayOfYear / 7;
		int year2 = start.Year;
		int num2 = start.DayOfYear / 7;
		List<string> list = new List<string>();
		for (int num3 = num; num3 >= 0; num3--)
		{
			string item = SignalStoreSqlScripts.TableNameSignalstorePrefixWVersion + "_" + year + "_" + num3;
			list.Add(item);
		}
		for (int num4 = 52; num4 >= num2; num4--)
		{
			string item2 = SignalStoreSqlScripts.TableNameSignalstorePrefixWVersion + "_" + year2 + "_" + num4;
			list.Add(item2);
		}
		return list;
	}

	private static List<string> GetWeekTablesForNonCrossingYearTime(DateTime end, DateTime start)
	{
		int year = end.Year;
		int num = end.DayOfYear / 7;
		int num2 = start.DayOfYear / 7;
		List<string> list = new List<string>();
		for (int num3 = num; num3 >= num2; num3--)
		{
			string item = SignalStoreSqlScripts.TableNameSignalstorePrefixWVersion + "_" + year + "_" + num3;
			list.Add(item);
		}
		return list;
	}

	internal static string GetSignalStoreTableName(DateTime expirerytime)
	{
		return SignalStoreSqlScripts.TableNameSignalstorePrefixWVersion + "_" + expirerytime.Year + "_" + expirerytime.DayOfYear / 7;
	}

	internal static string GetClusteredIndexNameForTable(string tableName)
	{
		return SignalStoreSqlScripts.SignalstoreClusteredIndexPrefix + "_" + tableName;
	}

	private void CreateWeekPartitionTable(string tableName)
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			TryCreateSignalStoreSqlObj(allPartition, tableName, SignalStoreSqlScripts.CreateSignalStoreTable(tableName));
			TryCreateSignalStoreSqlObj(allPartition, tableName, SignalStoreSqlScripts.CreateClusteredIndexOnSignalStore(tableName, GetClusteredIndexNameForTable(tableName)));
		}
	}

	private void TryCreateSignalStoreTablesAndSprocs()
	{
		List<SignalStoreSqlScripts.SignalStoreSqlScript> tableAndSprocEnumeration = SignalStoreSqlScripts.GetTableAndSprocEnumeration();
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			foreach (SignalStoreSqlScripts.SignalStoreSqlScript item in tableAndSprocEnumeration)
			{
				TryCreateSignalStoreSqlObj(allPartition, item.Name, item.Command);
			}
		}
	}

	private void TryCreateSignalStoreSqlObj(ISignalStorePartition signalStore, string sqlObjectName, string sqlCommandText)
	{
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sqlCommandText;
				signalStore.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(4580127u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} {1} successfully created in partition {2}.", new object[3]
			{
				"[SignalStore]",
				sqlObjectName,
				signalStore.GetDatabaseName()
			}));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4580128u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Creation of {1} not successful in partition {2}. Catching exception: {3}", "[SignalStore]", sqlObjectName, signalStore.GetDatabaseName(), ex));
			throw;
		}
	}

	internal void TryRemoveSignalStorePartition(ISignalStorePartition signalStorePartition)
	{
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				ULS.SendTraceTag(4580129u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Trying to delete signal store from partition ({1})", new object[2]
				{
					"[SignalStore]",
					signalStorePartition.GetDatabaseName()
				}));
				sqlCommand.CommandText = SignalStoreSqlScripts.RemoveSignalStoreTablesAndSprocs;
				signalStorePartition.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(4580130u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Successfully deleted signal store from partition ({1})", new object[2]
			{
				"[SignalStore]",
				signalStorePartition.GetDatabaseName()
			}));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4580131u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Aborting further signal store deletion. Signal store deletion was not successful from partition ({1}). Exception: {2}", "[SignalStore]", signalStorePartition.GetDatabaseName(), ex);
			throw;
		}
	}

	internal void TryRemoveAllSignalStore()
	{
		ULS.SendTraceTag(5854739u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Try to delete signal store from all partitions", new object[1] { "[SignalStore]" }));
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			TryRemoveSignalStorePartition(allPartition);
		}
		ULS.SendTraceTag(4580160u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Successfully deleted signal store from all partitions", new object[1] { "[SignalStore]" }));
	}

	public bool SqlTableExists(string sqlTableName, ISignalStorePartition signalStorePartition)
	{
		return signalStorePartition.SqlTableExists(sqlTableName);
	}

	public bool SqlSprocExists(string sqlSprocName, ISignalStorePartition signalStorePartition)
	{
		return signalStorePartition.SqlSprocExists(sqlSprocName);
	}

	private void ExecuteSprocDeleteExpiredSignals(ISignalStorePartition signalStore)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameDeleteExpiredSignals);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using IDataReader dataReader = signalStore.ExecuteReader(sqlCommand);
		object[] array = new object[dataReader.FieldCount];
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		while (dataReader.Read())
		{
			dataReader.GetValues(array);
			if (num > 0)
			{
				stringBuilder.Append(" ");
			}
			stringBuilder.Append(((string)array[0]).Trim());
			num++;
		}
		if (num > 0)
		{
			ULS.SendTraceTag(4580161u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Deleted expired signals from {1} table(s) ({2}) from the SignalStore partition ({3})", "[SignalStore]", num, stringBuilder, signalStore.GetDatabaseName()));
		}
	}

	internal void DeleteExpiredSignals()
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			ULS.SendTraceTag(4580162u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Checking for expired signals in SignalStore partition ({1})", new object[2]
			{
				"[SignalStore]",
				allPartition.GetDatabaseName()
			}));
			try
			{
				try
				{
					ExecuteSprocDeleteExpiredSignals(allPartition);
				}
				catch (SqlException)
				{
					if (!SqlSprocExists(SignalStoreSqlScripts.SprocNameDeleteExpiredSignals, allPartition))
					{
						ULS.SendTraceTag(4580163u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Stored procedure to delete expired signals did not exist", "[SignalStore]");
					}
					throw;
				}
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(4580164u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Aborting deletion of expired signals due to error. Will try again later. SignalStore partition ({1}). Exception: {2}", "[SignalStore]", allPartition.GetDatabaseName(), ex2);
				throw;
			}
		}
	}

	internal void ExecuteSprocsDetectMisbehavingUsersAndAddToExclusionList(ISignalStorePartition signalStorePartition, DateTime fromTime, DateTime toTime, int numberOfSignalsThreshold)
	{
		List<MisbehavingUser> list = new List<MisbehavingUser>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameDetectMisbehavingUsers))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@FromTime", SqlDbType.DateTime2).Value = fromTime;
			sqlCommand.Parameters.Add("@ToTime", SqlDbType.DateTime2).Value = toTime;
			sqlCommand.Parameters.Add("@NumberOfSignalsThreshold", SqlDbType.Int).Value = numberOfSignalsThreshold;
			using IDataReader dataReader = signalStorePartition.ExecuteReader(sqlCommand);
			while (dataReader.Read())
			{
				object[] array = new object[dataReader.FieldCount];
				dataReader.GetValues(array);
				list.Add(new MisbehavingUser((Guid)array[1], (string)array[0], (int)array[2], 0L));
			}
		}
		foreach (MisbehavingUser item in list)
		{
			ULS.SendTraceTag(4580165u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Blocking misbehaving user with {1} signals.", "[SignalStore]", item.LastWindowSignalCount);
			using SqlCommand sqlCommand2 = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameBlockUserFromSignalstore);
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.Add("@tenantId", SqlDbType.UniqueIdentifier).Value = item.TenantId;
			sqlCommand2.Parameters.Add("@fromNodeExternalId", SqlDbType.NVarChar).Value = item.FromExternalNodeId;
			sqlCommand2.Parameters.Add("@lastWindowSignalCount", SqlDbType.Int).Value = item.LastWindowSignalCount;
			sqlCommand2.Parameters.Add("@lastWindowSignalSize", SqlDbType.BigInt).Value = item.LastWindowSignalSize;
			int hash = crc.GetHash(item.FromExternalNodeId);
			int partitionBucket = SearchAnalyticsApi.GetPartitionBucket(hash);
			sqlCommand2.Parameters.Add("@partitionBucket", SqlDbType.SmallInt).Value = partitionBucket;
			signalStorePartition.ExecuteNonQuery(sqlCommand2);
		}
	}

	internal void DetectMisbehavingUsersAndAddToExclusionList(DateTime fromTime, DateTime toTime, int numberOfSignalsThreshold)
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			ULS.SendTraceTag(4580166u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Checking for misbehaving users in LinkDB partition ({1}) from {2} to {3} for number of signals above {4}", "[SignalStore]", allPartition.GetDatabaseName(), fromTime, toTime, numberOfSignalsThreshold));
			try
			{
				try
				{
					ExecuteSprocsDetectMisbehavingUsersAndAddToExclusionList(allPartition, fromTime, toTime, numberOfSignalsThreshold);
				}
				catch (SqlException)
				{
					if (!SqlSprocExists(SignalStoreSqlScripts.SprocNameDetectMisbehavingUsers, allPartition))
					{
						ULS.SendTraceTag(4580167u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Could not detect misbehaving users as stored procedure {1} did not exist", "[SignalStore]", SignalStoreSqlScripts.SprocNameDetectMisbehavingUsers);
					}
					else if (!SqlSprocExists(SignalStoreSqlScripts.SprocNameBlockUserFromSignalstore, allPartition))
					{
						ULS.SendTraceTag(4580168u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Could not detect misbehaving users as stored procedure {1} did not exist", "[SignalStore]", SignalStoreSqlScripts.SprocNameBlockUserFromSignalstore);
					}
					throw;
				}
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(4580169u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Aborting detecting of misbehaving users and adding to exclusion list due to error. Will try again later. SignalStore partition ({1}). Exception: {2}", "[SignalStore]", allPartition.GetDatabaseName(), ex2);
				throw;
			}
		}
	}

	internal void ExecuteSprocUnblockUsersForSignalstore(ISignalStorePartition signalStorePartition, DateTime expire)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameUnblockUsersForSignalstore);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@expire", SqlDbType.DateTime2).Value = expire;
		signalStorePartition.ExecuteNonQuery(sqlCommand);
	}

	internal void UnblockExpiredUsersInExcludedUsersList(TimeSpan timeSinceExpired)
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			ULS.SendTraceTag(4580170u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Unblocking users in excluded users list in SignalStore partition ({1}) that has been expired for {2} days", new object[3]
			{
				"[SignalStore]",
				allPartition.GetDatabaseName(),
				timeSinceExpired.TotalDays
			}));
			try
			{
				try
				{
					DateTime expire = DateTime.UtcNow.Subtract(timeSinceExpired);
					ExecuteSprocUnblockUsersForSignalstore(allPartition, expire);
				}
				catch (SqlException)
				{
					if (!SqlSprocExists(SignalStoreSqlScripts.SprocNameUnblockUsersForSignalstore, allPartition))
					{
						ULS.SendTraceTag(4580171u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Could not detect misbehaving users as stored procedure {1} did not exist", "[SignalStore]", SignalStoreSqlScripts.SprocNameUnblockUsersForSignalstore);
					}
					throw;
				}
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(4580172u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Aborting unblocking users due to error. Will try again later. SignalStore partition ({1}). Exception: {2}", "[SignalStore]", allPartition.GetDatabaseName(), ex2);
				throw;
			}
		}
	}

	internal void BlockUserFromSignalstore(Guid tenantId, string fromNodeExternalId, int lastWindowSignalCount, long lastWindowSignalSize, DateTime expire, int blockedCount)
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			int hash = crc.GetHash(fromNodeExternalId);
			int partitionBucket = SearchAnalyticsApi.GetPartitionBucket(hash);
			using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameBlockUserFromSignalstore);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@tenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@fromNodeExternalId", SqlDbType.NVarChar).Value = fromNodeExternalId;
			sqlCommand.Parameters.Add("@lastWindowSignalCount", SqlDbType.Int).Value = lastWindowSignalCount;
			sqlCommand.Parameters.Add("@lastWindowSignalSize", SqlDbType.BigInt).Value = lastWindowSignalSize;
			sqlCommand.Parameters.Add("@expire", SqlDbType.DateTime2).Value = expire;
			sqlCommand.Parameters.Add("@blockedCount", SqlDbType.Int).Value = blockedCount;
			sqlCommand.Parameters.Add("@partitionBucket", SqlDbType.SmallInt).Value = partitionBucket;
			allPartition.ExecuteNonQuery(sqlCommand);
		}
	}

	internal bool IsUserBlockedFromSignalstore(Guid tenantId, string fromNodeExternalId, ISignalStorePartition signalStorePartition)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameIsUserBlockedFromSignalstore);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@tenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		sqlCommand.Parameters.Add("@fromNodeExternalId", SqlDbType.NVarChar).Value = fromNodeExternalId;
		SqlParameter sqlParameter = new SqlParameter("returnVal", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add(sqlParameter);
		signalStorePartition.ExecuteNonQuery(sqlCommand);
		return Convert.ToInt32(sqlParameter.Value) == 1;
	}

	internal void UnblockAllUsersForSignalstore()
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			ULS.SendTraceTag(4580173u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Unblocking all users in SignalStore partition ({1})", new object[2]
			{
				"[SignalStore]",
				allPartition.GetDatabaseName()
			}));
			using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameUnblockUsersForSignalstore);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			allPartition.ExecuteNonQuery(sqlCommand);
		}
	}

	internal void UnblockTenantForSignalstore(Guid tenantId)
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			ULS.SendTraceTag(4580174u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Unblocking tenant in SignalStore partition ({1})", new object[2]
			{
				"[SignalStore]",
				allPartition.GetDatabaseName()
			}));
			using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameUnblockUsersForSignalstore);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@tenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			allPartition.ExecuteNonQuery(sqlCommand);
		}
	}

	internal void UnblockUserForSignalstore(Guid tenantId, string fromNodeExternalId)
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			ULS.SendTraceTag(4580175u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Unblocking user in SignalStore partition ({1})", new object[2]
			{
				"[SignalStore]",
				allPartition.GetDatabaseName()
			}));
			using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameUnblockUsersForSignalstore);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@tenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@fromNodeExternalId", SqlDbType.NVarChar).Value = fromNodeExternalId;
			allPartition.ExecuteNonQuery(sqlCommand);
		}
	}

	internal Dictionary<string, List<Dictionary<string, string>>> ReadExcludedUsers()
	{
		Dictionary<string, List<Dictionary<string, string>>> dictionary = new Dictionary<string, List<Dictionary<string, string>>>();
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
			using (SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameReadExcludedUsers))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				using IDataReader dataReader = allPartition.ExecuteReader(sqlCommand);
				while (dataReader.Read())
				{
					object[] array = new object[dataReader.FieldCount];
					dataReader.GetValues(array);
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					dictionary2["tenantId"] = ((Guid)array[0]/*cast due to .constrained prefix*/).ToString();
					dictionary2["fromExternalNodeId"] = (string)array[1];
					dictionary2["expire"] = ((DateTime)array[2]).ToLongDateString();
					dictionary2["blockedCount"] = ((int)array[3]).ToString(CultureInfo.InvariantCulture);
					dictionary2["lastWindowSignalCount"] = ((int)array[4]).ToString(CultureInfo.InvariantCulture);
					dictionary2["lastWindowSignalSize"] = ((long)array[5]).ToString(CultureInfo.InvariantCulture);
					dictionary2["partitionBucket"] = ((short)array[6]).ToString(CultureInfo.InvariantCulture);
					list.Add(dictionary2);
				}
			}
			dictionary.Add(allPartition.GetDatabaseName(), list);
		}
		return dictionary;
	}

	internal SignalStoreStatisticsSummary GetSignalStoreStatistics()
	{
		SignalStoreStatisticsSummary signalStoreStatisticsSummary = new SignalStoreStatisticsSummary();
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			SignalStoreStatistics signalStoreStats = new SignalStoreStatistics(allPartition, allPartition.GetDatabaseName());
			signalStoreStatisticsSummary.AddToList(signalStoreStats);
		}
		return signalStoreStatisticsSummary;
	}

	internal static void PopulateSqlParametersFromSignalStoreFilterArguments(SignalStoreFilterArguments arguments, SqlCommand command)
	{
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = arguments.TenantId;
		command.Parameters.Add("@FromNodeExternalId", SqlDbType.NVarChar).Value = arguments.FromNodeExternalId;
		command.Parameters.Add("@ToNodeExternalId", SqlDbType.NVarChar).Value = arguments.ToNodeExternalId;
		command.Parameters.Add("@EdgeType", SqlDbType.NVarChar).Value = arguments.EdgeType;
		command.Parameters.Add("@Source", SqlDbType.NVarChar).Value = arguments.Source;
		command.Parameters.Add("@InsertionTimeFrom", SqlDbType.DateTime2).Value = arguments.InsertionTimeFrom;
		command.Parameters.Add("@InsertionTimeTo", SqlDbType.DateTime2).Value = arguments.InsertionTimeTo;
		command.Parameters.Add("@ExternalTimeFrom", SqlDbType.DateTime2).Value = arguments.ExternalTimeFrom;
		command.Parameters.Add("@ExternalTimeTo", SqlDbType.DateTime2).Value = arguments.ExternalTimeTo;
		command.Parameters.Add("@ExpiresFrom", SqlDbType.DateTime2).Value = arguments.ExpiresFrom;
		command.Parameters.Add("@ExpiresTo", SqlDbType.DateTime2).Value = arguments.ExpiresTo;
	}

	internal List<SignalStoreCountResult> CountSignals(SignalStoreFilterArguments arguments)
	{
		List<SignalStoreCountResult> list = new List<SignalStoreCountResult>();
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			long num = 0L;
			ULS.SendTraceTag(4802503u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Counting signals in SignalStore partition ({1}) with filter {2}", new object[3]
			{
				"[SignalStore]",
				allPartition.GetDatabaseName(),
				arguments
			}));
			using (SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNameCountSignals))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				PopulateSqlParametersFromSignalStoreFilterArguments(arguments, sqlCommand);
				using IDataReader dataReader = allPartition.ExecuteReader(sqlCommand);
				if (dataReader.Read())
				{
					num += Convert.ToInt64(dataReader.GetValue(0), CultureInfo.InvariantCulture);
				}
			}
			list.Add(new SignalStoreCountResult
			{
				Count = num,
				DatabaseName = allPartition.GetDatabaseName()
			});
		}
		return list;
	}

	internal void PurgeSignals(SignalStoreFilterArguments arguments)
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			ULS.SendTraceTag(4802504u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Purging signals in SignalStore partition ({1}) with filter {2}", new object[3]
			{
				"[SignalStore]",
				allPartition.GetDatabaseName(),
				arguments
			}));
			using SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNamePurgeSignals);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			PopulateSqlParametersFromSignalStoreFilterArguments(arguments, sqlCommand);
			allPartition.ExecuteNonQuery(sqlCommand);
		}
	}

	internal IList<DataTable> GetSignalStoreUsageStatistics(IList<Guid> tenantIds)
	{
		ULS.SendTraceTag(4990031u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Retrieving signal statistics from LinkDB", new object[1] { "[SignalStore]" }));
		return SignalStoreUsageStatistics.Create(new SignalStoreStatisticsRepository(SignalStoreDbCollection.GetAllPartitions()), SignalStoreUsageStatisticsQueries.GetStatisticsQueries(tenantIds));
	}

	internal void PopulateSignalStoreUsageStatistics()
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			ULS.SendTraceTag(4990032u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Populating {1} table in SignalStore partition ({2})", new object[3]
			{
				"[SignalStore]",
				SignalStoreSqlScripts.TableNameSignalStoreStatistics,
				allPartition.GetDatabaseName()
			}));
			using (SqlCommand sqlCommand = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNamePopulateStatistics))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				allPartition.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(4990033u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Populating {1} table in SignalStore partition ({2})", new object[3]
			{
				"[SignalStore]",
				SignalStoreSqlScripts.TableNameSignalStoreStatisticsUsers,
				allPartition.GetDatabaseName()
			}));
			using SqlCommand sqlCommand2 = new SqlCommand("dbo." + SignalStoreSqlScripts.SprocNamePopulateStatisticsUsers);
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			allPartition.ExecuteNonQuery(sqlCommand2);
		}
	}

	internal IList<DataTable> GetNumberOfSignalsPerType(DateTime from, DateTime to)
	{
		ULS.SendTraceTag(5325020u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Fetching number of signals per type from LinkDB, interval ({1}:{2})", new object[3] { "[SignalStore]", from, to }));
		return SignalStoreUsageStatistics.Create(new SignalStoreStatisticsRepository(SignalStoreDbCollection.GetAllPartitions()), SignalStoreUsageStatisticsQueries.GetIntervalQueries(from, to));
	}

	internal List<string> GetPartitionWeekTableNames(ISignalStorePartition partition)
	{
		List<string> list = new List<string>();
		ULS.SendTraceTag(5854740u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "{0} Fetching week table names from signalstore partition located in {1}", new object[2]
		{
			"[SignalStore]",
			partition.GetDatabaseName()
		}));
		using SqlCommand query = new SqlCommand(SignalStoreSqlScripts.SqlQueryStringGetWeekTables);
		using IDataReader dataReader = partition.ExecuteReader(query);
		while (dataReader.Read())
		{
			object[] array = new object[dataReader.FieldCount];
			dataReader.GetValues(array);
			list.Add(array[0].ToString());
		}
		return list;
	}

	private ISignalStorePartition GetPartitionOfType(Type type)
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			if (allPartition.GetType() == type)
			{
				return allPartition;
			}
		}
		string message = $"Could not find a SignalStore partition of type {type.AssemblyQualifiedName}";
		throw new Exception(message);
	}

	internal ISignalStorePartition GetReportingStorePartition()
	{
		return GetPartitionOfType(typeof(AnalyticsReportingStoreWrapper));
	}

	private long ExportAllSignals(string tableName, ISignalStorePartition fromPartition, ISignalStorePartition toPartition)
	{
		string cmdText = SignalStoreSqlScripts.CreateQuerystringExportImportAllSignals(tableName, fromPartition.GetDatabaseName(), toPartition.GetDatabaseName());
		using SqlCommand command = new SqlCommand(cmdText);
		return toPartition.ExecuteNonQueryWithTimeout(command, 3600);
	}

	internal void CreateSpoAppUser()
	{
		foreach (ISignalStorePartition allPartition in SignalStoreDbCollection.GetAllPartitions())
		{
			string databaseConnectionString = allPartition.DatabaseConnectionString;
			using SqlConnection sqlConnection = new SqlConnection(databaseConnectionString);
			sqlConnection.Open();
			string sqlRoleName = SignalStoreSqlScripts.SqlRoleName;
			string cmdText = "\r\n                    IF NOT EXISTS (select name from sys.server_principals where name like  '_SPOApp_12_5121')\r\n                        CREATE LOGIN _SPOApp_12_5121 WITH PASSWORD = 'Mdfjd$sakj943857l7sdfh##30'\r\n                    IF NOT EXISTS (select name from sys.database_principals where name like '_SPOApp_12_5121')\r\n                        BEGIN\r\n                            CREATE USER _SPOApp_12_5121 WITH DEFAULT_SCHEMA = dbo \r\n                            EXEC sp_addrolemember N'" + sqlRoleName + "', N'_SPOApp_12_5121'\r\n                        END\r\n                    ";
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.ExecuteNonQuery();
		}
	}
}
