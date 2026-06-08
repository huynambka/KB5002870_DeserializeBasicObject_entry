using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPScaleOutDatabase : SPDatabase
{
	private class MoveInsertTVPAndStoredProcedure
	{
		public string TableValuedParameter { get; private set; }

		public string StoredProcedure { get; private set; }

		public MoveInsertTVPAndStoredProcedure(string tableValuedParameter, string storedProcedure)
		{
			TableValuedParameter = tableValuedParameter;
			StoredProcedure = storedProcedure;
		}
	}

	private const int MoveInsertMaxBufferSize = 1000;

	internal const string IsDataMoveInitializationErrorProperty = "IsDataMoveInitializationError";

	private SqlSession SqlSessionInternal => new SqlSession(((SPDatabase)this).DatabaseConnectionString, SqlSessionIdentity.Process, 0, bindReqGuid: false, ((SPDatabase)this).IsSqlAzure);

	internal SPScaleOutDatabase()
	{
	}

	internal SPScaleOutDatabase(string name, SPDatabaseServiceInstance serviceInstance)
		: base(name, serviceInstance)
	{
	}

	internal SPScaleOutDatabase(SPDatabaseParameters parameters)
		: base(parameters)
	{
	}

	internal abstract int GetMoveChunkWeight(long partitionWeightToMove);

	internal SPScaleOutDatabaseDataRange GetDataRange()
	{
		return GetDataRange(SqlSessionInternal);
	}

	internal void MoveData(SPScaleOutDatabase targetDatabase, int percentage, bool upper)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Expected O, but got Unknown
		ULS.SendTraceTag(930435u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "MoveData is called for source database with id {0} and the target database with id {1}. The {2} {3}% of the data in the source database will be moved.", ((SPPersistedObject)this).Id, ((SPPersistedObject)targetDatabase).Id, upper ? "upper" : "lower", percentage));
		SPScaleOutDatabaseDataRange dataRange = GetDataRange();
		SPScaleOutDatabaseDataRange dataRange2 = targetDatabase.GetDataRange();
		bool flag = true;
		Guid correlationId = Guid.NewGuid();
		DateTime uTCDateTime = GetUTCDateTime();
		DateTime uTCDateTime2 = targetDatabase.GetUTCDateTime();
		if (upper)
		{
			if (SPScaleOutDatabaseMap.CompareCompositeKey(dataRange.RangeEnd, dataRange2.RangeStart) != 0)
			{
				flag = false;
			}
		}
		else if (SPScaleOutDatabaseMap.CompareCompositeKey(dataRange.RangeStart, dataRange2.RangeEnd) != 0)
		{
			flag = false;
		}
		if (!flag)
		{
			SPException ex = new SPException(StringResourceManager.GetString("ScaleOutDatabaseDatabasesNotAdjacent"));
			((Exception)(object)ex).Data.Add("IsDataMoveInitializationError", true);
			throw ex;
		}
		List<byte[]> list = CalculateMovePlan(percentage, upper);
		byte[] array = dataRange.RangeStart;
		byte[] array2 = dataRange.RangeEnd;
		byte[] array3 = dataRange2.RangeStart;
		byte[] array4 = dataRange2.RangeEnd;
		int num = 0;
		checked
		{
			foreach (byte[] item in list)
			{
				SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Scale Out Infrastructure: Moving chunk with limit partition key: {0} from database {1} to database {2}.", new object[3]
				{
					ByteArrayToString(item),
					((SPPersistedObject)this).Id,
					((SPPersistedObject)targetDatabase).Id
				}));
				try
				{
					byte[] array5 = (upper ? array3 : array4);
					MarkDataSubRange(item, SPScaleOutDatabaseSubRangeMode.ReadOnly, upper, array, array2, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, correlationId, num, uTCDateTime, new SPScaleOutDatabaseLogDatabaseInformation(uTCDateTime2, dataRange2.ScaleOutDatabaseId));
					targetDatabase.ExtendDataRange(item, !upper, asChanging: true, array3, array4, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, correlationId, num, uTCDateTime2, new SPScaleOutDatabaseLogDatabaseInformation(uTCDateTime, dataRange.ScaleOutDatabaseId));
					if (upper)
					{
						array3 = item;
					}
					else
					{
						array4 = item;
					}
					using (SqlCommand sqlCommand = new SqlCommand("proc_ReadDataSubRange"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.Parameters.AddWithValue("@Upper", upper);
						sqlCommand.Parameters.Add("@ReadSubRangePoint", SqlDbType.VarBinary).Value = ((object)item) ?? ((object)DBNull.Value);
						sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = ((object)array) ?? ((object)DBNull.Value);
						sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = ((object)array2) ?? ((object)DBNull.Value);
						SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
						sqlParameter.Direction = ParameterDirection.Output;
						List<MoveInsertTVPAndStoredProcedure> list2 = new List<MoveInsertTVPAndStoredProcedure>();
						using (SqlDataReader sqlDataReader = SqlSessionInternal.ExecuteReader(sqlCommand))
						{
							while (sqlDataReader.Read())
							{
								int ordinal = 0;
								string tableValuedParameter = sqlDataReader.GetString(ordinal++);
								string storedProcedure = sqlDataReader.GetString(ordinal);
								list2.Add(new MoveInsertTVPAndStoredProcedure(tableValuedParameter, storedProcedure));
							}
							int num2 = 0;
							while (sqlDataReader.NextResult())
							{
								SPMonitoredScope val2 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Scale Out Infrastructure: Moving data for table number {0} from database {1} to database {2}.", new object[3]
								{
									num2,
									((SPPersistedObject)this).Id,
									((SPPersistedObject)targetDatabase).Id
								}));
								try
								{
									string tableValuedParameter2 = list2[num2].TableValuedParameter;
									string storedProcedure2 = list2[num2].StoredProcedure;
									DataTable dataTable = null;
									bool flag2 = sqlDataReader.Read();
									if (flag2)
									{
										dataTable = CreateSchemaDataTable(sqlDataReader);
									}
									int num3 = 1;
									while (flag2)
									{
										DataRow dataRow = dataTable.NewRow();
										for (int i = 0; i < sqlDataReader.FieldCount; i++)
										{
											string name = sqlDataReader.GetName(i);
											object value = sqlDataReader.GetValue(i);
											dataRow[name] = value;
										}
										dataTable.Rows.Add(dataRow);
										if (unchecked(num3 % 1000) == 0)
										{
											targetDatabase.FlushDataMoveBuffer(dataTable, tableValuedParameter2, storedProcedure2, !upper, array5, array3, array4);
											dataTable.Clear();
										}
										flag2 = sqlDataReader.Read();
										num3++;
									}
									if (dataTable != null && dataTable.Rows.Count > 0)
									{
										targetDatabase.FlushDataMoveBuffer(dataTable, tableValuedParameter2, storedProcedure2, !upper, array5, array3, array4);
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
								num2++;
							}
						}
						HandleScaleOutOperationError(sqlParameter);
					}
					targetDatabase.MarkDataSubRange(array5, SPScaleOutDatabaseSubRangeMode.ReadOnly, !upper, array3, array4, array5, SPScaleOutDatabaseSubRangeMode.Changing, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, correlationId, num, uTCDateTime, new SPScaleOutDatabaseLogDatabaseInformation(uTCDateTime2, dataRange2.ScaleOutDatabaseId));
					MarkDataSubRange(item, SPScaleOutDatabaseSubRangeMode.Deleted, upper, array, array2, item, SPScaleOutDatabaseSubRangeMode.ReadOnly, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, correlationId, num, uTCDateTime, new SPScaleOutDatabaseLogDatabaseInformation(uTCDateTime2, dataRange2.ScaleOutDatabaseId));
					targetDatabase.MarkDataSubRange(array5, SPScaleOutDatabaseSubRangeMode.ReadWrite, !upper, array3, array4, array5, SPScaleOutDatabaseSubRangeMode.ReadOnly, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, correlationId, num, uTCDateTime, new SPScaleOutDatabaseLogDatabaseInformation(uTCDateTime2, dataRange2.ScaleOutDatabaseId));
					ClearDeletedSubRange(upper, item, array, array2, SPScaleOutDatabaseMajorAction.DataMove, correlationId, num, uTCDateTime, new SPScaleOutDatabaseLogDatabaseInformation(uTCDateTime2, dataRange2.ScaleOutDatabaseId));
					if (upper)
					{
						array2 = item;
					}
					else
					{
						array = item;
					}
					num++;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
	}

	internal void ClearDeletedSubRange(bool upper, byte[] initialDeletedSubRangePoint, byte[] initialRangeStart, byte[] initialRangeEnd, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ClearDeletedSubRange for sub range point {0} on database {1}.", new object[2]
		{
			ByteArrayToString(initialDeletedSubRangePoint),
			((SPPersistedObject)this).Id
		}));
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_ClearDeletedSubRange");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddWithValue("@Upper", upper);
			sqlCommand.Parameters.Add("@InitialDeletedSubRangePoint", SqlDbType.VarBinary).Value = ((object)initialDeletedSubRangePoint) ?? ((object)DBNull.Value);
			sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = ((object)initialRangeStart) ?? ((object)DBNull.Value);
			sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = ((object)initialRangeEnd) ?? ((object)DBNull.Value);
			sqlCommand.Parameters.AddWithValue("@MajorActionType", ConvertFromMajorScaleOutAction(majorAction));
			sqlCommand.Parameters.AddWithValue("@CorrelationId", correlationId);
			sqlCommand.Parameters.AddWithValue("@LogDetails", SPScaleOutDatabaseLogEntry.CreateLogDetails(step, majorActionStartTimeOnCurrent, otherDatabaseInformation?.MajorActionStartTime, otherDatabaseInformation?.ScaleOutDatabaseId));
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlSessionInternal.ExecuteNonQuery(sqlCommand);
			HandleScaleOutOperationError(sqlParameter);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void CreateDataRange(byte[] rangeStart, byte[] rangeEnd)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_CreateDataRange");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary).Value = ((object)rangeStart) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary).Value = ((object)rangeEnd) ?? ((object)DBNull.Value);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlSessionInternal.ExecuteNonQuery(sqlCommand);
		HandleScaleOutOperationError(sqlParameter);
	}

	internal void RenewScaleOutDatabaseId()
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_RenewScaleOutDatabaseId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlSessionInternal.ExecuteNonQuery(sqlCommand);
	}

	internal void MarkDataSubRange(byte[] subRangePoint, SPScaleOutDatabaseSubRangeMode subRangeMode, bool upper, byte[] initialRangeStart, byte[] initialRangeEnd, byte[] initialSubRangePoint, SPScaleOutDatabaseSubRangeMode initialSubRangeMode, byte[] initialOppositeSubRangePoint, SPScaleOutDatabaseSubRangeMode initialOppositeSubRangeMode, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation)
	{
		ULS.SendTraceTag(1680577u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "MarkDataSubRange for sub range point {0} to mode {1} on database {2}.", new object[3]
		{
			ByteArrayToString(subRangePoint),
			subRangeMode.ToString(),
			((SPPersistedObject)this).Id
		}));
		MarkDataSubRange(subRangePoint, subRangeMode, upper, initialRangeStart, initialRangeEnd, initialSubRangePoint, initialSubRangeMode, initialOppositeSubRangePoint, initialOppositeSubRangeMode, majorAction, correlationId, step, majorActionStartTimeOnCurrent, otherDatabaseInformation, SqlSessionInternal, ((SPPersistedObject)this).Id);
	}

	internal void ExtendDataRange(byte[] rangePoint, bool upper, bool asChanging, byte[] initialRangeStart, byte[] initialRangeEnd, byte[] initialSubRangePoint, SPScaleOutDatabaseSubRangeMode initialSubRangeMode, byte[] initialOppositeSubRangePoint, SPScaleOutDatabaseSubRangeMode initialOppositeSubRangeMode, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation)
	{
		ULS.SendTraceTag(930436u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "ExtendDataRange to the range point {0} on database {1}.", new object[2]
		{
			ByteArrayToString(rangePoint),
			((SPPersistedObject)this).Id
		}));
		using SqlCommand sqlCommand = new SqlCommand("proc_ExtendRange");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@RangePoint", SqlDbType.VarBinary).Value = ((object)rangePoint) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.AddWithValue("@Upper", upper);
		sqlCommand.Parameters.AddWithValue("@AsChanging", asChanging);
		sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = ((object)initialRangeStart) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = ((object)initialRangeEnd) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = ((object)initialSubRangePoint) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = ConvertFromSubRangeMode(initialSubRangeMode);
		sqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = ((object)initialOppositeSubRangePoint) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = ConvertFromSubRangeMode(initialOppositeSubRangeMode);
		sqlCommand.Parameters.AddWithValue("@MajorActionType", ConvertFromMajorScaleOutAction(majorAction));
		sqlCommand.Parameters.AddWithValue("@CorrelationId", correlationId);
		sqlCommand.Parameters.AddWithValue("@LogDetails", SPScaleOutDatabaseLogEntry.CreateLogDetails(step, majorActionStartTimeOnCurrent, otherDatabaseInformation?.MajorActionStartTime, otherDatabaseInformation?.ScaleOutDatabaseId));
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlSessionInternal.ExecuteNonQuery(sqlCommand);
		HandleScaleOutOperationError(sqlParameter);
	}

	internal int GetPartitionsCountAndWeight(out long totalWeight)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Scale Out Infrastructure: GetPartitionsCountAndWeight for database {0}", new object[1] { ((SPPersistedObject)this).Id }));
		try
		{
			return GetPartitionsCountAndWeight(SqlSessionInternal, out totalWeight);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal DateTime GetUTCDateTime()
	{
		return GetUTCDateTime(SqlSessionInternal);
	}

	internal IEnumerable<SPScaleOutDatabaseLogEntry> GetScaleOutLogEntries(int count, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, byte[] rangeLimitPoint)
	{
		List<SPScaleOutDatabaseLogEntry> list = new List<SPScaleOutDatabaseLogEntry>();
		using SqlCommand sqlCommand = new SqlCommand("proc_QueryScaleOutLogWithRangeLimitPoint");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@Count", count);
		sqlCommand.Parameters.AddWithValue("@MajorActionType", ConvertFromMajorScaleOutAction(majorAction));
		sqlCommand.Parameters.AddWithValue("@CorrelationId", ((object)correlationId) ?? DBNull.Value);
		sqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = ((object)rangeLimitPoint) ?? ((object)DBNull.Value);
		using SqlDataReader sqlDataReader = SqlSessionInternal.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			list.Add(ReadScaleOutLogEntry(sqlDataReader));
		}
		return list;
	}

	internal IEnumerable<SPScaleOutDatabaseLogEntry> GetScaleOutLogEntries(int count, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId)
	{
		List<SPScaleOutDatabaseLogEntry> list = new List<SPScaleOutDatabaseLogEntry>();
		using SqlCommand sqlCommand = new SqlCommand("proc_QueryScaleOutLogWithCorrelationId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@Count", count);
		sqlCommand.Parameters.AddWithValue("@MajorActionType", ConvertFromMajorScaleOutAction(majorAction));
		sqlCommand.Parameters.AddWithValue("@CorrelationId", ((object)correlationId) ?? DBNull.Value);
		using SqlDataReader sqlDataReader = SqlSessionInternal.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			list.Add(ReadScaleOutLogEntry(sqlDataReader));
		}
		return list;
	}

	internal IEnumerable<SPScaleOutDatabaseLogEntry> GetScaleOutLogEntries(int count, SPScaleOutDatabaseMajorAction majorAction)
	{
		List<SPScaleOutDatabaseLogEntry> list = new List<SPScaleOutDatabaseLogEntry>();
		using SqlCommand sqlCommand = new SqlCommand("proc_QueryScaleOutLogWithMajorAction");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@Count", count);
		sqlCommand.Parameters.AddWithValue("@MajorActionType", ConvertFromMajorScaleOutAction(majorAction));
		using SqlDataReader sqlDataReader = SqlSessionInternal.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			list.Add(ReadScaleOutLogEntry(sqlDataReader));
		}
		return list;
	}

	internal IEnumerable<SPScaleOutDatabaseLogEntry> GetScaleOutLogEntries(int count)
	{
		List<SPScaleOutDatabaseLogEntry> list = new List<SPScaleOutDatabaseLogEntry>();
		using SqlCommand sqlCommand = new SqlCommand("proc_QueryScaleOutLog");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@Count", count);
		using SqlDataReader sqlDataReader = SqlSessionInternal.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			list.Add(ReadScaleOutLogEntry(sqlDataReader));
		}
		return list;
	}

	internal void ClearScaleOutLog(int logEntryTimeout)
	{
		ULS.SendTraceTag(930437u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "ClearScaleOutLog on database {0} with log entry timeout {1} minutes.", new object[2]
		{
			((SPPersistedObject)this).Id,
			logEntryTimeout
		}));
		using SqlCommand sqlCommand = new SqlCommand("proc_ClearScaleOutLog");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@LogEntryTimeout", logEntryTimeout);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlSessionInternal.ExecuteNonQuery(sqlCommand);
		HandleScaleOutOperationError(sqlParameter);
	}

	private List<byte[]> CalculateMovePlan(int percentage, bool upper)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		long totalWeight = -1L;
		GetPartitionsCountAndWeight(out totalWeight);
		long num = checked(totalWeight * percentage) / 100;
		List<byte[]> list = null;
		int num2 = -1;
		if (num > 0)
		{
			num2 = GetMoveChunkWeight(num);
			list = CreateDataMovePlan(totalWeight, num, num2, upper);
		}
		if (list == null || list.Count == 0)
		{
			SPException ex = new SPException(StringResourceManager.GetString("ScaleOutDatabaseMovePercentageNoData"));
			((Exception)(object)ex).Data.Add("IsDataMoveInitializationError", true);
			throw ex;
		}
		return list;
	}

	private void FlushDataMoveBuffer(DataTable buffer, string tvp, string storedProcedure, bool upper, byte[] subRangePoint, byte[] initialRangeStart, byte[] initialRangeEnd)
	{
		using SqlCommand sqlCommand = new SqlCommand(storedProcedure);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Data", SqlDbType.Structured);
		sqlParameter.TypeName = tvp;
		sqlParameter.Value = buffer;
		sqlCommand.Parameters.AddWithValue("@Upper", upper);
		sqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ((object)subRangePoint) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = ((object)initialRangeStart) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = ((object)initialRangeEnd) ?? ((object)DBNull.Value);
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Output;
		SqlSessionInternal.ExecuteNonQuery(sqlCommand);
		HandleScaleOutOperationError(sqlParameter2);
	}

	private List<byte[]> CreateDataMovePlan(long totalWeight, long weightToMove, int chunkSize, bool upper)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		List<byte[]> list = new List<byte[]>();
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "CreateDataMovePlan on database {0}", new object[1] { ((SPPersistedObject)this).Id }));
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_CreateDataMovePlan");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddWithValue("@Upper", upper);
			sqlCommand.Parameters.AddWithValue("@ChunkSize", chunkSize);
			sqlCommand.Parameters.AddWithValue("@WeightToMove", weightToMove);
			sqlCommand.Parameters.AddWithValue("@TotalWeight", totalWeight);
			using SqlDataReader sqlDataReader = SqlSessionInternal.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				byte[] array = null;
				int ordinal = 0;
				if (!sqlDataReader.IsDBNull(ordinal))
				{
					long bytes = sqlDataReader.GetBytes(0, 0L, null, 0, 0);
					array = new byte[bytes];
					sqlDataReader.GetBytes(0, 0L, array, 0, checked((int)bytes));
				}
				list.Add(array);
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void HandleScaleOutOperationError(SqlParameter errorCodeParameter)
	{
		HandleScaleOutOperationError(errorCodeParameter, ((SPPersistedObject)this).Id);
	}

	internal static SPScaleOutDatabaseDataRange GetDataRange(string connectionString, bool isAzure)
	{
		SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 300, bindReqGuid: false, isAzure);
		return GetDataRange(sqlSession);
	}

	internal static int GetPartitionsCountAndWeight(string connectionString, bool isAzure, out long totalWeight)
	{
		SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 300, bindReqGuid: false, isAzure);
		return GetPartitionsCountAndWeight(sqlSession, out totalWeight);
	}

	internal static void MarkDataSubRange(byte[] subRangePoint, SPScaleOutDatabaseSubRangeMode subRangeMode, bool upper, byte[] initialRangeStart, byte[] initialRangeEnd, byte[] initialSubRangePoint, SPScaleOutDatabaseSubRangeMode initialSubRangeMode, byte[] initialOppositeSubRangePoint, SPScaleOutDatabaseSubRangeMode initialOppositeSubRangeMode, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation, string connectionString, bool isAzure)
	{
		ULS.SendTraceTag(930438u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "MarkDataSubRange for sub range point {0} to mode {1} on unattached database.", new object[2]
		{
			ByteArrayToString(subRangePoint),
			subRangeMode.ToString()
		}));
		SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 300, bindReqGuid: false, isAzure);
		MarkDataSubRange(subRangePoint, subRangeMode, upper, initialRangeStart, initialRangeEnd, initialSubRangePoint, initialSubRangeMode, initialOppositeSubRangePoint, initialOppositeSubRangeMode, majorAction, correlationId, step, majorActionStartTimeOnCurrent, otherDatabaseInformation, sqlSession, Guid.Empty);
	}

	internal static DateTime GetUTCDateTime(string connectionString, bool isAzure)
	{
		SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 300, bindReqGuid: false, isAzure);
		return GetUTCDateTime(sqlSession);
	}

	private static SPScaleOutDatabaseDataRange GetDataRange(SqlSession sqlSession)
	{
		SPScaleOutDatabaseDataRange result = null;
		using (SqlCommand sqlCommand = new SqlCommand("proc_GetDataRange"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				result = ReadDataRange(sqlDataReader);
			}
		}
		return result;
	}

	private static void MarkDataSubRange(byte[] subRangePoint, SPScaleOutDatabaseSubRangeMode subRangeMode, bool upper, byte[] initialRangeStart, byte[] initialRangeEnd, byte[] initialSubRangePoint, SPScaleOutDatabaseSubRangeMode initialSubRangeMode, byte[] initialOppositeSubRangePoint, SPScaleOutDatabaseSubRangeMode initialOppositeSubRangeMode, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation, SqlSession sqlSession, Guid databaseId)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MarkDataSubRange");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = ((object)subRangePoint) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@SubRangeMode", SqlDbType.TinyInt).Value = ConvertFromSubRangeMode(subRangeMode);
		sqlCommand.Parameters.AddWithValue("@Upper", upper);
		sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = ((object)initialRangeStart) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = ((object)initialRangeEnd) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = ((object)initialSubRangePoint) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = ConvertFromSubRangeMode(initialSubRangeMode);
		sqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = ((object)initialOppositeSubRangePoint) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = ConvertFromSubRangeMode(initialOppositeSubRangeMode);
		sqlCommand.Parameters.AddWithValue("@MajorActionType", ConvertFromMajorScaleOutAction(majorAction));
		sqlCommand.Parameters.AddWithValue("@CorrelationId", correlationId);
		sqlCommand.Parameters.AddWithValue("@LogDetails", SPScaleOutDatabaseLogEntry.CreateLogDetails(step, majorActionStartTimeOnCurrent, otherDatabaseInformation?.MajorActionStartTime, otherDatabaseInformation?.ScaleOutDatabaseId));
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		HandleScaleOutOperationError(sqlParameter, databaseId);
	}

	private static int GetPartitionsCountAndWeight(SqlSession sqlSession, out long totalWeight)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		using SqlCommand sqlCommand = new SqlCommand("proc_GetPartitionsCountAndWeight");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
		if (sqlDataReader.Read())
		{
			num = sqlDataReader.GetInt32(0);
			totalWeight = sqlDataReader.GetInt64(1);
			return num;
		}
		ULS.SendTraceTag(930439u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The database partition count cannot be retrieved for database."));
		throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseMappingsInconsistency"));
	}

	private static DateTime GetUTCDateTime(SqlSession sqlSession)
	{
		DateTime result = DateTime.MinValue;
		using (SqlCommand sqlCommand = new SqlCommand("SELECT getutcdate();"))
		{
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetDateTime(0);
			}
		}
		return result;
	}

	private static string ByteArrayToString(byte[] bytes)
	{
		if (bytes != null)
		{
			return BitConverter.ToString(bytes);
		}
		return "NULL";
	}

	private static void HandleScaleOutOperationError(SqlParameter errorCodeParameter, Guid databaseId)
	{
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (errorCodeParameter.Value != null)
		{
			switch ((int)errorCodeParameter.Value)
			{
			case -1:
				ULS.SendTraceTag(930441u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to create a data range to the databasewith id {0}. But this range already exists in this database's range mappings.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseDataRangeAlreadyExists"));
			case -2:
				ULS.SendTraceTag(930442u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to mark a sub-range in database with id {0}, but the specified sub-range point is not in existing range boundaries ofthe database.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseSubRangeViolatesRange"));
			case -3:
				ULS.SendTraceTag(930443u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A scale-out operation has been submitted to the database with id {0}and rejected due to the expected values not matching with the database.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseExpectedValuesMismatch"));
			case -4:
				ULS.SendTraceTag(930444u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to convert a deleted sub-range into a different sub-range mode in database with id {0}.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseCannotModifyDeletedSubRange"));
			case -5:
				ULS.SendTraceTag(930445u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to extend the range in database {0}. But the specified range point is actually inside the existing range.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseRangeExtensionInvalid"));
			case -6:
				ULS.SendTraceTag(930446u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to extend the range in database {0}. But there is a sub-range on the extended side of the range which is not valid for extension.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseSubRangeInvalidForRangeExtension"));
			case -7:
				ULS.SendTraceTag(930447u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been mode to shrink a sub-range in database with id {0}.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseNewSubRangeNotSpansExistingSubRange"));
			case -8:
				ULS.SendTraceTag(930448u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to convert a read-only sub-range into a changing sub-range mode in database with id {0}.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseCannotChangeReadOnlySubRangeToChanging"));
			case -9:
				ULS.SendTraceTag(930449u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to convert a changing sub-range into a read-write sub-range mode in database with id {0}.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseCannotChangeChangingSubRangeToReadWrite"));
			case -10:
				ULS.SendTraceTag(930450u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to create a new sub-range which is intersecting with an existing sub-range at the opposite half of the range in database with id {0}.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseNewSubRangeIntersectsExistingOppositeSubRange"));
			case -11:
				ULS.SendTraceTag(930451u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to clear the scale out log in database with id {0} but there are recent log entries in the log.", new object[1] { databaseId }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseLogCannotBeClearedRecentEntries"));
			}
		}
	}

	private static DataTable CreateSchemaDataTable(SqlDataReader reader)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		for (int i = 0; i < reader.FieldCount; i = checked(i + 1))
		{
			DataColumn column = new DataColumn(reader.GetName(i), reader.GetFieldType(i));
			dataTable.Columns.Add(column);
		}
		return dataTable;
	}

	private static SPScaleOutDatabaseLogEntry ReadScaleOutLogEntry(SqlDataReader reader)
	{
		int num = 0;
		long num2 = -1L;
		SPScaleOutDatabaseMinorAction minorAction = ConvertToMinorScaleOutAction(reader.GetByte(num));
		checked
		{
			num++;
			SPScaleOutDatabaseMajorAction majorAction = ConvertToMajorScaleOutAction(reader.GetByte(num));
			num++;
			Guid guid = reader.GetGuid(num);
			num++;
			byte[] array = null;
			if (!reader.IsDBNull(num))
			{
				num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array = new byte[num2];
				reader.GetBytes(num, 0L, array, 0, (int)num2);
			}
			num++;
			byte[] array2 = null;
			if (!reader.IsDBNull(num))
			{
				num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array2 = new byte[num2];
				reader.GetBytes(num, 0L, array2, 0, (int)num2);
			}
			num++;
			DateTime dateTime = reader.GetDateTime(num);
			num++;
			string details = reader.GetString(num);
			num++;
			DateTime dateTime2 = reader.GetDateTime(num);
			return new SPScaleOutDatabaseLogEntry(majorAction, minorAction, guid, array, array2, dateTime, details, dateTime2);
		}
	}

	private static SPScaleOutDatabaseDataRange ReadDataRange(SqlDataReader reader)
	{
		int num = 0;
		long num2 = -1L;
		Guid guid = reader.GetGuid(num);
		checked
		{
			num++;
			byte[] array = null;
			if (!reader.IsDBNull(num))
			{
				num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array = new byte[num2];
				reader.GetBytes(num, 0L, array, 0, (int)num2);
			}
			num++;
			byte[] array2 = null;
			if (!reader.IsDBNull(num))
			{
				num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array2 = new byte[num2];
				reader.GetBytes(num, 0L, array2, 0, (int)num2);
			}
			num++;
			byte[] array3 = null;
			if (!reader.IsDBNull(num))
			{
				num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array3 = new byte[num2];
				reader.GetBytes(num, 0L, array3, 0, (int)num2);
			}
			num++;
			byte? subRangeMode = (reader.IsDBNull(num) ? ((byte?)null) : new byte?(reader.GetByte(num)));
			num++;
			byte[] array4 = null;
			if (!reader.IsDBNull(num))
			{
				num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array4 = new byte[num2];
				reader.GetBytes(num, 0L, array4, 0, (int)num2);
			}
			num++;
			byte? subRangeMode2 = (reader.IsDBNull(num) ? ((byte?)null) : new byte?(reader.GetByte(num)));
			num++;
			return new SPScaleOutDatabaseDataRange(guid, array, array2, array3, ConvertToSubRangeMode(subRangeMode), array4, ConvertToSubRangeMode(subRangeMode2));
		}
	}

	private static SPScaleOutDatabaseSubRangeMode ConvertToSubRangeMode(byte? subRangeMode)
	{
		SPScaleOutDatabaseSubRangeMode result = SPScaleOutDatabaseSubRangeMode.ReadWrite;
		switch (subRangeMode)
		{
		case 1:
			result = SPScaleOutDatabaseSubRangeMode.ReadOnly;
			break;
		case 2:
			result = SPScaleOutDatabaseSubRangeMode.Changing;
			break;
		case 3:
			result = SPScaleOutDatabaseSubRangeMode.Deleted;
			break;
		}
		return result;
	}

	private static object ConvertFromSubRangeMode(SPScaleOutDatabaseSubRangeMode subRangeMode)
	{
		object result = null;
		switch (subRangeMode)
		{
		case SPScaleOutDatabaseSubRangeMode.ReadWrite:
			result = DBNull.Value;
			break;
		case SPScaleOutDatabaseSubRangeMode.ReadOnly:
			result = (byte)1;
			break;
		case SPScaleOutDatabaseSubRangeMode.Changing:
			result = (byte)2;
			break;
		case SPScaleOutDatabaseSubRangeMode.Deleted:
			result = (byte)3;
			break;
		}
		return result;
	}

	private static byte ConvertFromMajorScaleOutAction(SPScaleOutDatabaseMajorAction action)
	{
		byte result = 0;
		switch (action)
		{
		case SPScaleOutDatabaseMajorAction.DataMove:
			result = 0;
			break;
		case SPScaleOutDatabaseMajorAction.Recovery:
			result = 1;
			break;
		}
		return result;
	}

	private static SPScaleOutDatabaseMajorAction ConvertToMajorScaleOutAction(byte action)
	{
		SPScaleOutDatabaseMajorAction result = SPScaleOutDatabaseMajorAction.DataMove;
		switch (action)
		{
		case 0:
			result = SPScaleOutDatabaseMajorAction.DataMove;
			break;
		case 1:
			result = SPScaleOutDatabaseMajorAction.Recovery;
			break;
		}
		return result;
	}

	private static SPScaleOutDatabaseMinorAction ConvertToMinorScaleOutAction(byte action)
	{
		SPScaleOutDatabaseMinorAction result = SPScaleOutDatabaseMinorAction.SubRangeMarkedReadWrite;
		switch (action)
		{
		case 0:
			result = SPScaleOutDatabaseMinorAction.SubRangeMarkedReadWrite;
			break;
		case 1:
			result = SPScaleOutDatabaseMinorAction.SubRangeMarkedReadOnly;
			break;
		case 2:
			result = SPScaleOutDatabaseMinorAction.SubRangeMarkedChanging;
			break;
		case 3:
			result = SPScaleOutDatabaseMinorAction.SubRangeMarkedDeleted;
			break;
		case 4:
			result = SPScaleOutDatabaseMinorAction.RangedExtended;
			break;
		case 5:
			result = SPScaleOutDatabaseMinorAction.DeletedSubRangeCleared;
			break;
		}
		return result;
	}
}
