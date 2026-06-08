namespace Microsoft.Office.Server.Search.Analytics.ContentPushStore;

internal static class ContentPushSqlScripts
{
	internal const string VersionPrefix = "_v";

	internal const string SprocPrefix = "proc_MSS_";

	internal const string QueueClusteredIndex = "FifoIdx";

	private const string TableVersionProcessingQueue = "1";

	private const string TableVersionIdMappingMap = "1";

	private const string TableVersionIdMappingAllocations = "1";

	private const string TableVersionStatus = "1";

	private const string TableNameProcessingQueuePrefix = "MSSCPProcessingQueue";

	private const string TableNameIdMappingMapPrefix = "MSSCPIdMappingMap";

	private const string TableNameIdMappingAllocationsPrefix = "MSSCPIdMappingAllocations";

	private const string TableNameStatusPrefix = "MSSCPStatus";

	internal const string TableNameProcessingQueue = "MSSCPProcessingQueue_v1";

	internal const string TableNameIdMappingMap = "MSSCPIdMappingMap_v1";

	internal const string TableNameIdMappingAllocations = "MSSCPIdMappingAllocations_v1";

	internal const string TableNameStatus = "MSSCPStatus_v1";

	private const string SprocVersionMapId = "1";

	private const string SprocVersionMapIdBatch = "2";

	private const string SprocVersionReverseMapping = "1";

	private const string SprocVersionIdMappingRemoveMapping = "1";

	private const string SprocVersionEnqueue = "2";

	private const string SprocVersionEnqueueBatch = "2";

	private const string SprocVersionDequeue = "2";

	private const string SprocVersionAbandon = "2";

	private const string SprocVersionComplete = "2";

	private const string SprocVersionQueueRessurrection = "2";

	private const string SprocVersionCreateStatus = "2";

	private const string SprocVersionCreateStatusBatch = "2";

	private const string SprocVersionUpdateStatus = "2";

	private const string SprocVersionUpdateStatusAndMappingAzure = "1";

	private const string SprocVersionUpdateStatusError = "2";

	private const string SprocVersionRemoveStatus = "2";

	private const string SprocVersionGetStatus = "2";

	private const string SprocVersionGetStatusBatch = "2";

	private const string SprocNameMapIdPrefix = "CPGetOrMap";

	private const string SprocNameMapIdBatchPrefix = "CPGetOrMapBatch";

	private const string SprocNameReverseMappingPrefix = "CPGetReverseId";

	private const string SprocNameIdMappingRemovePrefix = "CPRemoveMapping";

	private const string SprocNameEnqueuePrefix = "CPEnqueue";

	private const string SprocNameEnqueueBatchPrefix = "CPEnqueueBatch";

	private const string SprocNameDequeuePrefix = "CPDequeue";

	private const string SprocNameCompletePrefix = "CPComplete";

	private const string SprocNameAbandonPrefix = "CPAbandon";

	private const string SprocNameQueueRessurrectionPrefix = "CPQueueRessurrection";

	private const string SprocNameCreateStatusPrefix = "CPCreateStatus";

	private const string SprocNameCreateStatusBatchPrefix = "CPCreateStatusBatch";

	private const string SprocNameUpdateStatusPrefix = "CPUpdateStatus";

	private const string SprocNameUpdateStatusAndMappingAzurePrefix = "CPUpdateStatusAndMappingAzure";

	private const string SprocNameUpdateStatusErrorPrefix = "CPUpdateStatusError";

	private const string SprocNameRemoveStatusPrefix = "CPRemoveStatus";

	private const string SprocNameGetStatusPrefix = "CPGetStatus";

	private const string SprocNameGetStatusBatchPrefix = "CPGetStatusBatch";

	internal const string SprocNameMapId = "proc_MSS_CPGetOrMap_v1";

	internal const string SprocNameMapIdBatch = "proc_MSS_CPGetOrMapBatch_v2";

	internal const string SprocNameReverseMapping = "proc_MSS_CPGetReverseId_v1";

	internal const string SprocNameIdMappingRemoveMapping = "proc_MSS_CPRemoveMapping_v1";

	internal const string SprocNameEnqueue = "proc_MSS_CPEnqueue_v2";

	internal const string SprocNameEnqueueBatch = "proc_MSS_CPEnqueueBatch_v2";

	internal const string SprocNameDequeue = "proc_MSS_CPDequeue_v2";

	internal const string SprocNameComplete = "proc_MSS_CPComplete_v2";

	internal const string SprocNameAbandon = "proc_MSS_CPAbandon_v2";

	internal const string SprocNameQueueRessurrection = "proc_MSS_CPQueueRessurrection_v2";

	internal const string SprocNameCreateStatus = "proc_MSS_CPCreateStatus_v2";

	internal const string SprocNameCreateStatusBatch = "proc_MSS_CPCreateStatusBatch_v2";

	internal const string SprocNameUpdateStatus = "proc_MSS_CPUpdateStatus_v2";

	internal const string SprocNameUpdateStatusAndMappingAzure = "proc_MSS_CPUpdateStatusAndMappingAzure_v1";

	internal const string SprocNameUpdateStatusError = "proc_MSS_CPUpdateStatusError_v2";

	internal const string SprocNameRemoveStatus = "proc_MSS_CPRemoveStatus_v2";

	internal const string SprocNameGetStatus = "proc_MSS_CPGetStatus_v2";

	internal const string SprocNameGetStatusBatch = "proc_MSS_CPGetStatusBatch_v2";

	private const string TypeVersionQueueItem = "1";

	private const string TypeVersionMappingItem = "1";

	private const string TypeVersionStatusItem = "1";

	private const string TypeNameQueueItemPrefix = "MSSCP_QueueItem_Type";

	private const string TypeNameMappingItemPrefix = "MSSCP_MappingItem_Type";

	private const string TypeNameStatusItemPrefix = "MSSCP_StatusItem_Type";

	internal const string TypeNameQueueItem = "MSSCP_QueueItem_Type_v1";

	internal const string TypeNameMappingItem = "MSSCP_MappingItem_Type_v1";

	internal const string TypeNameStatusItem = "MSSCP_StatusItem_Type_v1";

	internal const string CreateQueueItemType = "\r\n            IF NOT EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'MSSCP_QueueItem_Type_v1' AND ss.name = N'dbo')\r\n            BEGIN\r\n                CREATE TYPE [dbo].[MSSCP_QueueItem_Type_v1] AS TABLE \r\n                    (\r\n                    [InternalId] [bigint] NOT NULL,\r\n\t                [Payload] [varbinary](max) NOT NULL\t                \r\n\t\t\t\t\t)\r\n            END";

	internal const string CreateMappingItemType = "\r\n            IF NOT EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'MSSCP_MappingItem_Type_v1' AND ss.name = N'dbo')\r\n            BEGIN\r\n                CREATE TYPE [dbo].[MSSCP_MappingItem_Type_v1] AS TABLE \r\n                    (\r\n                    [TenantId] [uniqueidentifier] NOT NULL,\r\n\t                [ExternalId] [nvarchar](440) NOT NULL\t                \r\n\t\t\t\t\t)\r\n            END";

	internal const string CreateStatusItemType = "\r\n            IF NOT EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'MSSCP_StatusItem_Type_v1' AND ss.name = N'dbo')\r\n            BEGIN\r\n                CREATE TYPE [dbo].[MSSCP_StatusItem_Type_v1] AS TABLE \r\n                    (\r\n                    [InternalId] [bigint] NOT NULL\r\n\t\t\t\t\t)\r\n            END";

	internal const string CreateIdMappingMapTable = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCPIdMappingMap_v1') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                  -- Create the IdMapping mapping table --\r\n                  CREATE TABLE [dbo].[MSSCPIdMappingMap_v1](\r\n                      [TenantId] [uniqueidentifier] NOT NULL,\r\n                      [ExternalId] [nvarchar] (440) NOT NULL,\r\n                      [InternalId] [bigint] NOT NULL PRIMARY KEY\t                \r\n                  ) ON [PRIMARY]\r\n                \r\n                  CREATE unique INDEX MSSCPIdMappingMap_v1_Tenant_External ON [MSSCPIdMappingMap_v1] (ExternalId, TenantId)\r\n                END                ";

	internal const string CreateIdMappingAllocationsTable = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCPIdMappingAllocations_v1') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the IdMapping allocations table --\r\n                CREATE TABLE [dbo].[MSSCPIdMappingAllocations_v1](\r\n                    [Start] [bigint] NOT NULL,\r\n                    [Owner] [uniqueidentifier] NOT NULL,\r\n                    [Length] [bigint] NOT NULL,\r\n                    [HighWater] [bigint] NOT NULL,\r\n                    CONSTRAINT MSSCPIdMappingAllocations_v1_PK_OwnerRange PRIMARY KEY (Start,Owner)\t                \r\n                ) ON [PRIMARY]\r\n                \r\n                INSERT INTO [dbo].[MSSCPIdMappingAllocations_v1] VALUES (4294967296,CAST(CAST(0 AS BINARY) AS UNIQUEIDENTIFIER), 9223372036854775807,0)      \r\n                END                ";

	internal const string CreateStatusTable = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCPStatus_v1') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the Status table --\r\n                CREATE TABLE [dbo].[MSSCPStatus_v1](\r\n                    [InternalId] [bigint] NOT NULL PRIMARY KEY,\r\n                    [Status] [smallint],\r\n                    [ErrorCode] [tinyint],\r\n                    [ErrorMessage] [nvarchar] (1024),\r\n                    [LastModified] [datetime] NOT NULL DEFAULT(GETUTCDATE()),\r\n                    [Created] [datetime] NOT NULL DEFAULT(GETUTCDATE())\r\n                ) ON [PRIMARY]\r\n                END                ";

	internal const string CreateQueueTable = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCPProcessingQueue_v1') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the Status table --\r\n                CREATE TABLE [dbo].[MSSCPProcessingQueue_v1](\r\n                    [FifoId] [bigint] NOT NULL IDENTITY(1,1),\r\n                    [InternalId] [bigint] NOT NULL UNIQUE,\r\n                    [Payload] [varbinary] (MAX) NOT NULL,\r\n                    [QueueState] [bit] NOT NULL DEFAULT(0),\r\n                    [TimeStamp] [datetime] NOT NULL DEFAULT(GETUTCDATE()),\r\n                    [TryCount] [tinyint] NOT NULL DEFAULT(0)\r\n                ) ON [PRIMARY]\r\n\r\n                CREATE CLUSTERED INDEX [FifoIdx] ON [dbo].[MSSCPProcessingQueue_v1]\r\n                (\r\n                    [FifoId]\r\n                ) ON [PRIMARY]\r\n\r\n                END                ";

	internal const string CreateSprocGetReverseMapping = "\r\n        IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetReverseId_v1') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPGetReverseId_v1]\r\n                    (\r\n                        @InternalId bigint\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n                        SELECT TenantId, ExternalId\r\n                        FROM [dbo].[MSSCPIdMappingMap_v1]\r\n                        WHERE InternalId = @InternalId\r\n                    END\r\n                 ')";

	internal const string CreateSprocIdMappingRemoveMapping = "\r\n        IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPRemoveMapping_v1') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPRemoveMapping_v1]\r\n                    (\r\n                        @InternalId bigint\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n                        DELETE [dbo].[MSSCPIdMappingMap_v1]\r\n                        OUTPUT deleted.InternalId\r\n                        WHERE InternalId = @InternalId \r\n                    END\r\n                 ')";

	internal const string CreateSprocMapIdBatch = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetOrMapBatch_v2') AND type = 'P')\r\n                    exec('\r\n                        CREATE PROCEDURE [dbo].[proc_MSS_CPGetOrMapBatch_v2] \r\n                        (\r\n\t                         @MappingItems [dbo].[MSSCP_MappingItem_Type_v1] READONLY\r\n                        )\r\n                        AS\r\n                        BEGIN\r\n                            DECLARE @tId uniqueidentifier\r\n                            DECLARE @eId nvarchar(440)\r\n                            DECLARE @resultTable table(InternalId BIGINT NOT NULL)\r\n\r\n                            DECLARE Input_Cursor CURSOR FOR\r\n                            SELECT TenantId, ExternalId \r\n                            FROM @MappingItems\r\n\r\n                            OPEN Input_Cursor;\r\n\r\n                            FETCH NEXT FROM Input_Cursor INTO @tId, @eId;\r\n                            WHILE @@FETCH_STATUS = 0\r\n                               BEGIN\r\n                                   INSERT INTO @resultTable\r\n                                   EXECUTE [dbo].[proc_MSS_CPGetOrMap_v1] @tId, @eId\r\n                                   FETCH NEXT FROM Input_Cursor INTO @tId, @eId;\r\n                               END\r\n\r\n                            CLOSE Input_Cursor;\r\n                            DEALLOCATE Input_Cursor;\r\n                        \r\n                            SELECT InternalId from @resultTable\r\n                         END\r\n                        ')";

	internal const string CreateSprocMapId = "\r\n    IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetOrMap_v1') AND type = 'P')\r\n                exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_CPGetOrMap_v1]\r\n                (\r\n                    @TenantId uniqueidentifier,\r\n                    @ExternalId nvarchar(440)                 \r\n                )\t\t\t\t\t\t\t\t\t\t\r\n                AS\r\n                BEGIN\r\n                    BEGIN TRAN\r\n    \r\n                    DECLARE @ResultVar table(NewValue BIGINT NOT NULL);\r\n                    DECLARE @NewValue BIGINT\r\n    \r\n                    SELECT \r\n                        @NewValue = InternalId \r\n                    FROM \r\n                        [MSSCPIdMappingMap_v1]\r\n                    WHERE\r\n                        TenantId = @TenantId AND ExternalId = @ExternalId\r\n    \r\n                    IF @@ROWCOUNT = 0 \r\n                    BEGIN\r\n                        UPDATE [dbo].[MSSCPIdMappingAllocations_v1]\r\n                        SET [HighWater]=[HighWater] + 1\r\n                        OUTPUT (inserted.Start+deleted.HighWater) INTO @ResultVar\r\n                        WHERE [Owner] = @TenantId\r\n                        AND [HighWater] < [Length]\r\n\r\n                        IF @@ROWCOUNT = 0\t\t \r\n                        BEGIN\r\n                            UPDATE [dbo].[MSSCPIdMappingAllocations_v1]\r\n                            SET [HighWater] = [HighWater] + 100000   \r\n                            OUTPUT (inserted.Start+deleted.HighWater),@TenantId, 100000,0 INTO [dbo].[MSSCPIdMappingAllocations_v1]\r\n                            WHERE [Owner] = CAST(CAST(0 AS BINARY) AS UNIQUEIDENTIFIER)\r\n            \r\n                            UPDATE [dbo].[MSSCPIdMappingAllocations_v1]\r\n                            SET [HighWater]=[HighWater] + 1\r\n                            OUTPUT (inserted.Start+deleted.HighWater) INTO @ResultVar\r\n                            WHERE [Owner] = @TenantId\r\n                            AND [HighWater] < [Length]\r\n                            \r\n                            SELECT @NewValue = NewValue FROM @ResultVar\r\n\r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            SELECT @NewValue = NewValue FROM @ResultVar\r\n                        END\r\n        \r\n                        INSERT INTO [dbo].[MSSCPIdMappingMap_v1] VALUES(@TenantId, @ExternalId, @NewValue)\r\n                    END\t\r\n                    COMMIT\r\n                    SELECT @NewValue\r\n                END\r\n            ')";

	internal const string CreateSprocEnqueue = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPEnqueue_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPEnqueue_v2] \r\n                    (\r\n\t                    @InternalId bigint,\r\n\t                    @PayLoad varbinary(max)\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n                \t    INSERT INTO MSSCPProcessingQueue_v1(InternalId, Payload) VALUES(@InternalId, @PayLoad)\r\n                    END\r\n                ')";

	internal const string CreateSprocBatchEnqueue = "\r\n             IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPEnqueueBatch_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPEnqueueBatch_v2] \r\n                    (\r\n\t                     @QueueItems [dbo].[MSSCP_QueueItem_Type_v1] READONLY\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n                    INSERT INTO [dbo].[MSSCPProcessingQueue_v1]\r\n                                        (\r\n\t\t\t\t\t\t\t                [InternalId]\r\n                                            ,[Payload]\r\n                                        )\r\n\t                                    SELECT\r\n\t\t\t                            qi.InternalId,\r\n\t\t\t                            qi.Payload\r\n\t\t\t                            FROM @QueueItems AS qi\r\n\t\t\t         END                    \r\n                    ')";

	internal const string CreateSprocDequeue = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPDequeue_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPDequeue_v2] \r\n                    AS\r\n                    BEGIN\r\n\t                    DECLARE @FifoID bigint\r\n\t                    DECLARE @InternalID bigint\r\n\t                    DECLARE @PayLoad varbinary(max)\r\n\t                    BEGIN TRAN\r\n\t\t                    SELECT TOP 1 @FifoID = FifoId, @InternalID = InternalId, @PayLoad = Payload\r\n\t\t                    FROM MSSCPProcessingQueue_v1\r\n\t\t                    WHERE QueueState = 0\r\n\t\t                    ORDER BY FifoId\r\n\t\t\r\n\t\t                    if @@ROWCOUNT = 1\r\n\t\t                    BEGIN\r\n\t\t\t                    UPDATE MSSCPProcessingQueue_v1 \r\n\t\t\t                    SET \r\n\t\t\t\t                    QueueState = 1,\r\n\t\t\t\t                    TryCount = TryCount + 1,\r\n\t\t\t\t                    TimeStamp = GETUTCDATE()\r\n\t\t\t                    WHERE \r\n\t\t\t\t                    FifoId = @FifoID\r\n\t\t                    END\r\n\t\t                    ELSE\r\n\t\t                    BEGIN\r\n\t\t\t                    SELECT @InternalID = null, @PayLoad = null\r\n\t\t                    END\r\n\t                    COMMIT\r\n\t                    SELECT @InternalID, @PayLoad\r\n                    END\r\n                ')";

	internal const string CreateSprocComplete = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPComplete_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPComplete_v2]\r\n                    (\r\n\t                    @InternalId bigint\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n\t                    DELETE MSSCPProcessingQueue_v1\r\n\t                    WHERE InternalId = @InternalId\r\n\r\n                    END\r\n                ')";

	internal const string CreateSprocAbandon = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPAbandon_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPAbandon_v2]\r\n                    (\r\n\t                    @InternalId bigint,\r\n\t                    @MaxTryCount int\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n\t                    BEGIN TRAN\r\n\t\t                    UPDATE MSSCPProcessingQueue_v1\r\n\t\t                    SET \r\n\t\t\t                    QueueState = 0,\r\n\t\t\t                    TryCount = TryCount + 1,\r\n\t\t\t                    TimeStamp = GETUTCDATE()\r\n\t\t                    WHERE\r\n\t\t\t                    InternalId = @InternalId AND\r\n\t\t\t                    TryCount <= @MaxTryCount \r\n\t\t\r\n\t\t                    IF @@ROWCOUNT = 0\r\n\t\t                    BEGIN\r\n\t\t\t                    DELETE MSSCPProcessingQueue_v1\r\n\t\t\t                    OUTPUT deleted.InternalId\r\n\t\t\t                    WHERE\r\n\t\t\t\t                    InternalId =  @InternalId AND\r\n\t\t\t\t                    TryCount > @MaxTryCount\r\n\t\t                    END\r\n\t                    COMMIT\r\n                    END\r\n\r\n                ')";

	internal const string CreateSprocGetStatus = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetStatus_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPGetStatus_v2]\r\n                    (\r\n\t                    @InternalId BIGINT\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    SELECT InternalId, Status, ErrorCode, ErrorMessage, LastModified, Created\r\n\t                    FROM MSSCPStatus_v1\r\n\t                    WHERE InternalId = @InternalId\r\n                    END\r\n                ')";

	internal const string CreateSprocGetStatusBatch = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPGetStatusBatch_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPGetStatusBatch_v2] \r\n                    (\r\n\t                     @InternalIds [dbo].[MSSCP_StatusItem_Type_v1] READONLY\r\n                    )\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    SELECT a.InternalId, b.Status, b.ErrorCode, b.ErrorMessage, b.LastModified, b.Created\r\n\t                    FROM @InternalIds as a\r\n                        LEFT OUTER JOIN MSSCPStatus_v1 as b\r\n                        ON a.InternalId = b.InternalId\r\n                    END\r\n                ')";

	internal const string CreateSprocRemoveStatus = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPRemoveStatus_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPRemoveStatus_v2]\r\n                    (\r\n\t                    @InternalId BIGINT\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    DELETE MSSCPStatus_v1\r\n\t                    WHERE InternalId = @InternalId\r\n                    END\r\n                ')";

	internal const string CreateSprocUpdateStatus = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPUpdateStatus_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPUpdateStatus_v2]\r\n                    (\r\n\t                    @InternalId BIGINT,\r\n\t                    @Status smallint\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    UPDATE MSSCPStatus_v1\r\n\t                    SET STATUS = @Status, ErrorCode = NULL, ErrorMessage = NULL, LastModified = GETUTCDATE()\r\n\t                    WHERE InternalId = @InternalId\r\n                    END\r\n                ')";

	internal const string CreateSprocUpdateStatusAndMappingAzure = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPUpdateStatusAndMappingAzure_v1') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPUpdateStatusAndMappingAzure_v1]\r\n                    (\r\n                        @InternalId BIGINT,\r\n                        @NewId BIGINT,\r\n                        @Status smallint\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n                        BEGIN TRAN\r\n                            UPDATE MSSCPStatus_v1\r\n                            SET STATUS = @Status, ErrorCode = NULL, ErrorMessage = NULL, LastModified = GETUTCDATE(), InternalId = @NewId\r\n                            WHERE InternalId = @InternalId\r\n\r\n                            UPDATE MSSCPIdMappingMap_v1\r\n                            SET InternalId = @NewId\r\n                            WHERE InternalId = @InternalId\r\n                        COMMIT\r\n                    END\r\n                ')";

	internal const string CreateSprocUpdateStatusError = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPUpdateStatusError_v2') AND type = 'P')\r\n                exec('                    \r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPUpdateStatusError_v2]\r\n                    (\r\n\t                    @InternalId BIGINT,\r\n\t                    @Status smallint,\r\n\t                    @ErrorCode smallint,\r\n\t                    @ErrorMessage nvarchar(1024)\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    UPDATE MSSCPStatus_v1\r\n\t                    SET STATUS = @Status, LastModified = GETUTCDATE(),\r\n\t                    ErrorCode = @ErrorCode, ErrorMessage = @ErrorMessage\r\n\t                    WHERE InternalId = @InternalId\r\n                    END\r\n                ')";

	internal const string CreateSprocCreateStatus = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPCreateStatus_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPCreateStatus_v2]\r\n                    (\r\n\t                    @InternalId BIGINT\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    BEGIN TRAN\r\n\t                    DECLARE @Indic BIGINT\r\n\t                    SELECT @Indic = InternalId from MSSCPStatus_v1 where InternalId = @InternalId\r\n\t                    IF @@ROWCOUNT = 0\r\n\t                    BEGIN\r\n\t\t                    INSERT INTO MSSCPStatus_v1 VALUES(@InternalId, 1, NULL, NULL, GETUTCDATE(), GETUTCDATE())\r\n\t                    END\r\n\t                    COMMIT\r\n                    END\r\n                ')";

	internal const string CreateSprocCreateStatusBatch = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPCreateStatusBatch_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPCreateStatusBatch_v2]\r\n                    (\r\n\t                     @InternalIds [dbo].[MSSCP_StatusItem_Type_v1] READONLY\r\n                    )\t\t\t\t\t\t\t\t\t\r\n                    AS\r\n                    BEGIN\r\n\t                    BEGIN TRAN\r\n \t                    BEGIN\r\n\t\t                    INSERT INTO MSSCPStatus_v1\r\n                            SELECT InternalId, 1, NULL, NULL, GETUTCDATE(), GETUTCDATE()\r\n                            FROM @InternalIds\r\n                            WHERE InternalId NOT IN (SELECT InternalId FROM MSSCPStatus_v1)\r\n\t                    END\r\n\t                    COMMIT\r\n                    END\r\n                ')";

	internal const string CreateSprocQueueRessurrection = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_CPQueueRessurrection_v2') AND type = 'P')\r\n                exec('\r\n                    CREATE PROCEDURE [dbo].[proc_MSS_CPQueueRessurrection_v2]\r\n                    (\r\n\t                    @MinMinutes int,\r\n\t                    @MaxTryCount int\r\n                    )\r\n                    AS\r\n                    BEGIN\r\n\t                    BEGIN TRANSACTION\r\n\t\t                    UPDATE MSSCPProcessingQueue_v1\r\n\t\t                    SET \r\n\t\t\t                    QueueState = 0,\r\n\t\t\t                    TimeStamp = GETUTCDATE()\r\n\t\t                    WHERE\r\n\t\t\t                    QueueState = 1 AND\r\n\t\t\t                    TryCount < @MaxTryCount AND\r\n\t\t\t                    DATEDIFF(MINUTE, TimeStamp, GETUTCDATE()) >= @MinMinutes\r\n\t\t\t\r\n\t\t                    DELETE MSSCPProcessingQueue_v1\r\n\t\t                    OUTPUT deleted.InternalId\r\n\t\t                    WHERE\r\n\t\t\t                    QueueState = 1 AND\r\n\t\t\t                    TryCount >= @MaxTryCount AND\r\n\t\t\t                    DATEDIFF(MINUTE, TimeStamp, GETUTCDATE()) >= @MinMinutes\r\n\t                    COMMIT\r\n                    END\r\n                ')";
}
