using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server;

internal class SPScaleOutDatabasePartitionManager : SqlPartitionManager
{
	private const string SetInitialResult = "\r\n            SET @Result = 0;\r\n";

	private const string CheckForTenantData = "\r\n            IF(@RangeEnd IS NULL)\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP(1) 1 FROM {0} WHERE @RangeStart <= {1})\r\n                BEGIN\r\n                    SET @Result = 1;\r\n                    RETURN;\r\n                END\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP(1) 1 FROM {0} WHERE @RangeStart <= {1} AND {1} < @RangeEnd)\r\n                BEGIN\r\n                    SET @Result = 1;\r\n                    RETURN;\r\n                END\r\n            END\r\n";

	private string partitionKeyColumnName;

	private int partitionKeySize;

	private ChangePartitionKeyForDestinationDelegate changePartitionKeyForDestination;

	private SqlSchema schema;

	public SPScaleOutDatabasePartitionManager(SPScaleOutDatabaseSqlSchema sqlSchema, SPLog log)
		: base(new List<SqlSchema> { sqlSchema }, log)
	{
		partitionKeyColumnName = sqlSchema.PartitionKeyName;
		partitionKeySize = sqlSchema.PartitionKeySize;
		schema = sqlSchema;
	}

	public void ClearData(ISPScaleOutDatabaseMapProvider databaseMapProvider, SqlPartitionKey partitionKey, int partitionChunkSize)
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		Guid currentForceRefreshTicket = SPScaleOutDatabaseCommandExecutor.GetCurrentForceRefreshTicket(databaseMapProvider);
		Guid mappingsTicket = Guid.Empty;
		int num = 0;
		do
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetStoredProcedure("proc_ClearPartitions");
			SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, partitionKeySize);
			sqlParameter.Direction = ParameterDirection.InputOutput;
			SqlParameter sqlParameter2 = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, partitionKeySize);
			sqlParameter2.Direction = ParameterDirection.InputOutput;
			SqlParameter sqlParameter3 = sPSqlCommand.Parameters.Add("@Limit", SqlDbType.Int);
			sqlParameter3.Value = partitionChunkSize;
			List<SPScaleOutDataRange> list = new List<SPScaleOutDataRange>();
			num = (int)SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabasesReportGaps(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
			{
				int num2 = 0;
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command))
				{
					if (sqlDataReader.Read())
					{
						num2 = sqlDataReader.GetInt32(0);
					}
					else
					{
						m_log.Debug(string.Format(CultureInfo.InvariantCulture, "ClearPartitions stored procedure did not return the cleared partition count while clearing for partitions ({0}) for scale-out database group {1}.", new object[2] { partitionKey, databaseMapProvider.Id }));
					}
				}
				return num2;
			}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
			{
				int num2 = ((stateObject != null) ? ((int)stateObject) : 0);
				num2 = checked(num2 + (int)recordsObj);
				continueOnNextDatabase = num2 < partitionChunkSize;
				return num2;
			}, databaseMapProvider, sPSqlCommand, partitionKey.StartIdBytes, partitionKey.EndIdBytes, partitionKeySize, list, isGapRetrial: false, currentForceRefreshTicket, out mappingsTicket);
			if (list.Count > 0)
			{
				m_log.Debug(string.Format(CultureInfo.InvariantCulture, "ClearPartitions stored procedure encountered a database range mismatch while clearing for partitions ({0}) for scale-out database group {1}.", new object[2] { partitionKey, databaseMapProvider.Id }));
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseMappingsInconsistency"));
			}
		}
		while (num >= partitionChunkSize);
	}

	public void AddPartitionKeyChangeOnDeserializationDelegate(ChangePartitionKeyForDestinationDelegate changePartitionKeyForDestinationDelegate)
	{
		changePartitionKeyForDestination = changePartitionKeyForDestinationDelegate;
	}

	public void Deserialize(ISPScaleOutDatabaseMapProvider databaseMapProvider, SeekableBinaryReader binaryReader)
	{
		long position = binaryReader.Position;
		SqlPartitionKey sqlPartitionKey = SqlPartitionKey.Deserialize(binaryReader);
		if (!sqlPartitionKey.IsRange || sqlPartitionKey.StartIdBytes == null || sqlPartitionKey.EndIdBytes == null)
		{
			throw new InvalidOperationException();
		}
		sqlPartitionKey = new SqlPartitionKey(changePartitionKeyForDestination(sqlPartitionKey.StartIdBytes), changePartitionKeyForDestination(sqlPartitionKey.EndIdBytes));
		m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Deserializing partition with values ({0}) to scale out database group with id {1}.", new object[2] { sqlPartitionKey, databaseMapProvider.Id }));
		SqlSessionWithRange[] array = SPScaleOutDatabaseMap.Local.CreateSqlSessionsForRangeNoCache(databaseMapProvider, sqlPartitionKey.StartIdBytes, SPScaleOutDatabaseCommandExecutor.IncrementByteArray(sqlPartitionKey.EndIdBytes, partitionKeySize));
		CheckTenantExistence(array, sqlPartitionKey);
		SqlSessionWithRange[] array2 = array;
		foreach (SqlSessionWithRange sqlSessionWithRange in array2)
		{
			binaryReader.Position = position;
			while (!binaryReader.StreamPositionEqualsLength)
			{
				Deserialize(sqlSessionWithRange.SqlSession, null, binaryReader, sqlSessionWithRange);
			}
		}
	}

	public void Serialize(ISPScaleOutDatabaseMapProvider databaseMapProvider, SqlPartitionKey partitionKey, BinaryWriter binaryWriter)
	{
		if (!partitionKey.IsRange || partitionKey.StartIdBytes == null || partitionKey.EndIdBytes == null)
		{
			throw new InvalidOperationException();
		}
		m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serializing partition with values ({0}) from scale out database group with id {1}.", new object[2] { partitionKey, databaseMapProvider.Id }));
		SqlSessionWithRange[] array = SPScaleOutDatabaseMap.Local.CreateSqlSessionsForRangeNoCache(databaseMapProvider, partitionKey.StartIdBytes, SPScaleOutDatabaseCommandExecutor.IncrementByteArray(partitionKey.EndIdBytes, partitionKeySize));
		SqlSessionWithRange[] array2 = array;
		foreach (SqlSessionWithRange sqlSessionWithRange in array2)
		{
			Serialize(null, sqlSessionWithRange.SqlSession, partitionKey, binaryWriter);
		}
	}

	protected override bool ShouldSkipDeserializationRow(object context, string columnName, object columnValue)
	{
		bool flag = false;
		if (columnName == partitionKeyColumnName)
		{
			if (!(columnValue is byte[] partitionKey))
			{
				throw new InvalidOperationException();
			}
			byte[] first = changePartitionKeyForDestination(partitionKey);
			if (!(context is SqlSessionWithRange sqlSessionWithRange))
			{
				throw new InvalidOperationException();
			}
			flag = SPScaleOutDatabaseMap.CompareCompositeKey(first, sqlSessionWithRange.RangeStart) < 0 || SPScaleOutDatabaseMap.CompareCompositeKey(first, sqlSessionWithRange.RangeEnd) >= 0;
		}
		if (!flag)
		{
			return base.ShouldSkipDeserializationRow(context, columnName, columnValue);
		}
		return true;
	}

	private void CheckTenantExistence(SqlSessionWithRange[] sqlSessionsWithRange, SqlPartitionKey partitionKey)
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n            SET @Result = 0;\r\n");
		foreach (Table value in schema.Tables.Values)
		{
			if (Table.CanSerializeAndDeserialize(value.BackupSetting))
			{
				stringBuilder.AppendFormat("\r\n            IF(@RangeEnd IS NULL)\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP(1) 1 FROM {0} WHERE @RangeStart <= {1})\r\n                BEGIN\r\n                    SET @Result = 1;\r\n                    RETURN;\r\n                END\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP(1) 1 FROM {0} WHERE @RangeStart <= {1} AND {1} < @RangeEnd)\r\n                BEGIN\r\n                    SET @Result = 1;\r\n                    RETURN;\r\n                END\r\n            END\r\n", value.Name, partitionKeyColumnName);
			}
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetQuery(stringBuilder.ToString());
		sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, partitionKeySize);
		sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, partitionKeySize);
		SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@Result", SqlDbType.TinyInt);
		sqlParameter.Direction = ParameterDirection.Output;
		byte[] queryRangeEnd = SPScaleOutDatabaseCommandExecutor.IncrementByteArray(partitionKey.EndIdBytes, partitionKeySize);
		foreach (SqlSessionWithRange sqlSessionWithRange in sqlSessionsWithRange)
		{
			SPScaleOutDatabaseCommandExecutor.SetRangeParametersIfExist(sPSqlCommand, partitionKey.StartIdBytes, queryRangeEnd, sqlSessionWithRange);
			sqlSessionWithRange.SqlSession.ExecuteNonQuery(sPSqlCommand);
			byte b = (byte)sqlParameter.Value;
			if (b == 1)
			{
				throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseTenantImportAlreadyExists"));
			}
		}
	}
}
