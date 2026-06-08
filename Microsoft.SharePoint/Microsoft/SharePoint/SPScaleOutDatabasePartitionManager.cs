using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint
{
	// Token: 0x02002726 RID: 10022
	internal class SPScaleOutDatabasePartitionManager : SqlPartitionManager
	{
		// Token: 0x06018294 RID: 98964 RVA: 0x0091F3D8 File Offset: 0x0091D5D8
		public SPScaleOutDatabasePartitionManager(SPScaleOutDatabaseSqlSchema sqlSchema, SPLog log)
			: base(new List<SqlSchema> { sqlSchema }, log)
		{
			this.partitionKeyColumnName = sqlSchema.PartitionKeyName;
			this.partitionKeySize = sqlSchema.PartitionKeySize;
			this.schema = sqlSchema;
		}

		// Token: 0x06018295 RID: 98965 RVA: 0x0091F4EC File Offset: 0x0091D6EC
		public void ClearData(ISPScaleOutDatabaseMapProvider databaseMapProvider, SqlPartitionKey partitionKey, int partitionChunkSize)
		{
			Guid currentForceRefreshTicket = SPScaleOutDatabaseCommandExecutor.GetCurrentForceRefreshTicket(databaseMapProvider);
			Guid empty = Guid.Empty;
			int num = 0;
			do
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("proc_ClearPartitions");
					SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, this.partitionKeySize);
					sqlParameter.Direction = ParameterDirection.InputOutput;
					SqlParameter sqlParameter2 = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, this.partitionKeySize);
					sqlParameter2.Direction = ParameterDirection.InputOutput;
					SqlParameter sqlParameter3 = spsqlCommand.Parameters.Add("@Limit", SqlDbType.Int);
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
								this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "ClearPartitions stored procedure did not return the cleared partition count while clearing for partitions ({0}) for scale-out database group {1}.", new object[] { partitionKey, databaseMapProvider.Id }));
							}
						}
						return num2;
					}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
					{
						int num3 = ((stateObject == null) ? 0 : ((int)stateObject));
						num3 += (int)recordsObj;
						continueOnNextDatabase = num3 < partitionChunkSize;
						return num3;
					}, databaseMapProvider, spsqlCommand, partitionKey.StartIdBytes, partitionKey.EndIdBytes, this.partitionKeySize, list, false, currentForceRefreshTicket, out empty);
					if (list.Count > 0)
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "ClearPartitions stored procedure encountered a database range mismatch while clearing for partitions ({0}) for scale-out database group {1}.", new object[] { partitionKey, databaseMapProvider.Id }));
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseMappingsInconsistency", new object[0]));
					}
				}
			}
			while (num >= partitionChunkSize);
		}

		// Token: 0x06018296 RID: 98966 RVA: 0x0091F6BC File Offset: 0x0091D8BC
		public void AddPartitionKeyChangeOnDeserializationDelegate(ChangePartitionKeyForDestinationDelegate changePartitionKeyForDestinationDelegate)
		{
			this.changePartitionKeyForDestination = changePartitionKeyForDestinationDelegate;
		}

		// Token: 0x06018297 RID: 98967 RVA: 0x0091F6C8 File Offset: 0x0091D8C8
		public void Deserialize(ISPScaleOutDatabaseMapProvider databaseMapProvider, SeekableBinaryReader binaryReader)
		{
			long position = binaryReader.Position;
			SqlPartitionKey sqlPartitionKey = SqlPartitionKey.Deserialize(binaryReader);
			if (!sqlPartitionKey.IsRange || sqlPartitionKey.StartIdBytes == null || sqlPartitionKey.EndIdBytes == null)
			{
				throw new InvalidOperationException();
			}
			sqlPartitionKey = new SqlPartitionKey(this.changePartitionKeyForDestination(sqlPartitionKey.StartIdBytes), this.changePartitionKeyForDestination(sqlPartitionKey.EndIdBytes));
			this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Deserializing partition with values ({0}) to scale out database group with id {1}.", new object[] { sqlPartitionKey, databaseMapProvider.Id }));
			SqlSessionWithRange[] array = SPScaleOutDatabaseMap.Local.CreateSqlSessionsForRangeNoCache(databaseMapProvider, sqlPartitionKey.StartIdBytes, SPScaleOutDatabaseCommandExecutor.IncrementByteArray(sqlPartitionKey.EndIdBytes, this.partitionKeySize));
			this.CheckTenantExistence(array, sqlPartitionKey);
			foreach (SqlSessionWithRange sqlSessionWithRange in array)
			{
				binaryReader.Position = position;
				while (!binaryReader.StreamPositionEqualsLength)
				{
					base.Deserialize(sqlSessionWithRange.SqlSession, null, binaryReader, sqlSessionWithRange, false, false);
				}
			}
		}

		// Token: 0x06018298 RID: 98968 RVA: 0x0091F7CC File Offset: 0x0091D9CC
		public void Serialize(ISPScaleOutDatabaseMapProvider databaseMapProvider, SqlPartitionKey partitionKey, BinaryWriter binaryWriter)
		{
			if (!partitionKey.IsRange || partitionKey.StartIdBytes == null || partitionKey.EndIdBytes == null)
			{
				throw new InvalidOperationException();
			}
			this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serializing partition with values ({0}) from scale out database group with id {1}.", new object[] { partitionKey, databaseMapProvider.Id }));
			SqlSessionWithRange[] array = SPScaleOutDatabaseMap.Local.CreateSqlSessionsForRangeNoCache(databaseMapProvider, partitionKey.StartIdBytes, SPScaleOutDatabaseCommandExecutor.IncrementByteArray(partitionKey.EndIdBytes, this.partitionKeySize));
			foreach (SqlSessionWithRange sqlSessionWithRange in array)
			{
				base.Serialize(null, sqlSessionWithRange.SqlSession, partitionKey, binaryWriter, false);
			}
		}

		// Token: 0x06018299 RID: 98969 RVA: 0x0091F878 File Offset: 0x0091DA78
		protected override bool ShouldSkipDeserializationRow(object context, string columnName, object columnValue)
		{
			bool flag = false;
			if (columnName == this.partitionKeyColumnName)
			{
				byte[] array = columnValue as byte[];
				if (array == null)
				{
					throw new InvalidOperationException();
				}
				array = this.changePartitionKeyForDestination(array);
				SqlSessionWithRange sqlSessionWithRange = context as SqlSessionWithRange;
				if (sqlSessionWithRange == null)
				{
					throw new InvalidOperationException();
				}
				flag = SPScaleOutDatabaseMap.CompareCompositeKey(array, sqlSessionWithRange.RangeStart) < 0 || SPScaleOutDatabaseMap.CompareCompositeKey(array, sqlSessionWithRange.RangeEnd) >= 0;
			}
			return flag || base.ShouldSkipDeserializationRow(context, columnName, columnValue);
		}

		// Token: 0x0601829A RID: 98970 RVA: 0x0091F8F8 File Offset: 0x0091DAF8
		private void CheckTenantExistence(SqlSessionWithRange[] sqlSessionsWithRange, SqlPartitionKey partitionKey)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n            SET @Result = 0;\r\n");
			foreach (Table table in this.schema.Tables.Values)
			{
				if (Table.CanSerializeAndDeserialize(table.BackupSetting))
				{
					stringBuilder.AppendFormat("\r\n            IF(@RangeEnd IS NULL)\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP(1) 1 FROM {0} WHERE @RangeStart <= {1})\r\n                BEGIN\r\n                    SET @Result = 1;\r\n                    RETURN;\r\n                END\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP(1) 1 FROM {0} WHERE @RangeStart <= {1} AND {1} < @RangeEnd)\r\n                BEGIN\r\n                    SET @Result = 1;\r\n                    RETURN;\r\n                END\r\n            END\r\n", table.Name, this.partitionKeyColumnName);
				}
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			spsqlCommand.SetQuery(stringBuilder.ToString());
			spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, this.partitionKeySize);
			spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, this.partitionKeySize);
			SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@Result", SqlDbType.TinyInt);
			sqlParameter.Direction = ParameterDirection.Output;
			byte[] array = SPScaleOutDatabaseCommandExecutor.IncrementByteArray(partitionKey.EndIdBytes, this.partitionKeySize);
			foreach (SqlSessionWithRange sqlSessionWithRange in sqlSessionsWithRange)
			{
				SPScaleOutDatabaseCommandExecutor.SetRangeParametersIfExist(spsqlCommand, partitionKey.StartIdBytes, array, sqlSessionWithRange);
				sqlSessionWithRange.SqlSession.ExecuteNonQuery(spsqlCommand);
				byte b = (byte)sqlParameter.Value;
				if (b == 1)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseTenantImportAlreadyExists", new object[0]));
				}
			}
		}

		// Token: 0x0400F5B0 RID: 62896
		private const string SetInitialResult = "\r\n            SET @Result = 0;\r\n";

		// Token: 0x0400F5B1 RID: 62897
		private const string CheckForTenantData = "\r\n            IF(@RangeEnd IS NULL)\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP(1) 1 FROM {0} WHERE @RangeStart <= {1})\r\n                BEGIN\r\n                    SET @Result = 1;\r\n                    RETURN;\r\n                END\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP(1) 1 FROM {0} WHERE @RangeStart <= {1} AND {1} < @RangeEnd)\r\n                BEGIN\r\n                    SET @Result = 1;\r\n                    RETURN;\r\n                END\r\n            END\r\n";

		// Token: 0x0400F5B2 RID: 62898
		private string partitionKeyColumnName;

		// Token: 0x0400F5B3 RID: 62899
		private int partitionKeySize;

		// Token: 0x0400F5B4 RID: 62900
		private ChangePartitionKeyForDestinationDelegate changePartitionKeyForDestination;

		// Token: 0x0400F5B5 RID: 62901
		private SqlSchema schema;
	}
}
