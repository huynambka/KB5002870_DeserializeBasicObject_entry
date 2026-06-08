using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CB5 RID: 11445
	[Serializable]
	internal class SPScaleOutDatabaseSqlSchema : SqlSchema
	{
		// Token: 0x0601BC26 RID: 113702 RVA: 0x009713DC File Offset: 0x0096F5DC
		public SPScaleOutDatabaseSqlSchema(SqlDbType partitionColType, int partitionKeySize, IEnumerable<string> tablesToScaleOut, string partitionQueryTarget, string partitionKeyName)
			: base(new SqlDbType?(partitionColType))
		{
			if (partitionKeySize > 900)
			{
				throw new InvalidOperationException("Partition key size cannot be larger than " + 900 + " bytes.");
			}
			if (string.IsNullOrEmpty(partitionKeyName))
			{
				throw new InvalidOperationException("Partition key name is null or empty.");
			}
			this.PartitionKeySize = partitionKeySize;
			this.TablesToScaleOut = tablesToScaleOut;
			this.PartitionQueryTarget = partitionQueryTarget;
			this.PartitionKeyName = partitionKeyName;
			this.AddScaleOutDatabaseTables();
		}

		// Token: 0x170090D5 RID: 37077
		// (get) Token: 0x0601BC27 RID: 113703 RVA: 0x00971454 File Offset: 0x0096F654
		// (set) Token: 0x0601BC28 RID: 113704 RVA: 0x0097145C File Offset: 0x0096F65C
		public int PartitionKeySize { get; private set; }

		// Token: 0x170090D6 RID: 37078
		// (get) Token: 0x0601BC29 RID: 113705 RVA: 0x00971465 File Offset: 0x0096F665
		// (set) Token: 0x0601BC2A RID: 113706 RVA: 0x0097146D File Offset: 0x0096F66D
		public IEnumerable<string> TablesToScaleOut { get; private set; }

		// Token: 0x170090D7 RID: 37079
		// (get) Token: 0x0601BC2B RID: 113707 RVA: 0x00971476 File Offset: 0x0096F676
		// (set) Token: 0x0601BC2C RID: 113708 RVA: 0x0097147E File Offset: 0x0096F67E
		public string PartitionQueryTarget { get; private set; }

		// Token: 0x170090D8 RID: 37080
		// (get) Token: 0x0601BC2D RID: 113709 RVA: 0x00971487 File Offset: 0x0096F687
		// (set) Token: 0x0601BC2E RID: 113710 RVA: 0x0097148F File Offset: 0x0096F68F
		public string PartitionKeyName { get; private set; }

		// Token: 0x170090D9 RID: 37081
		// (get) Token: 0x0601BC2F RID: 113711 RVA: 0x00971498 File Offset: 0x0096F698
		// (set) Token: 0x0601BC30 RID: 113712 RVA: 0x009714A0 File Offset: 0x0096F6A0
		private bool ScaleOutContentGenerated { get; set; }

		// Token: 0x0601BC31 RID: 113713 RVA: 0x009714AC File Offset: 0x0096F6AC
		internal override void ValidateSchema(bool strictTVFCheck, bool strictIndexNameCheck = true, bool strictBlobCheck = false)
		{
			List<string> list = new List<string>();
			foreach (string text in this.TablesToScaleOut)
			{
				if (list.Contains(text))
				{
					throw new InvalidOperationException("The data table " + text + " appears in the scale out tables more than once.");
				}
				list.Add(text);
				Table table = null;
				if (!base.Tables.TryGetValue(text, out table))
				{
					throw new InvalidOperationException("The specified data table " + text + " is not defined.");
				}
				if (table.PartitionColumn.Name != this.PartitionKeyName)
				{
					throw new InvalidOperationException("The partition key of table " + text + " does not match with the composite partition key of the schema.");
				}
			}
			base.ValidateSchema(strictTVFCheck, strictIndexNameCheck, strictBlobCheck);
		}

		// Token: 0x0601BC32 RID: 113714 RVA: 0x00971584 File Offset: 0x0096F784
		public void AddScaleOutDatabaseStoredProceduresAndTvps()
		{
			this.AddGetPartitionsCountAndWeightStoredProcedure();
			this.AddClearDeletedRangeStoredProcedure();
			this.AddCreateMovePlanStoredProcedure();
			this.AddInsertSubChunkStoredProceduresAndTvps();
			this.AddReadDataRangeStoredProcedure();
			this.AddClearPartitionsStoredProcedure();
			this.ScaleOutContentGenerated = true;
		}

		// Token: 0x0601BC33 RID: 113715 RVA: 0x009715B1 File Offset: 0x0096F7B1
		internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			if (!this.ScaleOutContentGenerated)
			{
				throw new InvalidOperationException("Scale-out content must be created before any generation can happen.");
			}
			base.GenerateTables(tw, dropExisting, createIfNotExists);
		}

		// Token: 0x0601BC34 RID: 113716 RVA: 0x009715CF File Offset: 0x0096F7CF
		public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
		{
			return false;
		}

		// Token: 0x0601BC35 RID: 113717 RVA: 0x009715D4 File Offset: 0x0096F7D4
		private void AddScaleOutDatabaseTables()
		{
			Table table = base.AddTable("DataRange", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("ScaleOutDatabaseId", SqlDbType.UniqueIdentifier, false),
				new Column("RangeStart", SqlDbType.VarBinary, this.PartitionKeySize, true),
				new Column("RangeEnd", SqlDbType.VarBinary, this.PartitionKeySize, true),
				new Column("LowerSubRangePoint", SqlDbType.VarBinary, this.PartitionKeySize, true),
				new Column("LowerSubRangeMode", SqlDbType.TinyInt, true),
				new Column("UpperSubRangePoint", SqlDbType.VarBinary, this.PartitionKeySize, true),
				new Column("UpperSubRangeMode", SqlDbType.TinyInt, true)
			});
			Index index = base.AddIndex("DataRange_RangeStart", table, IndexType.ClusteredUnique, new string[] { "RangeStart" });
			this.AddTVF("TVF_DataRange_RangeStart", index, new Restriction[]
			{
				new ParameterRestriction("RangeStart")
			});
			Table table2 = base.AddTable("ScaleOutLog", PartitionOptions.None, LargeValueTypesOffRowOption.Off, null, new Column[]
			{
				new Column("MinorActionType", SqlDbType.TinyInt, false),
				new Column("MajorActionType", SqlDbType.TinyInt, false),
				new Column("CorrelationId", SqlDbType.UniqueIdentifier, false),
				new Column("SubRangePoint", SqlDbType.VarBinary, this.PartitionKeySize, true),
				new Column("RangeLimitPoint", SqlDbType.VarBinary, this.PartitionKeySize, true),
				new Column("TimeStarted", SqlDbType.DateTime, false),
				new Column("Details", SqlDbType.NVarChar, -1, true),
				new Column("TimeCompleted", SqlDbType.DateTime, false)
			});
			Index index2 = base.AddIndex("ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType", table2, IndexType.ClusteredUnique, new string[] { "MajorActionType", "CorrelationId", "RangeLimitPoint", "MinorActionType" });
			this.AddTVF("TVF_ScaleOutLog_MajorActionType", index2, new Restriction[]
			{
				new ParameterRestriction("MajorActionType")
			});
			this.AddTVF("TVF_ScaleOutLog_MajorActionType_CorrelationId", index2, new Restriction[]
			{
				new ParameterRestriction("MajorActionType"),
				new ParameterRestriction("CorrelationId")
			});
			this.AddTVF("TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint", index2, new Restriction[]
			{
				new ParameterRestriction("MajorActionType"),
				new ParameterRestriction("CorrelationId"),
				new ParameterRestriction("RangeLimitPoint")
			});
			this.AddTVF("TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType", index2, new Restriction[]
			{
				new ParameterRestriction("MajorActionType"),
				new ParameterRestriction("CorrelationId"),
				new ParameterRestriction("RangeLimitPoint"),
				new ParameterRestriction("MinorActionType")
			});
		}

		// Token: 0x0601BC36 RID: 113718 RVA: 0x0097189C File Offset: 0x0096FA9C
		private void AddClearPartitionsStoredProcedure()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    DECLARE @ChunkEnd varbinary({2});\r\n    DECLARE @ChunkCount int;\r\n\r\n    DECLARE @Partitions TABLE(PartitionKey varbinary({2}));\r\n\r\n    INSERT INTO @Partitions\r\n    SELECT TOP(@Limit) {0}\r\n    FROM {1}\r\n    WHERE {0} >= @RangeStart AND ({0} < @RangeEnd OR @RangeEnd IS NULL) \r\n    ORDER BY {0} ASC\r\n\r\n    SELECT @ChunkCount = COUNT(1)\r\n    FROM @Partitions\r\n\r\n    IF (@ChunkCount = 0)\r\n    BEGIN\r\n    GOTO DONE\r\n    END\r\n\r\n    SELECT TOP 1 @ChunkEnd = PartitionKey\r\n    FROM @Partitions\r\n    ORDER BY PartitionKey DESC", new object[] { this.PartitionKeyName, this.PartitionQueryTarget, this.PartitionKeySize });
			stringBuilder.AppendLine();
			foreach (string text in this.TablesToScaleOut)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    DELETE\r\n    FROM {0}\r\n    WHERE {1} >= @RangeStart AND {1} <= @ChunkEnd\r\n    ", new object[] { text, this.PartitionKeyName });
				stringBuilder.AppendLine();
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n    SET NOCOUNT ON\r\n    BEGIN TRANSACTION\r\n    EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1/*ForWrite*/;\r\n    {0}\r\n    DONE:\r\n    {1}\r\n    COMMIT TRANSACTION\r\n    ", new object[]
			{
				stringBuilder.ToString(),
				"\r\n    SELECT @ChunkCount"
			});
			base.AddStoredProcedure("proc_ClearPartitions", text2, new StoredProcedureParameter[]
			{
				new StoredProcedureParameter("@RangeStart", SqlDbType.VarBinary, this.PartitionKeySize, true),
				new StoredProcedureParameter("@RangeEnd", SqlDbType.VarBinary, this.PartitionKeySize, true),
				new StoredProcedureParameter("@Limit", SqlDbType.Int)
			});
		}

		// Token: 0x0601BC37 RID: 113719 RVA: 0x009719E0 File Offset: 0x0096FBE0
		private void AddClearDeletedRangeStoredProcedure()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n    SET NOCOUNT ON\r\n    SET @ErrorCode = 0;\r\n    DECLARE @StartTime datetime;\r\n\r\n    SET @StartTime = getutcdate();\r\n\r\n    DECLARE @ShouldContinue bit;\r\n\r\n    IF (@Upper = 0)\r\n    BEGIN\r\n");
			this.GenerateClearStatements(stringBuilder, false);
			this.GenerateCheckAndRemoveDeletedRange(stringBuilder, false);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        EXEC proc_LogScaleOutOperation {0},\r\n                               @MajorActionType,\r\n                               @CorrelationId,\r\n                               @InitialDeletedSubRangePoint,\r\n                               {1},\r\n                               @StartTime,\r\n                               @LogDetails;\r\n", new object[] { 5, "@InitialRangeStart" });
			stringBuilder.Append("\r\n    END\r\n    ELSE\r\n    BEGIN\r\n");
			this.GenerateClearStatements(stringBuilder, true);
			this.GenerateCheckAndRemoveDeletedRange(stringBuilder, true);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        EXEC proc_LogScaleOutOperation {0},\r\n                               @MajorActionType,\r\n                               @CorrelationId,\r\n                               @InitialDeletedSubRangePoint,\r\n                               {1},\r\n                               @StartTime,\r\n                               @LogDetails;\r\n", new object[] { 5, "@InitialRangeEnd" });
			stringBuilder.Append("\r\n    END\r\n\r\nON_ERROR:\r\n");
			base.AddStoredProcedure("proc_ClearDeletedSubRange", stringBuilder.ToString(), new StoredProcedureParameter[]
			{
				new StoredProcedureParameter("@Upper", SqlDbType.Bit),
				new StoredProcedureParameter("@InitialDeletedSubRangePoint", SqlDbType.VarBinary, this.PartitionKeySize),
				new StoredProcedureParameter("@InitialRangeStart", SqlDbType.VarBinary, this.PartitionKeySize),
				new StoredProcedureParameter("@InitialRangeEnd", SqlDbType.VarBinary, this.PartitionKeySize),
				new StoredProcedureParameter("@MajorActionType", SqlDbType.TinyInt),
				new StoredProcedureParameter("@CorrelationId", SqlDbType.UniqueIdentifier),
				new StoredProcedureParameter("@LogDetails", SqlDbType.NVarChar, -1),
				new StoredProcedureParameter("@ErrorCode", SqlDbType.Int, true)
			});
		}

		// Token: 0x0601BC38 RID: 113720 RVA: 0x00971B30 File Offset: 0x0096FD30
		private void GenerateClearStatements(StringBuilder queryBuilder, bool upper)
		{
			foreach (string text in this.TablesToScaleOut)
			{
				this.GenerateCheckAndDeleteSubChunkLoop(queryBuilder, text, upper);
			}
		}

		// Token: 0x0601BC39 RID: 113721 RVA: 0x00971B80 File Offset: 0x0096FD80
		private void GenerateCheckAndDeleteSubChunkLoop(StringBuilder queryBuilder, string tableName, bool upper)
		{
			queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n            SET @ShouldContinue = 1;\r\n\r\n            WHILE (@ShouldContinue = 1)\r\n            BEGIN\r\n                IF EXISTS (SELECT 1 FROM DataRange\r\n                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                                 {5}.[fn_CompareRangePoints]({1}, @InitialDeletedSubRangePoint) = 0 AND\r\n                                 {2} = {4})\r\n                BEGIN\r\n                    {3}\r\n                    IF (@@ROWCOUNT < 1000)\r\n                    BEGIN\r\n                        SET @ShouldContinue = 0;\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @ErrorCode = -3;\r\n                    GOTO ON_ERROR;\r\n                END\r\n            END\r\n", new object[]
			{
				tableName,
				upper ? "UpperSubRangePoint" : "LowerSubRangePoint",
				upper ? "UpperSubRangeMode" : "LowerSubRangeMode",
				upper ? string.Format(CultureInfo.InvariantCulture, "\r\n                    DELETE TOP (1000) FROM {0} WHERE {1} >= @InitialDeletedSubRangePoint;\r\n", new object[] { tableName, this.PartitionKeyName }) : string.Format(CultureInfo.InvariantCulture, "\r\n                    IF @InitialDeletedSubRangePoint IS NULL\r\n                    BEGIN\r\n                        DELETE TOP (1000) {0};\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        DELETE TOP (1000) FROM {0} WHERE {1} < @InitialDeletedSubRangePoint;\r\n                    END\r\n", new object[] { tableName, this.PartitionKeyName }),
				3,
				base.SchemaName
			});
		}

		// Token: 0x0601BC3A RID: 113722 RVA: 0x00971C30 File Offset: 0x0096FE30
		private void GenerateCheckAndRemoveDeletedRange(StringBuilder queryBuilder, bool upper)
		{
			queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        UPDATE DataRange\r\n        SET {0} = NULL,\r\n            {1} = NULL,\r\n            {2} = @InitialDeletedSubRangePoint\r\n        FROM DataRange WITH (TABLOCKX)\r\n        WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n              ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n              {4}.[fn_CompareRangePoints]({0}, @InitialDeletedSubRangePoint) = 0 AND\r\n              {1} = {3};\r\n\r\n         IF (@@ROWCOUNT = 0)\r\n         BEGIN\r\n             SET @ErrorCode = -3;\r\n         END\r\n", new object[]
			{
				upper ? "UpperSubRangePoint" : "LowerSubRangePoint",
				upper ? "UpperSubRangeMode" : "LowerSubRangeMode",
				upper ? "RangeEnd" : "RangeStart",
				3,
				base.SchemaName
			});
		}

		// Token: 0x0601BC3B RID: 113723 RVA: 0x00971CA0 File Offset: 0x0096FEA0
		private void AddCreateMovePlanStoredProcedure()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n    SET NOCOUNT ON\r\n");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    SET NOCOUNT ON\r\n    DECLARE @MovePlan TABLE(CompositePartitionKey varbinary(max));\r\n    DECLARE @TempCompositePartitionKey varbinary(max);\r\n    DECLARE @TempWeight int;\r\n    DECLARE @CompositePartitionKey varbinary(max);\r\n    DECLARE @Weight int;\r\n    DECLARE @TotalAccumulativeWeight bigint;\r\n    DECLARE @NextTotalAccumulativeWeight bigint;\r\n    DECLARE @WeightChunkCutPoint bigint;\r\n    DECLARE @PartitionToAdd varbinary(max);\r\n    DECLARE @LastPartitionAdded varbinary(max);\r\n    DECLARE @PreviousPartition varbinary(max);\r\n    DECLARE @ShouldAddRangeEnd bit;\r\n    DECLARE @IsCompleted bit;\r\n    DECLARE @CurrentExceedsWeightToMove bit;\r\n    DECLARE @CurrentIncludedInWeightToMove bit;\r\n    DECLARE @CurrentExceedsChunk bit;\r\n    DECLARE @CurrentIncludedInChunk bit;\r\n    DECLARE @ShouldReevaluateCurrent bit;\r\n    DECLARE @CurrentWeightIncludedInChunk int;\r\n    IF(@Upper = 0)\r\n    BEGIN\r\n        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR\r\n        SELECT {0}, Weight FROM {1}\r\n        ORDER BY {0} ASC\r\n        OPEN partitionCursor\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR\r\n        SELECT {0}, Weight FROM {1}\r\n        ORDER BY {0} DESC\r\n        OPEN partitionCursor\r\n    END\r\n    SET @IsCompleted = 0;\r\n    SET @TotalAccumulativeWeight = 0;\r\n    SET @ShouldAddRangeEnd = 0;\r\n    SET @CurrentWeightIncludedInChunk = 0;\r\n    SET @WeightChunkCutPoint = @ChunkSize;\r\n    WHILE (@IsCompleted = 0)\r\n    BEGIN\r\n        IF(@TempCompositePartitionKey IS NULL)\r\n        BEGIN\r\n            FETCH NEXT FROM partitionCursor INTO @CompositePartitionKey, @Weight\r\n        END\r\n        ELSE\r\n        BEGIN\r\n            SET @CompositePartitionKey = @TempCompositePartitionKey;\r\n            SET @Weight = @TempWeight;\r\n        END\r\n        SET @TempCompositePartitionKey = NULL;\r\n        SET @TempWeight = NULL;\r\n        SET @PartitionToAdd = NULL;\r\n        SET @CurrentWeightIncludedInChunk = 0;\r\n        SET @ShouldReevaluateCurrent = 0;\r\n        SET @NextTotalAccumulativeWeight = @TotalAccumulativeWeight + @Weight;\r\n        SET @CurrentExceedsWeightToMove =\r\n            CASE WHEN @NextTotalAccumulativeWeight >= @WeightToMove THEN 1 ELSE 0 END;\r\n        SET @CurrentIncludedInWeightToMove =\r\n            CASE WHEN (@WeightToMove - @TotalAccumulativeWeight) > (@Weight / 2) THEN 1 ELSE 0 END;\r\n        SET @CurrentExceedsChunk =\r\n            CASE WHEN @NextTotalAccumulativeWeight >= @WeightChunkCutPoint THEN 1 ELSE 0 END;\r\n        SET @CurrentIncludedInChunk =\r\n            CASE WHEN @WeightChunkCutPoint >= @NextTotalAccumulativeWeight THEN 1\r\n                WHEN @Weight > @ChunkSize AND ((@WeightChunkCutPoint - @TotalAccumulativeWeight) = @ChunkSize) THEN 1\r\n                ELSE 0 END;\r\n        IF (@@FETCH_STATUS <> 0)\r\n        BEGIN\r\n            IF(@Upper = 0)\r\n            BEGIN\r\n                SET @ShouldAddRangeEnd = 1;\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                SET @PartitionToAdd = @CompositePartitionKey;\r\n            END\r\n            SET @IsCompleted = 1;\r\n        END\r\n        ELSE IF(@CurrentExceedsWeightToMove = 1 OR @CurrentExceedsChunk = 1)\r\n        BEGIN\r\n            IF(@CurrentIncludedInWeightToMove = 1 AND @CurrentIncludedInChunk = 1)\r\n            BEGIN\r\n                SET @CurrentWeightIncludedInChunk = @Weight;\r\n                IF(@Upper = 0)\r\n                BEGIN\r\n                    FETCH NEXT FROM partitionCursor INTO @TempCompositePartitionKey, @TempWeight\r\n                    IF (@@FETCH_STATUS <> 0)\r\n                    BEGIN\r\n                        SET @ShouldAddRangeEnd = 1;\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        SET @PartitionToAdd = @TempCompositePartitionKey;\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @PartitionToAdd = @CompositePartitionKey;\r\n                END\r\n            END\r\n            ELSE IF(@PreviousPartition IS NOT NULL)\r\n            BEGIN\r\n                IF(@CurrentExceedsWeightToMove = 1 AND @CurrentIncludedInWeightToMove = 1)\r\n                BEGIN\r\n                    SET @ShouldReevaluateCurrent = 1;\r\n                END\r\n                IF(@Upper = 0)\r\n                BEGIN\r\n                    SET @PartitionToAdd = @CompositePartitionKey;\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @PartitionToAdd = @PreviousPartition;\r\n                END\r\n            END\r\n            IF(@CurrentExceedsWeightToMove = 1 AND @ShouldReevaluateCurrent = 0)\r\n            BEGIN\r\n                SET @IsCompleted = 1;\r\n            END\r\n            IF(@CurrentExceedsChunk = 1)\r\n            BEGIN\r\n                SET @WeightChunkCutPoint = @TotalAccumulativeWeight + @CurrentWeightIncludedInChunk + @ChunkSize;\r\n            END\r\n        END\r\n        IF(@PartitionToAdd IS NOT NULL AND\r\n               (@LastPartitionAdded <> @PartitionToAdd OR\r\n                @LastPartitionAdded IS NULL))\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey) VALUES(@PartitionToAdd);\r\n            SET @LastPartitionAdded = @PartitionToAdd;\r\n        END\r\n        IF(@ShouldReevaluateCurrent = 1)\r\n        BEGIN\r\n            SET @TempCompositePartitionKey = @CompositePartitionKey;\r\n            SET @TempWeight = @Weight;\r\n            CONTINUE;\r\n        END\r\n        SET @TotalAccumulativeWeight = @NextTotalAccumulativeWeight;\r\n        SET @PreviousPartition = @CompositePartitionKey;\r\n    END\r\n    IF(@Upper = 0)\r\n    BEGIN\r\n        IF(@TotalWeight <= @WeightToMove OR @ShouldAddRangeEnd = 1)\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey)\r\n            SELECT RangeEnd From DataRange\r\n            WHERE RangeEnd <> @LastPartitionAdded OR RangeEnd IS NULL OR @LastPartitionAdded IS NULL;\r\n        END\r\n        SELECT CompositePartitionKey FROM @MovePlan\r\n        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) ASC, CompositePartitionKey ASC;\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        IF(@TotalWeight <= @WeightToMove)\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey)\r\n            SELECT RangeStart From DataRange\r\n            WHERE RangeStart <> @LastPartitionAdded;\r\n        END\r\n        SELECT CompositePartitionKey FROM @MovePlan\r\n        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) DESC, CompositePartitionKey DESC;\r\n    END\r\n", new object[] { this.PartitionKeyName, this.PartitionQueryTarget });
			base.AddStoredProcedure("proc_CreateDataMovePlan", stringBuilder.ToString(), new StoredProcedureParameter[]
			{
				new StoredProcedureParameter("@Upper", SqlDbType.Bit),
				new StoredProcedureParameter("@ChunkSize", SqlDbType.Int),
				new StoredProcedureParameter("@WeightToMove", SqlDbType.BigInt),
				new StoredProcedureParameter("@TotalWeight", SqlDbType.BigInt)
			});
		}

		// Token: 0x0601BC3C RID: 113724 RVA: 0x00971D3C File Offset: 0x0096FF3C
		private void AddInsertSubChunkStoredProceduresAndTvps()
		{
			foreach (string text in this.TablesToScaleOut)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\n    SET NOCOUNT ON\r\n    SET @ErrorCode = 0;\r\n\r\n    IF (@Upper = 0)\r\n    BEGIN\r\n");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ChangingSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n", new object[] { "LowerSubRangeMode", "LowerSubRangePoint", 2, base.SchemaName });
				stringBuilder.Append("\r\n    END\r\n    ELSE\r\n    BEGIN\r\n");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ChangingSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n", new object[] { "UpperSubRangeMode", "UpperSubRangePoint", 2, base.SchemaName });
				stringBuilder.Append("\r\n    END\r\n");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    INSERT INTO {0}({1})\r\n    SELECT {1} FROM @Data;\r\n", new object[]
				{
					text,
					SPScaleOutDatabaseSqlSchema.GetColumnsSequence(base.Tables[text])
				});
				stringBuilder.Append("\r\nON_ERROR:\r\n");
				List<Column> list = new List<Column>(base.Tables[text].GetPhysicalColumns());
				TableValuedParameter tableValuedParameter = base.AddTableValuedType(string.Format(CultureInfo.InvariantCulture, "tvpScaleOutInsert{0}", new object[] { text }), list.ToArray());
				base.AddStoredProcedure(string.Format(CultureInfo.InvariantCulture, "proc_ScaleOutInsert{0}", new object[] { text }), stringBuilder.ToString(), new StoredProcedureParameter[]
				{
					new StoredProcedureParameter("@Data", tableValuedParameter),
					new StoredProcedureParameter("@Upper", SqlDbType.Bit),
					new StoredProcedureParameter("@ChangingSubRangePoint", SqlDbType.VarBinary, this.PartitionKeySize),
					new StoredProcedureParameter("@InitialRangeStart", SqlDbType.VarBinary, this.PartitionKeySize),
					new StoredProcedureParameter("@InitialRangeEnd", SqlDbType.VarBinary, this.PartitionKeySize),
					new StoredProcedureParameter("@ErrorCode", SqlDbType.Int, true)
				});
			}
		}

		// Token: 0x0601BC3D RID: 113725 RVA: 0x00971F70 File Offset: 0x00970170
		private void AddReadDataRangeStoredProcedure()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n    SET NOCOUNT ON\r\n");
			this.GenerateSelectInsertTvpAndStoredProcedureNamesStatements(stringBuilder);
			stringBuilder.Append("\r\n    SET @ErrorCode =0;\r\n\r\n    IF (@Upper = 0)\r\n    BEGIN\r\n");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ReadSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n", new object[] { "LowerSubRangeMode", "LowerSubRangePoint", 1, base.SchemaName });
			this.GenerateReadDataRangeStatements(stringBuilder, false);
			stringBuilder.Append("\r\n    END\r\n    ELSE\r\n    BEGIN\r\n");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ReadSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n", new object[] { "UpperSubRangeMode", "UpperSubRangePoint", 1, base.SchemaName });
			this.GenerateReadDataRangeStatements(stringBuilder, true);
			stringBuilder.Append("\r\n    END\r\n\r\nON_ERROR:\r\n");
			base.AddStoredProcedure("proc_ReadDataSubRange", stringBuilder.ToString(), new StoredProcedureParameter[]
			{
				new StoredProcedureParameter("@Upper", SqlDbType.Bit),
				new StoredProcedureParameter("@ReadSubRangePoint", SqlDbType.VarBinary, -1),
				new StoredProcedureParameter("@InitialRangeStart", SqlDbType.VarBinary, -1),
				new StoredProcedureParameter("@InitialRangeEnd", SqlDbType.VarBinary, -1),
				new StoredProcedureParameter("@ErrorCode", SqlDbType.Int, true)
			});
		}

		// Token: 0x0601BC3E RID: 113726 RVA: 0x009720A8 File Offset: 0x009702A8
		private void GenerateReadDataRangeStatements(StringBuilder queryBuilder, bool upper)
		{
			foreach (string text in this.TablesToScaleOut)
			{
				queryBuilder.AppendFormat(CultureInfo.InvariantCulture, upper ? "\r\n        SELECT {0} FROM {1} WHERE {2} >= @ReadSubRangePoint;\r\n" : "\r\n        IF @ReadSubRangePoint IS NULL\r\n        BEGIN\r\n            SELECT {0} FROM {1};\r\n        END\r\n        ELSE\r\n        BEGIN\r\n            SELECT {0} FROM {1} WHERE {2} < @ReadSubRangePoint;\r\n        END\r\n", new object[]
				{
					SPScaleOutDatabaseSqlSchema.GetColumnsSequence(base.Tables[text]),
					text,
					this.PartitionKeyName
				});
			}
		}

		// Token: 0x0601BC3F RID: 113727 RVA: 0x00972134 File Offset: 0x00970334
		private void GenerateSelectInsertTvpAndStoredProcedureNamesStatements(StringBuilder queryBuilder)
		{
			queryBuilder.Append("\r\n    DECLARE @TvpAndStoredProcedures TABLE (Tvp nvarchar(128), StoredProcedure nvarchar(128));\r\n");
			foreach (string text in this.TablesToScaleOut)
			{
				queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)\r\n    VALUES ('{0}', '{1}')\r\n", new object[]
				{
					string.Format(CultureInfo.InvariantCulture, "tvpScaleOutInsert{0}", new object[] { text }),
					string.Format(CultureInfo.InvariantCulture, "proc_ScaleOutInsert{0}", new object[] { text })
				});
			}
			queryBuilder.Append("\r\n    SELECT Tvp, StoredProcedure FROM @TvpAndStoredProcedures;\r\n");
		}

		// Token: 0x0601BC40 RID: 113728 RVA: 0x009721EC File Offset: 0x009703EC
		private void AddGetPartitionsCountAndWeightStoredProcedure()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    SET NOCOUNT ON\r\n    SELECT COUNT(*) AS Count, CAST(ISNULL(SUM(Weight), 0) AS bigint) AS TotalWeight FROM\r\n    (SELECT DISTINCT({0}), Weight FROM {1}) AS DistinctPartitions", new object[] { this.PartitionKeyName, this.PartitionQueryTarget });
			base.AddStoredProcedure("proc_GetPartitionsCountAndWeight", stringBuilder.ToString(), new StoredProcedureParameter[0]);
		}

		// Token: 0x0601BC41 RID: 113729 RVA: 0x00972244 File Offset: 0x00970444
		private static string GetColumnsSequence(Table table)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (Column column in table.GetPhysicalColumns())
			{
				if (flag)
				{
					stringBuilder.Append(column.Name);
					flag = false;
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", {0}", new object[] { column.Name });
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04017423 RID: 95267
		internal const int MaxPartitionKeySize = 900;

		// Token: 0x04017424 RID: 95268
		private const int MaxTableNameLength = 128;

		// Token: 0x04017425 RID: 95269
		private const int SubRangeModeReadOnly = 1;

		// Token: 0x04017426 RID: 95270
		private const int SubRangeModeChanging = 2;

		// Token: 0x04017427 RID: 95271
		private const int SubRangeModeDeleted = 3;

		// Token: 0x04017428 RID: 95272
		private const int DeletedSubRangeClearedMinorActionType = 5;

		// Token: 0x04017429 RID: 95273
		private const string ScaleOutTransactionScopeForWrite = "\r\n    SET NOCOUNT ON\r\n    BEGIN TRANSACTION\r\n    EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1/*ForWrite*/;\r\n    {0}\r\n    DONE:\r\n    {1}\r\n    COMMIT TRANSACTION\r\n    ";

		// Token: 0x0401742A RID: 95274
		private const string GetChunkPartitionCount = "\r\n    SELECT @ChunkCount";

		// Token: 0x0401742B RID: 95275
		private const string GetPartitionsChunk = "\r\n    DECLARE @ChunkEnd varbinary({2});\r\n    DECLARE @ChunkCount int;\r\n\r\n    DECLARE @Partitions TABLE(PartitionKey varbinary({2}));\r\n\r\n    INSERT INTO @Partitions\r\n    SELECT TOP(@Limit) {0}\r\n    FROM {1}\r\n    WHERE {0} >= @RangeStart AND ({0} < @RangeEnd OR @RangeEnd IS NULL) \r\n    ORDER BY {0} ASC\r\n\r\n    SELECT @ChunkCount = COUNT(1)\r\n    FROM @Partitions\r\n\r\n    IF (@ChunkCount = 0)\r\n    BEGIN\r\n    GOTO DONE\r\n    END\r\n\r\n    SELECT TOP 1 @ChunkEnd = PartitionKey\r\n    FROM @Partitions\r\n    ORDER BY PartitionKey DESC";

		// Token: 0x0401742C RID: 95276
		private const string ClearPartitionsChunk = "\r\n    DELETE\r\n    FROM {0}\r\n    WHERE {1} >= @RangeStart AND {1} <= @ChunkEnd\r\n    ";

		// Token: 0x0401742D RID: 95277
		private const string GetPartitionsCountAndWeightQuery = "\r\n    SET NOCOUNT ON\r\n    SELECT COUNT(*) AS Count, CAST(ISNULL(SUM(Weight), 0) AS bigint) AS TotalWeight FROM\r\n    (SELECT DISTINCT({0}), Weight FROM {1}) AS DistinctPartitions";

		// Token: 0x0401742E RID: 95278
		private const string DeleteSubChunkUpper = "\r\n                    DELETE TOP (1000) FROM {0} WHERE {1} >= @InitialDeletedSubRangePoint;\r\n";

		// Token: 0x0401742F RID: 95279
		private const string DeleteSubChunkLower = "\r\n                    IF @InitialDeletedSubRangePoint IS NULL\r\n                    BEGIN\r\n                        DELETE TOP (1000) {0};\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        DELETE TOP (1000) FROM {0} WHERE {1} < @InitialDeletedSubRangePoint;\r\n                    END\r\n";

		// Token: 0x04017430 RID: 95280
		private const string CheckAndDeleteSubChunkLoop = "\r\n            SET @ShouldContinue = 1;\r\n\r\n            WHILE (@ShouldContinue = 1)\r\n            BEGIN\r\n                IF EXISTS (SELECT 1 FROM DataRange\r\n                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                                 {5}.[fn_CompareRangePoints]({1}, @InitialDeletedSubRangePoint) = 0 AND\r\n                                 {2} = {4})\r\n                BEGIN\r\n                    {3}\r\n                    IF (@@ROWCOUNT < 1000)\r\n                    BEGIN\r\n                        SET @ShouldContinue = 0;\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @ErrorCode = -3;\r\n                    GOTO ON_ERROR;\r\n                END\r\n            END\r\n";

		// Token: 0x04017431 RID: 95281
		private const string RemoveDeletedSubRange = "\r\n        UPDATE DataRange\r\n        SET {0} = NULL,\r\n            {1} = NULL,\r\n            {2} = @InitialDeletedSubRangePoint\r\n        FROM DataRange WITH (TABLOCKX)\r\n        WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n              ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n              {4}.[fn_CompareRangePoints]({0}, @InitialDeletedSubRangePoint) = 0 AND\r\n              {1} = {3};\r\n\r\n         IF (@@ROWCOUNT = 0)\r\n         BEGIN\r\n             SET @ErrorCode = -3;\r\n         END\r\n";

		// Token: 0x04017432 RID: 95282
		private const string RemoveDeletedSubRangeLogging = "\r\n        EXEC proc_LogScaleOutOperation {0},\r\n                               @MajorActionType,\r\n                               @CorrelationId,\r\n                               @InitialDeletedSubRangePoint,\r\n                               {1},\r\n                               @StartTime,\r\n                               @LogDetails;\r\n";

		// Token: 0x04017433 RID: 95283
		private const string CreateMovePlan = "\r\n    SET NOCOUNT ON\r\n    DECLARE @MovePlan TABLE(CompositePartitionKey varbinary(max));\r\n    DECLARE @TempCompositePartitionKey varbinary(max);\r\n    DECLARE @TempWeight int;\r\n    DECLARE @CompositePartitionKey varbinary(max);\r\n    DECLARE @Weight int;\r\n    DECLARE @TotalAccumulativeWeight bigint;\r\n    DECLARE @NextTotalAccumulativeWeight bigint;\r\n    DECLARE @WeightChunkCutPoint bigint;\r\n    DECLARE @PartitionToAdd varbinary(max);\r\n    DECLARE @LastPartitionAdded varbinary(max);\r\n    DECLARE @PreviousPartition varbinary(max);\r\n    DECLARE @ShouldAddRangeEnd bit;\r\n    DECLARE @IsCompleted bit;\r\n    DECLARE @CurrentExceedsWeightToMove bit;\r\n    DECLARE @CurrentIncludedInWeightToMove bit;\r\n    DECLARE @CurrentExceedsChunk bit;\r\n    DECLARE @CurrentIncludedInChunk bit;\r\n    DECLARE @ShouldReevaluateCurrent bit;\r\n    DECLARE @CurrentWeightIncludedInChunk int;\r\n    IF(@Upper = 0)\r\n    BEGIN\r\n        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR\r\n        SELECT {0}, Weight FROM {1}\r\n        ORDER BY {0} ASC\r\n        OPEN partitionCursor\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR\r\n        SELECT {0}, Weight FROM {1}\r\n        ORDER BY {0} DESC\r\n        OPEN partitionCursor\r\n    END\r\n    SET @IsCompleted = 0;\r\n    SET @TotalAccumulativeWeight = 0;\r\n    SET @ShouldAddRangeEnd = 0;\r\n    SET @CurrentWeightIncludedInChunk = 0;\r\n    SET @WeightChunkCutPoint = @ChunkSize;\r\n    WHILE (@IsCompleted = 0)\r\n    BEGIN\r\n        IF(@TempCompositePartitionKey IS NULL)\r\n        BEGIN\r\n            FETCH NEXT FROM partitionCursor INTO @CompositePartitionKey, @Weight\r\n        END\r\n        ELSE\r\n        BEGIN\r\n            SET @CompositePartitionKey = @TempCompositePartitionKey;\r\n            SET @Weight = @TempWeight;\r\n        END\r\n        SET @TempCompositePartitionKey = NULL;\r\n        SET @TempWeight = NULL;\r\n        SET @PartitionToAdd = NULL;\r\n        SET @CurrentWeightIncludedInChunk = 0;\r\n        SET @ShouldReevaluateCurrent = 0;\r\n        SET @NextTotalAccumulativeWeight = @TotalAccumulativeWeight + @Weight;\r\n        SET @CurrentExceedsWeightToMove =\r\n            CASE WHEN @NextTotalAccumulativeWeight >= @WeightToMove THEN 1 ELSE 0 END;\r\n        SET @CurrentIncludedInWeightToMove =\r\n            CASE WHEN (@WeightToMove - @TotalAccumulativeWeight) > (@Weight / 2) THEN 1 ELSE 0 END;\r\n        SET @CurrentExceedsChunk =\r\n            CASE WHEN @NextTotalAccumulativeWeight >= @WeightChunkCutPoint THEN 1 ELSE 0 END;\r\n        SET @CurrentIncludedInChunk =\r\n            CASE WHEN @WeightChunkCutPoint >= @NextTotalAccumulativeWeight THEN 1\r\n                WHEN @Weight > @ChunkSize AND ((@WeightChunkCutPoint - @TotalAccumulativeWeight) = @ChunkSize) THEN 1\r\n                ELSE 0 END;\r\n        IF (@@FETCH_STATUS <> 0)\r\n        BEGIN\r\n            IF(@Upper = 0)\r\n            BEGIN\r\n                SET @ShouldAddRangeEnd = 1;\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                SET @PartitionToAdd = @CompositePartitionKey;\r\n            END\r\n            SET @IsCompleted = 1;\r\n        END\r\n        ELSE IF(@CurrentExceedsWeightToMove = 1 OR @CurrentExceedsChunk = 1)\r\n        BEGIN\r\n            IF(@CurrentIncludedInWeightToMove = 1 AND @CurrentIncludedInChunk = 1)\r\n            BEGIN\r\n                SET @CurrentWeightIncludedInChunk = @Weight;\r\n                IF(@Upper = 0)\r\n                BEGIN\r\n                    FETCH NEXT FROM partitionCursor INTO @TempCompositePartitionKey, @TempWeight\r\n                    IF (@@FETCH_STATUS <> 0)\r\n                    BEGIN\r\n                        SET @ShouldAddRangeEnd = 1;\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        SET @PartitionToAdd = @TempCompositePartitionKey;\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @PartitionToAdd = @CompositePartitionKey;\r\n                END\r\n            END\r\n            ELSE IF(@PreviousPartition IS NOT NULL)\r\n            BEGIN\r\n                IF(@CurrentExceedsWeightToMove = 1 AND @CurrentIncludedInWeightToMove = 1)\r\n                BEGIN\r\n                    SET @ShouldReevaluateCurrent = 1;\r\n                END\r\n                IF(@Upper = 0)\r\n                BEGIN\r\n                    SET @PartitionToAdd = @CompositePartitionKey;\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @PartitionToAdd = @PreviousPartition;\r\n                END\r\n            END\r\n            IF(@CurrentExceedsWeightToMove = 1 AND @ShouldReevaluateCurrent = 0)\r\n            BEGIN\r\n                SET @IsCompleted = 1;\r\n            END\r\n            IF(@CurrentExceedsChunk = 1)\r\n            BEGIN\r\n                SET @WeightChunkCutPoint = @TotalAccumulativeWeight + @CurrentWeightIncludedInChunk + @ChunkSize;\r\n            END\r\n        END\r\n        IF(@PartitionToAdd IS NOT NULL AND\r\n               (@LastPartitionAdded <> @PartitionToAdd OR\r\n                @LastPartitionAdded IS NULL))\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey) VALUES(@PartitionToAdd);\r\n            SET @LastPartitionAdded = @PartitionToAdd;\r\n        END\r\n        IF(@ShouldReevaluateCurrent = 1)\r\n        BEGIN\r\n            SET @TempCompositePartitionKey = @CompositePartitionKey;\r\n            SET @TempWeight = @Weight;\r\n            CONTINUE;\r\n        END\r\n        SET @TotalAccumulativeWeight = @NextTotalAccumulativeWeight;\r\n        SET @PreviousPartition = @CompositePartitionKey;\r\n    END\r\n    IF(@Upper = 0)\r\n    BEGIN\r\n        IF(@TotalWeight <= @WeightToMove OR @ShouldAddRangeEnd = 1)\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey)\r\n            SELECT RangeEnd From DataRange\r\n            WHERE RangeEnd <> @LastPartitionAdded OR RangeEnd IS NULL OR @LastPartitionAdded IS NULL;\r\n        END\r\n        SELECT CompositePartitionKey FROM @MovePlan\r\n        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) ASC, CompositePartitionKey ASC;\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        IF(@TotalWeight <= @WeightToMove)\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey)\r\n            SELECT RangeStart From DataRange\r\n            WHERE RangeStart <> @LastPartitionAdded;\r\n        END\r\n        SELECT CompositePartitionKey FROM @MovePlan\r\n        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) DESC, CompositePartitionKey DESC;\r\n    END\r\n";

		// Token: 0x04017434 RID: 95284
		private const string CheckStateForMoveRead = "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ReadSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n";

		// Token: 0x04017435 RID: 95285
		private const string CheckStateForMoveInsert = "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ChangingSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n";

		// Token: 0x04017436 RID: 95286
		private const string ReadDataToMoveUpper = "\r\n        SELECT {0} FROM {1} WHERE {2} >= @ReadSubRangePoint;\r\n";

		// Token: 0x04017437 RID: 95287
		private const string ReadDataToMoveLower = "\r\n        IF @ReadSubRangePoint IS NULL\r\n        BEGIN\r\n            SELECT {0} FROM {1};\r\n        END\r\n        ELSE\r\n        BEGIN\r\n            SELECT {0} FROM {1} WHERE {2} < @ReadSubRangePoint;\r\n        END\r\n";

		// Token: 0x04017438 RID: 95288
		private const string InsertDataToMove = "\r\n    INSERT INTO {0}({1})\r\n    SELECT {1} FROM @Data;\r\n";

		// Token: 0x04017439 RID: 95289
		private const string InsertTvpAndSprocs = "\r\n    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)\r\n    VALUES ('{0}', '{1}')\r\n";

		// Token: 0x0401743A RID: 95290
		private const string ScaleOutInsertTvpNameFormat = "tvpScaleOutInsert{0}";

		// Token: 0x0401743B RID: 95291
		private const string ScaleOutInsertStoredProcedureNameFormat = "proc_ScaleOutInsert{0}";
	}
}
