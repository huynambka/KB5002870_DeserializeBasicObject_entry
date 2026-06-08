using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02002712 RID: 10002
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPScaleOutDatabaseCommandExecutor
	{
		// Token: 0x06018207 RID: 98823 RVA: 0x0091D850 File Offset: 0x0091BA50
		public static Guid GetCurrentForceRefreshTicket(ISPScaleOutDatabaseMapProvider mapProvider)
		{
			return SPScaleOutDatabaseMap.Local.GetCurrentForceRefreshTicket(mapProvider);
		}

		// Token: 0x06018208 RID: 98824 RVA: 0x0091D860 File Offset: 0x0091BA60
		public static object Execute(SPScaleOutDatabaseCommandExecutor.ExecuteDelegate operation, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKey)
		{
			Guid empty = Guid.Empty;
			SqlSession sqlSession = SPScaleOutDatabaseMap.Local.CreateSqlSession(mapProvider, compositeKey, Guid.Empty, out empty);
			SPScaleOutDatabaseQueryErrorCode spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.None;
			object obj = null;
			bool flag = false;
			try
			{
				obj = operation(sqlSession, command, out spscaleOutDatabaseQueryErrorCode);
				flag = true;
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(295362U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error has occured during a query. Details: {0}", new object[] { ex.Message }));
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(930452U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error has occured during a query. Details: {0}", new object[] { ex2.Message }));
			}
			if (spscaleOutDatabaseQueryErrorCode == SPScaleOutDatabaseQueryErrorCode.MappingError)
			{
				ULS.SendTraceTag(1348629U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The query for composite key {0} failed due to a mapping error against database with connection string {1}.", new object[]
				{
					(compositeKey == null) ? "NULL" : BitConverter.ToString(compositeKey),
					SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString)
				}));
			}
			int num = 0;
			while ((!flag || spscaleOutDatabaseQueryErrorCode == SPScaleOutDatabaseQueryErrorCode.MappingError) && num < 2)
			{
				sqlSession = SPScaleOutDatabaseMap.Local.CreateSqlSession(mapProvider, compositeKey, empty, out empty);
				Exception ex3 = null;
				spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.None;
				try
				{
					obj = operation(sqlSession, command, out spscaleOutDatabaseQueryErrorCode);
				}
				catch (SqlException ex4)
				{
					ex3 = ex4;
				}
				catch (InvalidOperationException ex5)
				{
					ex3 = ex5;
				}
				if (spscaleOutDatabaseQueryErrorCode == SPScaleOutDatabaseQueryErrorCode.MappingError)
				{
					ULS.SendTraceTag(1348630U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The query for composite key {0} failed due to a mapping error against database with connection string {1}.", new object[]
					{
						(compositeKey == null) ? "NULL" : BitConverter.ToString(compositeKey),
						SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString)
					}));
				}
				if (ex3 == null && spscaleOutDatabaseQueryErrorCode != SPScaleOutDatabaseQueryErrorCode.MappingError)
				{
					break;
				}
				if (num == 1)
				{
					SPScaleOutDatabaseCommandExecutor.ThrowOperationalDatabaseCannotBeFound(compositeKey, null, ex3);
				}
				num++;
			}
			return obj;
		}

		// Token: 0x06018209 RID: 98825 RVA: 0x0091DA50 File Offset: 0x0091BC50
		public static object ExecuteOnMultipleDatabases(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, int partitionKeySize)
		{
			Guid empty = Guid.Empty;
			return SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults, partitionKeySize, null, false, false, Guid.Empty, out empty);
		}

		// Token: 0x0601820A RID: 98826 RVA: 0x0091DA80 File Offset: 0x0091BC80
		public static object ExecuteOnMultipleDatabasesReportGaps(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, bool isGapRetrial, Guid retrialMappingsTicket, out Guid mappingsTicket)
		{
			return SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, false, partitionKeySize, skippedRanges, true, isGapRetrial, retrialMappingsTicket, out mappingsTicket);
		}

		// Token: 0x0601820B RID: 98827 RVA: 0x0091DAA8 File Offset: 0x0091BCA8
		public static void SetRangeParametersIfExist(SPSqlCommand command, byte[] queryRangeStart, byte[] queryRangeEnd, SqlSessionWithRange sqlSessionWithRange)
		{
			bool flag = false;
			if (command.Parameters.Contains("@RangeStart"))
			{
				byte[] array = ((SPScaleOutDatabaseMap.CompareCompositeKey(sqlSessionWithRange.RangeStart, queryRangeStart) > 0) ? sqlSessionWithRange.RangeStart : queryRangeStart);
				command.Parameters["@RangeStart"].Value = array ?? DBNull.Value;
				command.Parameters["@RangeStart"].Direction = ParameterDirection.InputOutput;
			}
			else
			{
				flag = true;
			}
			if (command.Parameters.Contains("@RangeEnd"))
			{
				byte[] array2 = ((SPScaleOutDatabaseMap.CompareCompositeKey(sqlSessionWithRange.RangeEnd, queryRangeEnd) < 0) ? sqlSessionWithRange.RangeEnd : queryRangeEnd);
				command.Parameters["@RangeEnd"].Value = array2 ?? DBNull.Value;
				command.Parameters["@RangeEnd"].Direction = ParameterDirection.InputOutput;
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0601820C RID: 98828 RVA: 0x0091DB88 File Offset: 0x0091BD88
		public static byte[] IncrementByteArray(byte[] input, int partitionKeySize)
		{
			byte[] array = new byte[partitionKeySize];
			if (input.Length < partitionKeySize)
			{
				Buffer.BlockCopy(input, 0, array, 0, input.Length);
				int num = input.Length;
				for (int i = input.Length; i < partitionKeySize - 1; i++)
				{
					array[num] = 0;
				}
				array[partitionKeySize - 1] = 1;
			}
			else
			{
				int num2 = input.Length - 1;
				while (num2 >= 0 && input[num2] == 255)
				{
					num2--;
				}
				if (num2 == -1)
				{
					array = null;
				}
				else
				{
					Buffer.BlockCopy(input, 0, array, 0, num2);
					array[num2] = input[num2] + 1;
					for (int j = num2 + 1; j < partitionKeySize; j++)
					{
						array[j] = 0;
					}
				}
			}
			return array;
		}

		// Token: 0x0601820D RID: 98829 RVA: 0x0091DC1C File Offset: 0x0091BE1C
		private static object ExecuteOnMultipleDatabases(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, bool justReportGaps, bool isGapRetrial, Guid retrialMappingsTicket, out Guid mappingsTicket)
		{
			Guid guid = retrialMappingsTicket;
			object obj = null;
			SPScaleOutDataRange spscaleOutDataRange = new SPScaleOutDataRange(compositeKeyStart, compositeKeyEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite);
			if (skippedRanges == null)
			{
				skippedRanges = new List<SPScaleOutDataRange>();
			}
			byte[] array = new byte[1];
			byte[] array2 = array;
			bool flag = isGapRetrial;
			do
			{
				obj = SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabasesInternal(executeAndReturnRecords, updateState, mapProvider, command, spscaleOutDataRange.RangeStart, spscaleOutDataRange.RangeEnd, parameterValuesDependOnCumulativeResults, justReportGaps, out guid, guid, partitionKeySize, skippedRanges, array2, out array2, obj, flag);
				flag = true;
				if (!justReportGaps && skippedRanges.Count > 0)
				{
					spscaleOutDataRange = skippedRanges[0];
					skippedRanges.Clear();
				}
				else
				{
					spscaleOutDataRange = null;
				}
			}
			while (spscaleOutDataRange != null);
			mappingsTicket = guid;
			return obj;
		}

		// Token: 0x0601820E RID: 98830 RVA: 0x0091DCB0 File Offset: 0x0091BEB0
		private static object ExecuteOnMultipleDatabasesInternal(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, bool justReportGaps, out Guid cachedMappingsVersion, Guid forceRefreshVersion, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, byte[] retrialGapPoint, out byte[] nextRetrialGapPoint, object state, bool isRangeEndExclusive)
		{
			bool flag = false;
			return SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabasesInternal(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults, justReportGaps, out cachedMappingsVersion, forceRefreshVersion, partitionKeySize, skippedRanges, retrialGapPoint, out nextRetrialGapPoint, state, isRangeEndExclusive, out flag);
		}

		// Token: 0x0601820F RID: 98831 RVA: 0x0091DCE4 File Offset: 0x0091BEE4
		private static object ExecuteOnMultipleDatabasesInternal(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, bool justReportGaps, out Guid cachedMappingsVersion, Guid forceRefreshVersion, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, byte[] retrialGapPoint, out byte[] nextRetrialGapPoint, object state, bool isRangeEndExclusive, out bool shouldContinue)
		{
			byte[] array = new byte[1];
			nextRetrialGapPoint = array;
			cachedMappingsVersion = Guid.Empty;
			if (!isRangeEndExclusive)
			{
				compositeKeyEnd = SPScaleOutDatabaseCommandExecutor.IncrementByteArray(compositeKeyEnd, partitionKeySize);
			}
			bool flag = forceRefreshVersion != Guid.Empty;
			List<SPScaleOutDataRange> list = null;
			SqlSessionWithRange[] array2 = SPScaleOutDatabaseMap.Local.CreateSqlSessionsForRange(mapProvider, compositeKeyStart, compositeKeyEnd, out list, forceRefreshVersion, out cachedMappingsVersion);
			SPScaleOutDataRange spscaleOutDataRange = SPScaleOutDatabaseCommandExecutor.FetchFirstGap(list);
			shouldContinue = true;
			foreach (SqlSessionWithRange sqlSessionWithRange in array2)
			{
				if (!justReportGaps && spscaleOutDataRange != null && SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDataRange.RangeStart, sqlSessionWithRange.RangeStart) < 0)
				{
					nextRetrialGapPoint = SPScaleOutDatabaseCommandExecutor.CheckForGapRetrialAndAddSkipped(spscaleOutDataRange.RangeStart, spscaleOutDataRange.RangeEnd, skippedRanges, retrialGapPoint, compositeKeyEnd, false, true, array2, compositeKeyStart, compositeKeyEnd, flag);
					break;
				}
				SPScaleOutDatabaseCommandExecutor.SetRangeParametersIfExist(command, compositeKeyStart, compositeKeyEnd, sqlSessionWithRange);
				byte[] array4;
				byte[] array5;
				SPScaleOutDatabaseCommandExecutor.GetRangeValuesFromCommand(command, out array4, out array5);
				object obj = null;
				bool flag2 = false;
				try
				{
					obj = executeAndReturnRecords(sqlSessionWithRange.SqlSession, command, state);
					flag2 = true;
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(295363U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error has occured during range query through scale out infrastructure. Details: {0}", new object[] { ex.Message }));
				}
				catch (InvalidOperationException ex2)
				{
					ULS.SendTraceTag(930455U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error has occured during range query through scale out infrastructure. Details: {0}", new object[] { ex2.Message }));
				}
				byte[] array6 = null;
				byte[] array7 = null;
				if (flag2)
				{
					SPScaleOutDatabaseCommandExecutor.GetRangeValuesFromCommand(command, out array6, out array7);
				}
				else
				{
					array6 = array4;
					array7 = array4;
				}
				if (SPScaleOutDatabaseMap.CompareCompositeKey(array6, array4) > 0)
				{
					ULS.SendTraceTag(1348631U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Gap encountered after execution at start - Composite Key: {0}, Composite Key End {1}. Query details: {2}.", new object[]
					{
						(array4 == null) ? "NULL" : BitConverter.ToString(array4),
						(array6 == null) ? "NULL" : BitConverter.ToString(array6),
						SPScaleOutDatabaseCommandExecutor.CreateQueryStateString(array2, compositeKeyStart, compositeKeyEnd)
					}));
					if (justReportGaps)
					{
						skippedRanges.Add(new SPScaleOutDataRange(array4, array6, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
					}
					else
					{
						if (SPScaleOutDatabaseMap.CompareCompositeKey(array4, retrialGapPoint) < 0)
						{
							SPScaleOutDatabaseCommandExecutor.ThrowOperationalDatabaseCannotBeFound(array4, retrialGapPoint, null);
						}
						if (parameterValuesDependOnCumulativeResults)
						{
							skippedRanges.Add(new SPScaleOutDataRange(array4, compositeKeyEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
							byte[] array9;
							if (!flag)
							{
								byte[] array8 = new byte[1];
								array9 = array8;
							}
							else
							{
								array9 = array6;
							}
							nextRetrialGapPoint = array9;
							break;
						}
						Guid empty = Guid.Empty;
						List<SPScaleOutDataRange> list2 = null;
						byte[] array10 = null;
						state = SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabasesInternal(executeAndReturnRecords, updateState, mapProvider, command, array4, array6, parameterValuesDependOnCumulativeResults, justReportGaps, out empty, cachedMappingsVersion, partitionKeySize, list2, array6, out array10, state, true, out shouldContinue);
					}
				}
				if (flag2 && shouldContinue)
				{
					state = updateState(obj, state, out shouldContinue);
				}
				if (!shouldContinue)
				{
					break;
				}
				if (SPScaleOutDatabaseMap.CompareCompositeKey(array7, array5) < 0)
				{
					if (!justReportGaps)
					{
						nextRetrialGapPoint = SPScaleOutDatabaseCommandExecutor.CheckForGapRetrialAndAddSkipped(array7, array5, skippedRanges, retrialGapPoint, compositeKeyEnd, true, false, array2, compositeKeyStart, compositeKeyEnd, flag);
						break;
					}
					skippedRanges.Add(new SPScaleOutDataRange(array7, array5, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
				}
			}
			if (justReportGaps)
			{
				skippedRanges.AddRange(list);
			}
			else if (shouldContinue && skippedRanges.Count == 0 && spscaleOutDataRange != null)
			{
				nextRetrialGapPoint = SPScaleOutDatabaseCommandExecutor.CheckForGapRetrialAndAddSkipped(spscaleOutDataRange.RangeStart, spscaleOutDataRange.RangeEnd, skippedRanges, retrialGapPoint, spscaleOutDataRange.RangeEnd, false, false, array2, compositeKeyStart, compositeKeyEnd, flag);
			}
			return state;
		}

		// Token: 0x06018210 RID: 98832 RVA: 0x0091E040 File Offset: 0x0091C240
		private static void GetRangeValuesFromCommand(SPSqlCommand command, out byte[] rangeStart, out byte[] rangeEnd)
		{
			object value = command.Parameters["@RangeStart"].Value;
			rangeStart = (byte[])((value == DBNull.Value) ? null : value);
			object value2 = command.Parameters["@RangeEnd"].Value;
			rangeEnd = (byte[])((value2 == DBNull.Value) ? null : value2);
		}

		// Token: 0x06018211 RID: 98833 RVA: 0x0091E0A0 File Offset: 0x0091C2A0
		private static byte[] CheckForGapRetrialAndAddSkipped(byte[] currentGapStart, byte[] currentGapEnd, List<SPScaleOutDataRange> skippedRanges, byte[] retrialGapPoint, byte[] nextRetrialRangeEnd, bool afterExecution, bool start, IEnumerable<SqlSessionWithRange> sqlSessionsWithRange, byte[] queryStart, byte[] queryEnd, bool mappingsRefreshExpected)
		{
			ULS.SendTraceTag(1348632U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Gap encountered {0} execution at {1} - Composite Key: {2}, Composite Key End {3}. Query details: {4}", new object[]
			{
				afterExecution ? "after" : "before",
				start ? "start" : "end",
				(currentGapStart == null) ? "NULL" : BitConverter.ToString(currentGapStart),
				(currentGapEnd == null) ? "NULL" : BitConverter.ToString(currentGapEnd),
				SPScaleOutDatabaseCommandExecutor.CreateQueryStateString(sqlSessionsWithRange, queryStart, queryEnd)
			}));
			if (SPScaleOutDatabaseMap.CompareCompositeKey(currentGapStart, retrialGapPoint) < 0)
			{
				SPScaleOutDatabaseCommandExecutor.ThrowOperationalDatabaseCannotBeFound(currentGapStart, retrialGapPoint, null);
			}
			skippedRanges.Add(new SPScaleOutDataRange(currentGapStart, nextRetrialRangeEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
			if (!mappingsRefreshExpected)
			{
				return new byte[1];
			}
			return currentGapEnd;
		}

		// Token: 0x06018212 RID: 98834 RVA: 0x0091E164 File Offset: 0x0091C364
		private static string CreateQueryStateString(IEnumerable<SqlSessionWithRange> sqlSessionsWithRange, byte[] queryStart, byte[] queryEnd)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SqlSessionWithRange sqlSessionWithRange in sqlSessionsWithRange)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Session for {0}: Start: {1}, End: {2}.", new object[]
				{
					SqlSession.GetConnectionStringForLogging(sqlSessionWithRange.SqlSession.ConnectionString),
					(sqlSessionWithRange.RangeStart == null) ? "NULL" : BitConverter.ToString(sqlSessionWithRange.RangeStart),
					(sqlSessionWithRange.RangeEnd == null) ? "NULL" : BitConverter.ToString(sqlSessionWithRange.RangeEnd)
				});
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "The query range start: {0}, end {1}.", new object[]
			{
				(queryStart == null) ? "NULL" : BitConverter.ToString(queryStart),
				(queryEnd == null) ? "NULL" : BitConverter.ToString(queryEnd)
			});
			return stringBuilder.ToString();
		}

		// Token: 0x06018213 RID: 98835 RVA: 0x0091E270 File Offset: 0x0091C470
		private static SPScaleOutDataRange FetchFirstGap(List<SPScaleOutDataRange> gaps)
		{
			SPScaleOutDataRange spscaleOutDataRange = null;
			if (gaps.Count > 0)
			{
				gaps.Sort((SPScaleOutDataRange range1, SPScaleOutDataRange range2) => SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeStart, range2.RangeStart));
				spscaleOutDataRange = gaps[0];
			}
			return spscaleOutDataRange;
		}

		// Token: 0x06018214 RID: 98836 RVA: 0x0091E2B4 File Offset: 0x0091C4B4
		private static void ThrowOperationalDatabaseCannotBeFound(byte[] compositeKey, byte[] compositeKeyEnd, Exception exception)
		{
			ULS.SendTraceTag(295364U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A valid and working database containing the necessary range data cannot be found. Composite Key: {0}", new object[] { BitConverter.ToString(compositeKey) }) + ((compositeKeyEnd == null) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " Composite Key End: {0}", new object[] { BitConverter.ToString(compositeKeyEnd) })) + ((exception != null) ? exception.Message : string.Empty));
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseMappingsInconsistency", new object[0]), exception);
		}

		// Token: 0x0400F558 RID: 62808
		private const string RangeStartParameterName = "@RangeStart";

		// Token: 0x0400F559 RID: 62809
		private const string RangeEndParameterName = "@RangeEnd";

		// Token: 0x02002713 RID: 10003
		// (Invoke) Token: 0x06018217 RID: 98839
		internal delegate object ExecuteDelegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode);

		// Token: 0x02002714 RID: 10004
		// (Invoke) Token: 0x0601821B RID: 98843
		internal delegate object UpdateState(object records, object state, out bool continueWithNextDatabase);

		// Token: 0x02002715 RID: 10005
		// (Invoke) Token: 0x0601821F RID: 98847
		internal delegate object ExecuteAndReturnRecords(SqlSession sqlSession, SPSqlCommand command, object state);
	}
}
