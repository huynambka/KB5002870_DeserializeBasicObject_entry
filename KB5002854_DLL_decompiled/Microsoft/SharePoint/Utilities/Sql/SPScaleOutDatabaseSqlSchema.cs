using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SPScaleOutDatabaseSqlSchema : SqlSchema
{
	internal const int MaxPartitionKeySize = 900;

	private const int MaxTableNameLength = 128;

	private const int SubRangeModeReadOnly = 1;

	private const int SubRangeModeChanging = 2;

	private const int SubRangeModeDeleted = 3;

	private const int DeletedSubRangeClearedMinorActionType = 5;

	private const string ScaleOutTransactionScopeForWrite = "\r\n    SET NOCOUNT ON\r\n    BEGIN TRANSACTION\r\n    EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1/*ForWrite*/;\r\n    {0}\r\n    DONE:\r\n    {1}\r\n    COMMIT TRANSACTION\r\n    ";

	private const string GetChunkPartitionCount = "\r\n    SELECT @ChunkCount";

	private const string GetPartitionsChunk = "\r\n    DECLARE @ChunkEnd varbinary({2});\r\n    DECLARE @ChunkCount int;\r\n\r\n    DECLARE @Partitions TABLE(PartitionKey varbinary({2}));\r\n\r\n    INSERT INTO @Partitions\r\n    SELECT TOP(@Limit) {0}\r\n    FROM {1}\r\n    WHERE {0} >= @RangeStart AND ({0} < @RangeEnd OR @RangeEnd IS NULL) \r\n    ORDER BY {0} ASC\r\n\r\n    SELECT @ChunkCount = COUNT(1)\r\n    FROM @Partitions\r\n\r\n    IF (@ChunkCount = 0)\r\n    BEGIN\r\n    GOTO DONE\r\n    END\r\n\r\n    SELECT TOP 1 @ChunkEnd = PartitionKey\r\n    FROM @Partitions\r\n    ORDER BY PartitionKey DESC";

	private const string ClearPartitionsChunk = "\r\n    DELETE\r\n    FROM {0}\r\n    WHERE {1} >= @RangeStart AND {1} <= @ChunkEnd\r\n    ";

	private const string GetPartitionsCountAndWeightQuery = "\r\n    SET NOCOUNT ON\r\n    SELECT COUNT(*) AS Count, CAST(ISNULL(SUM(Weight), 0) AS bigint) AS TotalWeight FROM\r\n    (SELECT DISTINCT({0}), Weight FROM {1}) AS DistinctPartitions";

	private const string DeleteSubChunkUpper = "\r\n                    DELETE TOP (1000) FROM {0} WHERE {1} >= @InitialDeletedSubRangePoint;\r\n";

	private const string DeleteSubChunkLower = "\r\n                    IF @InitialDeletedSubRangePoint IS NULL\r\n                    BEGIN\r\n                        DELETE TOP (1000) {0};\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        DELETE TOP (1000) FROM {0} WHERE {1} < @InitialDeletedSubRangePoint;\r\n                    END\r\n";

	private const string CheckAndDeleteSubChunkLoop = "\r\n            SET @ShouldContinue = 1;\r\n\r\n            WHILE (@ShouldContinue = 1)\r\n            BEGIN\r\n                IF EXISTS (SELECT 1 FROM DataRange\r\n                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                                 {5}.[fn_CompareRangePoints]({1}, @InitialDeletedSubRangePoint) = 0 AND\r\n                                 {2} = {4})\r\n                BEGIN\r\n                    {3}\r\n                    IF (@@ROWCOUNT < 1000)\r\n                    BEGIN\r\n                        SET @ShouldContinue = 0;\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @ErrorCode = -3;\r\n                    GOTO ON_ERROR;\r\n                END\r\n            END\r\n";

	private const string RemoveDeletedSubRange = "\r\n        UPDATE DataRange\r\n        SET {0} = NULL,\r\n            {1} = NULL,\r\n            {2} = @InitialDeletedSubRangePoint\r\n        FROM DataRange WITH (TABLOCKX)\r\n        WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n              ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n              {4}.[fn_CompareRangePoints]({0}, @InitialDeletedSubRangePoint) = 0 AND\r\n              {1} = {3};\r\n\r\n         IF (@@ROWCOUNT = 0)\r\n         BEGIN\r\n             SET @ErrorCode = -3;\r\n         END\r\n";

	private const string RemoveDeletedSubRangeLogging = "\r\n        EXEC proc_LogScaleOutOperation {0},\r\n                               @MajorActionType,\r\n                               @CorrelationId,\r\n                               @InitialDeletedSubRangePoint,\r\n                               {1},\r\n                               @StartTime,\r\n                               @LogDetails;\r\n";

	private const string CreateMovePlan = "\r\n    SET NOCOUNT ON\r\n    DECLARE @MovePlan TABLE(CompositePartitionKey varbinary(max));\r\n    DECLARE @TempCompositePartitionKey varbinary(max);\r\n    DECLARE @TempWeight int;\r\n    DECLARE @CompositePartitionKey varbinary(max);\r\n    DECLARE @Weight int;\r\n    DECLARE @TotalAccumulativeWeight bigint;\r\n    DECLARE @NextTotalAccumulativeWeight bigint;\r\n    DECLARE @WeightChunkCutPoint bigint;\r\n    DECLARE @PartitionToAdd varbinary(max);\r\n    DECLARE @LastPartitionAdded varbinary(max);\r\n    DECLARE @PreviousPartition varbinary(max);\r\n    DECLARE @ShouldAddRangeEnd bit;\r\n    DECLARE @IsCompleted bit;\r\n    DECLARE @CurrentExceedsWeightToMove bit;\r\n    DECLARE @CurrentIncludedInWeightToMove bit;\r\n    DECLARE @CurrentExceedsChunk bit;\r\n    DECLARE @CurrentIncludedInChunk bit;\r\n    DECLARE @ShouldReevaluateCurrent bit;\r\n    DECLARE @CurrentWeightIncludedInChunk int;\r\n    IF(@Upper = 0)\r\n    BEGIN\r\n        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR\r\n        SELECT {0}, Weight FROM {1}\r\n        ORDER BY {0} ASC\r\n        OPEN partitionCursor\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR\r\n        SELECT {0}, Weight FROM {1}\r\n        ORDER BY {0} DESC\r\n        OPEN partitionCursor\r\n    END\r\n    SET @IsCompleted = 0;\r\n    SET @TotalAccumulativeWeight = 0;\r\n    SET @ShouldAddRangeEnd = 0;\r\n    SET @CurrentWeightIncludedInChunk = 0;\r\n    SET @WeightChunkCutPoint = @ChunkSize;\r\n    WHILE (@IsCompleted = 0)\r\n    BEGIN\r\n        IF(@TempCompositePartitionKey IS NULL)\r\n        BEGIN\r\n            FETCH NEXT FROM partitionCursor INTO @CompositePartitionKey, @Weight\r\n        END\r\n        ELSE\r\n        BEGIN\r\n            SET @CompositePartitionKey = @TempCompositePartitionKey;\r\n            SET @Weight = @TempWeight;\r\n        END\r\n        SET @TempCompositePartitionKey = NULL;\r\n        SET @TempWeight = NULL;\r\n        SET @PartitionToAdd = NULL;\r\n        SET @CurrentWeightIncludedInChunk = 0;\r\n        SET @ShouldReevaluateCurrent = 0;\r\n        SET @NextTotalAccumulativeWeight = @TotalAccumulativeWeight + @Weight;\r\n        SET @CurrentExceedsWeightToMove =\r\n            CASE WHEN @NextTotalAccumulativeWeight >= @WeightToMove THEN 1 ELSE 0 END;\r\n        SET @CurrentIncludedInWeightToMove =\r\n            CASE WHEN (@WeightToMove - @TotalAccumulativeWeight) > (@Weight / 2) THEN 1 ELSE 0 END;\r\n        SET @CurrentExceedsChunk =\r\n            CASE WHEN @NextTotalAccumulativeWeight >= @WeightChunkCutPoint THEN 1 ELSE 0 END;\r\n        SET @CurrentIncludedInChunk =\r\n            CASE WHEN @WeightChunkCutPoint >= @NextTotalAccumulativeWeight THEN 1\r\n                WHEN @Weight > @ChunkSize AND ((@WeightChunkCutPoint - @TotalAccumulativeWeight) = @ChunkSize) THEN 1\r\n                ELSE 0 END;\r\n        IF (@@FETCH_STATUS <> 0)\r\n        BEGIN\r\n            IF(@Upper = 0)\r\n            BEGIN\r\n                SET @ShouldAddRangeEnd = 1;\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                SET @PartitionToAdd = @CompositePartitionKey;\r\n            END\r\n            SET @IsCompleted = 1;\r\n        END\r\n        ELSE IF(@CurrentExceedsWeightToMove = 1 OR @CurrentExceedsChunk = 1)\r\n        BEGIN\r\n            IF(@CurrentIncludedInWeightToMove = 1 AND @CurrentIncludedInChunk = 1)\r\n            BEGIN\r\n                SET @CurrentWeightIncludedInChunk = @Weight;\r\n                IF(@Upper = 0)\r\n                BEGIN\r\n                    FETCH NEXT FROM partitionCursor INTO @TempCompositePartitionKey, @TempWeight\r\n                    IF (@@FETCH_STATUS <> 0)\r\n                    BEGIN\r\n                        SET @ShouldAddRangeEnd = 1;\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        SET @PartitionToAdd = @TempCompositePartitionKey;\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @PartitionToAdd = @CompositePartitionKey;\r\n                END\r\n            END\r\n            ELSE IF(@PreviousPartition IS NOT NULL)\r\n            BEGIN\r\n                IF(@CurrentExceedsWeightToMove = 1 AND @CurrentIncludedInWeightToMove = 1)\r\n                BEGIN\r\n                    SET @ShouldReevaluateCurrent = 1;\r\n                END\r\n                IF(@Upper = 0)\r\n                BEGIN\r\n                    SET @PartitionToAdd = @CompositePartitionKey;\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @PartitionToAdd = @PreviousPartition;\r\n                END\r\n            END\r\n            IF(@CurrentExceedsWeightToMove = 1 AND @ShouldReevaluateCurrent = 0)\r\n            BEGIN\r\n                SET @IsCompleted = 1;\r\n            END\r\n            IF(@CurrentExceedsChunk = 1)\r\n            BEGIN\r\n                SET @WeightChunkCutPoint = @TotalAccumulativeWeight + @CurrentWeightIncludedInChunk + @ChunkSize;\r\n            END\r\n        END\r\n        IF(@PartitionToAdd IS NOT NULL AND\r\n               (@LastPartitionAdded <> @PartitionToAdd OR\r\n                @LastPartitionAdded IS NULL))\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey) VALUES(@PartitionToAdd);\r\n            SET @LastPartitionAdded = @PartitionToAdd;\r\n        END\r\n        IF(@ShouldReevaluateCurrent = 1)\r\n        BEGIN\r\n            SET @TempCompositePartitionKey = @CompositePartitionKey;\r\n            SET @TempWeight = @Weight;\r\n            CONTINUE;\r\n        END\r\n        SET @TotalAccumulativeWeight = @NextTotalAccumulativeWeight;\r\n        SET @PreviousPartition = @CompositePartitionKey;\r\n    END\r\n    IF(@Upper = 0)\r\n    BEGIN\r\n        IF(@TotalWeight <= @WeightToMove OR @ShouldAddRangeEnd = 1)\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey)\r\n            SELECT RangeEnd From DataRange\r\n            WHERE RangeEnd <> @LastPartitionAdded OR RangeEnd IS NULL OR @LastPartitionAdded IS NULL;\r\n        END\r\n        SELECT CompositePartitionKey FROM @MovePlan\r\n        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) ASC, CompositePartitionKey ASC;\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        IF(@TotalWeight <= @WeightToMove)\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey)\r\n            SELECT RangeStart From DataRange\r\n            WHERE RangeStart <> @LastPartitionAdded;\r\n        END\r\n        SELECT CompositePartitionKey FROM @MovePlan\r\n        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) DESC, CompositePartitionKey DESC;\r\n    END\r\n";

	private const string CheckStateForMoveRead = "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ReadSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n";

	private const string CheckStateForMoveInsert = "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ChangingSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n";

	private const string ReadDataToMoveUpper = "\r\n        SELECT {0} FROM {1} WHERE {2} >= @ReadSubRangePoint;\r\n";

	private const string ReadDataToMoveLower = "\r\n        IF @ReadSubRangePoint IS NULL\r\n        BEGIN\r\n            SELECT {0} FROM {1};\r\n        END\r\n        ELSE\r\n        BEGIN\r\n            SELECT {0} FROM {1} WHERE {2} < @ReadSubRangePoint;\r\n        END\r\n";

	private const string InsertDataToMove = "\r\n    INSERT INTO {0}({1})\r\n    SELECT {1} FROM @Data;\r\n";

	private const string InsertTvpAndSprocs = "\r\n    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)\r\n    VALUES ('{0}', '{1}')\r\n";

	private const string ScaleOutInsertTvpNameFormat = "tvpScaleOutInsert{0}";

	private const string ScaleOutInsertStoredProcedureNameFormat = "proc_ScaleOutInsert{0}";

	public int PartitionKeySize { get; private set; }

	public IEnumerable<string> TablesToScaleOut { get; private set; }

	public string PartitionQueryTarget { get; private set; }

	public string PartitionKeyName { get; private set; }

	private bool ScaleOutContentGenerated { get; set; }

	public SPScaleOutDatabaseSqlSchema(SqlDbType partitionColType, int partitionKeySize, IEnumerable<string> tablesToScaleOut, string partitionQueryTarget, string partitionKeyName)
		: base(partitionColType)
	{
		if (partitionKeySize > 900)
		{
			throw new InvalidOperationException("Partition key size cannot be larger than " + 900 + " bytes.");
		}
		if (string.IsNullOrEmpty(partitionKeyName))
		{
			throw new InvalidOperationException("Partition key name is null or empty.");
		}
		PartitionKeySize = partitionKeySize;
		TablesToScaleOut = tablesToScaleOut;
		PartitionQueryTarget = partitionQueryTarget;
		PartitionKeyName = partitionKeyName;
		AddScaleOutDatabaseTables();
	}

	internal override void ValidateSchema(bool strictTVFCheck, bool strictIndexNameCheck = true, bool strictBlobCheck = false)
	{
		List<string> list = new List<string>();
		foreach (string item in TablesToScaleOut)
		{
			if (list.Contains(item))
			{
				throw new InvalidOperationException("The data table " + item + " appears in the scale out tables more than once.");
			}
			list.Add(item);
			Table value = null;
			if (!base.Tables.TryGetValue(item, out value))
			{
				throw new InvalidOperationException("The specified data table " + item + " is not defined.");
			}
			if (value.PartitionColumn.Name != PartitionKeyName)
			{
				throw new InvalidOperationException("The partition key of table " + item + " does not match with the composite partition key of the schema.");
			}
		}
		base.ValidateSchema(strictTVFCheck, strictIndexNameCheck, strictBlobCheck);
	}

	public void AddScaleOutDatabaseStoredProceduresAndTvps()
	{
		AddGetPartitionsCountAndWeightStoredProcedure();
		AddClearDeletedRangeStoredProcedure();
		AddCreateMovePlanStoredProcedure();
		AddInsertSubChunkStoredProceduresAndTvps();
		AddReadDataRangeStoredProcedure();
		AddClearPartitionsStoredProcedure();
		ScaleOutContentGenerated = true;
	}

	internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		if (!ScaleOutContentGenerated)
		{
			throw new InvalidOperationException("Scale-out content must be created before any generation can happen.");
		}
		base.GenerateTables(tw, dropExisting, createIfNotExists);
	}

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		return false;
	}

	private void AddScaleOutDatabaseTables()
	{
		Table tbl = AddTable("DataRange", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column("ScaleOutDatabaseId", SqlDbType.UniqueIdentifier, nullable: false), new Column("RangeStart", SqlDbType.VarBinary, PartitionKeySize, nullable: true), new Column("RangeEnd", SqlDbType.VarBinary, PartitionKeySize, nullable: true), new Column("LowerSubRangePoint", SqlDbType.VarBinary, PartitionKeySize, nullable: true), new Column("LowerSubRangeMode", SqlDbType.TinyInt, nullable: true), new Column("UpperSubRangePoint", SqlDbType.VarBinary, PartitionKeySize, nullable: true), new Column("UpperSubRangeMode", SqlDbType.TinyInt, nullable: true));
		Index idx = AddIndex("DataRange_RangeStart", tbl, IndexType.ClusteredUnique, "RangeStart");
		AddTVF("TVF_DataRange_RangeStart", idx, new ParameterRestriction("RangeStart"));
		Table tbl2 = AddTable("ScaleOutLog", PartitionOptions.None, LargeValueTypesOffRowOption.Off, null, new Column("MinorActionType", SqlDbType.TinyInt, nullable: false), new Column("MajorActionType", SqlDbType.TinyInt, nullable: false), new Column("CorrelationId", SqlDbType.UniqueIdentifier, nullable: false), new Column("SubRangePoint", SqlDbType.VarBinary, PartitionKeySize, nullable: true), new Column("RangeLimitPoint", SqlDbType.VarBinary, PartitionKeySize, nullable: true), new Column("TimeStarted", SqlDbType.DateTime, nullable: false), new Column("Details", SqlDbType.NVarChar, -1, nullable: true), new Column("TimeCompleted", SqlDbType.DateTime, nullable: false));
		Index idx2 = AddIndex("ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType", tbl2, IndexType.ClusteredUnique, "MajorActionType", "CorrelationId", "RangeLimitPoint", "MinorActionType");
		AddTVF("TVF_ScaleOutLog_MajorActionType", idx2, new ParameterRestriction("MajorActionType"));
		AddTVF("TVF_ScaleOutLog_MajorActionType_CorrelationId", idx2, new ParameterRestriction("MajorActionType"), new ParameterRestriction("CorrelationId"));
		AddTVF("TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint", idx2, new ParameterRestriction("MajorActionType"), new ParameterRestriction("CorrelationId"), new ParameterRestriction("RangeLimitPoint"));
		AddTVF("TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType", idx2, new ParameterRestriction("MajorActionType"), new ParameterRestriction("CorrelationId"), new ParameterRestriction("RangeLimitPoint"), new ParameterRestriction("MinorActionType"));
	}

	private void AddClearPartitionsStoredProcedure()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    DECLARE @ChunkEnd varbinary({2});\r\n    DECLARE @ChunkCount int;\r\n\r\n    DECLARE @Partitions TABLE(PartitionKey varbinary({2}));\r\n\r\n    INSERT INTO @Partitions\r\n    SELECT TOP(@Limit) {0}\r\n    FROM {1}\r\n    WHERE {0} >= @RangeStart AND ({0} < @RangeEnd OR @RangeEnd IS NULL) \r\n    ORDER BY {0} ASC\r\n\r\n    SELECT @ChunkCount = COUNT(1)\r\n    FROM @Partitions\r\n\r\n    IF (@ChunkCount = 0)\r\n    BEGIN\r\n    GOTO DONE\r\n    END\r\n\r\n    SELECT TOP 1 @ChunkEnd = PartitionKey\r\n    FROM @Partitions\r\n    ORDER BY PartitionKey DESC", new object[3] { PartitionKeyName, PartitionQueryTarget, PartitionKeySize });
		stringBuilder.AppendLine();
		foreach (string item in TablesToScaleOut)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    DELETE\r\n    FROM {0}\r\n    WHERE {1} >= @RangeStart AND {1} <= @ChunkEnd\r\n    ", new object[2] { item, PartitionKeyName });
			stringBuilder.AppendLine();
		}
		string body = string.Format(CultureInfo.InvariantCulture, "\r\n    SET NOCOUNT ON\r\n    BEGIN TRANSACTION\r\n    EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1/*ForWrite*/;\r\n    {0}\r\n    DONE:\r\n    {1}\r\n    COMMIT TRANSACTION\r\n    ", new object[2]
		{
			stringBuilder.ToString(),
			"\r\n    SELECT @ChunkCount"
		});
		AddStoredProcedure("proc_ClearPartitions", body, new StoredProcedureParameter("@RangeStart", SqlDbType.VarBinary, PartitionKeySize, isOut: true), new StoredProcedureParameter("@RangeEnd", SqlDbType.VarBinary, PartitionKeySize, isOut: true), new StoredProcedureParameter("@Limit", SqlDbType.Int));
	}

	private void AddClearDeletedRangeStoredProcedure()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n    SET NOCOUNT ON\r\n    SET @ErrorCode = 0;\r\n    DECLARE @StartTime datetime;\r\n\r\n    SET @StartTime = getutcdate();\r\n\r\n    DECLARE @ShouldContinue bit;\r\n\r\n    IF (@Upper = 0)\r\n    BEGIN\r\n");
		GenerateClearStatements(stringBuilder, upper: false);
		GenerateCheckAndRemoveDeletedRange(stringBuilder, upper: false);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        EXEC proc_LogScaleOutOperation {0},\r\n                               @MajorActionType,\r\n                               @CorrelationId,\r\n                               @InitialDeletedSubRangePoint,\r\n                               {1},\r\n                               @StartTime,\r\n                               @LogDetails;\r\n", new object[2] { 5, "@InitialRangeStart" });
		stringBuilder.Append("\r\n    END\r\n    ELSE\r\n    BEGIN\r\n");
		GenerateClearStatements(stringBuilder, upper: true);
		GenerateCheckAndRemoveDeletedRange(stringBuilder, upper: true);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        EXEC proc_LogScaleOutOperation {0},\r\n                               @MajorActionType,\r\n                               @CorrelationId,\r\n                               @InitialDeletedSubRangePoint,\r\n                               {1},\r\n                               @StartTime,\r\n                               @LogDetails;\r\n", new object[2] { 5, "@InitialRangeEnd" });
		stringBuilder.Append("\r\n    END\r\n\r\nON_ERROR:\r\n");
		AddStoredProcedure("proc_ClearDeletedSubRange", stringBuilder.ToString(), new StoredProcedureParameter("@Upper", SqlDbType.Bit), new StoredProcedureParameter("@InitialDeletedSubRangePoint", SqlDbType.VarBinary, PartitionKeySize), new StoredProcedureParameter("@InitialRangeStart", SqlDbType.VarBinary, PartitionKeySize), new StoredProcedureParameter("@InitialRangeEnd", SqlDbType.VarBinary, PartitionKeySize), new StoredProcedureParameter("@MajorActionType", SqlDbType.TinyInt), new StoredProcedureParameter("@CorrelationId", SqlDbType.UniqueIdentifier), new StoredProcedureParameter("@LogDetails", SqlDbType.NVarChar, -1), new StoredProcedureParameter("@ErrorCode", SqlDbType.Int, isOut: true));
	}

	private void GenerateClearStatements(StringBuilder queryBuilder, bool upper)
	{
		foreach (string item in TablesToScaleOut)
		{
			GenerateCheckAndDeleteSubChunkLoop(queryBuilder, item, upper);
		}
	}

	private void GenerateCheckAndDeleteSubChunkLoop(StringBuilder queryBuilder, string tableName, bool upper)
	{
		queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n            SET @ShouldContinue = 1;\r\n\r\n            WHILE (@ShouldContinue = 1)\r\n            BEGIN\r\n                IF EXISTS (SELECT 1 FROM DataRange\r\n                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                                 {5}.[fn_CompareRangePoints]({1}, @InitialDeletedSubRangePoint) = 0 AND\r\n                                 {2} = {4})\r\n                BEGIN\r\n                    {3}\r\n                    IF (@@ROWCOUNT < 1000)\r\n                    BEGIN\r\n                        SET @ShouldContinue = 0;\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @ErrorCode = -3;\r\n                    GOTO ON_ERROR;\r\n                END\r\n            END\r\n", tableName, upper ? "UpperSubRangePoint" : "LowerSubRangePoint", upper ? "UpperSubRangeMode" : "LowerSubRangeMode", upper ? string.Format(CultureInfo.InvariantCulture, "\r\n                    DELETE TOP (1000) FROM {0} WHERE {1} >= @InitialDeletedSubRangePoint;\r\n", new object[2] { tableName, PartitionKeyName }) : string.Format(CultureInfo.InvariantCulture, "\r\n                    IF @InitialDeletedSubRangePoint IS NULL\r\n                    BEGIN\r\n                        DELETE TOP (1000) {0};\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        DELETE TOP (1000) FROM {0} WHERE {1} < @InitialDeletedSubRangePoint;\r\n                    END\r\n", new object[2] { tableName, PartitionKeyName }), 3, base.SchemaName);
	}

	private void GenerateCheckAndRemoveDeletedRange(StringBuilder queryBuilder, bool upper)
	{
		queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        UPDATE DataRange\r\n        SET {0} = NULL,\r\n            {1} = NULL,\r\n            {2} = @InitialDeletedSubRangePoint\r\n        FROM DataRange WITH (TABLOCKX)\r\n        WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n              ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n              {4}.[fn_CompareRangePoints]({0}, @InitialDeletedSubRangePoint) = 0 AND\r\n              {1} = {3};\r\n\r\n         IF (@@ROWCOUNT = 0)\r\n         BEGIN\r\n             SET @ErrorCode = -3;\r\n         END\r\n", upper ? "UpperSubRangePoint" : "LowerSubRangePoint", upper ? "UpperSubRangeMode" : "LowerSubRangeMode", upper ? "RangeEnd" : "RangeStart", 3, base.SchemaName);
	}

	private void AddCreateMovePlanStoredProcedure()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n    SET NOCOUNT ON\r\n");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    SET NOCOUNT ON\r\n    DECLARE @MovePlan TABLE(CompositePartitionKey varbinary(max));\r\n    DECLARE @TempCompositePartitionKey varbinary(max);\r\n    DECLARE @TempWeight int;\r\n    DECLARE @CompositePartitionKey varbinary(max);\r\n    DECLARE @Weight int;\r\n    DECLARE @TotalAccumulativeWeight bigint;\r\n    DECLARE @NextTotalAccumulativeWeight bigint;\r\n    DECLARE @WeightChunkCutPoint bigint;\r\n    DECLARE @PartitionToAdd varbinary(max);\r\n    DECLARE @LastPartitionAdded varbinary(max);\r\n    DECLARE @PreviousPartition varbinary(max);\r\n    DECLARE @ShouldAddRangeEnd bit;\r\n    DECLARE @IsCompleted bit;\r\n    DECLARE @CurrentExceedsWeightToMove bit;\r\n    DECLARE @CurrentIncludedInWeightToMove bit;\r\n    DECLARE @CurrentExceedsChunk bit;\r\n    DECLARE @CurrentIncludedInChunk bit;\r\n    DECLARE @ShouldReevaluateCurrent bit;\r\n    DECLARE @CurrentWeightIncludedInChunk int;\r\n    IF(@Upper = 0)\r\n    BEGIN\r\n        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR\r\n        SELECT {0}, Weight FROM {1}\r\n        ORDER BY {0} ASC\r\n        OPEN partitionCursor\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR\r\n        SELECT {0}, Weight FROM {1}\r\n        ORDER BY {0} DESC\r\n        OPEN partitionCursor\r\n    END\r\n    SET @IsCompleted = 0;\r\n    SET @TotalAccumulativeWeight = 0;\r\n    SET @ShouldAddRangeEnd = 0;\r\n    SET @CurrentWeightIncludedInChunk = 0;\r\n    SET @WeightChunkCutPoint = @ChunkSize;\r\n    WHILE (@IsCompleted = 0)\r\n    BEGIN\r\n        IF(@TempCompositePartitionKey IS NULL)\r\n        BEGIN\r\n            FETCH NEXT FROM partitionCursor INTO @CompositePartitionKey, @Weight\r\n        END\r\n        ELSE\r\n        BEGIN\r\n            SET @CompositePartitionKey = @TempCompositePartitionKey;\r\n            SET @Weight = @TempWeight;\r\n        END\r\n        SET @TempCompositePartitionKey = NULL;\r\n        SET @TempWeight = NULL;\r\n        SET @PartitionToAdd = NULL;\r\n        SET @CurrentWeightIncludedInChunk = 0;\r\n        SET @ShouldReevaluateCurrent = 0;\r\n        SET @NextTotalAccumulativeWeight = @TotalAccumulativeWeight + @Weight;\r\n        SET @CurrentExceedsWeightToMove =\r\n            CASE WHEN @NextTotalAccumulativeWeight >= @WeightToMove THEN 1 ELSE 0 END;\r\n        SET @CurrentIncludedInWeightToMove =\r\n            CASE WHEN (@WeightToMove - @TotalAccumulativeWeight) > (@Weight / 2) THEN 1 ELSE 0 END;\r\n        SET @CurrentExceedsChunk =\r\n            CASE WHEN @NextTotalAccumulativeWeight >= @WeightChunkCutPoint THEN 1 ELSE 0 END;\r\n        SET @CurrentIncludedInChunk =\r\n            CASE WHEN @WeightChunkCutPoint >= @NextTotalAccumulativeWeight THEN 1\r\n                WHEN @Weight > @ChunkSize AND ((@WeightChunkCutPoint - @TotalAccumulativeWeight) = @ChunkSize) THEN 1\r\n                ELSE 0 END;\r\n        IF (@@FETCH_STATUS <> 0)\r\n        BEGIN\r\n            IF(@Upper = 0)\r\n            BEGIN\r\n                SET @ShouldAddRangeEnd = 1;\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                SET @PartitionToAdd = @CompositePartitionKey;\r\n            END\r\n            SET @IsCompleted = 1;\r\n        END\r\n        ELSE IF(@CurrentExceedsWeightToMove = 1 OR @CurrentExceedsChunk = 1)\r\n        BEGIN\r\n            IF(@CurrentIncludedInWeightToMove = 1 AND @CurrentIncludedInChunk = 1)\r\n            BEGIN\r\n                SET @CurrentWeightIncludedInChunk = @Weight;\r\n                IF(@Upper = 0)\r\n                BEGIN\r\n                    FETCH NEXT FROM partitionCursor INTO @TempCompositePartitionKey, @TempWeight\r\n                    IF (@@FETCH_STATUS <> 0)\r\n                    BEGIN\r\n                        SET @ShouldAddRangeEnd = 1;\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        SET @PartitionToAdd = @TempCompositePartitionKey;\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @PartitionToAdd = @CompositePartitionKey;\r\n                END\r\n            END\r\n            ELSE IF(@PreviousPartition IS NOT NULL)\r\n            BEGIN\r\n                IF(@CurrentExceedsWeightToMove = 1 AND @CurrentIncludedInWeightToMove = 1)\r\n                BEGIN\r\n                    SET @ShouldReevaluateCurrent = 1;\r\n                END\r\n                IF(@Upper = 0)\r\n                BEGIN\r\n                    SET @PartitionToAdd = @CompositePartitionKey;\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    SET @PartitionToAdd = @PreviousPartition;\r\n                END\r\n            END\r\n            IF(@CurrentExceedsWeightToMove = 1 AND @ShouldReevaluateCurrent = 0)\r\n            BEGIN\r\n                SET @IsCompleted = 1;\r\n            END\r\n            IF(@CurrentExceedsChunk = 1)\r\n            BEGIN\r\n                SET @WeightChunkCutPoint = @TotalAccumulativeWeight + @CurrentWeightIncludedInChunk + @ChunkSize;\r\n            END\r\n        END\r\n        IF(@PartitionToAdd IS NOT NULL AND\r\n               (@LastPartitionAdded <> @PartitionToAdd OR\r\n                @LastPartitionAdded IS NULL))\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey) VALUES(@PartitionToAdd);\r\n            SET @LastPartitionAdded = @PartitionToAdd;\r\n        END\r\n        IF(@ShouldReevaluateCurrent = 1)\r\n        BEGIN\r\n            SET @TempCompositePartitionKey = @CompositePartitionKey;\r\n            SET @TempWeight = @Weight;\r\n            CONTINUE;\r\n        END\r\n        SET @TotalAccumulativeWeight = @NextTotalAccumulativeWeight;\r\n        SET @PreviousPartition = @CompositePartitionKey;\r\n    END\r\n    IF(@Upper = 0)\r\n    BEGIN\r\n        IF(@TotalWeight <= @WeightToMove OR @ShouldAddRangeEnd = 1)\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey)\r\n            SELECT RangeEnd From DataRange\r\n            WHERE RangeEnd <> @LastPartitionAdded OR RangeEnd IS NULL OR @LastPartitionAdded IS NULL;\r\n        END\r\n        SELECT CompositePartitionKey FROM @MovePlan\r\n        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) ASC, CompositePartitionKey ASC;\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        IF(@TotalWeight <= @WeightToMove)\r\n        BEGIN\r\n            INSERT INTO @MovePlan(CompositePartitionKey)\r\n            SELECT RangeStart From DataRange\r\n            WHERE RangeStart <> @LastPartitionAdded;\r\n        END\r\n        SELECT CompositePartitionKey FROM @MovePlan\r\n        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) DESC, CompositePartitionKey DESC;\r\n    END\r\n", new object[2] { PartitionKeyName, PartitionQueryTarget });
		AddStoredProcedure("proc_CreateDataMovePlan", stringBuilder.ToString(), new StoredProcedureParameter("@Upper", SqlDbType.Bit), new StoredProcedureParameter("@ChunkSize", SqlDbType.Int), new StoredProcedureParameter("@WeightToMove", SqlDbType.BigInt), new StoredProcedureParameter("@TotalWeight", SqlDbType.BigInt));
	}

	private void AddInsertSubChunkStoredProceduresAndTvps()
	{
		foreach (string item in TablesToScaleOut)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n    SET NOCOUNT ON\r\n    SET @ErrorCode = 0;\r\n\r\n    IF (@Upper = 0)\r\n    BEGIN\r\n");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ChangingSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n", "LowerSubRangeMode", "LowerSubRangePoint", 2, base.SchemaName);
			stringBuilder.Append("\r\n    END\r\n    ELSE\r\n    BEGIN\r\n");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ChangingSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n", "UpperSubRangeMode", "UpperSubRangePoint", 2, base.SchemaName);
			stringBuilder.Append("\r\n    END\r\n");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    INSERT INTO {0}({1})\r\n    SELECT {1} FROM @Data;\r\n", new object[2]
			{
				item,
				GetColumnsSequence(base.Tables[item])
			});
			stringBuilder.Append("\r\nON_ERROR:\r\n");
			List<Column> list = new List<Column>(base.Tables[item].GetPhysicalColumns());
			TableValuedParameter tvp = AddTableValuedType(string.Format(CultureInfo.InvariantCulture, "tvpScaleOutInsert{0}", new object[1] { item }), list.ToArray());
			AddStoredProcedure(string.Format(CultureInfo.InvariantCulture, "proc_ScaleOutInsert{0}", new object[1] { item }), stringBuilder.ToString(), new StoredProcedureParameter("@Data", tvp), new StoredProcedureParameter("@Upper", SqlDbType.Bit), new StoredProcedureParameter("@ChangingSubRangePoint", SqlDbType.VarBinary, PartitionKeySize), new StoredProcedureParameter("@InitialRangeStart", SqlDbType.VarBinary, PartitionKeySize), new StoredProcedureParameter("@InitialRangeEnd", SqlDbType.VarBinary, PartitionKeySize), new StoredProcedureParameter("@ErrorCode", SqlDbType.Int, isOut: true));
		}
	}

	private void AddReadDataRangeStoredProcedure()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n    SET NOCOUNT ON\r\n");
		GenerateSelectInsertTvpAndStoredProcedureNamesStatements(stringBuilder);
		stringBuilder.Append("\r\n    SET @ErrorCode =0;\r\n\r\n    IF (@Upper = 0)\r\n    BEGIN\r\n");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ReadSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n", "LowerSubRangeMode", "LowerSubRangePoint", 1, base.SchemaName);
		GenerateReadDataRangeStatements(stringBuilder, upper: false);
		stringBuilder.Append("\r\n    END\r\n    ELSE\r\n    BEGIN\r\n");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n        IF NOT EXISTS (SELECT 1 FROM DataRange\r\n                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND\r\n                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND\r\n                             {0} = {2} AND\r\n                             {3}.[fn_CompareRangePoints]({1}, @ReadSubRangePoint) = 0)\r\n        BEGIN\r\n            SET @ErrorCode = -3;\r\n            GOTO On_Error;\r\n        END\r\n", "UpperSubRangeMode", "UpperSubRangePoint", 1, base.SchemaName);
		GenerateReadDataRangeStatements(stringBuilder, upper: true);
		stringBuilder.Append("\r\n    END\r\n\r\nON_ERROR:\r\n");
		AddStoredProcedure("proc_ReadDataSubRange", stringBuilder.ToString(), new StoredProcedureParameter("@Upper", SqlDbType.Bit), new StoredProcedureParameter("@ReadSubRangePoint", SqlDbType.VarBinary, -1), new StoredProcedureParameter("@InitialRangeStart", SqlDbType.VarBinary, -1), new StoredProcedureParameter("@InitialRangeEnd", SqlDbType.VarBinary, -1), new StoredProcedureParameter("@ErrorCode", SqlDbType.Int, isOut: true));
	}

	private void GenerateReadDataRangeStatements(StringBuilder queryBuilder, bool upper)
	{
		foreach (string item in TablesToScaleOut)
		{
			queryBuilder.AppendFormat(CultureInfo.InvariantCulture, upper ? "\r\n        SELECT {0} FROM {1} WHERE {2} >= @ReadSubRangePoint;\r\n" : "\r\n        IF @ReadSubRangePoint IS NULL\r\n        BEGIN\r\n            SELECT {0} FROM {1};\r\n        END\r\n        ELSE\r\n        BEGIN\r\n            SELECT {0} FROM {1} WHERE {2} < @ReadSubRangePoint;\r\n        END\r\n", new object[3]
			{
				GetColumnsSequence(base.Tables[item]),
				item,
				PartitionKeyName
			});
		}
	}

	private void GenerateSelectInsertTvpAndStoredProcedureNamesStatements(StringBuilder queryBuilder)
	{
		queryBuilder.Append("\r\n    DECLARE @TvpAndStoredProcedures TABLE (Tvp nvarchar(128), StoredProcedure nvarchar(128));\r\n");
		foreach (string item in TablesToScaleOut)
		{
			queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)\r\n    VALUES ('{0}', '{1}')\r\n", new object[2]
			{
				string.Format(CultureInfo.InvariantCulture, "tvpScaleOutInsert{0}", new object[1] { item }),
				string.Format(CultureInfo.InvariantCulture, "proc_ScaleOutInsert{0}", new object[1] { item })
			});
		}
		queryBuilder.Append("\r\n    SELECT Tvp, StoredProcedure FROM @TvpAndStoredProcedures;\r\n");
	}

	private void AddGetPartitionsCountAndWeightStoredProcedure()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n    SET NOCOUNT ON\r\n    SELECT COUNT(*) AS Count, CAST(ISNULL(SUM(Weight), 0) AS bigint) AS TotalWeight FROM\r\n    (SELECT DISTINCT({0}), Weight FROM {1}) AS DistinctPartitions", new object[2] { PartitionKeyName, PartitionQueryTarget });
		AddStoredProcedure("proc_GetPartitionsCountAndWeight", stringBuilder.ToString());
	}

	private static string GetColumnsSequence(Table table)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (Column physicalColumn in table.GetPhysicalColumns())
		{
			if (flag)
			{
				stringBuilder.Append(physicalColumn.Name);
				flag = false;
			}
			else
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", {0}", new object[1] { physicalColumn.Name });
			}
		}
		return stringBuilder.ToString();
	}
}
