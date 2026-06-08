using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Analytics.ContentPushStore;

internal class ContentPushStore
{
	internal const int MaxRetryCount = 10;

	private const string PushStoreUlsPrefix = "[PushStore]";

	private volatile bool muteNonCreationSprocs;

	private readonly Func<ushort, SearchLinksDatabase> GetDBInstance;

	private readonly QueueStoreLayer queueStoreLayer;

	private readonly StatusStoreLayer statusStoreLayer;

	private readonly MappingStoreLayer mappingStoreLayer;

	private LinksStoreCollection LinksStores { get; set; }

	public QueueStoreLayer QueueStorage => queueStoreLayer;

	public StatusStoreLayer StatusStorage => statusStoreLayer;

	internal MappingStoreLayer MappingStorage => mappingStoreLayer;

	public ContentPushStore(LinksStoreCollection linksStores, Func<ushort, SearchLinksDatabase> getDbInstance)
	{
		LinksStores = linksStores;
		GetDBInstance = getDbInstance;
		queueStoreLayer = new QueueStoreLayer(this);
		statusStoreLayer = new StatusStoreLayer(this);
		mappingStoreLayer = new MappingStoreLayer(this);
	}

	private IList<object[]> ExecuteSproc(SearchLinksDatabase db, string sprocName, params ShadowSqlParameter[] parameters)
	{
		List<object[]> list = new List<object[]>();
		using SqlCommand sqlCommand = new SqlCommand("dbo." + sprocName);
		try
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (parameters != null)
			{
				foreach (ShadowSqlParameter shadowSqlParameter in parameters)
				{
					SqlParameter sqlParameter = sqlCommand.Parameters.Add(shadowSqlParameter.ParamName, shadowSqlParameter.ParamType);
					sqlParameter.Value = shadowSqlParameter.ParamValue;
					if (!string.IsNullOrEmpty(shadowSqlParameter.ParamTypeName))
					{
						sqlParameter.TypeName = shadowSqlParameter.ParamTypeName;
					}
				}
			}
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				list.Add(array);
			}
			return list;
		}
		finally
		{
			sqlCommand.Parameters.Clear();
		}
	}

	private static bool IsCreationSproc(string sprocName)
	{
		switch (sprocName)
		{
		case "proc_MSS_CPDequeue_v2":
		case "proc_MSS_CPQueueRessurrection_v2":
			return false;
		default:
			return true;
		}
	}

	private bool ShouldExecuteSproc(string sprocName)
	{
		if (!IsCreationSproc(sprocName) && muteNonCreationSprocs)
		{
			return false;
		}
		return true;
	}

	internal IList<object[]> SafeExecuteSproc(string sprocName, string tableInvolved, string typeInvolved, params ShadowSqlParameter[] parameters)
	{
		SearchLinksDatabase db = GetDBInstance(0);
		try
		{
			if (ShouldExecuteSproc(sprocName))
			{
				return ExecuteSproc(db, sprocName, parameters);
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4745153u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Exception thrown when using sproc ({1}): {2}", "[PushStore]", sprocName, ex);
			if (IsCreationSproc(sprocName))
			{
				if (!SqlSprocExists(sprocName))
				{
					ULS.SendTraceTag(4745154u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Sprocs not created yet. Initiating creation and re-trying.", "[PushStore]");
					TryCreateContentPushTablesAndSprocs();
					muteNonCreationSprocs = false;
					return ExecuteSproc(db, sprocName, parameters);
				}
				if (!SqlTableExists(tableInvolved))
				{
					ULS.SendTraceTag(4745155u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Table named [dbo].[{1}] needs to be created. Initiating creation and re-trying.", "[PushStore]", tableInvolved);
					TryCreateContentPushTablesAndSprocs();
					muteNonCreationSprocs = false;
					return ExecuteSproc(db, sprocName, parameters);
				}
				if (!SqlTypeExists(typeInvolved))
				{
					ULS.SendTraceTag(4825871u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Type named [dbo].[{1}] needs to be created. Initiating creation and re-trying.", "[PushStore]", typeInvolved);
					TryCreateContentPushTablesAndSprocs();
					muteNonCreationSprocs = false;
					return ExecuteSproc(db, sprocName, parameters);
				}
				throw;
			}
			muteNonCreationSprocs = true;
		}
		return new List<object[]>(1);
	}

	private void TryCreateContentPushTablesAndSprocs()
	{
		foreach (LinksStore item in (IEnumerable<LinksStore>)LinksStores)
		{
			TryCreateContentPushTablesAndSprocsForLinksStore(item);
		}
	}

	internal static void TryCreateContentPushTablesAndSprocsForLinksStore(LinksStore linksStore)
	{
		TryCreateContentPushStoreSqlObj(linksStore, "MSSCP_QueueItem_Type_v1", "\r\n            IF NOT EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'MSSCP_QueueItem_Type_v1' AND ss.name = N'dbo')\r\n            BEGIN\r\n                CREATE TYPE [dbo].[MSSCP_QueueItem_Type_v1] AS TABLE \r\n                    (\r\n                    [InternalId] [bigint] NOT NULL,\r\n\t                [Payload] [varbinary](max) NOT NULL\t                \r\n\t\t\t\t\t)\r\n            END");
		TryCreateContentPushStoreSqlObj(linksStore, "MSSCP_MappingItem_Type_v1", "\r\n            IF NOT EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'MSSCP_MappingItem_Type_v1' AND ss.name = N'dbo')\r\n            BEGIN\r\n                CREATE TYPE [dbo].[MSSCP_MappingItem_Type_v1] AS TABLE \r\n                    (\r\n                    [TenantId] [uniqueidentifier] NOT NULL,\r\n\t                [ExternalId] [nvarchar](440) NOT NULL\t                \r\n\t\t\t\t\t)\r\n            END");
		TryCreateContentPushStoreSqlObj(linksStore, "MSSCP_StatusItem_Type_v1", "\r\n            IF NOT EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'MSSCP_StatusItem_Type_v1' AND ss.name = N'dbo')\r\n            BEGIN\r\n                CREATE TYPE [dbo].[MSSCP_StatusItem_Type_v1] AS TABLE \r\n                    (\r\n                    [InternalId] [bigint] NOT NULL\r\n\t\t\t\t\t)\r\n            END");
		TryCreateContentPushStoreSqlObj(linksStore, "MSSCPIdMappingMap_v1", "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCPIdMappingMap_v1') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                  -- Create the IdMapping mapping table --\r\n                  CREATE TABLE [dbo].[MSSCPIdMappingMap_v1](\r\n                      [TenantId] [uniqueidentifier] NOT NULL,\r\n                      [ExternalId] [nvarchar] (440) NOT NULL,\r\n                      [InternalId] [bigint] NOT NULL PRIMARY KEY\t                \r\n                  ) ON [PRIMARY]\r\n                \r\n                  CREATE unique INDEX MSSCPIdMappingMap_v1_Tenant_External ON [MSSCPIdMappingMap_v1] (ExternalId, TenantId)\r\n                END                ");
		TryCreateContentPushStoreSqlObj(linksStore, "MSSCPIdMappingAllocations_v1", "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCPIdMappingAllocations_v1') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the IdMapping allocations table --\r\n                CREATE TABLE [dbo].[MSSCPIdMappingAllocations_v1](\r\n                    [Start] [bigint] NOT NULL,\r\n                    [Owner] [uniqueidentifier] NOT NULL,\r\n                    [Length] [bigint] NOT NULL,\r\n                    [HighWater] [bigint] NOT NULL,\r\n                    CONSTRAINT MSSCPIdMappingAllocations_v1_PK_OwnerRange PRIMARY KEY (Start,Owner)\t                \r\n                ) ON [PRIMARY]\r\n                \r\n                INSERT INTO [dbo].[MSSCPIdMappingAllocations_v1] VALUES (4294967296,CAST(CAST(0 AS BINARY) AS UNIQUEIDENTIFIER), 9223372036854775807,0)      \r\n                END                ");
		TryCreateContentPushStoreSqlObj(linksStore, "MSSCPProcessingQueue_v1", "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCPProcessingQueue_v1') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the Status table --\r\n                CREATE TABLE [dbo].[MSSCPProcessingQueue_v1](\r\n                    [FifoId] [bigint] NOT NULL IDENTITY(1,1),\r\n                    [InternalId] [bigint] NOT NULL UNIQUE,\r\n                    [Payload] [varbinary] (MAX) NOT NULL,\r\n                    [QueueState] [bit] NOT NULL DEFAULT(0),\r\n                    [TimeStamp] [datetime] NOT NULL DEFAULT(GETUTCDATE()),\r\n                    [TryCount] [tinyint] NOT NULL DEFAULT(0)\r\n                ) ON [PRIMARY]\r\n\r\n                CREATE CLUSTERED INDEX [FifoIdx] ON [dbo].[MSSCPProcessingQueue_v1]\r\n                (\r\n                    [FifoId]\r\n                ) ON [PRIMARY]\r\n\r\n                END                ");
		TryCreateContentPushStoreSqlObj(linksStore, "MSSCPStatus_v1", "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCPStatus_v1') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the Status table --\r\n                CREATE TABLE [dbo].[MSSCPStatus_v1](\r\n                    [InternalId] [bigint] NOT NULL PRIMARY KEY,\r\n                    [Status] [smallint],\r\n                    [ErrorCode] [tinyint],\r\n                    [ErrorMessage] [nvarchar] (1024),\r\n                    [LastModified] [datetime] NOT NULL DEFAULT(GETUTCDATE()),\r\n                    [Created] [datetime] NOT NULL DEFAULT(GETUTCDATE())\r\n                ) ON [PRIMARY]\r\n                END                ");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPGetOrMap_v1", "\r\n    IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetOrMap_v1') AND type = 'P')\r\n                exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_CPGetOrMap_v1]\r\n                (\r\n                    @TenantId uniqueidentifier,\r\n                    @ExternalId nvarchar(440)                 \r\n                )\t\t\t\t\t\t\t\t\t\t\r\n                AS\r\n                BEGIN\r\n                    BEGIN TRAN\r\n    \r\n                    DECLARE @ResultVar table(NewValue BIGINT NOT NULL);\r\n                    DECLARE @NewValue BIGINT\r\n    \r\n                    SELECT \r\n                        @NewValue = InternalId \r\n                    FROM \r\n                        [MSSCPIdMappingMap_v1]\r\n                    WHERE\r\n                        TenantId = @TenantId AND ExternalId = @ExternalId\r\n    \r\n                    IF @@ROWCOUNT = 0 \r\n                    BEGIN\r\n                        UPDATE [dbo].[MSSCPIdMappingAllocations_v1]\r\n                        SET [HighWater]=[HighWater] + 1\r\n                        OUTPUT (inserted.Start+deleted.HighWater) INTO @ResultVar\r\n                        WHERE [Owner] = @TenantId\r\n                        AND [HighWater] < [Length]\r\n\r\n                        IF @@ROWCOUNT = 0\t\t \r\n                        BEGIN\r\n                            UPDATE [dbo].[MSSCPIdMappingAllocations_v1]\r\n                            SET [HighWater] = [HighWater] + 100000   \r\n                            OUTPUT (inserted.Start+deleted.HighWater),@TenantId, 100000,0 INTO [dbo].[MSSCPIdMappingAllocations_v1]\r\n                            WHERE [Owner] = CAST(CAST(0 AS BINARY) AS UNIQUEIDENTIFIER)\r\n            \r\n                            UPDATE [dbo].[MSSCPIdMappingAllocations_v1]\r\n                            SET [HighWater]=[HighWater] + 1\r\n                            OUTPUT (inserted.Start+deleted.HighWater) INTO @ResultVar\r\n                            WHERE [Owner] = @TenantId\r\n                            AND [HighWater] < [Length]\r\n                            \r\n                            SELECT @NewValue = NewValue FROM @ResultVar\r\n\r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            SELECT @NewValue = NewValue FROM @ResultVar\r\n                        END\r\n        \r\n                        INSERT INTO [dbo].[MSSCPIdMappingMap_v1] VALUES(@TenantId, @ExternalId, @NewValue)\r\n                    END\t\r\n                    COMMIT\r\n                    SELECT @NewValue\r\n                END\r\n            ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPGetOrMapBatch_v2", "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetOrMapBatch_v2') AND type = 'P')\r\n                    exec('\r\n                        CREATE PROCEDURE [dbo].[proc_MSS_CPGetOrMapBatch_v2] \r\n                        (\r\n\t                         @MappingItems [dbo].[MSSCP_MappingItem_Type_v1] READONLY\r\n                        )\r\n                        AS\r\n                        BEGIN\r\n                            DECLARE @tId uniqueidentifier\r\n                            DECLARE @eId nvarchar(440)\r\n                            DECLARE @resultTable table(InternalId BIGINT NOT NULL)\r\n\r\n                            DECLARE Input_Cursor CURSOR FOR\r\n                            SELECT TenantId, ExternalId \r\n                            FROM @MappingItems\r\n\r\n                            OPEN Input_Cursor;\r\n\r\n                            FETCH NEXT FROM Input_Cursor INTO @tId, @eId;\r\n                            WHILE @@FETCH_STATUS = 0\r\n                               BEGIN\r\n                                   INSERT INTO @resultTable\r\n                                   EXECUTE [dbo].[proc_MSS_CPGetOrMap_v1] @tId, @eId\r\n                                   FETCH NEXT FROM Input_Cursor INTO @tId, @eId;\r\n                               END\r\n\r\n                            CLOSE Input_Cursor;\r\n                            DEALLOCATE Input_Cursor;\r\n                        \r\n                            SELECT InternalId from @resultTable\r\n                         END\r\n                        ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPGetReverseId_v1", "\r\n        IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetReverseId_v1') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPGetReverseId_v1]\r\n                    (\r\n                        @InternalId bigint\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n                        SELECT TenantId, ExternalId\r\n                        FROM [dbo].[MSSCPIdMappingMap_v1]\r\n                        WHERE InternalId = @InternalId\r\n                    END\r\n                 ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPRemoveMapping_v1", "\r\n        IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPRemoveMapping_v1') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPRemoveMapping_v1]\r\n                    (\r\n                        @InternalId bigint\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n                        DELETE [dbo].[MSSCPIdMappingMap_v1]\r\n                        OUTPUT deleted.InternalId\r\n                        WHERE InternalId = @InternalId \r\n                    END\r\n                 ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPEnqueue_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPEnqueue_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPEnqueue_v2] \r\n                    (\r\n\t                    @InternalId bigint,\r\n\t                    @PayLoad varbinary(max)\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n                \t    INSERT INTO MSSCPProcessingQueue_v1(InternalId, Payload) VALUES(@InternalId, @PayLoad)\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPEnqueueBatch_v2", "\r\n             IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPEnqueueBatch_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPEnqueueBatch_v2] \r\n                    (\r\n\t                     @QueueItems [dbo].[MSSCP_QueueItem_Type_v1] READONLY\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n                    INSERT INTO [dbo].[MSSCPProcessingQueue_v1]\r\n                                        (\r\n\t\t\t\t\t\t\t                [InternalId]\r\n                                            ,[Payload]\r\n                                        )\r\n\t                                    SELECT\r\n\t\t\t                            qi.InternalId,\r\n\t\t\t                            qi.Payload\r\n\t\t\t                            FROM @QueueItems AS qi\r\n\t\t\t         END                    \r\n                    ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPDequeue_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPDequeue_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPDequeue_v2] \r\n                    AS\r\n                    BEGIN\r\n\t                    DECLARE @FifoID bigint\r\n\t                    DECLARE @InternalID bigint\r\n\t                    DECLARE @PayLoad varbinary(max)\r\n\t                    BEGIN TRAN\r\n\t\t                    SELECT TOP 1 @FifoID = FifoId, @InternalID = InternalId, @PayLoad = Payload\r\n\t\t                    FROM MSSCPProcessingQueue_v1\r\n\t\t                    WHERE QueueState = 0\r\n\t\t                    ORDER BY FifoId\r\n\t\t\r\n\t\t                    if @@ROWCOUNT = 1\r\n\t\t                    BEGIN\r\n\t\t\t                    UPDATE MSSCPProcessingQueue_v1 \r\n\t\t\t                    SET \r\n\t\t\t\t                    QueueState = 1,\r\n\t\t\t\t                    TryCount = TryCount + 1,\r\n\t\t\t\t                    TimeStamp = GETUTCDATE()\r\n\t\t\t                    WHERE \r\n\t\t\t\t                    FifoId = @FifoID\r\n\t\t                    END\r\n\t\t                    ELSE\r\n\t\t                    BEGIN\r\n\t\t\t                    SELECT @InternalID = null, @PayLoad = null\r\n\t\t                    END\r\n\t                    COMMIT\r\n\t                    SELECT @InternalID, @PayLoad\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPComplete_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPComplete_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPComplete_v2]\r\n                    (\r\n\t                    @InternalId bigint\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n\t                    DELETE MSSCPProcessingQueue_v1\r\n\t                    WHERE InternalId = @InternalId\r\n\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPAbandon_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPAbandon_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPAbandon_v2]\r\n                    (\r\n\t                    @InternalId bigint,\r\n\t                    @MaxTryCount int\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n\t                    BEGIN TRAN\r\n\t\t                    UPDATE MSSCPProcessingQueue_v1\r\n\t\t                    SET \r\n\t\t\t                    QueueState = 0,\r\n\t\t\t                    TryCount = TryCount + 1,\r\n\t\t\t                    TimeStamp = GETUTCDATE()\r\n\t\t                    WHERE\r\n\t\t\t                    InternalId = @InternalId AND\r\n\t\t\t                    TryCount <= @MaxTryCount \r\n\t\t\r\n\t\t                    IF @@ROWCOUNT = 0\r\n\t\t                    BEGIN\r\n\t\t\t                    DELETE MSSCPProcessingQueue_v1\r\n\t\t\t                    OUTPUT deleted.InternalId\r\n\t\t\t                    WHERE\r\n\t\t\t\t                    InternalId =  @InternalId AND\r\n\t\t\t\t                    TryCount > @MaxTryCount\r\n\t\t                    END\r\n\t                    COMMIT\r\n                    END\r\n\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPQueueRessurrection_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPQueueRessurrection_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPQueueRessurrection_v2]\r\n                    (\r\n\t                    @MinMinutes int,\r\n\t                    @MaxTryCount int\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n\t                    BEGIN TRANSACTION\r\n\t\t                    UPDATE MSSCPProcessingQueue_v1\r\n\t\t                    SET \r\n\t\t\t                    QueueState = 0,\r\n\t\t\t                    TimeStamp = GETUTCDATE()\r\n\t\t                    WHERE\r\n\t\t\t                    QueueState = 1 AND\r\n\t\t\t                    TryCount < @MaxTryCount AND\r\n\t\t\t                    DATEDIFF(MINUTE, TimeStamp, GETUTCDATE()) >= @MinMinutes\r\n\t\t\t\r\n\t\t                    DELETE MSSCPProcessingQueue_v1\r\n\t\t                    OUTPUT deleted.InternalId\r\n\t\t                    WHERE\r\n\t\t\t                    QueueState = 1 AND\r\n\t\t\t                    TryCount >= @MaxTryCount AND\r\n\t\t\t                    DATEDIFF(MINUTE, TimeStamp, GETUTCDATE()) >= @MinMinutes\r\n\t                    COMMIT\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPGetStatus_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetStatus_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPGetStatus_v2]\r\n                    (\r\n\t                    @InternalId BIGINT\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    SELECT InternalId, Status, ErrorCode, ErrorMessage, LastModified, Created\r\n\t                    FROM MSSCPStatus_v1\r\n\t                    WHERE InternalId = @InternalId\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPGetStatusBatch_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetStatusBatch_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPGetStatusBatch_v2] \r\n                    (\r\n\t                     @InternalIds [dbo].[MSSCP_StatusItem_Type_v1] READONLY\r\n                    )\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    SELECT a.InternalId, b.Status, b.ErrorCode, b.ErrorMessage, b.LastModified, b.Created\r\n\t                    FROM @InternalIds as a\r\n                        LEFT OUTER JOIN MSSCPStatus_v1 as b\r\n                        ON a.InternalId = b.InternalId\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPRemoveStatus_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPRemoveStatus_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPRemoveStatus_v2]\r\n                    (\r\n\t                    @InternalId BIGINT\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    DELETE MSSCPStatus_v1\r\n\t                    WHERE InternalId = @InternalId\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPUpdateStatus_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPUpdateStatus_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPUpdateStatus_v2]\r\n                    (\r\n\t                    @InternalId BIGINT,\r\n\t                    @Status smallint\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    UPDATE MSSCPStatus_v1\r\n\t                    SET STATUS = @Status, ErrorCode = NULL, ErrorMessage = NULL, LastModified = GETUTCDATE()\r\n\t                    WHERE InternalId = @InternalId\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPUpdateStatusAndMappingAzure_v1", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPUpdateStatusAndMappingAzure_v1') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPUpdateStatusAndMappingAzure_v1]\r\n                    (\r\n                        @InternalId BIGINT,\r\n                        @NewId BIGINT,\r\n                        @Status smallint\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n                        BEGIN TRAN\r\n                            UPDATE MSSCPStatus_v1\r\n                            SET STATUS = @Status, ErrorCode = NULL, ErrorMessage = NULL, LastModified = GETUTCDATE(), InternalId = @NewId\r\n                            WHERE InternalId = @InternalId\r\n\r\n                            UPDATE MSSCPIdMappingMap_v1\r\n                            SET InternalId = @NewId\r\n                            WHERE InternalId = @InternalId\r\n                        COMMIT\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPUpdateStatusError_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPUpdateStatusError_v2') AND type = 'P')\r\n                exec('                    \r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPUpdateStatusError_v2]\r\n                    (\r\n\t                    @InternalId BIGINT,\r\n\t                    @Status smallint,\r\n\t                    @ErrorCode smallint,\r\n\t                    @ErrorMessage nvarchar(1024)\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    UPDATE MSSCPStatus_v1\r\n\t                    SET STATUS = @Status, LastModified = GETUTCDATE(),\r\n\t                    ErrorCode = @ErrorCode, ErrorMessage = @ErrorMessage\r\n\t                    WHERE InternalId = @InternalId\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPCreateStatus_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPCreateStatus_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPCreateStatus_v2]\r\n                    (\r\n\t                    @InternalId BIGINT\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    BEGIN TRAN\r\n\t                    DECLARE @Indic BIGINT\r\n\t                    SELECT @Indic = InternalId from MSSCPStatus_v1 where InternalId = @InternalId\r\n\t                    IF @@ROWCOUNT = 0\r\n\t                    BEGIN\r\n\t\t                    INSERT INTO MSSCPStatus_v1 VALUES(@InternalId, 1, NULL, NULL, GETUTCDATE(), GETUTCDATE())\r\n\t                    END\r\n\t                    COMMIT\r\n                    END\r\n                ')");
		TryCreateContentPushStoreSqlObj(linksStore, "proc_MSS_CPCreateStatusBatch_v2", "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPCreateStatusBatch_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPCreateStatusBatch_v2]\r\n                    (\r\n\t                     @InternalIds [dbo].[MSSCP_StatusItem_Type_v1] READONLY\r\n                    )\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    BEGIN TRAN\r\n \t                    BEGIN\r\n\t\t                    INSERT INTO MSSCPStatus_v1\r\n                            SELECT InternalId, 1, NULL, NULL, GETUTCDATE(), GETUTCDATE()\r\n                            FROM @InternalIds\r\n                            WHERE InternalId NOT IN (SELECT InternalId FROM MSSCPStatus_v1)\r\n\t                    END\r\n\t                    COMMIT\r\n                    END\r\n                ')");
	}

	internal void TryRemoveAllContentPushStore()
	{
		foreach (LinksStore item in (IEnumerable<LinksStore>)LinksStores)
		{
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPGetOrMap_v1");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPGetOrMapBatch_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPGetReverseId_v1");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPRemoveMapping_v1");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPEnqueue_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPEnqueueBatch_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPDequeue_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPComplete_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPAbandon_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPQueueRessurrection_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPGetStatus_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPGetStatusBatch_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPRemoveStatus_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPUpdateStatus_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPUpdateStatusAndMappingAzure_v1");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPUpdateStatusError_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPCreateStatus_v2");
			TryRemoveContentPushStoreSqlSproc(item, "proc_MSS_CPCreateStatusBatch_v2");
			TryRemoveContentPushStoreSqlTable(item, "MSSCPIdMappingMap_v1");
			TryRemoveContentPushStoreSqlTable(item, "MSSCPIdMappingAllocations_v1");
			TryRemoveContentPushStoreSqlTable(item, "MSSCPProcessingQueue_v1");
			TryRemoveContentPushStoreSqlTable(item, "MSSCPStatus_v1");
			TryRemoveContentPushStoreSqlType(item, "MSSCP_QueueItem_Type_v1");
			TryRemoveContentPushStoreSqlType(item, "MSSCP_MappingItem_Type_v1");
			TryRemoveContentPushStoreSqlType(item, "MSSCP_StatusItem_Type_v1");
		}
	}

	private static void TryCreateContentPushStoreSqlObj(LinksStore linksStore, string sqlObjectName, string sqlCommandText)
	{
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sqlCommandText;
				linksStore.Database.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(4745156u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} {1} successfully created.", new object[2] { "[PushStore]", sqlObjectName }));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4745157u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Creation of {1} not successful. Catching exception: {2}", new object[3] { "[PushStore]", sqlObjectName, ex }));
			throw;
		}
	}

	private void TryRemoveContentPushStoreSqlType(LinksStore linksStore, string sqlTypeName)
	{
		string sqlCommandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='{0}') \r\n                DROP TYPE dbo.{0}\r\n            ", new object[1] { sqlTypeName });
		TryRemoveContentPushStoreSqlObj(linksStore, sqlTypeName, sqlCommandText);
	}

	private void TryRemoveContentPushStoreSqlTable(LinksStore linksStore, string sqlTableName)
	{
		string sqlCommandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.{0}') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) \r\n                DROP TABLE dbo.{0}\r\n            ", new object[1] { sqlTableName });
		TryRemoveContentPushStoreSqlObj(linksStore, sqlTableName, sqlCommandText);
	}

	private void TryRemoveContentPushStoreSqlSproc(LinksStore linksStore, string sqlSprocName)
	{
		string sqlCommandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE name = '{0}' AND type = 'P') \r\n                DROP PROCEDURE dbo.{0}\r\n            ", new object[1] { sqlSprocName });
		TryRemoveContentPushStoreSqlObj(linksStore, sqlSprocName, sqlCommandText);
	}

	private void TryRemoveContentPushStoreSqlObj(LinksStore linksStore, string sqlObjectName, string sqlCommandText)
	{
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sqlCommandText;
				linksStore.Database.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(5817756u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} {1} successfully removed.", new object[2] { "[PushStore]", sqlObjectName }));
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(5817757u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Removal of {1} not successful. Catching exception: {2}", new object[3] { "[PushStore]", sqlObjectName, ex }));
			throw;
		}
	}

	public bool SqlSprocExists(string sqlSprocName)
	{
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.{0}') AND type = 'P') SELECT 0                 \r\n                ELSE SELECT -1                 \r\n                ", new object[1] { sqlSprocName });
		foreach (LinksStore item in (IEnumerable<LinksStore>)LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = commandText;
			using SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int @int = sqlDataReader.GetInt32(0);
			if (@int == -1)
			{
				return false;
			}
		}
		return true;
	}

	public bool SqlTypeExists(string sqlTypeName)
	{
		if (string.IsNullOrEmpty(sqlTypeName))
		{
			return true;
		}
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON  st.schema_id = ss.schema_id WHERE st.name = N'{0}' AND ss.name = N'dbo') SELECT 0                 \r\n                ELSE SELECT -1                 \r\n                ", new object[1] { sqlTypeName });
		foreach (LinksStore item in (IEnumerable<LinksStore>)LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = commandText;
			using SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int @int = sqlDataReader.GetInt32(0);
			if (@int == -1)
			{
				return false;
			}
		}
		return true;
	}

	public bool SqlTableExists(string sqlTableName)
	{
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'{0}') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) SELECT 0                 \r\n                ELSE SELECT -1                 \r\n                ", new object[1] { sqlTableName });
		foreach (LinksStore item in (IEnumerable<LinksStore>)LinksStores)
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = commandText;
			using SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			int @int = sqlDataReader.GetInt32(0);
			if (@int == -1)
			{
				return false;
			}
		}
		return true;
	}
}
