using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200270F RID: 9999
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPScaleOutDatabase : SPDatabase
	{
		// Token: 0x060181D4 RID: 98772 RVA: 0x0091B8E3 File Offset: 0x00919AE3
		internal SPScaleOutDatabase()
		{
		}

		// Token: 0x060181D5 RID: 98773 RVA: 0x0091B8EB File Offset: 0x00919AEB
		internal SPScaleOutDatabase(string name, SPDatabaseServiceInstance serviceInstance)
			: base(name, serviceInstance)
		{
		}

		// Token: 0x060181D6 RID: 98774 RVA: 0x0091B8F5 File Offset: 0x00919AF5
		internal SPScaleOutDatabase(SPDatabaseParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x17007448 RID: 29768
		// (get) Token: 0x060181D7 RID: 98775 RVA: 0x0091B8FE File Offset: 0x00919AFE
		private SqlSession SqlSessionInternal
		{
			get
			{
				return new SqlSession(base.DatabaseConnectionString, SqlSessionIdentity.Process, 0, false, new bool?(base.IsSqlAzure), null);
			}
		}

		// Token: 0x060181D8 RID: 98776
		internal abstract int GetMoveChunkWeight(long partitionWeightToMove);

		// Token: 0x060181D9 RID: 98777 RVA: 0x0091B91A File Offset: 0x00919B1A
		internal SPScaleOutDatabaseDataRange GetDataRange()
		{
			return SPScaleOutDatabase.GetDataRange(this.SqlSessionInternal);
		}

		// Token: 0x060181DA RID: 98778 RVA: 0x0091B928 File Offset: 0x00919B28
		internal void MoveData(SPScaleOutDatabase targetDatabase, int percentage, bool upper)
		{
			ULS.SendTraceTag(930435U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "MoveData is called for source database with id {0} and the target database with id {1}. The {2} {3}% of the data in the source database will be moved.", new object[]
			{
				base.Id,
				targetDatabase.Id,
				upper ? "upper" : "lower",
				percentage
			}));
			SPScaleOutDatabaseDataRange dataRange = this.GetDataRange();
			SPScaleOutDatabaseDataRange dataRange2 = targetDatabase.GetDataRange();
			bool flag = true;
			Guid guid = Guid.NewGuid();
			DateTime utcdateTime = this.GetUTCDateTime();
			DateTime utcdateTime2 = targetDatabase.GetUTCDateTime();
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
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseDatabasesNotAdjacent", new object[0]))
				{
					Data = { { "IsDataMoveInitializationError", true } }
				};
			}
			List<byte[]> list = this.CalculateMovePlan(percentage, upper);
			byte[] array = dataRange.RangeStart;
			byte[] array2 = dataRange.RangeEnd;
			byte[] array3 = dataRange2.RangeStart;
			byte[] array4 = dataRange2.RangeEnd;
			int num = 0;
			foreach (byte[] array5 in list)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Scale Out Infrastructure: Moving chunk with limit partition key: {0} from database {1} to database {2}.", new object[]
				{
					SPScaleOutDatabase.ByteArrayToString(array5),
					base.Id,
					targetDatabase.Id
				})))
				{
					byte[] array6 = (upper ? array3 : array4);
					this.MarkDataSubRange(array5, SPScaleOutDatabaseSubRangeMode.ReadOnly, upper, array, array2, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, guid, num, utcdateTime, new SPScaleOutDatabaseLogDatabaseInformation(utcdateTime2, dataRange2.ScaleOutDatabaseId));
					targetDatabase.ExtendDataRange(array5, !upper, true, array3, array4, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, guid, num, utcdateTime2, new SPScaleOutDatabaseLogDatabaseInformation(utcdateTime, dataRange.ScaleOutDatabaseId));
					if (upper)
					{
						array3 = array5;
					}
					else
					{
						array4 = array5;
					}
					using (SqlCommand sqlCommand = new SqlCommand("proc_ReadDataSubRange"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.Parameters.AddWithValue("@Upper", upper);
						sqlCommand.Parameters.Add("@ReadSubRangePoint", SqlDbType.VarBinary).Value = array5 ?? DBNull.Value;
						sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = array ?? DBNull.Value;
						sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = array2 ?? DBNull.Value;
						SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
						sqlParameter.Direction = ParameterDirection.Output;
						List<SPScaleOutDatabase.MoveInsertTVPAndStoredProcedure> list2 = new List<SPScaleOutDatabase.MoveInsertTVPAndStoredProcedure>();
						using (SqlDataReader sqlDataReader = this.SqlSessionInternal.ExecuteReader(sqlCommand))
						{
							while (sqlDataReader.Read())
							{
								int num2 = 0;
								string @string = sqlDataReader.GetString(num2++);
								string string2 = sqlDataReader.GetString(num2);
								list2.Add(new SPScaleOutDatabase.MoveInsertTVPAndStoredProcedure(@string, string2));
							}
							int num3 = 0;
							while (sqlDataReader.NextResult())
							{
								using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Scale Out Infrastructure: Moving data for table number {0} from database {1} to database {2}.", new object[] { num3, base.Id, targetDatabase.Id })))
								{
									string tableValuedParameter = list2[num3].TableValuedParameter;
									string storedProcedure = list2[num3].StoredProcedure;
									DataTable dataTable = null;
									bool flag2 = sqlDataReader.Read();
									if (flag2)
									{
										dataTable = SPScaleOutDatabase.CreateSchemaDataTable(sqlDataReader);
									}
									int num4 = 1;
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
										if (num4 % 1000 == 0)
										{
											targetDatabase.FlushDataMoveBuffer(dataTable, tableValuedParameter, storedProcedure, !upper, array6, array3, array4);
											dataTable.Clear();
										}
										flag2 = sqlDataReader.Read();
										num4++;
									}
									if (dataTable != null && dataTable.Rows.Count > 0)
									{
										targetDatabase.FlushDataMoveBuffer(dataTable, tableValuedParameter, storedProcedure, !upper, array6, array3, array4);
									}
								}
								num3++;
							}
						}
						this.HandleScaleOutOperationError(sqlParameter);
					}
					targetDatabase.MarkDataSubRange(array6, SPScaleOutDatabaseSubRangeMode.ReadOnly, !upper, array3, array4, array6, SPScaleOutDatabaseSubRangeMode.Changing, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, guid, num, utcdateTime, new SPScaleOutDatabaseLogDatabaseInformation(utcdateTime2, dataRange2.ScaleOutDatabaseId));
					this.MarkDataSubRange(array5, SPScaleOutDatabaseSubRangeMode.Deleted, upper, array, array2, array5, SPScaleOutDatabaseSubRangeMode.ReadOnly, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, guid, num, utcdateTime, new SPScaleOutDatabaseLogDatabaseInformation(utcdateTime2, dataRange2.ScaleOutDatabaseId));
					targetDatabase.MarkDataSubRange(array6, SPScaleOutDatabaseSubRangeMode.ReadWrite, !upper, array3, array4, array6, SPScaleOutDatabaseSubRangeMode.ReadOnly, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, SPScaleOutDatabaseMajorAction.DataMove, guid, num, utcdateTime, new SPScaleOutDatabaseLogDatabaseInformation(utcdateTime2, dataRange2.ScaleOutDatabaseId));
					this.ClearDeletedSubRange(upper, array5, array, array2, SPScaleOutDatabaseMajorAction.DataMove, guid, num, utcdateTime, new SPScaleOutDatabaseLogDatabaseInformation(utcdateTime2, dataRange2.ScaleOutDatabaseId));
					if (upper)
					{
						array2 = array5;
					}
					else
					{
						array = array5;
					}
					num++;
				}
			}
		}

		// Token: 0x060181DB RID: 98779 RVA: 0x0091BEF8 File Offset: 0x0091A0F8
		internal void ClearDeletedSubRange(bool upper, byte[] initialDeletedSubRangePoint, byte[] initialRangeStart, byte[] initialRangeEnd, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ClearDeletedSubRange for sub range point {0} on database {1}.", new object[]
			{
				SPScaleOutDatabase.ByteArrayToString(initialDeletedSubRangePoint),
				base.Id
			})))
			{
				using (SqlCommand sqlCommand = new SqlCommand("proc_ClearDeletedSubRange"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.AddWithValue("@Upper", upper);
					sqlCommand.Parameters.Add("@InitialDeletedSubRangePoint", SqlDbType.VarBinary).Value = initialDeletedSubRangePoint ?? DBNull.Value;
					sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = initialRangeStart ?? DBNull.Value;
					sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = initialRangeEnd ?? DBNull.Value;
					sqlCommand.Parameters.AddWithValue("@MajorActionType", SPScaleOutDatabase.ConvertFromMajorScaleOutAction(majorAction));
					sqlCommand.Parameters.AddWithValue("@CorrelationId", correlationId);
					sqlCommand.Parameters.AddWithValue("@LogDetails", SPScaleOutDatabaseLogEntry.CreateLogDetails(step, majorActionStartTimeOnCurrent, (otherDatabaseInformation == null) ? null : new DateTime?(otherDatabaseInformation.MajorActionStartTime), (otherDatabaseInformation == null) ? null : new Guid?(otherDatabaseInformation.ScaleOutDatabaseId)));
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					this.SqlSessionInternal.ExecuteNonQuery(sqlCommand);
					this.HandleScaleOutOperationError(sqlParameter);
				}
			}
		}

		// Token: 0x060181DC RID: 98780 RVA: 0x0091C0C8 File Offset: 0x0091A2C8
		internal void CreateDataRange(byte[] rangeStart, byte[] rangeEnd)
		{
			using (SqlCommand sqlCommand = new SqlCommand("proc_CreateDataRange"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary).Value = rangeStart ?? DBNull.Value;
				sqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary).Value = rangeEnd ?? DBNull.Value;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				this.SqlSessionInternal.ExecuteNonQuery(sqlCommand);
				this.HandleScaleOutOperationError(sqlParameter);
			}
		}

		// Token: 0x060181DD RID: 98781 RVA: 0x0091C174 File Offset: 0x0091A374
		internal void RenewScaleOutDatabaseId()
		{
			using (SqlCommand sqlCommand = new SqlCommand("proc_RenewScaleOutDatabaseId"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				this.SqlSessionInternal.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x060181DE RID: 98782 RVA: 0x0091C1BC File Offset: 0x0091A3BC
		internal void MarkDataSubRange(byte[] subRangePoint, SPScaleOutDatabaseSubRangeMode subRangeMode, bool upper, byte[] initialRangeStart, byte[] initialRangeEnd, byte[] initialSubRangePoint, SPScaleOutDatabaseSubRangeMode initialSubRangeMode, byte[] initialOppositeSubRangePoint, SPScaleOutDatabaseSubRangeMode initialOppositeSubRangeMode, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation)
		{
			ULS.SendTraceTag(1680577U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "MarkDataSubRange for sub range point {0} to mode {1} on database {2}.", new object[]
			{
				SPScaleOutDatabase.ByteArrayToString(subRangePoint),
				subRangeMode.ToString(),
				base.Id
			}));
			SPScaleOutDatabase.MarkDataSubRange(subRangePoint, subRangeMode, upper, initialRangeStart, initialRangeEnd, initialSubRangePoint, initialSubRangeMode, initialOppositeSubRangePoint, initialOppositeSubRangeMode, majorAction, correlationId, step, majorActionStartTimeOnCurrent, otherDatabaseInformation, this.SqlSessionInternal, base.Id);
		}

		// Token: 0x060181DF RID: 98783 RVA: 0x0091C240 File Offset: 0x0091A440
		internal void ExtendDataRange(byte[] rangePoint, bool upper, bool asChanging, byte[] initialRangeStart, byte[] initialRangeEnd, byte[] initialSubRangePoint, SPScaleOutDatabaseSubRangeMode initialSubRangeMode, byte[] initialOppositeSubRangePoint, SPScaleOutDatabaseSubRangeMode initialOppositeSubRangeMode, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation)
		{
			ULS.SendTraceTag(930436U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "ExtendDataRange to the range point {0} on database {1}.", new object[]
			{
				SPScaleOutDatabase.ByteArrayToString(rangePoint),
				base.Id
			}));
			using (SqlCommand sqlCommand = new SqlCommand("proc_ExtendRange"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@RangePoint", SqlDbType.VarBinary).Value = rangePoint ?? DBNull.Value;
				sqlCommand.Parameters.AddWithValue("@Upper", upper);
				sqlCommand.Parameters.AddWithValue("@AsChanging", asChanging);
				sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = initialRangeStart ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = initialRangeEnd ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = initialSubRangePoint ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = SPScaleOutDatabase.ConvertFromSubRangeMode(initialSubRangeMode);
				sqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = initialOppositeSubRangePoint ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = SPScaleOutDatabase.ConvertFromSubRangeMode(initialOppositeSubRangeMode);
				sqlCommand.Parameters.AddWithValue("@MajorActionType", SPScaleOutDatabase.ConvertFromMajorScaleOutAction(majorAction));
				sqlCommand.Parameters.AddWithValue("@CorrelationId", correlationId);
				sqlCommand.Parameters.AddWithValue("@LogDetails", SPScaleOutDatabaseLogEntry.CreateLogDetails(step, majorActionStartTimeOnCurrent, (otherDatabaseInformation == null) ? null : new DateTime?(otherDatabaseInformation.MajorActionStartTime), (otherDatabaseInformation == null) ? null : new Guid?(otherDatabaseInformation.ScaleOutDatabaseId)));
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				this.SqlSessionInternal.ExecuteNonQuery(sqlCommand);
				this.HandleScaleOutOperationError(sqlParameter);
			}
		}

		// Token: 0x060181E0 RID: 98784 RVA: 0x0091C48C File Offset: 0x0091A68C
		internal int GetPartitionsCountAndWeight(out long totalWeight)
		{
			int partitionsCountAndWeight;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Scale Out Infrastructure: GetPartitionsCountAndWeight for database {0}", new object[] { base.Id })))
			{
				partitionsCountAndWeight = SPScaleOutDatabase.GetPartitionsCountAndWeight(this.SqlSessionInternal, out totalWeight);
			}
			return partitionsCountAndWeight;
		}

		// Token: 0x060181E1 RID: 98785 RVA: 0x0091C4F0 File Offset: 0x0091A6F0
		internal DateTime GetUTCDateTime()
		{
			return SPScaleOutDatabase.GetUTCDateTime(this.SqlSessionInternal);
		}

		// Token: 0x060181E2 RID: 98786 RVA: 0x0091C500 File Offset: 0x0091A700
		internal IEnumerable<SPScaleOutDatabaseLogEntry> GetScaleOutLogEntries(int count, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, byte[] rangeLimitPoint)
		{
			List<SPScaleOutDatabaseLogEntry> list = new List<SPScaleOutDatabaseLogEntry>();
			using (SqlCommand sqlCommand = new SqlCommand("proc_QueryScaleOutLogWithRangeLimitPoint"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@Count", count);
				sqlCommand.Parameters.AddWithValue("@MajorActionType", SPScaleOutDatabase.ConvertFromMajorScaleOutAction(majorAction));
				sqlCommand.Parameters.AddWithValue("@CorrelationId", correlationId ?? DBNull.Value);
				sqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = rangeLimitPoint ?? DBNull.Value;
				using (SqlDataReader sqlDataReader = this.SqlSessionInternal.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add(SPScaleOutDatabase.ReadScaleOutLogEntry(sqlDataReader));
					}
				}
			}
			return list;
		}

		// Token: 0x060181E3 RID: 98787 RVA: 0x0091C5F4 File Offset: 0x0091A7F4
		internal IEnumerable<SPScaleOutDatabaseLogEntry> GetScaleOutLogEntries(int count, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId)
		{
			List<SPScaleOutDatabaseLogEntry> list = new List<SPScaleOutDatabaseLogEntry>();
			using (SqlCommand sqlCommand = new SqlCommand("proc_QueryScaleOutLogWithCorrelationId"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@Count", count);
				sqlCommand.Parameters.AddWithValue("@MajorActionType", SPScaleOutDatabase.ConvertFromMajorScaleOutAction(majorAction));
				sqlCommand.Parameters.AddWithValue("@CorrelationId", correlationId ?? DBNull.Value);
				using (SqlDataReader sqlDataReader = this.SqlSessionInternal.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add(SPScaleOutDatabase.ReadScaleOutLogEntry(sqlDataReader));
					}
				}
			}
			return list;
		}

		// Token: 0x060181E4 RID: 98788 RVA: 0x0091C6C4 File Offset: 0x0091A8C4
		internal IEnumerable<SPScaleOutDatabaseLogEntry> GetScaleOutLogEntries(int count, SPScaleOutDatabaseMajorAction majorAction)
		{
			List<SPScaleOutDatabaseLogEntry> list = new List<SPScaleOutDatabaseLogEntry>();
			using (SqlCommand sqlCommand = new SqlCommand("proc_QueryScaleOutLogWithMajorAction"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@Count", count);
				sqlCommand.Parameters.AddWithValue("@MajorActionType", SPScaleOutDatabase.ConvertFromMajorScaleOutAction(majorAction));
				using (SqlDataReader sqlDataReader = this.SqlSessionInternal.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add(SPScaleOutDatabase.ReadScaleOutLogEntry(sqlDataReader));
					}
				}
			}
			return list;
		}

		// Token: 0x060181E5 RID: 98789 RVA: 0x0091C774 File Offset: 0x0091A974
		internal IEnumerable<SPScaleOutDatabaseLogEntry> GetScaleOutLogEntries(int count)
		{
			List<SPScaleOutDatabaseLogEntry> list = new List<SPScaleOutDatabaseLogEntry>();
			using (SqlCommand sqlCommand = new SqlCommand("proc_QueryScaleOutLog"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@Count", count);
				using (SqlDataReader sqlDataReader = this.SqlSessionInternal.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add(SPScaleOutDatabase.ReadScaleOutLogEntry(sqlDataReader));
					}
				}
			}
			return list;
		}

		// Token: 0x060181E6 RID: 98790 RVA: 0x0091C808 File Offset: 0x0091AA08
		internal void ClearScaleOutLog(int logEntryTimeout)
		{
			ULS.SendTraceTag(930437U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "ClearScaleOutLog on database {0} with log entry timeout {1} minutes.", new object[] { base.Id, logEntryTimeout }));
			using (SqlCommand sqlCommand = new SqlCommand("proc_ClearScaleOutLog"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@LogEntryTimeout", logEntryTimeout);
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				this.SqlSessionInternal.ExecuteNonQuery(sqlCommand);
				this.HandleScaleOutOperationError(sqlParameter);
			}
		}

		// Token: 0x060181E7 RID: 98791 RVA: 0x0091C8C8 File Offset: 0x0091AAC8
		private List<byte[]> CalculateMovePlan(int percentage, bool upper)
		{
			long num = -1L;
			this.GetPartitionsCountAndWeight(out num);
			long num2 = num * (long)percentage / 100L;
			List<byte[]> list = null;
			if (num2 > 0L)
			{
				int moveChunkWeight = this.GetMoveChunkWeight(num2);
				list = this.CreateDataMovePlan(num, num2, moveChunkWeight, upper);
			}
			if (list == null || list.Count == 0)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseMovePercentageNoData", new object[0]))
				{
					Data = { { "IsDataMoveInitializationError", true } }
				};
			}
			return list;
		}

		// Token: 0x060181E8 RID: 98792 RVA: 0x0091C948 File Offset: 0x0091AB48
		private void FlushDataMoveBuffer(DataTable buffer, string tvp, string storedProcedure, bool upper, byte[] subRangePoint, byte[] initialRangeStart, byte[] initialRangeEnd)
		{
			using (SqlCommand sqlCommand = new SqlCommand(storedProcedure))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Data", SqlDbType.Structured);
				sqlParameter.TypeName = tvp;
				sqlParameter.Value = buffer;
				sqlCommand.Parameters.AddWithValue("@Upper", upper);
				sqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = subRangePoint ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = initialRangeStart ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = initialRangeEnd ?? DBNull.Value;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				sqlParameter2.Direction = ParameterDirection.Output;
				this.SqlSessionInternal.ExecuteNonQuery(sqlCommand);
				this.HandleScaleOutOperationError(sqlParameter2);
			}
		}

		// Token: 0x060181E9 RID: 98793 RVA: 0x0091CA4C File Offset: 0x0091AC4C
		private List<byte[]> CreateDataMovePlan(long totalWeight, long weightToMove, int chunkSize, bool upper)
		{
			List<byte[]> list = new List<byte[]>();
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "CreateDataMovePlan on database {0}", new object[] { base.Id })))
			{
				using (SqlCommand sqlCommand = new SqlCommand("proc_CreateDataMovePlan"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.AddWithValue("@Upper", upper);
					sqlCommand.Parameters.AddWithValue("@ChunkSize", chunkSize);
					sqlCommand.Parameters.AddWithValue("@WeightToMove", weightToMove);
					sqlCommand.Parameters.AddWithValue("@TotalWeight", totalWeight);
					using (SqlDataReader sqlDataReader = this.SqlSessionInternal.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							byte[] array = null;
							int num = 0;
							if (!sqlDataReader.IsDBNull(num))
							{
								long bytes = sqlDataReader.GetBytes(0, 0L, null, 0, 0);
								array = new byte[bytes];
								sqlDataReader.GetBytes(0, 0L, array, 0, (int)bytes);
							}
							list.Add(array);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060181EA RID: 98794 RVA: 0x0091CBA0 File Offset: 0x0091ADA0
		private void HandleScaleOutOperationError(SqlParameter errorCodeParameter)
		{
			SPScaleOutDatabase.HandleScaleOutOperationError(errorCodeParameter, base.Id);
		}

		// Token: 0x060181EB RID: 98795 RVA: 0x0091CBB0 File Offset: 0x0091ADB0
		internal static SPScaleOutDatabaseDataRange GetDataRange(string connectionString, bool isAzure)
		{
			SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 300, false, new bool?(isAzure), null);
			return SPScaleOutDatabase.GetDataRange(sqlSession);
		}

		// Token: 0x060181EC RID: 98796 RVA: 0x0091CBD8 File Offset: 0x0091ADD8
		internal static int GetPartitionsCountAndWeight(string connectionString, bool isAzure, out long totalWeight)
		{
			SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 300, false, new bool?(isAzure), null);
			return SPScaleOutDatabase.GetPartitionsCountAndWeight(sqlSession, out totalWeight);
		}

		// Token: 0x060181ED RID: 98797 RVA: 0x0091CC04 File Offset: 0x0091AE04
		internal static void MarkDataSubRange(byte[] subRangePoint, SPScaleOutDatabaseSubRangeMode subRangeMode, bool upper, byte[] initialRangeStart, byte[] initialRangeEnd, byte[] initialSubRangePoint, SPScaleOutDatabaseSubRangeMode initialSubRangeMode, byte[] initialOppositeSubRangePoint, SPScaleOutDatabaseSubRangeMode initialOppositeSubRangeMode, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation, string connectionString, bool isAzure)
		{
			ULS.SendTraceTag(930438U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "MarkDataSubRange for sub range point {0} to mode {1} on unattached database.", new object[]
			{
				SPScaleOutDatabase.ByteArrayToString(subRangePoint),
				subRangeMode.ToString()
			}));
			SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 300, false, new bool?(isAzure), null);
			SPScaleOutDatabase.MarkDataSubRange(subRangePoint, subRangeMode, upper, initialRangeStart, initialRangeEnd, initialSubRangePoint, initialSubRangeMode, initialOppositeSubRangePoint, initialOppositeSubRangeMode, majorAction, correlationId, step, majorActionStartTimeOnCurrent, otherDatabaseInformation, sqlSession, Guid.Empty);
		}

		// Token: 0x060181EE RID: 98798 RVA: 0x0091CC8C File Offset: 0x0091AE8C
		internal static DateTime GetUTCDateTime(string connectionString, bool isAzure)
		{
			SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 300, false, new bool?(isAzure), null);
			return SPScaleOutDatabase.GetUTCDateTime(sqlSession);
		}

		// Token: 0x060181EF RID: 98799 RVA: 0x0091CCB4 File Offset: 0x0091AEB4
		private static SPScaleOutDatabaseDataRange GetDataRange(SqlSession sqlSession)
		{
			SPScaleOutDatabaseDataRange spscaleOutDatabaseDataRange = null;
			using (SqlCommand sqlCommand = new SqlCommand("proc_GetDataRange"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						spscaleOutDatabaseDataRange = SPScaleOutDatabase.ReadDataRange(sqlDataReader);
					}
				}
			}
			return spscaleOutDatabaseDataRange;
		}

		// Token: 0x060181F0 RID: 98800 RVA: 0x0091CD24 File Offset: 0x0091AF24
		private static void MarkDataSubRange(byte[] subRangePoint, SPScaleOutDatabaseSubRangeMode subRangeMode, bool upper, byte[] initialRangeStart, byte[] initialRangeEnd, byte[] initialSubRangePoint, SPScaleOutDatabaseSubRangeMode initialSubRangeMode, byte[] initialOppositeSubRangePoint, SPScaleOutDatabaseSubRangeMode initialOppositeSubRangeMode, SPScaleOutDatabaseMajorAction majorAction, Guid correlationId, int step, DateTime majorActionStartTimeOnCurrent, SPScaleOutDatabaseLogDatabaseInformation otherDatabaseInformation, SqlSession sqlSession, Guid databaseId)
		{
			using (SqlCommand sqlCommand = new SqlCommand("proc_MarkDataSubRange"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = subRangePoint ?? DBNull.Value;
				sqlCommand.Parameters.Add("@SubRangeMode", SqlDbType.TinyInt).Value = SPScaleOutDatabase.ConvertFromSubRangeMode(subRangeMode);
				sqlCommand.Parameters.AddWithValue("@Upper", upper);
				sqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = initialRangeStart ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = initialRangeEnd ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = initialSubRangePoint ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = SPScaleOutDatabase.ConvertFromSubRangeMode(initialSubRangeMode);
				sqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = initialOppositeSubRangePoint ?? DBNull.Value;
				sqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = SPScaleOutDatabase.ConvertFromSubRangeMode(initialOppositeSubRangeMode);
				sqlCommand.Parameters.AddWithValue("@MajorActionType", SPScaleOutDatabase.ConvertFromMajorScaleOutAction(majorAction));
				sqlCommand.Parameters.AddWithValue("@CorrelationId", correlationId);
				sqlCommand.Parameters.AddWithValue("@LogDetails", SPScaleOutDatabaseLogEntry.CreateLogDetails(step, majorActionStartTimeOnCurrent, (otherDatabaseInformation == null) ? null : new DateTime?(otherDatabaseInformation.MajorActionStartTime), (otherDatabaseInformation == null) ? null : new Guid?(otherDatabaseInformation.ScaleOutDatabaseId)));
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlSession.ExecuteNonQuery(sqlCommand);
				SPScaleOutDatabase.HandleScaleOutOperationError(sqlParameter, databaseId);
			}
		}

		// Token: 0x060181F1 RID: 98801 RVA: 0x0091CF34 File Offset: 0x0091B134
		private static int GetPartitionsCountAndWeight(SqlSession sqlSession, out long totalWeight)
		{
			int num = -1;
			using (SqlCommand sqlCommand = new SqlCommand("proc_GetPartitionsCountAndWeight"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
				{
					if (!sqlDataReader.Read())
					{
						ULS.SendTraceTag(930439U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The database partition count cannot be retrieved for database.", new object[0]));
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseMappingsInconsistency", new object[0]));
					}
					num = sqlDataReader.GetInt32(0);
					totalWeight = sqlDataReader.GetInt64(1);
				}
			}
			return num;
		}

		// Token: 0x060181F2 RID: 98802 RVA: 0x0091CFF0 File Offset: 0x0091B1F0
		private static DateTime GetUTCDateTime(SqlSession sqlSession)
		{
			DateTime dateTime = DateTime.MinValue;
			using (SqlCommand sqlCommand = new SqlCommand("SELECT getutcdate();"))
			{
				sqlCommand.CommandType = CommandType.Text;
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						dateTime = sqlDataReader.GetDateTime(0);
					}
				}
			}
			return dateTime;
		}

		// Token: 0x060181F3 RID: 98803 RVA: 0x0091D064 File Offset: 0x0091B264
		private static string ByteArrayToString(byte[] bytes)
		{
			if (bytes != null)
			{
				return BitConverter.ToString(bytes);
			}
			return "NULL";
		}

		// Token: 0x060181F4 RID: 98804 RVA: 0x0091D078 File Offset: 0x0091B278
		private static void HandleScaleOutOperationError(SqlParameter errorCodeParameter, Guid databaseId)
		{
			if (errorCodeParameter.Value == null)
			{
				return;
			}
			switch ((int)errorCodeParameter.Value)
			{
			case -11:
				ULS.SendTraceTag(930451U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to clear the scale out log in database with id {0} but there are recent log entries in the log.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseLogCannotBeClearedRecentEntries", new object[0]));
			case -10:
				ULS.SendTraceTag(930450U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to create a new sub-range which is intersecting with an existing sub-range at the opposite half of the range in database with id {0}.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseNewSubRangeIntersectsExistingOppositeSubRange", new object[0]));
			case -9:
				ULS.SendTraceTag(930449U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to convert a changing sub-range into a read-write sub-range mode in database with id {0}.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseCannotChangeChangingSubRangeToReadWrite", new object[0]));
			case -8:
				ULS.SendTraceTag(930448U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to convert a read-only sub-range into a changing sub-range mode in database with id {0}.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseCannotChangeReadOnlySubRangeToChanging", new object[0]));
			case -7:
				ULS.SendTraceTag(930447U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been mode to shrink a sub-range in database with id {0}.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseNewSubRangeNotSpansExistingSubRange", new object[0]));
			case -6:
				ULS.SendTraceTag(930446U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to extend the range in database {0}. But there is a sub-range on the extended side of the range which is not valid for extension.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseSubRangeInvalidForRangeExtension", new object[0]));
			case -5:
				ULS.SendTraceTag(930445U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to extend the range in database {0}. But the specified range point is actually inside the existing range.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseRangeExtensionInvalid", new object[0]));
			case -4:
				ULS.SendTraceTag(930444U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to convert a deleted sub-range into a different sub-range mode in database with id {0}.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseCannotModifyDeletedSubRange", new object[0]));
			case -3:
				ULS.SendTraceTag(930443U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A scale-out operation has been submitted to the database with id {0}and rejected due to the expected values not matching with the database.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseExpectedValuesMismatch", new object[0]));
			case -2:
				ULS.SendTraceTag(930442U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to mark a sub-range in database with id {0}, but the specified sub-range point is not in existing range boundaries ofthe database.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseSubRangeViolatesRange", new object[0]));
			case -1:
				ULS.SendTraceTag(930441U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An attempt has been made to create a data range to the databasewith id {0}. But this range already exists in this database's range mappings.", new object[] { databaseId }));
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseDataRangeAlreadyExists", new object[0]));
			default:
				return;
			}
		}

		// Token: 0x060181F5 RID: 98805 RVA: 0x0091D430 File Offset: 0x0091B630
		private static DataTable CreateSchemaDataTable(SqlDataReader reader)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			for (int i = 0; i < reader.FieldCount; i++)
			{
				DataColumn dataColumn = new DataColumn(reader.GetName(i), reader.GetFieldType(i));
				dataTable.Columns.Add(dataColumn);
			}
			return dataTable;
		}

		// Token: 0x060181F6 RID: 98806 RVA: 0x0091D480 File Offset: 0x0091B680
		private static SPScaleOutDatabaseLogEntry ReadScaleOutLogEntry(SqlDataReader reader)
		{
			int num = 0;
			SPScaleOutDatabaseMinorAction spscaleOutDatabaseMinorAction = SPScaleOutDatabase.ConvertToMinorScaleOutAction(reader.GetByte(num));
			num++;
			SPScaleOutDatabaseMajorAction spscaleOutDatabaseMajorAction = SPScaleOutDatabase.ConvertToMajorScaleOutAction(reader.GetByte(num));
			num++;
			Guid guid = reader.GetGuid(num);
			num++;
			byte[] array = null;
			if (!reader.IsDBNull(num))
			{
				long num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array = new byte[num2];
				reader.GetBytes(num, 0L, array, 0, (int)num2);
			}
			num++;
			byte[] array2 = null;
			if (!reader.IsDBNull(num))
			{
				long num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array2 = new byte[num2];
				reader.GetBytes(num, 0L, array2, 0, (int)num2);
			}
			num++;
			DateTime dateTime = reader.GetDateTime(num);
			num++;
			string @string = reader.GetString(num);
			num++;
			DateTime dateTime2 = reader.GetDateTime(num);
			return new SPScaleOutDatabaseLogEntry(spscaleOutDatabaseMajorAction, spscaleOutDatabaseMinorAction, guid, array, array2, dateTime, @string, dateTime2);
		}

		// Token: 0x060181F7 RID: 98807 RVA: 0x0091D564 File Offset: 0x0091B764
		private static SPScaleOutDatabaseDataRange ReadDataRange(SqlDataReader reader)
		{
			int num = 0;
			Guid guid = reader.GetGuid(num);
			num++;
			byte[] array = null;
			if (!reader.IsDBNull(num))
			{
				long num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array = new byte[num2];
				reader.GetBytes(num, 0L, array, 0, (int)num2);
			}
			num++;
			byte[] array2 = null;
			if (!reader.IsDBNull(num))
			{
				long num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array2 = new byte[num2];
				reader.GetBytes(num, 0L, array2, 0, (int)num2);
			}
			num++;
			byte[] array3 = null;
			if (!reader.IsDBNull(num))
			{
				long num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array3 = new byte[num2];
				reader.GetBytes(num, 0L, array3, 0, (int)num2);
			}
			num++;
			byte? b = (reader.IsDBNull(num) ? null : new byte?(reader.GetByte(num)));
			num++;
			byte[] array4 = null;
			if (!reader.IsDBNull(num))
			{
				long num2 = reader.GetBytes(num, 0L, null, 0, 0);
				array4 = new byte[num2];
				reader.GetBytes(num, 0L, array4, 0, (int)num2);
			}
			num++;
			byte? b2 = (reader.IsDBNull(num) ? null : new byte?(reader.GetByte(num)));
			num++;
			return new SPScaleOutDatabaseDataRange(guid, array, array2, array3, SPScaleOutDatabase.ConvertToSubRangeMode(b), array4, SPScaleOutDatabase.ConvertToSubRangeMode(b2));
		}

		// Token: 0x060181F8 RID: 98808 RVA: 0x0091D6BC File Offset: 0x0091B8BC
		private static SPScaleOutDatabaseSubRangeMode ConvertToSubRangeMode(byte? subRangeMode)
		{
			SPScaleOutDatabaseSubRangeMode spscaleOutDatabaseSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
			byte valueOrDefault = subRangeMode.GetValueOrDefault();
			if (subRangeMode != null)
			{
				switch (valueOrDefault)
				{
				case 1:
					spscaleOutDatabaseSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadOnly;
					break;
				case 2:
					spscaleOutDatabaseSubRangeMode = SPScaleOutDatabaseSubRangeMode.Changing;
					break;
				case 3:
					spscaleOutDatabaseSubRangeMode = SPScaleOutDatabaseSubRangeMode.Deleted;
					break;
				}
			}
			return spscaleOutDatabaseSubRangeMode;
		}

		// Token: 0x060181F9 RID: 98809 RVA: 0x0091D6FC File Offset: 0x0091B8FC
		private static object ConvertFromSubRangeMode(SPScaleOutDatabaseSubRangeMode subRangeMode)
		{
			object obj = null;
			switch (subRangeMode)
			{
			case SPScaleOutDatabaseSubRangeMode.ReadWrite:
				obj = DBNull.Value;
				break;
			case SPScaleOutDatabaseSubRangeMode.ReadOnly:
				obj = 1;
				break;
			case SPScaleOutDatabaseSubRangeMode.Changing:
				obj = 2;
				break;
			case SPScaleOutDatabaseSubRangeMode.Deleted:
				obj = 3;
				break;
			}
			return obj;
		}

		// Token: 0x060181FA RID: 98810 RVA: 0x0091D748 File Offset: 0x0091B948
		private static byte ConvertFromMajorScaleOutAction(SPScaleOutDatabaseMajorAction action)
		{
			byte b = 0;
			switch (action)
			{
			case SPScaleOutDatabaseMajorAction.DataMove:
				b = 0;
				break;
			case SPScaleOutDatabaseMajorAction.Recovery:
				b = 1;
				break;
			}
			return b;
		}

		// Token: 0x060181FB RID: 98811 RVA: 0x0091D770 File Offset: 0x0091B970
		private static SPScaleOutDatabaseMajorAction ConvertToMajorScaleOutAction(byte action)
		{
			SPScaleOutDatabaseMajorAction spscaleOutDatabaseMajorAction = SPScaleOutDatabaseMajorAction.DataMove;
			switch (action)
			{
			case 0:
				spscaleOutDatabaseMajorAction = SPScaleOutDatabaseMajorAction.DataMove;
				break;
			case 1:
				spscaleOutDatabaseMajorAction = SPScaleOutDatabaseMajorAction.Recovery;
				break;
			}
			return spscaleOutDatabaseMajorAction;
		}

		// Token: 0x060181FC RID: 98812 RVA: 0x0091D798 File Offset: 0x0091B998
		private static SPScaleOutDatabaseMinorAction ConvertToMinorScaleOutAction(byte action)
		{
			SPScaleOutDatabaseMinorAction spscaleOutDatabaseMinorAction = SPScaleOutDatabaseMinorAction.SubRangeMarkedReadWrite;
			switch (action)
			{
			case 0:
				spscaleOutDatabaseMinorAction = SPScaleOutDatabaseMinorAction.SubRangeMarkedReadWrite;
				break;
			case 1:
				spscaleOutDatabaseMinorAction = SPScaleOutDatabaseMinorAction.SubRangeMarkedReadOnly;
				break;
			case 2:
				spscaleOutDatabaseMinorAction = SPScaleOutDatabaseMinorAction.SubRangeMarkedChanging;
				break;
			case 3:
				spscaleOutDatabaseMinorAction = SPScaleOutDatabaseMinorAction.SubRangeMarkedDeleted;
				break;
			case 4:
				spscaleOutDatabaseMinorAction = SPScaleOutDatabaseMinorAction.RangedExtended;
				break;
			case 5:
				spscaleOutDatabaseMinorAction = SPScaleOutDatabaseMinorAction.DeletedSubRangeCleared;
				break;
			}
			return spscaleOutDatabaseMinorAction;
		}

		// Token: 0x0400F552 RID: 62802
		private const int MoveInsertMaxBufferSize = 1000;

		// Token: 0x0400F553 RID: 62803
		internal const string IsDataMoveInitializationErrorProperty = "IsDataMoveInitializationError";

		// Token: 0x02002710 RID: 10000
		private class MoveInsertTVPAndStoredProcedure
		{
			// Token: 0x060181FD RID: 98813 RVA: 0x0091D7E0 File Offset: 0x0091B9E0
			public MoveInsertTVPAndStoredProcedure(string tableValuedParameter, string storedProcedure)
			{
				this.TableValuedParameter = tableValuedParameter;
				this.StoredProcedure = storedProcedure;
			}

			// Token: 0x17007449 RID: 29769
			// (get) Token: 0x060181FE RID: 98814 RVA: 0x0091D7F6 File Offset: 0x0091B9F6
			// (set) Token: 0x060181FF RID: 98815 RVA: 0x0091D7FE File Offset: 0x0091B9FE
			public string TableValuedParameter { get; private set; }

			// Token: 0x1700744A RID: 29770
			// (get) Token: 0x06018200 RID: 98816 RVA: 0x0091D807 File Offset: 0x0091BA07
			// (set) Token: 0x06018201 RID: 98817 RVA: 0x0091D80F File Offset: 0x0091BA0F
			public string StoredProcedure { get; private set; }
		}
	}
}
