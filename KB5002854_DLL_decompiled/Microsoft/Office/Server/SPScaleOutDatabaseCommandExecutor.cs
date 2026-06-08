using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPScaleOutDatabaseCommandExecutor
{
	internal delegate object ExecuteDelegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode);

	internal delegate object UpdateState(object records, object state, out bool continueWithNextDatabase);

	internal delegate object ExecuteAndReturnRecords(SqlSession sqlSession, SPSqlCommand command, object state);

	private const string RangeStartParameterName = "@RangeStart";

	private const string RangeEndParameterName = "@RangeEnd";

	public static Guid GetCurrentForceRefreshTicket(ISPScaleOutDatabaseMapProvider mapProvider)
	{
		return SPScaleOutDatabaseMap.Local.GetCurrentForceRefreshTicket(mapProvider);
	}

	public static object Execute(ExecuteDelegate operation, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKey)
	{
		Guid version = Guid.Empty;
		SqlSession sqlSession = SPScaleOutDatabaseMap.Local.CreateSqlSession(mapProvider, compositeKey, Guid.Empty, out version);
		SPScaleOutDatabaseQueryErrorCode errorCode = SPScaleOutDatabaseQueryErrorCode.None;
		object result = null;
		bool flag = false;
		try
		{
			result = operation(sqlSession, command, out errorCode);
			flag = true;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(295362u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error has occured during a query. Details: {0}", new object[1] { ex.Message }));
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(930452u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error has occured during a query. Details: {0}", new object[1] { ex2.Message }));
		}
		if (errorCode == SPScaleOutDatabaseQueryErrorCode.MappingError)
		{
			ULS.SendTraceTag(1348629u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The query for composite key {0} failed due to a mapping error against database with connection string {1}.", new object[2]
			{
				(compositeKey == null) ? "NULL" : BitConverter.ToString(compositeKey),
				SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString)
			}));
		}
		int num = 0;
		while ((!flag || errorCode == SPScaleOutDatabaseQueryErrorCode.MappingError) && num < 2)
		{
			sqlSession = SPScaleOutDatabaseMap.Local.CreateSqlSession(mapProvider, compositeKey, version, out version);
			Exception ex3 = null;
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			try
			{
				result = operation(sqlSession, command, out errorCode);
			}
			catch (SqlException ex4)
			{
				ex3 = ex4;
			}
			catch (InvalidOperationException ex5)
			{
				ex3 = ex5;
			}
			if (errorCode == SPScaleOutDatabaseQueryErrorCode.MappingError)
			{
				ULS.SendTraceTag(1348630u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The query for composite key {0} failed due to a mapping error against database with connection string {1}.", new object[2]
				{
					(compositeKey == null) ? "NULL" : BitConverter.ToString(compositeKey),
					SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString)
				}));
			}
			if (ex3 == null && errorCode != SPScaleOutDatabaseQueryErrorCode.MappingError)
			{
				break;
			}
			if (num == 1)
			{
				ThrowOperationalDatabaseCannotBeFound(compositeKey, null, ex3);
			}
			num = checked(num + 1);
		}
		return result;
	}

	public static object ExecuteOnMultipleDatabases(ExecuteAndReturnRecords executeAndReturnRecords, UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, int partitionKeySize)
	{
		Guid mappingsTicket = Guid.Empty;
		return ExecuteOnMultipleDatabases(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults, partitionKeySize, null, justReportGaps: false, isGapRetrial: false, Guid.Empty, out mappingsTicket);
	}

	public static object ExecuteOnMultipleDatabasesReportGaps(ExecuteAndReturnRecords executeAndReturnRecords, UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, bool isGapRetrial, Guid retrialMappingsTicket, out Guid mappingsTicket)
	{
		return ExecuteOnMultipleDatabases(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults: false, partitionKeySize, skippedRanges, justReportGaps: true, isGapRetrial, retrialMappingsTicket, out mappingsTicket);
	}

	public static void SetRangeParametersIfExist(SPSqlCommand command, byte[] queryRangeStart, byte[] queryRangeEnd, SqlSessionWithRange sqlSessionWithRange)
	{
		bool flag = false;
		if (command.Parameters.Contains("@RangeStart"))
		{
			byte[] array = ((SPScaleOutDatabaseMap.CompareCompositeKey(sqlSessionWithRange.RangeStart, queryRangeStart) > 0) ? sqlSessionWithRange.RangeStart : queryRangeStart);
			command.Parameters["@RangeStart"].Value = ((object)array) ?? ((object)DBNull.Value);
			command.Parameters["@RangeStart"].Direction = ParameterDirection.InputOutput;
		}
		else
		{
			flag = true;
		}
		if (command.Parameters.Contains("@RangeEnd"))
		{
			byte[] array2 = ((SPScaleOutDatabaseMap.CompareCompositeKey(sqlSessionWithRange.RangeEnd, queryRangeEnd) < 0) ? sqlSessionWithRange.RangeEnd : queryRangeEnd);
			command.Parameters["@RangeEnd"].Value = ((object)array2) ?? ((object)DBNull.Value);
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

	public static byte[] IncrementByteArray(byte[] input, int partitionKeySize)
	{
		byte[] array = new byte[partitionKeySize];
		checked
		{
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
				while (num2 >= 0 && input[num2] == byte.MaxValue)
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
					array[num2] = (byte)(input[num2] + 1);
					for (int j = num2 + 1; j < partitionKeySize; j++)
					{
						array[j] = 0;
					}
				}
			}
			return array;
		}
	}

	private static object ExecuteOnMultipleDatabases(ExecuteAndReturnRecords executeAndReturnRecords, UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, bool justReportGaps, bool isGapRetrial, Guid retrialMappingsTicket, out Guid mappingsTicket)
	{
		Guid cachedMappingsVersion = retrialMappingsTicket;
		object obj = null;
		SPScaleOutDataRange sPScaleOutDataRange = new SPScaleOutDataRange(compositeKeyStart, compositeKeyEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite);
		if (skippedRanges == null)
		{
			skippedRanges = new List<SPScaleOutDataRange>();
		}
		byte[] array = new byte[1];
		byte[] nextRetrialGapPoint = array;
		bool isRangeEndExclusive = isGapRetrial;
		do
		{
			obj = ExecuteOnMultipleDatabasesInternal(executeAndReturnRecords, updateState, mapProvider, command, sPScaleOutDataRange.RangeStart, sPScaleOutDataRange.RangeEnd, parameterValuesDependOnCumulativeResults, justReportGaps, out cachedMappingsVersion, cachedMappingsVersion, partitionKeySize, skippedRanges, nextRetrialGapPoint, out nextRetrialGapPoint, obj, isRangeEndExclusive);
			isRangeEndExclusive = true;
			if (!justReportGaps && skippedRanges.Count > 0)
			{
				sPScaleOutDataRange = skippedRanges[0];
				skippedRanges.Clear();
			}
			else
			{
				sPScaleOutDataRange = null;
			}
		}
		while (sPScaleOutDataRange != null);
		mappingsTicket = cachedMappingsVersion;
		return obj;
	}

	private static object ExecuteOnMultipleDatabasesInternal(ExecuteAndReturnRecords executeAndReturnRecords, UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, bool justReportGaps, out Guid cachedMappingsVersion, Guid forceRefreshVersion, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, byte[] retrialGapPoint, out byte[] nextRetrialGapPoint, object state, bool isRangeEndExclusive)
	{
		bool shouldContinue = false;
		return ExecuteOnMultipleDatabasesInternal(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults, justReportGaps, out cachedMappingsVersion, forceRefreshVersion, partitionKeySize, skippedRanges, retrialGapPoint, out nextRetrialGapPoint, state, isRangeEndExclusive, out shouldContinue);
	}

	private static object ExecuteOnMultipleDatabasesInternal(ExecuteAndReturnRecords executeAndReturnRecords, UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, bool justReportGaps, out Guid cachedMappingsVersion, Guid forceRefreshVersion, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, byte[] retrialGapPoint, out byte[] nextRetrialGapPoint, object state, bool isRangeEndExclusive, out bool shouldContinue)
	{
		byte[] array = new byte[1];
		nextRetrialGapPoint = array;
		cachedMappingsVersion = Guid.Empty;
		if (!isRangeEndExclusive)
		{
			compositeKeyEnd = IncrementByteArray(compositeKeyEnd, partitionKeySize);
		}
		bool flag = forceRefreshVersion != Guid.Empty;
		List<SPScaleOutDataRange> gaps = null;
		SqlSessionWithRange[] array2 = SPScaleOutDatabaseMap.Local.CreateSqlSessionsForRange(mapProvider, compositeKeyStart, compositeKeyEnd, out gaps, forceRefreshVersion, out cachedMappingsVersion);
		SPScaleOutDataRange sPScaleOutDataRange = FetchFirstGap(gaps);
		shouldContinue = true;
		SqlSessionWithRange[] array3 = array2;
		foreach (SqlSessionWithRange sqlSessionWithRange in array3)
		{
			if (!justReportGaps && sPScaleOutDataRange != null && SPScaleOutDatabaseMap.CompareCompositeKey(sPScaleOutDataRange.RangeStart, sqlSessionWithRange.RangeStart) < 0)
			{
				nextRetrialGapPoint = CheckForGapRetrialAndAddSkipped(sPScaleOutDataRange.RangeStart, sPScaleOutDataRange.RangeEnd, skippedRanges, retrialGapPoint, compositeKeyEnd, afterExecution: false, start: true, array2, compositeKeyStart, compositeKeyEnd, flag);
				break;
			}
			SetRangeParametersIfExist(command, compositeKeyStart, compositeKeyEnd, sqlSessionWithRange);
			GetRangeValuesFromCommand(command, out var rangeStart, out var rangeEnd);
			object records = null;
			bool flag2 = false;
			try
			{
				records = executeAndReturnRecords(sqlSessionWithRange.SqlSession, command, state);
				flag2 = true;
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(295363u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error has occured during range query through scale out infrastructure. Details: {0}", new object[1] { ex.Message }));
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(930455u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error has occured during range query through scale out infrastructure. Details: {0}", new object[1] { ex2.Message }));
			}
			byte[] rangeStart2 = null;
			byte[] rangeEnd2 = null;
			if (flag2)
			{
				GetRangeValuesFromCommand(command, out rangeStart2, out rangeEnd2);
			}
			else
			{
				rangeStart2 = rangeStart;
				rangeEnd2 = rangeStart;
			}
			if (SPScaleOutDatabaseMap.CompareCompositeKey(rangeStart2, rangeStart) > 0)
			{
				ULS.SendTraceTag(1348631u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Gap encountered after execution at start - Composite Key: {0}, Composite Key End {1}. Query details: {2}.", new object[3]
				{
					(rangeStart == null) ? "NULL" : BitConverter.ToString(rangeStart),
					(rangeStart2 == null) ? "NULL" : BitConverter.ToString(rangeStart2),
					CreateQueryStateString(array2, compositeKeyStart, compositeKeyEnd)
				}));
				if (justReportGaps)
				{
					skippedRanges.Add(new SPScaleOutDataRange(rangeStart, rangeStart2, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
				}
				else
				{
					if (SPScaleOutDatabaseMap.CompareCompositeKey(rangeStart, retrialGapPoint) < 0)
					{
						ThrowOperationalDatabaseCannotBeFound(rangeStart, retrialGapPoint, null);
					}
					if (parameterValuesDependOnCumulativeResults)
					{
						skippedRanges.Add(new SPScaleOutDataRange(rangeStart, compositeKeyEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
						byte[] array5;
						if (!flag)
						{
							byte[] array4 = new byte[1];
							array5 = array4;
						}
						else
						{
							array5 = rangeStart2;
						}
						nextRetrialGapPoint = array5;
						break;
					}
					Guid cachedMappingsVersion2 = Guid.Empty;
					List<SPScaleOutDataRange> skippedRanges2 = null;
					byte[] nextRetrialGapPoint2 = null;
					state = ExecuteOnMultipleDatabasesInternal(executeAndReturnRecords, updateState, mapProvider, command, rangeStart, rangeStart2, parameterValuesDependOnCumulativeResults, justReportGaps, out cachedMappingsVersion2, cachedMappingsVersion, partitionKeySize, skippedRanges2, rangeStart2, out nextRetrialGapPoint2, state, isRangeEndExclusive: true, out shouldContinue);
				}
			}
			if (flag2 && shouldContinue)
			{
				state = updateState(records, state, out shouldContinue);
			}
			if (!shouldContinue)
			{
				break;
			}
			if (SPScaleOutDatabaseMap.CompareCompositeKey(rangeEnd2, rangeEnd) < 0)
			{
				if (!justReportGaps)
				{
					nextRetrialGapPoint = CheckForGapRetrialAndAddSkipped(rangeEnd2, rangeEnd, skippedRanges, retrialGapPoint, compositeKeyEnd, afterExecution: true, start: false, array2, compositeKeyStart, compositeKeyEnd, flag);
					break;
				}
				skippedRanges.Add(new SPScaleOutDataRange(rangeEnd2, rangeEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
			}
		}
		if (justReportGaps)
		{
			skippedRanges.AddRange(gaps);
		}
		else if (shouldContinue && skippedRanges.Count == 0 && sPScaleOutDataRange != null)
		{
			nextRetrialGapPoint = CheckForGapRetrialAndAddSkipped(sPScaleOutDataRange.RangeStart, sPScaleOutDataRange.RangeEnd, skippedRanges, retrialGapPoint, sPScaleOutDataRange.RangeEnd, afterExecution: false, start: false, array2, compositeKeyStart, compositeKeyEnd, flag);
		}
		return state;
	}

	private static void GetRangeValuesFromCommand(SPSqlCommand command, out byte[] rangeStart, out byte[] rangeEnd)
	{
		object value = command.Parameters["@RangeStart"].Value;
		rangeStart = (byte[])((value == DBNull.Value) ? null : value);
		object value2 = command.Parameters["@RangeEnd"].Value;
		rangeEnd = (byte[])((value2 == DBNull.Value) ? null : value2);
	}

	private static byte[] CheckForGapRetrialAndAddSkipped(byte[] currentGapStart, byte[] currentGapEnd, List<SPScaleOutDataRange> skippedRanges, byte[] retrialGapPoint, byte[] nextRetrialRangeEnd, bool afterExecution, bool start, IEnumerable<SqlSessionWithRange> sqlSessionsWithRange, byte[] queryStart, byte[] queryEnd, bool mappingsRefreshExpected)
	{
		ULS.SendTraceTag(1348632u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Gap encountered {0} execution at {1} - Composite Key: {2}, Composite Key End {3}. Query details: {4}", afterExecution ? "after" : "before", start ? "start" : "end", (currentGapStart == null) ? "NULL" : BitConverter.ToString(currentGapStart), (currentGapEnd == null) ? "NULL" : BitConverter.ToString(currentGapEnd), CreateQueryStateString(sqlSessionsWithRange, queryStart, queryEnd)));
		if (SPScaleOutDatabaseMap.CompareCompositeKey(currentGapStart, retrialGapPoint) < 0)
		{
			ThrowOperationalDatabaseCannotBeFound(currentGapStart, retrialGapPoint, null);
		}
		skippedRanges.Add(new SPScaleOutDataRange(currentGapStart, nextRetrialRangeEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite));
		if (!mappingsRefreshExpected)
		{
			return new byte[1];
		}
		return currentGapEnd;
	}

	private static string CreateQueryStateString(IEnumerable<SqlSessionWithRange> sqlSessionsWithRange, byte[] queryStart, byte[] queryEnd)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SqlSessionWithRange item in sqlSessionsWithRange)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Session for {0}: Start: {1}, End: {2}.", new object[3]
			{
				SqlSession.GetConnectionStringForLogging(item.SqlSession.ConnectionString),
				(item.RangeStart == null) ? "NULL" : BitConverter.ToString(item.RangeStart),
				(item.RangeEnd == null) ? "NULL" : BitConverter.ToString(item.RangeEnd)
			});
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "The query range start: {0}, end {1}.", new object[2]
		{
			(queryStart == null) ? "NULL" : BitConverter.ToString(queryStart),
			(queryEnd == null) ? "NULL" : BitConverter.ToString(queryEnd)
		});
		return stringBuilder.ToString();
	}

	private static SPScaleOutDataRange FetchFirstGap(List<SPScaleOutDataRange> gaps)
	{
		SPScaleOutDataRange result = null;
		if (gaps.Count > 0)
		{
			gaps.Sort((SPScaleOutDataRange range1, SPScaleOutDataRange range2) => SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeStart, range2.RangeStart));
			result = gaps[0];
		}
		return result;
	}

	private static void ThrowOperationalDatabaseCannotBeFound(byte[] compositeKey, byte[] compositeKeyEnd, Exception exception)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(295364u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A valid and working database containing the necessary range data cannot be found. Composite Key: {0}", new object[1] { BitConverter.ToString(compositeKey) }) + ((compositeKeyEnd == null) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " Composite Key End: {0}", new object[1] { BitConverter.ToString(compositeKeyEnd) })) + ((exception != null) ? exception.Message : string.Empty));
		throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseMappingsInconsistency"), exception);
	}
}
