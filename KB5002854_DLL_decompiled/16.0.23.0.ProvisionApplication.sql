CREATE USER [AccessSystemOwner] WITHOUT LOGIN;
CREATE USER [AccessOwner] WITHOUT LOGIN;
GO

CREATE SCHEMA [Access] AUTHORIZATION AccessOwner;
GO
CREATE SCHEMA [AccessSystem] AUTHORIZATION AccessSystemOwner;
GO
CREATE SCHEMA [AccessRuntime] AUTHORIZATION AccessOwner;
GO

ALTER USER [AccessSystemOwner] WITH DEFAULT_SCHEMA = [AccessSystem];
ALTER USER [AccessOwner] WITH DEFAULT_SCHEMA = [Access];
GO

CREATE SCHEMA [AccessExternal] AUTHORIZATION AccessOwner;
GO

CREATE TYPE [AccessSystem].[ObjectIdentityTable]
AS
TABLE
(
	[ID] INT PRIMARY KEY NOT NULL,
	[Version] DATETIME2(6) NOT NULL
);

GO

CREATE TYPE [AccessSystem].[QueryColumnsTable]
AS
TABLE
(
	[QueryName] [nvarchar] (128) NULL,
	[QueryColumn] [nvarchar](128) NULL,
	[Definition] [nvarchar] (max) NULL,
	[SimpleDefinition] [nvarchar](max) NULL,
	[DependentOn] [nvarchar](128) NULL,
	[IsUpdatable] [bit] NULL,
	[Key] [nvarchar](4) NULL,
	[FKeyDetails] [nvarchar] (256) NULL,
	[BaseTable] [nvarchar](128) NULL,
	[BaseColumn] [nvarchar] (128) NULL,
	[BaseAlias] [nvarchar] (128) NULL,
	[ParentTable] [nvarchar] (128) NULL,
	[ParentColumn] [nvarchar] (128) NULL
);

GO

CREATE TYPE [AccessSystem].[ObjectNameList] AS TABLE 
( ObjectName nvarchar(128) NOT NULL, ObjectType Int NOT NULL )
GO

CREATE TYPE [AccessSystem].[DependencyTypeList] AS TABLE 
( DependencyType Int NOT NULL )
GO

CREATE TYPE [AccessExternal].[Document] FROM NVARCHAR(255) NULL
GO

CREATE TYPE [AccessExternal].[User] FROM NVARCHAR(255) NULL
GO

 CREATE TABLE [AccessSystem].[Objects]( 
	[ID] int IDENTITY, 
	[ObjectName] nvarchar(128) NOT NULL, 
	[ObjectTypeNumber] int NOT NULL, 
	[Description] nvarchar(350), 
	[Definition] nvarchar(max), 
	[OrderBy] nvarchar(max), 
	[LastModified] datetime2(6) NOT NULL, 
	[CreatedBy] nvarchar(255), 
	[ModifiedBy] nvarchar(255), 
	[ParentId] int, 
	[Attachment] varbinary(max),
	[Properties] nvarchar(max),
	[IsReadOnly] bit
) 

CREATE INDEX Objects_ObjectType_Index ON [AccessSystem].[Objects]([ObjectTypeNumber])
ALTER TABLE [AccessSystem].[Objects] ADD CONSTRAINT PK_Objects_ID PRIMARY KEY ([ID])
ALTER TABLE [AccessSystem].[Objects] ADD CONSTRAINT UQ_Objects_NameType UNIQUE ([ObjectName], [ObjectTypeNumber])
ALTER TABLE [AccessSystem].[Objects] ADD CONSTRAINT FK_Objects_ParentId FOREIGN KEY ([ParentId]) REFERENCES [AccessSystem].[Objects]([ID])
ALTER TABLE [AccessSystem].[Objects] ADD CONSTRAINT DF_Objects_ObjectTypeNumber DEFAULT -1 FOR [ObjectTypeNumber]

CREATE TABLE [AccessSystem].[ObjectDependencies](
	[ID] int IDENTITY NOT NULL,
	[ObjectID] int NOT NULL,
	[SupportingObjectName] nvarchar(128) NOT NULL,
	[DependencyType] int NOT NULL
)

CREATE UNIQUE CLUSTERED INDEX [ObjectDependencies_ObjectId_SupportingObjectName_Index] ON [AccessSystem].[ObjectDependencies]([ObjectId] ASC, [SupportingObjectName] ASC, [DependencyType] ASC);
ALTER TABLE [AccessSystem].[ObjectDependencies] ADD CONSTRAINT PK_ObjectsDependencies PRIMARY KEY NONCLUSTERED ([ID]);
ALTER TABLE [AccessSystem].[ObjectDependencies] ADD CONSTRAINT [FK_ObjectDependencies_Objects_ObjectID]
	FOREIGN KEY([ObjectID]) REFERENCES [AccessSystem].[Objects] ([ID])
	ON DELETE CASCADE
GO

CREATE TABLE [AccessSystem].[ObjectStorage](
	[ObjectID] int NOT NULL,
	[FilePath] nvarchar(450) NOT NULL,
	[ContentType] nvarchar(50) NOT NULL,
	[Contents] varbinary(MAX) NOT NULL,
	[LastModifiedInSQL] datetime2(6) NOT NULL
)

ALTER TABLE [AccessSystem].[ObjectStorage] ADD CONSTRAINT PK_ObjectStorage_ObjectId PRIMARY KEY ([ObjectID]);
ALTER TABLE [AccessSystem].[ObjectStorage] ADD CONSTRAINT FK_ObjectStorage_Objects_ObjectID
	FOREIGN KEY([ObjectID]) REFERENCES [AccessSystem].[Objects] ([ID])
	ON DELETE CASCADE
	ON UPDATE NO ACTION
GO

CREATE TABLE [AccessSystem].[ApplicationProperties](
	[ID] int IDENTITY,
	[PropertyName] nvarchar(128) NOT NULL,
	[PropertyValue] nvarchar(max) NOT NULL
)

ALTER TABLE [AccessSystem].[ApplicationProperties] ADD CONSTRAINT PK_ApplicationProperties_ID PRIMARY KEY ([ID])
ALTER TABLE [AccessSystem].[ApplicationProperties] ADD CONSTRAINT UQ_ApplicationProperties_PropertyName UNIQUE ([PropertyName])

CREATE TABLE [AccessSystem].[HostProperties](
	[ID] int IDENTITY,
	[PropertyName] nvarchar(128) NOT NULL,
	[PropertyValue] nvarchar(max) NOT NULL
)

ALTER TABLE [AccessSystem].[HostProperties] ADD CONSTRAINT PK_HostProperties_ID PRIMARY KEY ([ID])
ALTER TABLE [AccessSystem].[HostProperties] ADD CONSTRAINT UQ_HostProperties_PropertyName UNIQUE ([PropertyName])

CREATE TABLE [AccessSystem].[ColumnProperties]( 
	[ObjectId] int NOT NULL, 
	[ColumnName] nvarchar(128) NOT NULL, 
	[Properties] nvarchar(max),
	[ExtendedAttributes] nvarchar(max),
	[DefaultValue] nvarchar(max),
	[ComputedValue] nvarchar(max)
)

ALTER TABLE [AccessSystem].[ColumnProperties] ADD CONSTRAINT PK_ColumnProperties PRIMARY KEY ([ObjectId], [ColumnName])
ALTER TABLE [AccessSystem].[ColumnProperties] ADD CONSTRAINT FK_ColumnProperies FOREIGN KEY ([ObjectId]) REFERENCES [AccessSystem].[Objects]([ID]) ON DELETE CASCADE

CREATE TABLE [AccessSystem].[QueryColumns](
	[QueryName] [nvarchar] (128) NULL,
	[QueryColumn] [nvarchar](128) NULL,
	[Definition] [nvarchar] (max) NULL,
	[SimpleDefinition] [nvarchar](max) NULL,
	[DependentOn] [nvarchar](128) NULL,
	[IsUpdatable] [bit] NULL,
	[Key] [nvarchar](4) NULL,
	[FKeyDetails] [nvarchar] (256) NULL,
	[BaseTable] [nvarchar](128) NULL,
	[BaseColumn] [nvarchar] (128) NULL,
	[BaseAlias] [nvarchar] (128) NULL,
	[ParentTable] [nvarchar] (128) NULL,
	[ParentColumn] [nvarchar] (128) NULL
)

CREATE CLUSTERED INDEX QueryColumns_QueryName_Index ON [AccessSystem].[QueryColumns]([QueryName])

CREATE TABLE [AccessSystem].[FieldSchemaCache](
	[ObjectId] [int] NOT NULL,
	[Name] [nvarchar] (128) NULL,
	[Type] [nvarchar] (128) NULL,
	[MaxLength] [smallint] NULL,
	[IsNullable] [bit] NULL,
	[IsIdentity] [bit] NULL,
	[Precision] [tinyint]  NULL,
	[Scale] [tinyint]  NULL,
	[ComputedValue] [nvarchar] (max) NULL,
	[DefaultValue] [nvarchar] (max) NULL,
	[IsPrimaryKey] [bit] NULL,
	[AccessProperties] [nvarchar] (max) NULL,
	[ExtendedAttributes] [nvarchar] (max) NULL,
	[QueryName] [nvarchar] (128) NULL,
	[QueryColumn] [nvarchar](128) NULL,
	[Definition] [nvarchar] (max) NULL,
	[SimpleDefinition] [nvarchar](max) NULL,
	[DependentOn] [nvarchar](128) NULL,
	[IsUpdatable] [bit] NULL,
	[Key] [nvarchar](4) NULL,
	[FKeyDetails] [nvarchar] (256) NULL,
	[BaseTable] [nvarchar](128) NULL,
	[BaseColumn] [nvarchar] (128) NULL,
	[BaseAlias] [nvarchar] (128) NULL,
	[ParentTable] [nvarchar] (128) NULL,
	[ParentColumn] [nvarchar] (128) NULL
)

CREATE CLUSTERED INDEX FieldSchemaCache_ObjectId_Index ON [AccessSystem].[FieldSchemaCache]([ObjectId])
ALTER TABLE [AccessSystem].[FieldSchemaCache] ADD CONSTRAINT FK_FieldSchemaCache_ObjectId FOREIGN KEY ([ObjectId]) REFERENCES [AccessSystem].[Objects]([ID]) ON DELETE CASCADE

CREATE TABLE [AccessSystem].[RemotingSchemaCache](
	[ObjectId] [int] NOT NULL,
	[DependentObjectId] [int] NOT NULL,
	[ObjectName] [nvarchar] (128) NULL,
	[Definition] [nvarchar] (max) NULL,
	[LinkedTable] [int] NULL
)

CREATE CLUSTERED INDEX RemotingSchemaCache_ObjectId_Index ON [AccessSystem].[RemotingSchemaCache]([ObjectId])
ALTER TABLE [AccessSystem].[RemotingSchemaCache] ADD CONSTRAINT FK_RemotingSchemaCache_ObjectId FOREIGN KEY ([ObjectId]) REFERENCES [AccessSystem].[Objects]([ID]) ON DELETE CASCADE

CREATE TABLE [Access].[Trace](
	[ID] int IDENTITY, 
	[MacroName] nvarchar(128),
	[ActionName] nvarchar(128),
	[Operand] nvarchar(4000),
	[Output] nvarchar(max),
	[TargetRow] nvarchar(4000),
	[Timestamp] datetime2(3) NOT NULL,
	[RuntimeErrorMessage] nvarchar(4000)
)

ALTER TABLE [Access].[Trace] ADD CONSTRAINT PK_Trace_ID PRIMARY KEY ([ID])

GO

CREATE TABLE [Access].[ActionEvents?](
	[Id] int IDENTITY(1,1) NOT NULL,
	[Type] int NOT NULL,
	[Status] int NOT NULL,
	[CreatedOn] datetime2(3) NOT NULL,
	[CompletedOn] datetime2(3) NULL,
	[LockedAt] datetime2(3) NULL,
	[RetryCount] int NOT NULL,
)

GO

ALTER TABLE [Access].[ActionEvents?] ADD  CONSTRAINT [PK_ActionEvents?] PRIMARY KEY CLUSTERED ([Id])
GO

ALTER TABLE [Access].[ActionEvents?] ADD  CONSTRAINT [DF_ActionEvents?_Type]  DEFAULT ((0)) FOR [Type]
GO

ALTER TABLE [Access].[ActionEvents?] ADD  CONSTRAINT [DF_ActionEvents?_Status]  DEFAULT ((0)) FOR [Status]
GO

ALTER TABLE [Access].[ActionEvents?] ADD  CONSTRAINT [DF_ActionEvents?_RetryCount]  DEFAULT ((0)) FOR [RetryCount]
GO

CREATE TABLE [Access].[ActionEventArguments?](
	[Id] int IDENTITY(1,1) NOT NULL,
	[EventId] int NOT NULL,
	[Key] nvarchar(100) NOT NULL,
	[Value] nvarchar(max) NULL,
	[DataType] int NOT NULL,
)

GO

ALTER TABLE [Access].[ActionEventArguments?] ADD  CONSTRAINT [PK_ActionEventArguments?] PRIMARY KEY CLUSTERED ([Id])
GO

ALTER TABLE [Access].[ActionEventArguments?] ADD  CONSTRAINT [UQ_ActionEventArguments?_EventArgument] UNIQUE ([EventId], [Key])
GO

ALTER TABLE [Access].[ActionEventArguments?] ADD CONSTRAINT [FK_ActionEventArguments?_ActionEvents?] FOREIGN KEY (EventId) REFERENCES Access.[ActionEvents?](Id) ON DELETE  CASCADE 
GO

ALTER TABLE [Access].[ActionEventArguments?] ADD  CONSTRAINT [DF_ActionEventArguments?_DataType]  DEFAULT ((0)) FOR [DataType]
GO

CREATE TABLE [AccessExternal].[Documents]
(
	[ID] nvarchar(255) not null,
	[Title] [nvarchar](100),
	[Properties] [nvarchar](4000),
	[Created] [datetime],
	[LastUpdated] [datetime],
	[Modified] [datetime],
	[FrameUrlPreview] [nvarchar](2048),
)
GO

ALTER TABLE [AccessExternal].[Documents] ADD CONSTRAINT PK_AccessExternal_Documents_ID PRIMARY KEY ([ID])
GO

CREATE TABLE [AccessExternal].[Users]
(
	[ID] nvarchar(255) not null,
	[Department] nvarchar(255),
	[DisplayName] nvarchar(255),
	[Email] nvarchar(255),
	[JobTitle] nvarchar(255),
	[LoginName] nvarchar(255),
	[Mobile] nvarchar(255),
	[PrincipleType] int,
	[SipAddress] nvarchar(255),
	[LastUpdated] [datetime],
)
GO

ALTER TABLE [AccessExternal].[Users] ADD CONSTRAINT PK_AccessExternal_Users_ID PRIMARY KEY ([ID])
GO

CREATE TABLE [AccessSystem].[MultipleValueMappingRelationship]
(
	[ObjectId] int NOT NULL,
	[ColumnName] nvarchar(255) NOT NULL,
	[TargetSqlObjectId] int NOT NULL,
	[TargetColumnName] nvarchar(255) NOT NULL,
	[MappingTableName] nvarchar(255) NOT NULL
)

ALTER TABLE [AccessSystem].[MultipleValueMappingRelationship] ADD CONSTRAINT PK_MultipleValueMappingRelationship PRIMARY KEY([ObjectId], [ColumnName])
GO

CREATE TABLE [AccessSystem].[ExternalDataSource]
(
	[ID] int IDENTITY,
	[SourceName] nvarchar(255) NOT NULL,
	[SourceUri] nvarchar(max) NOT NULL,
	[SourceType] nvarchar(255) NOT NULL,
	[Metadata] nvarchar(max),
	[LastUpdated] [datetime]
)

ALTER TABLE [AccessSystem].[ExternalDataSource] ADD CONSTRAINT PK_ExternalDataSource PRIMARY KEY([ID])
GO

CREATE TABLE [AccessSystem].[ResourceAccessScopeInfo]
(
	[ID] int IDENTITY,
	[ResourceAppID] nvarchar(255) NOT NULL,
	[AccessScopeID] nvarchar(255) NOT NULL
)

ALTER TABLE [AccessSystem].[ResourceAccessScopeInfo] ADD CONSTRAINT PK_ResourceAccessScopeInfo PRIMARY KEY([ID])
GO

CREATE TABLE [AccessSystem].[OAuthAccessInfo]
(
	[ID] int IDENTITY,
	[UserID] nvarchar(255) NOT NULL,
	[ResourceUrl] nvarchar(max) NOT NULL,
	[TokenID] nvarchar(255),
	[AccessTokenExpiresOn] datetime2,
	[EncryptedAccessToken] nvarchar(max),
	[EncryptedRefreshToken] nvarchar(max)
)

ALTER TABLE [AccessSystem].[OAuthAccessInfo] ADD CONSTRAINT PK_OAuthAccessInfo PRIMARY KEY([ID])
GO

GO

CREATE VIEW [AccessSystem].[ObjectSelect]
AS
SELECT 
	a.[ID], a.[ObjectName], a.[ObjectTypeNumber], a.[Description], a.[Definition], a.[OrderBy], a.[LastModified], a.[CreatedBy], a.[ModifiedBy], a.[ParentId], a.[Attachment],
	storage.[FilePath], storage.[ContentType], storage.[Contents],
	CASE a.[ObjectTypeNumber] WHEN 100 THEN s.[type] COLLATE CATALOG_DEFAULT ELSE NULL END AS [TypeDescription],
	CASE a.[ObjectTypeNumber]
	WHEN 100 THEN
		s.[modify_date]
	ELSE
		(
		SELECT TOP(1) 
			[LastModifiedInSQL]
		FROM
			[AccessSystem].[ObjectStorage]
		WHERE
			a.[ID] = [AccessSystem].[ObjectStorage].[ObjectID]
		ORDER BY
			[LastModifiedInSQL] DESC
		)
	END AS [LastModifiedInSQL],
	CASE a.[ObjectTypeNumber] WHEN 100 THEN s.[object_id] WHEN 101 THEN s.[object_id] ELSE NULL END AS [SqlObjectId]
FROM 
	[AccessSystem].[Objects] AS a
LEFT OUTER JOIN 
	sys.objects AS s 
ON 
	a.[ObjectName] = s.[name] COLLATE CATALOG_DEFAULT AND
	s.[schema_id]
	IN
	(
	SELECT [schema_id]
	FROM sys.schemas
	WHERE [name] = 'Access'
	)
LEFT OUTER JOIN
	(
	SELECT
		[ObjectID],
		[FilePath],
		[ContentType],
		[Contents]
	FROM
		[AccessSystem].[ObjectStorage]
	) AS storage
ON
	a.[ID] = storage.[ObjectID] 
GO

CREATE FUNCTION [AccessSystem].[GetDependentObjects](
	@accessObjectName nvarchar(128)
)
RETURNS TABLE
AS
RETURN
(
	WITH

	DependentObjects (ID, DependentID, NestingLevel, AncestorIDList)
	AS
	(

		SELECT Objects.ID, ObjectDependencies.ObjectID AS DependentID, 0 AS NestingLevel, CAST('' AS varchar(max)) AS AncestorIDList
		FROM [AccessSystem].[ObjectDependencies]
			INNER JOIN [AccessSystem].[Objects] ON Objects.ObjectName = ObjectDependencies.SupportingObjectName COLLATE CATALOG_DEFAULT
		WHERE ObjectDependencies.SupportingObjectName = @accessObjectName COLLATE CATALOG_DEFAULT AND ObjectDependencies.DependencyType = 1
		UNION ALL

		SELECT Objects.ID, ObjectDependencies.ObjectID, DependentObjects.NestingLevel+1, AncestorIDList + '('+ CAST(DependentObjects.ID AS varchar(max)) + ')'
		FROM [AccessSystem].[Objects]
			INNER JOIN DependentObjects ON Objects.ID = DependentObjects.DependentID
			INNER JOIN [AccessSystem].[ObjectDependencies] ON ObjectDependencies.SupportingObjectName = Objects.ObjectName COLLATE CATALOG_DEFAULT
			WHERE ObjectDependencies.DependencyType = 1
				AND CHARINDEX('(' + CAST(DependentObjects.DependentID  As varchar(max)) + ')', AncestorIDList) < 1 

	)

	SELECT ID, DependentID, NestingLevel
	FROM DependentObjects
)
GO

CREATE FUNCTION [AccessSystem].[GetSupportingObjects](
	@accessObjectNames [AccessSystem].[ObjectNameList] READONLY
)
RETURNS TABLE
AS
RETURN
(
	WITH

	SupportingObjects (ID, AncestorIDList)
	AS
	(

		SELECT Objects.ID, CAST('' AS varchar(max)) AS AncestorIDList
		FROM [AccessSystem].[Objects]
			INNER JOIN @accessObjectNames AS AccessObjectNames ON Objects.ObjectName = AccessObjectNames.ObjectName COLLATE CATALOG_DEFAULT
			WHERE Objects.ObjectTypeNumber IN (100, 101) 
		UNION ALL

		SELECT Objects.ID, AncestorIDList + '('+ CAST(SupportingObjects.ID  AS varchar(max)) + ')'
		FROM [AccessSystem].[Objects]
			INNER JOIN [AccessSystem].[ObjectDependencies] ON Objects.ObjectName = ObjectDependencies.SupportingObjectName COLLATE CATALOG_DEFAULT
			INNER JOIN SupportingObjects ON ObjectDependencies.ObjectID = SupportingObjects.ID
			WHERE ObjectDependencies.DependencyType = 1 
				AND CHARINDEX('(' + CAST(SupportingObjects.ID As varchar(max)) + ')', AncestorIDList) < 1 
	)

	SELECT ID, AncestorIDList
	FROM SupportingObjects
)
GO

CREATE FUNCTION [AccessSystem].[GetCircularDependencyRootObjectNameForQuery](
	@objectId int,
	@parentObjects [AccessSystem].[ObjectNameList] READONLY
)
RETURNS nvarchar(128)
BEGIN

	DECLARE @circularDependencyRootObjectId int;

	DECLARE @ObjectTypeDescription char(2);
	SET @ObjectTypeDescription = (SELECT [TypeDescription] FROM [AccessSystem].[ObjectSelect] WHERE [ID] = @objectId);

	IF (@ObjectTypeDescription IN ('v', 'if'))
	BEGIN
		WITH AncestorSqlObjectsList(ID, ParentID, AncestorIDList, LoopingNode)
		AS
		(

			SELECT Objects.ID, Objects.ID AS ParentID, CAST('' AS varchar(max)) AS AncestorIDList, NULL AS LoopingNode
			FROM [AccessSystem].[Objects]
				INNER JOIN @parentObjects AS ParentObjects ON Objects.ObjectName = ParentObjects.ObjectName COLLATE CATALOG_DEFAULT
				WHERE Objects.ObjectTypeNumber IN (100, 101) 

			UNION ALL

			SELECT
				AncestorSqlObjectsList.ParentID,
				Objects.ID AS ParentID,
				AncestorIDList + '('+ CAST(AncestorSqlObjectsList.ParentID AS varchar(max)) + ')',
				(CASE CHARINDEX('(' + CAST(AncestorSqlObjectsList.ParentID As varchar(max)) + ')', AncestorIDList) WHEN 0 THEN NULL ELSE AncestorSqlObjectsList.ParentID END) AS LoopingNode
			FROM AncestorSqlObjectsList
				INNER JOIN [AccessSystem].[ObjectDependencies] ON ObjectDependencies.ObjectID = AncestorSqlObjectsList.ParentID
				INNER JOIN [AccessSystem].[Objects] ON Objects.ObjectName = ObjectDependencies.SupportingObjectName COLLATE CATALOG_DEFAULT
				WHERE ObjectDependencies.DependencyType = 1 
				AND LoopingNode IS NULL
		)
		SELECT TOP 1 @circularDependencyRootObjectId = LoopingNode FROM AncestorSqlObjectsList WHERE LoopingNode IS NOT NULL;
	END

	RETURN (SELECT [ObjectName] FROM [AccessSystem].[Objects] WHERE ID = @circularDependencyRootObjectId)
END
GO

CREATE FUNCTION [AccessSystem].[GetRemotingSchema](
	@accessObjectNames [AccessSystem].[ObjectNameList] READONLY
)
RETURNS TABLE
AS
RETURN
(

	WITH RemoteObjects (ID, ObjectName)
	AS
	(

		SELECT Objects.ID, Objects.ObjectName COLLATE CATALOG_DEFAULT
		FROM [AccessSystem].[Objects]
		WHERE Objects.ObjectTypeNumber = 101
		UNION ALL

		SELECT Objects.ID, Objects.ObjectName COLLATE CATALOG_DEFAULT
		FROM [AccessSystem].[Objects]
			INNER JOIN [AccessSystem].[ObjectDependencies] ON Objects.ID = ObjectDependencies.ObjectID
			INNER JOIN RemoteObjects ON ObjectDependencies.SupportingObjectName = RemoteObjects.ObjectName COLLATE CATALOG_DEFAULT
			WHERE ObjectDependencies.DependencyType = 1
	)

	SELECT DISTINCT Objects.ID, Objects.ObjectName, Objects.Definition,
		CASE Objects.ObjectTypeNumber WHEN 101 THEN 1 ELSE 0 END AS 'LinkedTable'
	FROM [AccessSystem].[Objects]
		INNER JOIN AccessSystem.GetSupportingObjects(@accessObjectNames) AS SupportingObjects ON Objects.ID = SupportingObjects.ID
		INNER JOIN RemoteObjects ON Objects.ID = RemoteObjects.ID
)
GO

CREATE FUNCTION [AccessSystem].[GetDependentQueries](
	@accessObjectName nvarchar(128)
)
RETURNS TABLE 
AS
RETURN 
(
	SELECT DISTINCT accobj.ID, DependentObjects.NestingLevel
	FROM [AccessSystem].[Objects] AS accobj
		INNER JOIN AccessSystem.GetDependentObjects(@accessObjectName) AS DependentObjects ON accobj.ID = DependentObjects.DependentID
		INNER JOIN sys.objects AS sysobj ON accobj.ObjectName = sysobj.name COLLATE CATALOG_DEFAULT
	WHERE accobj.ObjectTypeNumber = 100 AND (sysobj.type = 'V' OR sysobj.type = 'IF')
)
GO

CREATE PROCEDURE [AccessSystem].[GetObjects]
	@objectId int
AS
BEGIN
	IF @objectId IS NULL
		SELECT [ID], [ObjectName], [ObjectTypeNumber], [Description], [Definition], [OrderBy], [LastModified], [CreatedBy], [ModifiedBy], [ParentId], [Attachment], [FilePath], [ContentType], [Contents], [TypeDescription], [LastModifiedInSQL], [SqlObjectId]
		FROM 
			[AccessSystem].[ObjectSelect]
		ORDER BY
			[ParentId], [ID]
	ELSE
		SELECT [ID], [ObjectName], [ObjectTypeNumber], [Description], [Definition], [OrderBy], [LastModified], [CreatedBy], [ModifiedBy], [ParentId], [Attachment], [FilePath], [ContentType], [Contents], [TypeDescription], [LastModifiedInSQL], [SqlObjectId]
		FROM 
			[AccessSystem].[ObjectSelect] 
		WHERE 
			[ID] = @objectId OR 
			[ParentId] = @objectId
		ORDER BY
			[ParentId], [ID]
END
GO

CREATE PROCEDURE [AccessSystem].[GetAccessObject]
	@objectName nvarchar (128),
	@objectTypeNumber int
AS
BEGIN

	SELECT [ID], [ObjectName], [ObjectTypeNumber], [Description], [Definition], [OrderBy], [LastModified], [CreatedBy], [ModifiedBy], [ParentId], [Attachment], [FilePath], [ContentType], [Contents], [TypeDescription], [LastModifiedInSQL], [SqlObjectId]
	FROM 
			[AccessSystem].[ObjectSelect]
	WHERE
		[ObjectName] = @objectName AND 
		[ObjectTypeNumber] = @objectTypeNumber
	ORDER BY
		[ParentId], [ID]
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectsInsert]
	@objectName nvarchar(128), 
	@objectTypeNumber int, 
	@definition nvarchar(max), 
	@description nvarchar(350), 
	@parentId int, 
	@createdBy nvarchar(255),
	@orderBy nvarchar(max) = NULL,
	@supportingObjects [AccessSystem].[ObjectNameList] READONLY,
	@id int OUTPUT
AS
BEGIN
	DECLARE @lastModified datetime2(6)

	IF (@objectTypeNumber = 100)
		SELECT
			@lastModified = [modify_date]
		FROM
			sys.objects INNER JOIN sys.schemas
		ON
			sys.objects.schema_id = sys.schemas.schema_id
		WHERE 
			sys.objects.name = @objectName COLLATE CATALOG_DEFAULT AND sys.schemas.name = N'Access'
	ELSE
		SET @lastModified = SYSUTCDATETIME()

	INSERT INTO [AccessSystem].[Objects](
		[ObjectName],
		[ObjectTypeNumber],
		[Definition],
		[Description],
		[ParentId],
		[CreatedBy],
		[OrderBy],
		[LastModified])
	VALUES (
		@objectName,
		@objectTypeNumber,
		@definition,
		@description,
		@parentId,
		@createdBy,
		@orderBy,
		@lastModified)

	SET @id = SCOPE_IDENTITY()

	DECLARE @circularDependencyRootName nvarchar(4000)
	SET @circularDependencyRootName = [AccessSystem].[GetCircularDependencyRootObjectNameForQuery] (@id, @supportingObjects)
	IF @circularDependencyRootName IS NOT NULL
	BEGIN
		DECLARE @errorMessage nvarchar(4000)
		SET @errorMessage = N'Circular reference caused by ' + @circularDependencyRootName + '.';
		THROW 50001, @errorMessage, 1;
	END

	INSERT INTO [AccessSystem].[ObjectDependencies] ([ObjectID], [SupportingObjectName], [DependencyType])
	SELECT @id, [SupportingObjects].[ObjectName], [SupportingObjects].[ObjectType]
	FROM @supportingObjects as SupportingObjects
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectStorageInsert]
	@objectName nvarchar(128), 
	@objectTypeNumber int, 
	@definition nvarchar(max), 
	@description nvarchar(350), 
	@parentId int, 
	@createdBy nvarchar(255),
	@filePath nvarchar(450),
	@contentType nvarchar(50),
	@contents varbinary(MAX),
	@supportingObjects [AccessSystem].[ObjectNameList] READONLY,
	@id int OUTPUT
AS
BEGIN
	EXEC [AccessSystem].[ObjectsInsert]
		@objectName = @objectName,
		@objectTypeNumber = @objectTypeNumber,
		@definition = @definition,
		@description = @description,
		@parentId = @parentId,
		@createdBy = @createdBy,
		@supportingObjects = @supportingObjects,
		@id = @id OUTPUT

	INSERT INTO [AccessSystem].[ObjectStorage](
		[ObjectID],
		[FilePath],
		[ContentType],
		[Contents],
		[LastModifiedInSQL])
	VALUES (
		@id,
		@filePath,
		@contentType,
		@contents,
		N'0001-01-01 00:00:00') 
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectsUpdate]
	@id int,
	@objectName nvarchar(128),
	@lastModified datetime2(6),
	@definition nvarchar(max),
	@description nvarchar(350),
	@modifiedBy nvarchar(255),
	@orderBy nvarchar(max) = NULL,
	@supportingObjects [AccessSystem].[ObjectNameList] READONLY
AS
BEGIN
	DECLARE @errorMessage nvarchar(4000)
	IF EXISTS(SELECT 1 FROM [AccessSystem].[Objects] WHERE [ID] = @id AND [LastModified] = @lastModified)
		BEGIN
			IF ((SELECT [ObjectTypeNumber] FROM [AccessSystem].[Objects] WHERE ID=@id)  = 100)
				SELECT 
					@lastModified = [modify_date] 
				FROM 
					sys.objects INNER JOIN sys.schemas
				ON
					sys.objects.schema_id = sys.schemas.schema_id
				WHERE 
					sys.objects.name = @objectName COLLATE CATALOG_DEFAULT AND sys.schemas.name = N'Access'
			ELSE
				SET @lastModified = SYSUTCDATETIME()

			UPDATE [AccessSystem].[Objects]
			SET
				[ObjectName] = @objectName,
				[LastModified] = @lastModified,
				[Definition] = @definition,
				[Description] = @description,
				[ModifiedBy] = @modifiedBy,
				[OrderBy] = @orderBy
			WHERE
				[ID] = @id

			DELETE FROM [AccessSystem].[ObjectDependencies] WHERE [ObjectID] = @id

			DECLARE @circularDependencyRootName nvarchar(4000)
			SET @circularDependencyRootName = [AccessSystem].[GetCircularDependencyRootObjectNameForQuery] (@id, @supportingObjects)
			IF @circularDependencyRootName IS NOT NULL
			BEGIN
				SET @errorMessage = N'Circular reference caused by ' + @circularDependencyRootName + '.';
				THROW 50001, @errorMessage, 1;
			END

			INSERT INTO [AccessSystem].[ObjectDependencies] ([ObjectID], [SupportingObjectName], [DependencyType])
			SELECT @id, [SupportingObjects].[ObjectName], [SupportingObjects].[ObjectType]
			FROM @supportingObjects as SupportingObjects
		END
	ELSE
		BEGIN
			SET @errorMessage = @objectName + N' cannot be saved because someone else has made changes to it.';
			THROW 50006, @errorMessage, 1;
		END
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectsUpdateOrderBy]
	@id int,
	@orderBy nvarchar(max)
AS
BEGIN
	UPDATE [AccessSystem].[Objects]
	SET
		[OrderBy] = @orderBy
	WHERE
		[ID] = @id
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectsUpdateProperties]
	@id int,
	@properties nvarchar(max)
AS
BEGIN
	UPDATE [AccessSystem].[Objects]
	SET
		[Properties] = @properties
	WHERE
		[ID] = @id
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectStorageUpdate]
	@id int,
	@objectName nvarchar(128),
	@lastModified datetime2(6),
	@definition nvarchar(max),
	@description nvarchar(350),
	@modifiedBy nvarchar(255),
	@supportingObjects [AccessSystem].[ObjectNameList] READONLY,
	@filePath nvarchar(450),
	@contents varbinary(MAX)
AS
BEGIN

	EXEC [AccessSystem].[ObjectsUpdate]
		@id = @id,
		@objectName = @objectName,
		@lastModified = @lastModified,
		@definition = @definition,
		@description = @description,
		@modifiedBy = @modifiedBy,
		@supportingObjects = @supportingObjects

	UPDATE [AccessSystem].[ObjectStorage]
	SET
		[FilePath] = @filePath,
		[Contents] = @contents,
		[LastModifiedInSQL] = @lastModified
	WHERE
		[ObjectID] = @id
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectsDelete]
	@id int,
	@lastModified datetime2(6)
AS
BEGIN
	IF EXISTS(SELECT 1 FROM [AccessSystem].[Objects] WHERE [ID] = @id AND [LastModified] = @lastModified)
		DELETE FROM [AccessSystem].[Objects] 
		WHERE 
			([ID] = @id AND [LastModified] = @lastModified)
			OR ([ParentId] = @id AND ((SELECT [LastModified] FROM [AccessSystem].[Objects] WHERE [ID] = @id) = @lastModified))
	ELSE
		THROW 50005, N'Sorry, the object couldn''t be deleted as another user has modified it.', 1;
END
GO

CREATE FUNCTION [AccessSystem].[ObjectsVersionSelect](
	@objectName nvarchar(128)
)
RETURNS datetime2(6)
AS
BEGIN
	DECLARE @lastModified datetime2(6)
	SELECT @lastModified = modify_date FROM sys.objects WHERE [name] = @objectName
	RETURN @lastModified
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectDefinitionSelect]
	@objectName nvarchar(128),
	@objectTypeNumber int
AS
BEGIN
	SELECT [Definition]
	FROM
		[AccessSystem].[Objects]
	WHERE
		[ObjectName] = @objectName AND
		[ObjectTypeNumber] = @objectTypeNumber
END
GO

CREATE FUNCTION [AccessSystem].[ApplicationPropertiesSelect](
	@name nvarchar(128)
)
RETURNS nvarchar(max)
AS
BEGIN
	DECLARE @value nvarchar(max)
	SELECT @value = PropertyValue FROM [AccessSystem].[ApplicationProperties] WHERE PropertyName = @name
	RETURN @value
END
GO

CREATE PROCEDURE [AccessSystem].[ApplicationPropertiesInsert]
	@name nvarchar(128),
	@value nvarchar(max)
AS
BEGIN
	INSERT INTO [AccessSystem].[ApplicationProperties] (PropertyName, PropertyValue) VALUES (@name, @value)
END
GO

CREATE PROCEDURE [AccessSystem].[ApplicationPropertiesUpdate]
	@name nvarchar(128),
	@value nvarchar(max)
AS
BEGIN

	IF @value IS NULL
	BEGIN
		DELETE FROM [AccessSystem].[ApplicationProperties] WHERE PropertyName = @name
	END
	ELSE
	BEGIN
		UPDATE [AccessSystem].[ApplicationProperties] SET PropertyValue = @value WHERE PropertyName = @name
		IF @@rowcount = 0
		BEGIN

			EXEC [AccessSystem].[ApplicationPropertiesInsert] @name, @value
		END
	END
END
GO

CREATE PROCEDURE [AccessSystem].[ApplicationPropertiesUpdateIf]
	@name nvarchar(128),
	@originalValue nvarchar(max),
	@newValue nvarchar(max)
AS
BEGIN
	UPDATE [AccessSystem].[ApplicationProperties] SET [PropertyValue] = @newValue WHERE [PropertyName] = @name AND [PropertyValue] = @originalValue
	return @@rowcount
END
GO

CREATE PROCEDURE [AccessSystem].[ApplicationPropertiesDelete]
	@name nvarchar(128),
	@value nvarchar(max)
AS
BEGIN
	IF @value IS NULL
	BEGIN
		DELETE FROM [AccessSystem].[ApplicationProperties] WHERE PropertyName = @name
	END
	ELSE
	BEGIN
		DELETE FROM [AccessSystem].[ApplicationProperties] WHERE PropertyName = @name AND PropertyValue = @value
	END
	RETURN @@rowcount
END
GO

CREATE PROCEDURE [AccessSystem].[ApplicationDesignLockSet]
AS
BEGIN
	SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
	DECLARE @timestamp datetime
	BEGIN TRANSACTION
		SET @timestamp = (SELECT PropertyValue FROM [AccessSystem].[ApplicationProperties] WHERE PropertyName = N'ApplicationDesignLock')
		IF @timestamp IS NULL
			INSERT INTO [AccessSystem].[ApplicationProperties] (PropertyName, PropertyValue) VALUES (N'ApplicationDesignLock', GETDATE())
		ELSE
			IF @timestamp = N'' OR ABS(DATEDIFF(minute, @timestamp, GETDATE())) > 5
				UPDATE [AccessSystem].[ApplicationProperties] SET PropertyValue = GETDATE() WHERE PropertyName = N'ApplicationDesignLock'
			ELSE
				BEGIN
					ROLLBACK TRANSACTION;
					THROW 50004, N'The application is currently saving the changes from another operation. Please try again momentarily.', 1;
				END
	COMMIT TRANSACTION
	RETURN @@rowcount
END
GO

CREATE PROCEDURE [AccessSystem].[UserObjectApplicationDesignLockSet]
AS
BEGIN
	DECLARE @isLocked nvarchar(16)
	SET @isLocked = (SELECT PropertyValue FROM [AccessSystem].[HostProperties] WHERE PropertyName = N'IsLocked')
	IF  @isLocked = N'True'
		THROW 50009, N'This app has been locked down by its developer so that no changes can be made. Sorry!', 1;
	BEGIN
		EXEC [AccessSystem].[ApplicationDesignLockSet];
		EXEC [AccessSystem].[HostPropertiesUpdate] @name=N'IsEdited', @value=N'True';
 	END
END
GO

CREATE PROCEDURE [AccessSystem].[ApplicationDesignLockClear]
	@status INT OUTPUT
AS
BEGIN
	UPDATE [AccessSystem].[ApplicationProperties] SET PropertyValue = N'' WHERE [PropertyName] = N'ApplicationDesignLock' AND [PropertyValue]<> N''
	SET @status = @@rowcount;
END
GO

CREATE PROCEDURE [AccessSystem].[ColumnPropertiesInsert]
	@objectId int,
	@columnName nvarchar(128),
	@properties nvarchar(max),
	@extendedAttributes nvarchar(max),
	@defaultValue nvarchar(max),
	@computedValue nvarchar(max)
AS
BEGIN
	INSERT INTO [AccessSystem].[ColumnProperties] (
		ObjectId,
		ColumnName,
		Properties,
		ExtendedAttributes,
		DefaultValue,
		ComputedValue
		)
	VALUES (
		@objectId,
		@columnName,
		@properties,
		@extendedAttributes,
		@defaultValue,
		@computedValue
		)
END
GO

CREATE PROCEDURE [AccessSystem].[ColumnPropertiesUpdate]
	@objectId int,
	@columnName nvarchar(128),
	@properties nvarchar(max),
	@extendedAttributes nvarchar(max),
	@defaultValue nvarchar(max),
	@computedValue nvarchar(max)
AS
BEGIN

	IF @properties IS NULL AND @extendedAttributes IS NULL AND @defaultValue IS NULL AND @computedValue IS NULL
	BEGIN
		EXEC [AccessSystem].[ColumnPropertiesDelete]
			@objectId = @objectId,
			@columnName = @columnName
		RETURN
	END

	UPDATE
		[AccessSystem].[ColumnProperties]
	SET
		Properties = @properties,
		ExtendedAttributes = @extendedAttributes,
		DefaultValue = @defaultValue,
		ComputedValue = @computedValue
	WHERE
		ObjectId = @objectId AND
		ColumnName = @columnName

	IF @@rowcount = 0
	BEGIN

		EXEC [AccessSystem].[ColumnPropertiesInsert]
			@objectId = @objectId,
			@columnName = @columnName,
			@properties = @properties,
			@extendedAttributes = @extendedAttributes,
			@defaultValue = @defaultValue,
			@computedValue = @computedValue
	END
END
GO

CREATE PROCEDURE [AccessSystem].[ColumnPropertiesDelete]
	@objectId int,
	@columnName nvarchar(128)
AS
BEGIN
	DELETE FROM
		[AccessSystem].[ColumnProperties]
	WHERE
		ObjectId = @objectId AND
		ColumnName = @columnName
END
GO

CREATE PROCEDURE [AccessSystem].[ColumnPropertiesColumnRename]
	@objectId int,
	@oldColumnName nvarchar(128),
	@newColumnName nvarchar(128)
AS
BEGIN
	Update
		[AccessSystem].[ColumnProperties]
	SET
		ColumnName = @newColumnName
	WHERE
		ObjectId = @objectId AND
		ColumnName = @oldColumnName
END
GO

CREATE FUNCTION [AccessSystem].[GetUpdatedObjects](@ClientObjects [AccessSystem].[ObjectIdentityTable] READONLY)
RETURNS @UpdatedObjects TABLE
(
	[ClientHas] BIT NOT NULL,
	[ID] INT NOT NULL,
	[ObjectName] NVARCHAR(128) NOT NULL,
	[ObjectTypeNumber] INT NOT NULL,
	[Description] NVARCHAR(350) NULL,
	[Definition] NVARCHAR(MAX) NULL,
	[OrderBy] NVARCHAR(MAX) NULL,
	[LastModified] DATETIME2(6) NOT NULL,
	[CreatedBy] NVARCHAR(255) NULL,
	[ModifiedBy] NVARCHAR(255) NULL,
	[ParentID] INT NULL,
	[Attachment] VARBINARY(MAX) NULL,
	[FilePath] NVARCHAR(450) NULL,
	[ContentType] NVARCHAR(50) NULL,
	[Contents] VARBINARY(MAX) NULL,
	[TypeDescription] CHAR(2) NULL,
	[LastModifiedInSQL] DATETIME2(6) NULL,
	[SQLObjectID] INT NULL
)
AS
BEGIN
	INSERT INTO @UpdatedObjects
	SELECT
		[ChangedObjects].[ClientHas],
		[AccessSystem].[ObjectSelect].[ID], [AccessSystem].[ObjectSelect].[ObjectName], [AccessSystem].[ObjectSelect].[ObjectTypeNumber], [AccessSystem].[ObjectSelect].[Description], [AccessSystem].[ObjectSelect].[Definition], [AccessSystem].[ObjectSelect].[OrderBy],
		[AccessSystem].[ObjectSelect].[LastModified], [AccessSystem].[ObjectSelect].[CreatedBy], [AccessSystem].[ObjectSelect].[ModifiedBy], [AccessSystem].[ObjectSelect].[ParentId], [AccessSystem].[ObjectSelect].[Attachment], [AccessSystem].[ObjectSelect].[FilePath],
		[AccessSystem].[ObjectSelect].[ContentType], [AccessSystem].[ObjectSelect].[Contents], [AccessSystem].[ObjectSelect].[TypeDescription], [AccessSystem].[ObjectSelect].[LastModifiedInSQL], [AccessSystem].[ObjectSelect].[SqlObjectId]
	FROM
		[AccessSystem].[ObjectSelect] JOIN
			(
			SELECT
				[ServerObjects].[ID],
				CASE WHEN [@ClientObjects].[ID] IS NULL THEN 0 ELSE 1 END AS [ClientHas]
			FROM
				[AccessSystem].[Objects] AS [ServerObjects]
			LEFT JOIN
				@ClientObjects ON [@ClientObjects].[ID] = [ServerObjects].[ID]
			LEFT JOIN
				[AccessSystem].[Objects] AS [ServerParentObject] ON [ServerParentObject].[ID] = [ServerObjects].[ParentId]
			LEFT JOIN
				@ClientObjects AS [ClientParentObject] ON [ClientParentObject].[ID] = [ServerObjects].[ParentId]

			WHERE
			(
					[ServerObjects].[ParentID] IS NULL 
				OR
					[ClientParentObject].[Version] is NULL
				OR
					[ClientParentObject].[Version] <> [ServerParentObject].[LastModified] 
			)
			AND
			(
					[@ClientObjects].[ID] IS NULL
				OR
					[@ClientObjects].[Version] <> [ServerObjects].[LastModified] 
			)
			) AS [ChangedObjects]
		ON [AccessSystem].[ObjectSelect].[ID] = [ChangedObjects].[ID]
	ORDER BY
			[AccessSystem].[ObjectSelect].[ParentId], [AccessSystem].[ObjectSelect].[ID];
	RETURN;
END;
GO

CREATE FUNCTION [AccessSystem].[GetDeletedObjects](@ClientObjects [AccessSystem].[ObjectIdentityTable] READONLY)
RETURNS @DeletedObjects TABLE ([ID] INT NOT NULL)
AS
BEGIN
	INSERT INTO @DeletedObjects
	SELECT
		[@ClientObjects].[ID]
	FROM
		@ClientObjects
	WHERE
		NOT EXISTS
		(
			SELECT
				[ID]
			FROM
				[AccessSystem].[Objects] AS [ServerObjects]
			WHERE
				[ServerObjects].[ParentID] IS NULL
			AND
				[ServerObjects].[ID] = [@ClientObjects].[ID]
		);

	RETURN;
END;
GO

CREATE PROCEDURE [AccessSystem].[QueryObjectInsert]
	@objectName nvarchar(128), 
	@objectTypeNumber int, 
	@definition nvarchar(max), 
	@description nvarchar(350), 
	@parentId int, 
	@createdBy nvarchar(255),
	@orderBy nvarchar(max) = NULL,
	@supportingObjects [AccessSystem].[ObjectNameList] READONLY,
	@id int OUTPUT
AS
BEGIN
	EXEC [AccessSystem].[ObjectsInsert] @objectName, @objectTypeNumber, @definition, @description, @parentId, @createdBy, @orderBy, @supportingObjects, @id OUTPUT

	SELECT [QueryName], [QueryColumn], [Definition], [SimpleDefinition], [DependentOn], [IsUpdatable], [Key], [FKeyDetails], [BaseTable], [BaseColumn], [BaseAlias], [ParentTable], [ParentColumn] FROM [AccessSystem].[QueryColumns]
	SELECT 
		TABLE_NAME, 
		COLUMN_NAME 
	FROM 
		INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS K INNER JOIN 
		sys.key_constraints AS C 
		ON K.CONSTRAINT_NAME = C.NAME 
	WHERE 
		(C.type = 'PK')
END
GO

CREATE PROCEDURE [AccessSystem].[QueryObjectUpdate]
	@id int,
	@objectName nvarchar(128),
	@lastModified datetime2(6),
	@definition nvarchar(max),
	@description nvarchar(350),
	@modifiedBy nvarchar(255),
	@supportingObjects [AccessSystem].[ObjectNameList] READONLY,
	@orderBy nvarchar(max) = NULL
AS
BEGIN
	EXEC [AccessSystem].[ObjectsUpdate] @id, @objectName, @lastModified, @definition, @description, @modifiedBy, @orderBy, @supportingObjects
	SELECT [QueryName], [QueryColumn], [Definition], [SimpleDefinition], [DependentOn], [IsUpdatable], [Key], [FKeyDetails], [BaseTable], [BaseColumn], [BaseAlias], [ParentTable], [ParentColumn] FROM [AccessSystem].[QueryColumns]
	SELECT 
		TABLE_NAME, 
		COLUMN_NAME 
	FROM 
		INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS K INNER JOIN 
		sys.key_constraints AS C 
		ON K.CONSTRAINT_NAME = C.NAME 
	WHERE 
		(C.type = 'PK')
END
GO

CREATE PROCEDURE [AccessSystem].[QueryObjectUpdateOrderBy]
	@id int,
	@orderBy nvarchar(max) = NULL
AS
BEGIN
	EXEC [AccessSystem].[ObjectsUpdateOrderBy] @id, @orderBy
	SELECT [QueryName], [QueryColumn], [Definition], [SimpleDefinition], [DependentOn], [IsUpdatable], [Key], [FKeyDetails], [BaseTable], [BaseColumn], [BaseAlias], [ParentTable], [ParentColumn] FROM [AccessSystem].[QueryColumns]
	SELECT 
		TABLE_NAME, 
		COLUMN_NAME 
	FROM 
		INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS K INNER JOIN 
		sys.key_constraints AS C 
		ON K.CONSTRAINT_NAME = C.NAME 
	WHERE 
		(C.type = 'PK')
END
GO

CREATE PROCEDURE [AccessSystem].[DatabaseCollationInfoSelect]
	@ComparisonStyle INT OUTPUT,
	@LCID INT OUTPUT
AS
BEGIN
	SET @ComparisonStyle = CONVERT(INT, DATABASEPROPERTYEX(DB_NAME(), 'ComparisonStyle'));
	SET @LCID = CONVERT(INT, DATABASEPROPERTYEX(DB_NAME(), 'LCID'));
END
GO

CREATE FUNCTION [AccessSystem].[DatabaseCollationSelect]()
RETURNS NVARCHAR(128)
AS
BEGIN
	DECLARE @Collation NVARCHAR(128);

	SET @Collation = CONVERT(NVARCHAR(128), DATABASEPROPERTYEX(DB_NAME(), 'Collation'));

	RETURN @Collation;
END
GO

CREATE PROCEDURE [AccessSystem].[QueryColumnsInsert]
	@QueryColumnsData [AccessSystem].[QueryColumnsTable] READONLY
AS
BEGIN
	INSERT INTO [AccessSystem].[QueryColumns](
		[QueryName],
		[QueryColumn],
		[Definition],
		[SimpleDefinition],
		[DependentOn],
		[IsUpdatable],
		[Key],
		[FKeyDetails],
		[BaseTable],
		[BaseColumn],
		[BaseAlias],
		[ParentTable],
		[ParentColumn])
	SELECT
		[QueryName],
		[QueryColumn],
		[Definition],
		[SimpleDefinition],
		[DependentOn],
		[IsUpdatable],
		[Key],
		[FKeyDetails],
		[BaseTable],
		[BaseColumn],
		[BaseAlias],
		[ParentTable],
		[ParentColumn]
	FROM
		@QueryColumnsData
END
GO

CREATE PROCEDURE [AccessSystem].[QueryColumnsDelete]
	@objectName nvarchar(128)
AS
BEGIN
	DELETE FROM
		[AccessSystem].[QueryColumns]
	WHERE
		[QueryName] = @objectName
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectsDeleteByObjectName]
	@objectName nvarchar(128)
AS
BEGIN
	DELETE FROM [AccessSystem].[Objects] WHERE [ObjectName] = @objectName
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectDependenciesUpdateSupportingObjectName]
	@oldSupportingObjectName nvarchar(128),
	@newSupportingObjectName nvarchar(128),
	@dependencyTypes [AccessSystem].[DependencyTypeList] READONLY
AS
BEGIN
	UPDATE [AccessSystem].[ObjectDependencies]
	SET
		SupportingObjectName = @newSupportingObjectName
	FROM [AccessSystem].[ObjectDependencies]
		INNER JOIN @dependencyTypes AS AccessDependencyTypes ON ObjectDependencies.DependencyType = AccessDependencyTypes.DependencyType 
	WHERE
		SupportingObjectName = @oldSupportingObjectName 
END
GO

CREATE FUNCTION [AccessSystem].[GetDependentObjectsByID](
	@accessObjectId int
)
RETURNS TABLE
AS
RETURN
(
	WITH

	DependentObjects (ID, DependentID, DependencyType, AncestorIDList)
	AS
	(

		SELECT Objects.ID, ObjectDependencies.ObjectID AS DependentID, ObjectDependencies.DependencyType, CAST('' AS varchar(max)) AS AncestorIDList
		FROM [AccessSystem].[ObjectDependencies]
			INNER JOIN [AccessSystem].[Objects] ON Objects.ObjectName = ObjectDependencies.SupportingObjectName COLLATE CATALOG_DEFAULT
		WHERE 
			Objects.ID = @accessObjectId
				AND
			((Objects.ObjectTypeNumber IN (100, 101) AND ObjectDependencies.DependencyType IN (1, 2, 4))
				OR 
			(Objects.ObjectTypeNumber = 102 AND ObjectDependencies.DependencyType IN (3, 5)))
		UNION ALL

		SELECT Objects.ID, ObjectDependencies.ObjectID, ObjectDependencies.DependencyType, AncestorIDList + '('+ CAST(DependentObjects.ID  AS varchar(max)) + ')'
		FROM [AccessSystem].Objects
			INNER JOIN DependentObjects ON Objects.ID = DependentObjects.DependentID 
			INNER JOIN [AccessSystem].[ObjectDependencies] ON ObjectDependencies.SupportingObjectName = Objects.ObjectName COLLATE CATALOG_DEFAULT
		WHERE 
			((Objects.ObjectTypeNumber IN (100, 101) AND ObjectDependencies.DependencyType IN (1, 2, 4))
				OR 
			(Objects.ObjectTypeNumber = 102 AND ObjectDependencies.DependencyType IN (3, 5)))
				AND
			DependentObjects.DependencyType <> 3 
				AND
			CHARINDEX('(' + CAST(DependentObjects.DependentID  As varchar(max)) + ')', AncestorIDList) < 1 

	)

	SELECT DISTINCT ID, DependentID, DependencyType
	FROM DependentObjects
)
GO

CREATE FUNCTION [AccessSystem].[ColumnExists]
(
@tableOrQueryName nvarchar(128),
@columnName nvarchar(64)
)
RETURNS int
AS
BEGIN
RETURN
(
SELECT COUNT(*) FROM [AccessSystem].[ObjectSelect]
INNER JOIN [sys].[columns] on sys.columns.object_id = [ObjectSelect].[SqlObjectId]
WHERE [ObjectSelect].[ObjectName] = @tableOrQueryName
		AND ([ObjectSelect].[ObjectTypeNumber] = 100 
			OR [ObjectSelect].[ObjectTypeNumber] = 101)
		AND sys.columns.name = @columnName
)
END
GO

CREATE PROCEDURE [AccessSystem].[UpdateObjectName]
	@objectName nvarchar (128),
	@objectId int
AS
BEGIN
	UPDATE [AccessSystem].[Objects]
	SET
		[ObjectName] = @objectName
	WHERE
		[ID] = @objectId
END
GO

CREATE FUNCTION [AccessSystem].[GetParentAndChildDependentObjectsByID](
	@objectId int
)
RETURNS TABLE
AS
RETURN
(
	SELECT DISTINCT [ObjectSelect].ID, [ObjectSelect].ObjectName, [ObjectSelect].ObjectTypeNumber, [ObjectSelect].Description, [ObjectSelect].Definition, [ObjectSelect].OrderBy, 
					[ObjectSelect].LastModified, [ObjectSelect].CreatedBy, [ObjectSelect].ModifiedBy, [ObjectSelect].ParentId, [ObjectSelect].Attachment, [ObjectSelect].FilePath, 
					[ObjectSelect].ContentType, [ObjectSelect].Contents, [ObjectSelect].TypeDescription, [ObjectSelect].LastModifiedInSQL, [ObjectSelect].SqlObjectId
	FROM [AccessSystem].[ObjectSelect]
		INNER JOIN [AccessSystem].[GetDependentObjectsByID](@objectId) AS DependentObjects
		ON 
		DependentObjects.DependentID = [ObjectSelect].ID
			OR
		DependentObjects.DependentID = ParentId

)
GO

CREATE PROCEDURE [AccessSystem].[UpdateStorageObjectName]
	@filePath nvarchar (128),
	@objectId int
AS
BEGIN
	UPDATE [AccessSystem].[ObjectStorage]
	SET
		[FilePath] = @filePath
	WHERE
		[ObjectID] = @objectId
END
GO

CREATE PROCEDURE [AccessSystem].[HostPropertiesUpdate]
	@name nvarchar(128),
	@value nvarchar(max)
AS
BEGIN

	IF @value IS NULL
	BEGIN
		DELETE FROM [AccessSystem].[HostProperties] WHERE PropertyName = @name;
	END
	ELSE
	BEGIN
		UPDATE [AccessSystem].[HostProperties] SET PropertyValue = @value WHERE PropertyName = @name;
		IF @@rowcount = 0
		BEGIN

			INSERT INTO [AccessSystem].[HostProperties] (PropertyName, PropertyValue) VALUES (@name, @value);
		END
	END
END
GO

CREATE PROCEDURE [AccessSystem].[OfficeAppSettingsUpdate]
	@officeAppId nvarchar(128),
	@newDefinition nvarchar(max),
	@parentId int, 
	@description nvarchar(350), 
	@createdBy nvarchar(255),
	@supportingObjects [AccessSystem].[ObjectNameList] READONLY,
	@id int OUTPUT
AS
BEGIN
	UPDATE 
		[AccessSystem].[Objects]
	SET
		[Definition] = @newDefinition,
		[LastModified] = SYSUTCDATETIME(),
		[ModifiedBy] = @createdBy
	WHERE
		[ObjectName] = @officeAppId
	AND
		[ObjectTypeNumber] = 112

	IF @@rowCount = 0
	BEGIN

		EXEC [AccessSystem].[ObjectsInsert]
			@objectName = @officeAppId,
			@objectTypeNumber = 112,
			@definition = @newDefinition,
			@description = @description,
			@parentId = @parentId,
			@createdBy = @createdBy,
			@supportingObjects = @supportingObjects,
			@id = @id OUTPUT

	END
END
GO

CREATE PROCEDURE [AccessSystem].[ObjectReadOnlyStatusUpdate]
	@objectName nvarchar (128),
	@isReadOnly bit
AS
BEGIN
	UPDATE [AccessSystem].[Objects]
	SET [IsReadOnly] = @isReadOnly
	WHERE [ObjectName] = @objectName
END
GO

INSERT INTO [AccessSystem].[ApplicationProperties] (PropertyName, PropertyValue) VALUES
('SystemSchemaVersion', {1})

INSERT INTO [AccessSystem].[ApplicationProperties] (PropertyName, PropertyValue) VALUES
('OriginalSystemSchemaVersion', {1})

INSERT INTO [AccessSystem].[ApplicationProperties] (PropertyName, PropertyValue) VALUES
('ProtocolVersion', {0})

INSERT INTO [AccessSystem].[ApplicationProperties] (PropertyName, PropertyValue) VALUES
('OriginalProtocolVersion', {0})

DECLARE @supportingobjectlist AccessSystem.ObjectNameList
EXEC [AccessSystem].[ObjectsInsert] @objectName='Trace', @objectTypeNumber=100, @description=NULL, @definition=NULL, @parentId=NULL, @createdBy=N'Current User', @supportingObjects=@supportingobjectlist, @id=NULL; 

GO

CREATE PROCEDURE [AccessSystem].[LogActionTrace]
	@macroName nvarchar(128),
	@actionName nvarchar(128),
	@operand nvarchar(4000),
	@output nvarchar(max),
	@targetRow nvarchar(4000),
	@errorMsg nvarchar(4000)
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Access].[Trace] 
		VALUES(@macroName, @actionName, @operand, @output, @targetRow, GetDate(), @errorMsg)
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO

CREATE TRIGGER TraceAfterInsert
	ON [Access].[Trace]
	AFTER INSERT
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @countAfterInsert int
	SELECT
		@countAfterInsert = COUNT(*)
	FROM
		[Access].[Trace]

	DECLARE @rowsToDelete INT = @countAfterInsert - 1000
	IF @rowsToDelete >  0
	BEGIN

		DELETE
			TOP (@rowsToDelete)
		FROM
			[Access].[Trace]
	END
END
GO

CREATE FUNCTION [AccessSystem].[GetTableColumns](
	@accessObjectId int,
	@sqlObjectId int)
RETURNS TABLE
AS
RETURN(
	SELECT 
		c.[name] AS [Name],
		t.[name] AS [Type],
		c.[max_length] AS [MaxLength],
		c.[precision] AS [Precision],
		c.[scale] AS [Scale],
		c.[is_nullable] AS [IsNullable],
		c.[is_identity] AS [IsIdentity],
		c.[column_id] AS [SqlColumnId],
		p.[ComputedValue] AS [ComputedValue],
		p.[DefaultValue] AS [DefaultValue],
		k.[is_primary_key] AS [IsPrimaryKey],
		p.[Properties] AS [AccessProperties],
		p.[ExtendedAttributes] AS [ExtendedAttributes]
	FROM 
		sys.columns AS c
	INNER JOIN 
		sys.types AS t 
	ON 
		c.user_type_id = t.user_type_id
	LEFT OUTER JOIN 
		[AccessSystem].[ColumnProperties] AS p
	ON 
		@accessObjectId = p.ObjectId AND 
		c.name = p.ColumnName COLLATE CATALOG_DEFAULT
	LEFT OUTER JOIN (
		SELECT 
			i.is_primary_key,
			ic.column_id 
		FROM
			sys.indexes AS i 
		INNER JOIN 
			sys.index_columns AS ic 
		ON
			i.index_id = ic.index_id AND
			i.object_id = ic.object_id
		WHERE
			ic.object_id = @sqlObjectId AND
			i.is_primary_key = 1) AS k
	ON
		k.column_id = c.column_id
	WHERE 
		c.object_id = @sqlObjectId
)
GO

CREATE PROCEDURE [AccessSystem].[GetUserTableSchema](
	@tableName nvarchar(128))
AS 
BEGIN

	DECLARE @accessObjectId int
	DECLARE @sqlObjectId int

	SELECT 
		@accessObjectId = ID,
		@sqlObjectId = SqlObjectId
	FROM 
		[AccessSystem].[ObjectSelect]
	WHERE
		[ObjectName] = @tableName AND
		[ObjectTypeNumber] = 100 AND
		[TypeDescription] = 'U'

	IF @accessObjectId IS NULL OR @sqlObjectId IS NULL
		THROW 50007, N'Object cannot be found.', 1;

	SELECT [ID], [ObjectName], [ObjectTypeNumber], [Description], [Definition], [OrderBy], [LastModified], [CreatedBy], [ModifiedBy], [ParentId], [Attachment], [FilePath], [ContentType], [Contents], [TypeDescription], [LastModifiedInSQL], [SqlObjectId]
	FROM
		[AccessSystem].[ObjectSelect]
	WHERE
		[ObjectName] = @tableName AND
		[ObjectTypeNumber] = 100

	SELECT
		[Name], [Type], [MaxLength], [Precision], [Scale], [IsNullable], [IsIdentity], [ComputedValue], [DefaultValue], [IsPrimaryKey], [AccessProperties], [ExtendedAttributes]
	FROM
		[AccessSystem].[GetTableColumns](@accessObjectId, @sqlObjectId)

	SELECT
		i.[name] AS [IndexName],
		i.[is_unique] AS [IsUniqueIndex],
		c.[name] AS [ColumnName],
		ic.[is_descending_key] AS [IsDescendingKey]
	FROM 
		sys.index_columns ic 
	INNER JOIN 
		sys.indexes i 
	ON 
		ic.object_id = i.object_id AND 
		ic.index_id = i.index_id
	INNER JOIN
		sys.columns AS c
	ON
		c.[column_id] = ic.[column_id] AND
		c.[object_id] = @sqlObjectId
	WHERE
		i.object_id = @sqlObjectId AND
		i.[is_primary_key] = 0
END
GO

CREATE PROCEDURE [AccessSystem].[UpdateSchemaCaches](
	@objectName nvarchar(128))
AS
BEGIN

	DECLARE @accessObjectId int
	DECLARE @sqlObjectId int
	DECLARE @typeDescription nvarchar(2)

	SELECT 
		@accessObjectId = ID,
		@typeDescription = TypeDescription,
		@sqlObjectId = SqlObjectId
	FROM 
		[AccessSystem].[ObjectSelect]
	WHERE
		[ObjectName] = @objectName AND
		([ObjectTypeNumber] = 100 OR [ObjectTypeNumber] = 101)

	IF @accessObjectId IS NULL OR @sqlObjectId IS NULL
	BEGIN
		DECLARE @errorMessage nvarchar(max)
		SET @errorMessage = 'The record source ' + @objectName + ' specified on this form does not exist.';
		THROW 50003, @errorMessage, 1;
	END

	DELETE FROM [AccessSystem].[FieldSchemaCache] WHERE 
		[ObjectId] = @accessObjectId

	IF @typeDescription IN ('U')
	BEGIN
		INSERT INTO [AccessSystem].[FieldSchemaCache]
			([ObjectId], [Name], [Type], [MaxLength], [IsNullable], [IsIdentity],  [Precision], [Scale], [ComputedValue], [DefaultValue], [IsPrimaryKey], [AccessProperties], [ExtendedAttributes])
		SELECT
			@accessObjectId AS [ObjectId], [Name], [Type], [MaxLength], [IsNullable], [IsIdentity], [Precision], [Scale], [ComputedValue], [DefaultValue], [IsPrimaryKey], [AccessProperties], [ExtendedAttributes]
		FROM
			[AccessSystem].[GetTableColumns](@accessObjectId, @sqlObjectId)
	END
	ELSE IF @typeDescription IN ('V', 'TF', 'IF') 	
	BEGIN
		INSERT INTO [AccessSystem].[FieldSchemaCache]
		([ObjectId], [Name], [Type], [MaxLength], [IsNullable], [ComputedValue], [Precision], [Scale], [DefaultValue], 
		 [QueryName], [QueryColumn], [Definition], [SimpleDefinition], [DependentOn], [IsUpdatable], [Key], [FKeyDetails], 
		 [BaseTable], [BaseColumn], [BaseAlias], [ParentTable], [ParentColumn], [AccessProperties], [ExtendedAttributes])
		SELECT 
			@accessObjectId AS [ObjectId],
			q.[QueryColumn] AS [Name],
			t.[name] AS [Type],
			c.[max_length] AS [MaxLength],
			c.[is_nullable] AS [IsNullable],
			ac.[ComputedValue] AS [ComputedValue],
			c.[precision] AS [Precision],
			c.[scale] AS [Scale],
			ac.[DefaultValue] AS [DefaultValue],
			q.[QueryName],
			q.[QueryColumn],
			q.[Definition],
			q.[SimpleDefinition],
			q.[DependentOn],
			q.[IsUpdatable]	 &	~c.[is_computed] AS [IsUpdatable],
			q.[Key],
			q.[FKeyDetails],
			q.[BaseTable],
			q.[BaseColumn],
			q.[BaseAlias],
			q.[ParentTable],
			q.[ParentColumn],
			ac.[Properties] AS [AccessProperties],
			ac.[ExtendedAttributes] AS [ExtendedAttributes]
		FROM 
			[AccessSystem].[QueryColumns] AS q
		LEFT OUTER JOIN
			sys.columns AS c
		ON
			c.object_id = OBJECT_ID('Access.' + q.ParentTable)
			AND c.Name = q.ParentColumn COLLATE CATALOG_DEFAULT
		INNER JOIN 
			sys.types AS t 
		ON 
			c.user_type_id = t.user_type_id
		LEFT OUTER JOIN
			[AccessSystem].[Objects] AS ao
		ON
			ao.[ObjectName] = q.[ParentTable] COLLATE CATALOG_DEFAULT
		LEFT OUTER JOIN
			[AccessSystem].[ColumnProperties] AS ac
		ON
			ao.[ID] = ac.[ObjectId]
		AND 
			ac.[ColumnName] =  q.[ParentColumn] COLLATE CATALOG_DEFAULT
		WHERE
			q.QueryName = @objectName  COLLATE CATALOG_DEFAULT

		AND (ao.[ObjectTypeNumber] = 100 OR ao.[ObjectTypeNumber] = 101 OR ao.[ID] IS NULL)
	END
	ELSE 
	BEGIN
		INSERT INTO [AccessSystem].[FieldSchemaCache]
		([ObjectId], [Name], [Type], [MaxLength], [IsNullable], [IsIdentity])
		SELECT
			@accessObjectId AS [ObjectId] , 
			c.[name] AS [Name],
			t.[name] AS [Type],
			c.[max_length] AS [MaxLength],
			c.[is_nullable] AS [IsNullable],
			c.[is_identity] AS [IsIdentity]
		FROM 
			sys.columns AS c
		INNER JOIN 
			sys.types AS t 
		ON 
			c.user_type_id = t.user_type_id
		WHERE 
			c.object_id = @sqlObjectId
	END

	DELETE FROM [AccessSystem].[RemotingSchemaCache] WHERE 
		[ObjectId] = @accessObjectId

	DECLARE @objectNames [AccessSystem].[ObjectNameList]
	INSERT INTO @objectNames (ObjectName, ObjectType) VALUES (@objectName, 100)

	INSERT INTO [AccessSystem].[RemotingSchemaCache] 
		([ObjectId], [DependentObjectId], [ObjectName], [Definition], [LinkedTable])
		SELECT @accessObjectId AS [ObjectId], [ID], [ObjectName], [Definition], [LinkedTable] 
		FROM [AccessSystem].[GetRemotingSchema] (@objectNames)
END
GO

CREATE PROCEDURE [AccessSystem].[UpdateRemotingSchemaCachePKInfo](
	@objectName nvarchar(128),
	@columnName nvarchar(128))
AS
BEGIN
	UPDATE 
		[AccessSystem].[GetFieldSchemaCache]
	SET 
		[IsIdentity] = 1, [IsPrimaryKey] = 1
	WHERE 
		[Name] = @columnName AND 
		[ObjectId] IN(
			SELECT 
				ID
			FROM 
				[AccessSystem].[ObjectSelect]
			WHERE 
				[ObjectName] = @objectName AND [ObjectTypeNumber] = 101)
END
GO

CREATE FUNCTION [AccessSystem].[GetParameterSchema](
	@objectName nvarchar(128))
RETURNS TABLE
AS
RETURN(
	SELECT
		p.[name] AS [Name],
		t.[name] AS [Type],
		p.[max_length] AS [MaxLength],
		p.[is_output] AS [IsOutput],
		p.[precision] AS [Precision],
		p.[scale] AS [Scale]
	FROM 
		sys.parameters p
	INNER JOIN 
		sys.types AS t
	ON 
		p.user_type_id = t.user_type_id
	WHERE
		p.object_id = OBJECT_ID('Access.' + @objectName)
)
GO

CREATE VIEW [AccessSystem].[GetRemotingSchemaCache]
AS
SELECT
	[AccessSystem].[RemotingSchemaCache].[DependentObjectId],
	[AccessSystem].[Objects].[ObjectName] AS DependentObjectName,
	[AccessSystem].[RemotingSchemaCache].[ObjectName],
	[AccessSystem].[RemotingSchemaCache].[Definition],
	[AccessSystem].[RemotingSchemaCache].[LinkedTable]
FROM
	[AccessSystem].[RemotingSchemaCache]
INNER JOIN
	[AccessSystem].[Objects] 
ON 
	[AccessSystem].[Objects].[ID] = [AccessSystem].[RemotingSchemaCache].[ObjectId]
WHERE
	[AccessSystem].[Objects].[ObjectTypeNumber] IN (100, 101)
GO

CREATE VIEW [AccessSystem].[GetFieldSchemaCache]
AS
SELECT
	[AccessSystem].[FieldSchemaCache].[ObjectId],
	[AccessSystem].[Objects].[ObjectName],
	[AccessSystem].[FieldSchemaCache].[Name],
	[AccessSystem].[FieldSchemaCache].[Type],
	[AccessSystem].[FieldSchemaCache].[MaxLength],
	[AccessSystem].[FieldSchemaCache].[IsNullable],
	[AccessSystem].[FieldSchemaCache].[IsIdentity],
	[AccessSystem].[FieldSchemaCache].[Precision],
	[AccessSystem].[FieldSchemaCache].[Scale],
	[AccessSystem].[FieldSchemaCache].[ComputedValue],
	[AccessSystem].[FieldSchemaCache].[DefaultValue],
	[AccessSystem].[FieldSchemaCache].[IsPrimaryKey],
	[AccessSystem].[FieldSchemaCache].[AccessProperties],
	[AccessSystem].[FieldSchemaCache].[ExtendedAttributes],
	[AccessSystem].[FieldSchemaCache].[QueryName],
	[AccessSystem].[FieldSchemaCache].[QueryColumn],
	[AccessSystem].[FieldSchemaCache].[Definition],
	[AccessSystem].[FieldSchemaCache].[SimpleDefinition],
	[AccessSystem].[FieldSchemaCache].[DependentOn],
	[AccessSystem].[FieldSchemaCache].[IsUpdatable],
	[AccessSystem].[FieldSchemaCache].[Key],
	[AccessSystem].[FieldSchemaCache].[FKeyDetails],
	[AccessSystem].[FieldSchemaCache].[BaseTable],
	[AccessSystem].[FieldSchemaCache].[BaseColumn],
	[AccessSystem].[FieldSchemaCache].[BaseAlias],
	[AccessSystem].[FieldSchemaCache].[ParentTable],
	[AccessSystem].[FieldSchemaCache].[ParentColumn]
FROM
	[AccessSystem].[Objects]
INNER JOIN
	[AccessSystem].[FieldSchemaCache] 
ON 
	[AccessSystem].[Objects].[ID] = [AccessSystem].[FieldSchemaCache].[ObjectId]
WHERE
	[ObjectTypeNumber] IN (100, 101)
GO

EXEC [AccessSystem].[UpdateSchemaCaches] 'Trace'
GO

CREATE FUNCTION [Access].[ExistInvalidEmailAddresses?] ( @emailAddresses NVARCHAR(MAX) )
RETURNS BIT
AS
BEGIN

DECLARE @existInvalidEmail BIT
DECLARE @email NVARCHAR(255)
DECLARE @pos INT

SET @existInvalidEmail = 0

WHILE LEN(@emailAddresses) > 0
BEGIN
	SELECT @pos  = CHARINDEX(';', @emailAddresses)

	IF @pos = 0
		SELECT @pos = LEN(@emailAddresses)

	SELECT @email = SUBSTRING(@emailAddresses, 1, @pos-1)

	-- check if email is valid
	-- if it is invalid, then set the flag and return
	IF (@email <> '' AND @email NOT LIKE '_%@__%.__%')
		SET @existInvalidEmail = 1  

	IF @existInvalidEmail = 1
		RETURN @existInvalidEmail

	SELECT @emailAddresses = SUBSTRING(@emailAddresses, @pos+1, LEN(@emailAddresses)-@pos)
END

RETURN @existInvalidEmail
END

GO

CREATE TRIGGER [Access].[_dm_ActionEventArguments?_AFTER_INSERT]
   ON  [Access].[ActionEventArguments?]
   AFTER INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
	DECLARE @_dm_temp_dummy Int

	DECLARE @_dm_key NVarChar(100)
	DECLARE @_dm_value NVarChar(max)
	DECLARE @_dm_datatype int
	DECLARE _dm_cur1 CURSOR LOCAL STATIC FOR 
		SELECT [Key], [Value], [DataType] FROM [INSERTED]

	OPEN _dm_cur1

	FETCH NEXT FROM
		_dm_cur1
	INTO
		@_dm_key,
		@_dm_value,
		@_dm_datatype
	WHILE @@FETCH_STATUS = 0
	BEGIN
		IF @_dm_datatype = 0
		BEGIN
			IF [Access].[ExistInvalidEmailAddresses?](@_dm_value) = 1
			BEGIN
				DECLARE @errorMessage nvarchar(max)
				SET @errorMessage = N'"' + @_dm_value + N'" contains invalid email addresses in "' + @_dm_key + N'" field.';
				THROW 50010, @errorMessage, 1;
			END
		END

		FETCH NEXT FROM
			_dm_cur1
		INTO
			@_dm_key,
			@_dm_value,
			@_dm_datatype
	END
	CLOSE _dm_cur1
	DEALLOCATE _dm_cur1
END
GO

CREATE PROCEDURE [AccessSystem].[GetEntityTypeMetadata]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT
		[ID],
		'Access' AS [SchemaName],
		[ObjectName]  COLLATE DATABASE_DEFAULT AS ObjectName,
		[ObjectTypeNumber],
		[Description],
		[Definition],
		[OrderBy],
		[LastModified],
		[CreatedBy],
		[ModifiedBy],
		[ParentId],
		[Attachment],
		[FilePath],
		[ContentType],
		[Contents],
		[TypeDescription],
		[LastModifiedInSQL],
		[SqlObjectId]
	FROM 
		[AccessSystem].[ObjectSelect]
	WHERE [ObjectTypeNumber] = 100	AND
		([TypeDescription] in ('U', 'V'))
	UNION
	SELECT
		st.object_id [ID],
		ss.name AS [SchemaName],
		st.name COLLATE DATABASE_DEFAULT [ObjectName],
		100 AS ObjectTypeNumber,
		NULL AS Description,
		NULL AS Definition,
		NULL AS OrderBy,
		CAST(st.modify_date as VARCHAR) AS LastModified,
		NULL AS CreatedBy,
		NULL AS ModifiedBy,
		NULL AS ParentId,
		NULL AS Attachment,
		NULL AS FilePath,
		NULL AS ContentType,
		NULL AS Contents,
		NULL AS TypeDescription,
		CAST(st.modify_date as VARCHAR) AS LastModifiedInSQL,
		st.object_id AS [SqlObjectId]
	FROM sys.tables AS st, sys.schemas AS ss
	WHERE st.schema_id = ss.schema_id AND ss.name = 'AccessExternal'
	ORDER BY
		[ParentId], [ID]

	SELECT
		mvr.[ObjectId] AS [SourceID],
		'Access' AS [SourceSchema],
		so.[ObjectName] AS [SourceName],
		mvr.[ColumnName] As [SourceColumnName],
		SCHEMA_NAME(st.[schema_id]) AS [TargetSchema],
		st.[name] AS [TargetName],
		mvr.[TargetColumnName] AS [TargetColumnName],
		mvr.[MappingTableName] AS [MappingTableName]
	FROM
		[AccessSystem].[MultipleValueMappingRelationship] AS mvr
	INNER JOIN [AccessSystem].[Objects] AS so ON mvr.[ObjectId] = so.[ID]
	INNER JOIN sys.tables AS st ON mvr.[TargetSqlObjectId] = st.[object_id]
	ORDER BY mvr.[ObjectId]

	SELECT
		os.Id AS ObjectId,
		os.SqlObjectId,
		os.ObjectName COLLATE DATABASE_DEFAULT AS ObjectName,
		[Name] COLLATE DATABASE_DEFAULT AS Name,
		[Type],
		[MaxLength],
		[Precision],
		[Scale],
		[IsNullable],
		[IsIdentity],
		[ComputedValue],
		[DefaultValue],
		[IsPrimaryKey],
		[AccessProperties],
		[ExtendedAttributes],
		[SqlColumnId]
	FROM
		[AccessSystem].[ObjectSelect] AS os
	CROSS APPLY 
		[AccessSystem].[GetTableColumns](os.ID, os.SqlObjectId) AS gtc
	WHERE os.[ObjectTypeNumber] = 100  AND
		(os.[TypeDescription] in ('U', 'V'))
	UNION
	SELECT
		st.object_id AS ObjectId,
		st.object_id AS SqlObjectId,
		st.name COLLATE DATABASE_DEFAULT AS ObjectName,
		sc.name COLLATE DATABASE_DEFAULT AS Name, 
		(SELECT isc.DATA_TYPE FROM information_schema.columns AS isc WHERE isc.TABLE_NAME=st.name AND isc.COLUMN_NAME = sc.name) AS Type,
		sc.max_length AS MaxLength,
		sc.precision AS Precision,
		sc.scale AS Scale,
		sc.is_nullable AS IsNullable,
		sc.is_identity AS IsIdentity,
		NULL AS ComputedValue,
		NULL AS DefaultValue,
		NULL AS IsPrimaryKey,
		NULL AS AccessProperties,
		NULL AS ExtendedAttributes,
		sc.column_id AS SqlColumnId
	FROM sys.tables AS st, sys.schemas AS ss, sys.columns AS sc 
	WHERE st.schema_id = ss.schema_id AND ss.name = 'AccessExternal' AND sc.object_id = st.object_id
	ORDER BY SqlObjectId

END
GO

CREATE PROCEDURE [AccessSystem].[GetColumnTypeName]
	@schemaName nvarchar(255),
	@tableName nvarchar(255),
	@columnName nvarchar(255),
	@columnTypeName nvarchar(128) OUTPUT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT
		@columnTypeName = stype.name
	FROM
		sys.types AS stype
	INNER JOIN sys.columns AS sc ON sc.system_type_id = stype.system_type_id AND sc.user_type_id = stype.user_type_id
	INNER JOIN sys.tables AS st ON st.object_id = sc.object_id
	WHERE SCHEMA_NAME(st.schema_id) = @schemaName AND st.name = @tableName AND sc.name = @columnName
END
GO

CREATE PROCEDURE [AccessSystem].[CreateMultipleValueLookupMapping]
	@newTableName nvarchar(255),
	@sourceName nvarchar(255),
	@sourceColumnName nvarchar(255),
	@targetSchema nvarchar(255),
	@targetName nvarchar(255),
	@targetColumnName nvarchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	-- Insert a record into [AccessSystem].[MultipleValueMappingRelationship]
	-- MultipleValueMappingRelationship can verify the source column has already been mapped with other or not.
	DECLARE @sourceObjectId int
	DECLARE @targetSqlObjectId int

	SELECT @sourceObjectId = [ID] FROM [AccessSystem].[Objects] WHERE [ObjectName] = @sourceName AND [ObjectTypeNumber]=100
	SELECT 
		@targetSqlObjectId = st.[object_id] 
	FROM sys.tables AS st 
	WHERE st.[name] = @targetName AND SCHEMA_NAME(st.[schema_id]) = @targetSchema

	INSERT INTO [AccessSystem].[MultipleValueMappingRelationship] (
		[ObjectId],
		[ColumnName],
		[TargetSqlObjectId],
		[TargetColumnName],
		[MappingTableName])
	VALUES (
		@sourceObjectId,
		@sourceColumnName,
		@targetSqlObjectId,
		@targetColumnName,
		@newTableName
	)

	-- Create a new lookup mapping table
	DECLARE @sourceColumnType nvarchar(128)
	DECLARE @targetColumnType nvarchar(128)
	DECLARE @newSourceColumnName nvarchar(255)
	DECLARE @newTargetColumnName nvarchar(255)
	DECLARE @CreateSQLString NVARCHAR(MAX)
	DECLARE @AlterSQLString NVARCHAR(MAX)

	SET @newSourceColumnName = '#' + @sourceName
	SET @newTargetColumnName = @targetName + '#';

	EXEC [AccessSystem].[GetColumnTypeName] N'Access', @sourceName, @sourceColumnName, @sourceColumnType OUTPUT
	EXEC [AccessSystem].[GetColumnTypeName] @targetSchema, @targetName, @targetColumnName, @targetColumnType OUTPUT

	SET @CreateSQLString = 
	N'CREATE TABLE [Access].[' + @newTableName + N'](' +
	 				 @newSourceColumnName + N' int NOT NULL, ' + 
					 N'Ordinal int NOT NULL, ' +
					 @newTargetColumnName + N' ' + @targetColumnType + N' NOT NULL)'
	EXEC (@CreateSQLString)

	SET @AlterSQLString = 
	N'ALTER TABLE [Access].[' + @newTableName + N'] ADD CONSTRAINT PK_' + @newTableName + N' PRIMARY KEY(' + @newSourceColumnName + N', Ordinal)'

	-- We need enable the following constraints if we want to make SQL Server to verify the lookupping. But it may need to ask the input value be primary field value from client.
	-- ALTER TABLE [Access].[' + @newTableName + N'] ADD CONSTRAINT FK_' + @newSourceColumnName + N' FOREIGN KEY(' + @newSourceColumnName + N') REFERENCES ' + N'[Access].[' + @sourceName + N'](' + @sourceColumnName + N') ON DELETE CASCADE
	-- ALTER TABLE [Access].[' + @newTableName + N'] ADD CONSTRAINT FK_' + @newTargetColumnName + N' FOREIGN KEY(' + @newTargetColumnName + N') REFERENCES ' + N'[' + @targetSchema + N'].[' + @targetName + N'](' + @targetColumnName + N') ON DELETE CASCADE
	EXEC (@AlterSQLString)
END
GO

CREATE PROCEDURE [AccessSystem].[InsertExternalDataSource]
	@sourceName nvarchar(255),
	@sourceUri nvarchar(max),
	@sourceType nvarchar(255)	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	if (NOT EXISTS(select [ID] from [AccessSystem].[ExternalDataSource] where [SourceUri] = @sourceUri AND [SourceType] = @sourceType))
	BEGIN
		INSERT INTO [AccessSystem].[ExternalDataSource]
				([SourceName]
				,[SourceUri]
				,[SourceType])
		VALUES
				(@sourceName
				,@sourceUri
				,@sourceType)
	END
END
GO

CREATE PROCEDURE [AccessSystem].[InsertOneAccessScope]
	@resourceAppID nvarchar(255),
	@accessScopeID nvarchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	if (NOT EXISTS(SELECT [ID] FROM [AccessSystem].[ResourceAccessScopeInfo] WHERE [ResourceAppID] = @resourceAppID AND [AccessScopeID] = @accessScopeID))
	BEGIN
		INSERT INTO [AccessSystem].[ResourceAccessScopeInfo]
				([ResourceAppID]
				,[AccessScopeID])
		VALUES
				(@resourceAppID
				,@accessScopeID)
	END
END
GO

CREATE PROCEDURE [AccessSystem].[DeleteAccessScopes]
	@deleteAll bit = 0,
	@resourceAppID nvarchar(255),
	@accessScopeID nvarchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF (@deleteAll = 1)
	BEGIN
		DELETE FROM [AccessSystem].[ResourceAccessScopeInfo]
	END
	ELSE
	BEGIN
		IF (@accessScopeID IS NULL)
		BEGIN
			DELETE FROM [AccessSystem].[ResourceAccessScopeInfo] WHERE [ResourceAppID] = @resourceAppID
		END
		ELSE
		BEGIN
			DELETE FROM [AccessSystem].[ResourceAccessScopeInfo] WHERE [ResourceAppID] = @resourceAppID AND [AccessScopeID] = @accessScopeID
		END
	END
END
GO

CREATE PROCEDURE [AccessSystem].[GetAccessScopes]
	@resourceAppID nvarchar(255),
	@accessScopeID nvarchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    IF (@resourceAppID IS NULL)
	BEGIN
		SELECT [ResourceAppID], [AccessScopeID] FROM [AccessSystem].[ResourceAccessScopeInfo] ORDER BY [ResourceAppID]
	END
	ELSE
	BEGIN
		IF (@accessScopeID IS NULL)
		BEGIN
			SELECT [ResourceAppID], [AccessScopeID] FROM [AccessSystem].[ResourceAccessScopeInfo] WHERE [ResourceAppID] = @resourceAppID ORDER BY [ResourceAppID]
		END
		ELSE
		BEGIN
			SELECT [ResourceAppID], [AccessScopeID] FROM [AccessSystem].[ResourceAccessScopeInfo] WHERE [ResourceAppID] = @resourceAppID AND [AccessScopeID] = @accessScopeID ORDER BY [ResourceAppID]
		END
	END
END
GO

CREATE PROCEDURE [AccessSystem].[UpdateOAuthTokenInfo]
	@userID nvarchar(255),
	@resourceUrl nvarchar(max),
	@accessTokenExpiresOn datetime2,
	@tokenID nvarchar(255),
	@encryptedAccessToken nvarchar(max),
	@encryptedRefreshToken nvarchar(max)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	if (NOT EXISTS(SELECT [ID] FROM [AccessSystem].[OAuthAccessInfo] WHERE [UserID] = @userID AND [ResourceUrl] = @resourceUrl))
	BEGIN
		INSERT INTO [AccessSystem].[OAuthAccessInfo]
				([UserID]
				,[ResourceUrl]
				,[AccessTokenExpiresOn]
				,[TokenID]
				,[EncryptedAccessToken]
				,[EncryptedRefreshToken])
		VALUES
				(@userID
				,@resourceUrl
				,@accessTokenExpiresOn
				,@tokenID
				,@encryptedAccessToken
				,@encryptedRefreshToken)
	END
	else
	BEGIN
		UPDATE 
			[AccessSystem].[OAuthAccessInfo] 
		SET 
			[AccessTokenExpiresOn] = @accessTokenExpiresOn, [TokenID] = @tokenID, [EncryptedAccessToken] = @encryptedAccessToken, [EncryptedRefreshToken] = @encryptedRefreshToken
		WHERE
			[UserID] = @userID AND [ResourceUrl] = @resourceUrl
	END
END
GO

CREATE PROCEDURE [AccessSystem].[DeleteOAuthTokenInfo]
	@deleteAll bit = 0,
	@userID nvarchar(255),
	@resourceUrl nvarchar(max)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF (@deleteAll = 1)
	BEGIN
		DELETE FROM [AccessSystem].[OAuthAccessInfo]
	END
	ELSE
	BEGIN
		IF (@resourceUrl IS NULL)
		BEGIN
			DELETE FROM [AccessSystem].[OAuthAccessInfo] WHERE [UserID] = @userID
		END
		ELSE
		BEGIN
			DELETE FROM [AccessSystem].[OAuthAccessInfo] WHERE [UserID] = @userID AND [ResourceUrl] = @resourceUrl
		END
	END
END
GO

CREATE PROCEDURE [AccessSystem].[GetAccessTokenInfo]
	@userID nvarchar(255),
	@resourceUrl nvarchar(max)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT	[UserID]
			,[ResourceUrl]
			,[AccessTokenExpiresOn]
			,[TokenID]
			,[EncryptedAccessToken]
			,[EncryptedRefreshToken]
	FROM [AccessSystem].[OAuthAccessInfo]
	WHERE 
		[UserID] = @userID AND [ResourceUrl] = @resourceUrl

END
GO

GO

CREATE TYPE [AccessSystem].[TimeZoneDefinitions] AS TABLE
(
	[ModifiedOn] datetime2 NULL,
	[TimeZoneCode] int NOT NULL,
	[OrganizationId] uniqueidentifier NULL,
	[TimeZoneDefinitionId] uniqueidentifier NOT NULL,
	[CreatedOn] datetime2 NULL,
	[Bias] int NULL,
	[DaylightName] nvarchar(100) NULL,
	[CreatedBy] uniqueidentifier NULL,
	[UserInterfaceName] nvarchar(100) NOT NULL,
	[StandardName] nvarchar(100) NOT NULL,
	[ModifiedBy] uniqueidentifier NULL,
	[CreatedOnBehalfBy] uniqueidentifier NULL,
	[ModifiedOnBehalfBy] uniqueidentifier NULL
);
GO

CREATE TYPE [AccessSystem].[TimeZoneRules] AS TABLE
(
	[ModifiedBy] uniqueidentifier NULL,
	[StandardDay] int NOT NULL,
	[ModifiedOn] datetime2 NULL,
	[StandardMinute] int NOT NULL,
	[StandardBias] int NOT NULL,
	[StandardYear] int NOT NULL,
	[DaylightMonth] int NOT NULL,
	[StandardDayOfWeek] int NOT NULL,
	[DaylightSecond] int NOT NULL,
	[Bias] int NOT NULL,
	[TimeZoneRuleVersionNumber] int NOT NULL,
	[DaylightBias] int NOT NULL,
	[StandardMonth] int NOT NULL,
	[EffectiveDateTime] datetime2 NOT NULL,
	[CreatedBy] uniqueidentifier NULL,
	[DaylightHour] int NOT NULL,
	[StandardHour] int NOT NULL,
	[CreatedOn] datetime2 NULL,
	[DaylightYear] int NOT NULL,
	[StandardSecond] int NOT NULL,
	[DaylightMinute] int NOT NULL,
	[TimeZoneDefinitionId] uniqueidentifier NOT NULL,
	[DaylightDayOfWeek] int NOT NULL,
	[TimeZoneRuleId] uniqueidentifier NOT NULL,
	[DaylightDay] int NOT NULL,
	[OrganizationId] uniqueidentifier NULL,
	[ModifiedOnBehalfBy] uniqueidentifier NULL,
	[CreatedOnBehalfBy] uniqueidentifier NULL
);
GO

CREATE TABLE [AccessSystem].[TimeZoneDefinitionBase](
	[ModifiedOn] datetime2 NULL,
	[TimeZoneCode] int NOT NULL,
	[OrganizationId] uniqueidentifier NULL,
	[TimeZoneDefinitionId] uniqueidentifier NOT NULL,
	[CreatedOn] datetime2 NULL,
	[Bias] int NULL,
	[DaylightName] nvarchar(100) NULL,
	[CreatedBy] uniqueidentifier NULL,
	[UserInterfaceName] nvarchar(100) NOT NULL,
	[StandardName] nvarchar(100) NOT NULL,
	[ModifiedBy] uniqueidentifier NULL,
	[CreatedOnBehalfBy] uniqueidentifier NULL,
	[ModifiedOnBehalfBy] uniqueidentifier NULL
);
GO
ALTER TABLE [AccessSystem].[TimeZoneDefinitionBase] ADD CONSTRAINT PK_TimeZoneDefinitionBase_TimeZoneDefinitionId PRIMARY KEY ([TimeZoneDefinitionId] ASC)
GO

CREATE TABLE [AccessSystem].[TimeZoneRuleBase](
	[ModifiedBy] uniqueidentifier NULL,
	[StandardDay] int NOT NULL,
	[ModifiedOn] datetime2 NULL,
	[StandardMinute] int NOT NULL,
	[StandardBias] int NOT NULL,
	[StandardYear] int NOT NULL,
	[DaylightMonth] int NOT NULL,
	[StandardDayOfWeek] int NOT NULL,
	[DaylightSecond] int NOT NULL,
	[Bias] int NOT NULL,
	[TimeZoneRuleVersionNumber] int NOT NULL,
	[DaylightBias] int NOT NULL,
	[StandardMonth] int NOT NULL,
	[EffectiveDateTime] datetime2 NOT NULL,
	[CreatedBy] uniqueidentifier NULL,
	[DaylightHour] int NOT NULL,
	[StandardHour] int NOT NULL,
	[CreatedOn] datetime2 NULL,
	[DaylightYear] int NOT NULL,
	[StandardSecond] int NOT NULL,
	[DaylightMinute] int NOT NULL,
	[TimeZoneDefinitionId] uniqueidentifier NOT NULL,
	[DaylightDayOfWeek] int NOT NULL,
	[TimeZoneRuleId] uniqueidentifier NOT NULL,
	[DaylightDay] int NOT NULL,
	[OrganizationId] uniqueidentifier NULL,
	[ModifiedOnBehalfBy] uniqueidentifier NULL,
	[CreatedOnBehalfBy] uniqueidentifier NULL
);
GO
ALTER TABLE [AccessSystem].[TimeZoneRuleBase] ADD CONSTRAINT PK_TimeZoneRuleBase_TimeZoneRuleId PRIMARY KEY ([TimeZoneRuleId] ASC)
GO

ALTER TABLE [AccessSystem].[TimeZoneRuleBase] ADD CONSTRAINT [FK_TimeZoneRuleBase] FOREIGN KEY([TimeZoneDefinitionId]) REFERENCES [AccessSystem].[TimeZoneDefinitionBase] ([TimeZoneDefinitionId])
GO

ALTER TABLE [AccessSystem].[TimeZoneRuleBase] CHECK CONSTRAINT [FK_TimeZoneRuleBase]
GO

GO

CREATE PROCEDURE [AccessSystem].[PopulateTimeZoneData]
	@Definitions [AccessSystem].[TimeZoneDefinitions] READONLY,
	@Rules [AccessSystem].[TimeZoneRules] READONLY
	AS
	BEGIN
		SET NOCOUNT ON
		INSERT INTO [AccessSystem].[TimeZoneDefinitionBase]
			SELECT
				[ModifiedOn],
				[TimeZoneCode],
				[OrganizationId],
				[TimeZoneDefinitionId],
				[CreatedOn],
				[Bias],
				[DaylightName],
				[CreatedBy],
				[UserInterfaceName],
				[StandardName],
				[ModifiedBy],
				[CreatedOnBehalfBy],
				[ModifiedOnBehalfBy]
			FROM
				@Definitions;

		INSERT INTO [AccessSystem].[TimeZoneRuleBase]
			SELECT
				[ModifiedBy],
				[StandardDay],
				[ModifiedOn],
				[StandardMinute],
				[StandardBias],
				[StandardYear],
				[DaylightMonth],
				[StandardDayOfWeek],
				[DaylightSecond],
				[Bias],
				[TimeZoneRuleVersionNumber],
				[DaylightBias],
				[StandardMonth],
				[EffectiveDateTime],
				[CreatedBy],
				[DaylightHour],
				[StandardHour],
				[CreatedOn],
				[DaylightYear],
				[StandardSecond],
				[DaylightMinute],
				[TimeZoneDefinitionId],
				[DaylightDayOfWeek],
				[TimeZoneRuleId],
				[DaylightDay],
				[OrganizationId],
				[ModifiedOnBehalfBy],
				[CreatedOnBehalfBy]
			FROM
				@Rules
	END
GO

CREATE FUNCTION [AccessSystem].[FirstDayOfMonth] ( 
  @Date     datetime2(3),
  @Month	int
)
RETURNS datetime2(3)
AS
BEGIN
  DECLARE @Result datetime2(3)
  SET @Result = DATEADD( day, 1 - DATEPART( day, @Date ), @Date )
  IF DATEPART( month, @Result ) <> DATEPART( month, @Date ) 
    SET @Result = NULL
  SET @Result = DATEADD( mm, @Month - DATEPART(mm, @Result), @Result)
  RETURN (CONVERT(datetime2(3), CONVERT(nvarchar, @Result, 112)))
END
GO

CREATE FUNCTION [AccessSystem].[GetCutoverTime](
	@CurrentTime datetime2(3), 
	@Year int, 
	@Month int,
	@Day int,
	@Hour int,
	@Minute int,
	@Second int,
	@Milliseconds int,
	@Weekday int)
RETURNS datetime2(3)
AS
BEGIN
	DECLARE @DateCutover datetime2(3)
	IF (@Year <> 0)
		RETURN NULL ---raiseerror here

	DECLARE @WorkingTime datetime2(3)
	DECLARE @ScratchTime datetime2(3)
	DECLARE @BestWeekdayDate int
	DECLARE @WorkingWeekdayNumber int
	DECLARE @TargetWeekdayNumber int
	DECLARE @TargetYear int
	DECLARE @TargetMonth int
	DECLARE @TargetWeekday int     -- range [0..6] == [Sunday..Saturday]

-- The time is a day in the month style time
--
--   the convention is the Day is 1-5 specifying 1st, 2nd... Last
--   day within the month. The day is WeekDay.
--

--        
--        Compute the target month and year
--        

        SET @TargetWeekdayNumber = @Day;
        IF ( @TargetWeekdayNumber > 5 or @TargetWeekdayNumber = 0 ) 
	BEGIN
            RETURN null ---raise error here
	END

        SET @TargetWeekday = @Weekday
        SET @TargetMonth = @Month
        SET @TargetYear = DATEPART(yy, @CurrentTime)

        SET @BestWeekdayDate = 0

	SET @WorkingTime = AccessSystem.FirstDayOfMonth(@CurrentTime, @TargetMonth)
	SET @WorkingTime = DATEADD(hh, @Hour, @WorkingTime)
	SET @WorkingTime = DATEADD(mi, @Minute, @WorkingTime)
	SET @WorkingTime = DATEADD(ss, @Second, @WorkingTime)
	SET @WorkingTime = DATEADD(ms, @Milliseconds, @WorkingTime)

	SET @ScratchTime = @WorkingTime

---	RETURN @WorkingTime

--        
--        Compute bias to target weekday
--        
        IF ( AccessSystem.NTDayOfWeek( @ScratchTime) > @TargetWeekday ) 
	BEGIN
            SET @WorkingTime = DATEADD(dd, (7-(AccessSystem.NTDayOfWeek(@ScratchTime) - @TargetWeekday)), @WorkingTime)
        END
        ELSE IF ( AccessSystem.NTDayOfWeek(@ScratchTime) < @TargetWeekday ) 
	BEGIN
            SET @WorkingTime = DATEADD(dd, @TargetWeekday - AccessSystem.NTDayOfWeek(@ScratchTime), @WorkingTime)
        END

---	RETURN @WorkingTime

--        
--         We are now at the first weekday that matches our target weekday
--        

        SET @BestWeekdayDate = DATEPART(dd, @WorkingTime)
        SET @WorkingWeekdayNumber = 1

--        
--         Keep going one week at a time until we either pass the
--         target weekday, or we match exactly
--        
	SET @ScratchTime = @WorkingTime
---	RETURN @ScratchTime

        while ( @WorkingWeekdayNumber < @TargetWeekdayNumber ) 
	BEGIN
            SET @WorkingTime = DATEADD(dd, 7, @WorkingTime)
	    IF (DATEPART(mm, @WorkingTime) <> DATEPART(mm, @ScratchTime))
		break;
	    SET @ScratchTime = @WorkingTime
            SET @WorkingWeekdayNumber = @WorkingWeekdayNumber + 1
        END

        RETURN @ScratchTime  
END
GO

CREATE FUNCTION [AccessSystem].[NTDayOfWeek](@Date datetime2(3))
RETURNS int
AS
BEGIN
	RETURN (DATEPART(dw, @Date) + @@DATEFIRST -1) % 7

END
GO

CREATE FUNCTION [AccessSystem].[TzSpecificLocalTimeToUTC](
	@LocalTime  datetime2(3),
	@Bias int,
	@DaylightBias int,
	@DaylightYear int, 
	@DaylightMonth int,
	@DaylightDay int,
	@DaylightHour int,
	@DaylightMinute int,
	@DaylightSecond int,
	@DaylightMilliseconds int,
	@DaylightWeekday int,
	@StandardBias int,
	@StandardYear int, 
	@StandardMonth int,
	@StandardDay int,
	@StandardHour int,
	@StandardMinute int,
	@StandardSecond int,
	@StandardMilliseconds int,
	@StandardWeekday int )
RETURNS datetime2(3)
AS
BEGIN

    DECLARE @TimeZoneBias int
    DECLARE @NewTimeZoneBias int
    DECLARE @LocalCustomBias int
    DECLARE @StandardTime datetime2(3)
    DECLARE @DaylightTime datetime2(3)
    DECLARE @ComputedUniversalTime datetime2(3)
    DECLARE @bDaylightTimeZone bit

--    
--    
--    

    SET @NewTimeZoneBias = @Bias

--    
--    
--    

    IF ( @StandardMonth <> 0 AND @DaylightMonth <>0 )
	BEGIN

--        
--        
--        
--        
--        

        SET @StandardTime = AccessSystem.GetCutoverTime(	@LocalTime,
												@StandardYear, 
												@StandardMonth,
												@StandardDay,
												@StandardHour,
												@StandardMinute,
												@StandardSecond,
												@StandardMilliseconds,
												@StandardWeekday)

		IF ( @StandardTime is NULL)
		BEGIN
			RETURN NULL --- raise error here
		END

        SET @DaylightTime = AccessSystem.GetCutoverTime(	@LocalTime,
												@DaylightYear, 
												@DaylightMonth,
												@DaylightDay,
												@DaylightHour,
												@DaylightMinute,
												@DaylightSecond,
												@DaylightMilliseconds,
												@DaylightWeekday)

		IF ( @DaylightTime is NULL)
		BEGIN
			RETURN NULL --- raise error here
		END

--        
--        
--        
--        

        IF ( @DaylightTime < @StandardTime ) 
		BEGIN

--            
--            
--            
--            

            IF ( ( @LocalTime >= @DaylightTime) AND
                 ( @LocalTime <  @StandardTime) ) 
			BEGIN
                SET @bDaylightTimeZone = 1
            END
            ELSE 
			BEGIN
                SET @bDaylightTimeZone = 0
            END
        END
        ELSE 
		BEGIN

--            
--            
--            
--            

            IF ( (@LocalTime >= @StandardTime ) AND
                 (@LocalTime <  @DaylightTime ) )
			BEGIN
				SET @bDaylightTimeZone = 0
			END
            ELSE 
			BEGIN
				SET @bDaylightTimeZone = 1
            END
        END

--        
--        
--        
--        

		IF ( @bDaylightTimeZone = 1)
		BEGIN
	        SET @LocalCustomBias = @DaylightBias
		END
		ELSE
		BEGIN
			SET @LocalCustomBias = @StandardBias;
		END

        SET @TimeZoneBias = @NewTimeZoneBias + @LocalCustomBias
    END
    ELSE 
	BEGIN
        SET @TimeZoneBias = @NewTimeZoneBias
    END

    SET @ComputedUniversalTime = DATEADD(mi, @TimeZoneBias, @LocalTime)

    RETURN @ComputedUniversalTime
END
GO

CREATE FUNCTION [AccessSystem].[UTCToLocalTime](	@UTCTime  datetime2(3) )
RETURNS datetime2(3)
AS
BEGIN
	DECLARE @timezonecode 	int
	DECLARE @ResultDateTime datetime2(3)

	-- Access only uses a single time zone, ID = 0
	SET @timezonecode = 0

	SELECT @ResultDateTime = AccessSystem.UTCToTzCodeSpecificLocalTime(@UTCTime,
						@timezonecode)

	RETURN @ResultDateTime

END
GO

CREATE FUNCTION [AccessSystem].[UTCToTzCodeSpecificLocalTime](	@UTCTime  datetime2(3), @timezonecode int )
RETURNS datetime2(3)
AS
BEGIN
	DECLARE @Bias 	int
	DECLARE @DaylightBias 	int
	DECLARE @DaylightYear 	int
	DECLARE @DaylightMonth 	int
	DECLARE @DaylightDay 	int
	DECLARE @DaylightHour	int
	DECLARE @DaylightMinute	int
	DECLARE	@DaylightSecond	int
	DECLARE @DaylightMilliseconds int
	DECLARE @DaylightWeekday 	int
	DECLARE @StandardBias 	int
	DECLARE @StandardYear 	int
	DECLARE	@StandardMonth 	int
	DECLARE @StandardDay 	int
	DECLARE @StandardHour 	int
	DECLARE @StandardMinute int
	DECLARE @StandardSecond int
	DECLARE @StandardMilliseconds int
	DECLARE @StandardWeekday int 
	DECLARE @EffectiveDateTime datetime2(3)
	DECLARE @ResultDateTime datetime2(3)
	DECLARE @FuzzySearchDateTime datetime2(3)

	SET @DaylightMilliseconds = 0
	SET @StandardMilliseconds = 0

	IF @UTCTime <= '1/2/1900'
	BEGIN
		RETURN @UTCTime
	END

	SELECT @FuzzySearchDateTime = DATEADD(day, 1, @UTCTime)

	SELECT top 1 @Bias = r.Bias, 
		@DaylightBias = r.DaylightBias,
		@DaylightYear = r.DaylightYear,
		@DaylightMonth = r.DaylightMonth,
		@DaylightDay = r.DaylightDay,
		@DaylightHour = r.DaylightHour,
		@DaylightMinute = r.DaylightMinute,
		@DaylightSecond = r.DaylightSecond,
		@DaylightWeekday = r.DaylightDayOfWeek,
		@StandardBias = r.StandardBias,
		@StandardYear = r.StandardYear,
		@StandardMonth = r.StandardMonth,
		@StandardDay = r.StandardDay,
		@StandardHour = r.StandardHour,
		@StandardMinute = r.StandardMinute,
		@StandardSecond = r.StandardSecond,
		@StandardWeekday = r.StandardDayOfWeek,
		@EffectiveDateTime = r.EffectiveDateTime
	FROM [AccessSystem].[TimeZoneRuleBase] AS r
	JOIN [AccessSystem].[TimeZoneDefinitionBase] AS d ON d.TimeZoneDefinitionId = r.TimeZoneDefinitionId
	WHERE r.EffectiveDateTime <= @FuzzySearchDateTime AND d.TimeZoneCode = @timezonecode

	ORDER BY r.TimeZoneRuleVersionNumber DESC, r.EffectiveDateTime DESC

	SELECT @ResultDateTime = AccessSystem.UTCToTzSpecificLocalTime(@UTCTime,
						@Bias,
						@DaylightBias,
						@DaylightYear, 
						@DaylightMonth,
						@DaylightDay,
						@DaylightHour,
						@DaylightMinute,
						@DaylightSecond,
						@DaylightMilliseconds,
						@DaylightWeekday,
						@StandardBias,
						@StandardYear, 
						@StandardMonth,
						@StandardDay,
						@StandardHour,
						@StandardMinute,
						@StandardSecond,
						@StandardMilliseconds,
						@StandardWeekday)

	IF @ResultDateTime < @EffectiveDateTime
	BEGIN
		SELECT top 1 @Bias = r.Bias, 
			@DaylightBias = r.DaylightBias,
			@DaylightYear = r.DaylightYear,
			@DaylightMonth = r.DaylightMonth,
			@DaylightDay = r.DaylightDay,
			@DaylightHour = r.DaylightHour,
			@DaylightMinute = r.DaylightMinute,
			@DaylightSecond = r.DaylightSecond,
			@DaylightWeekday = r.DaylightDayOfWeek,
			@StandardBias = r.StandardBias,
			@StandardYear = r.StandardYear,
			@StandardMonth = r.StandardMonth,
			@StandardDay = r.StandardDay,
			@StandardHour = r.StandardHour,
			@StandardMinute = r.StandardMinute,
			@StandardSecond = r.StandardSecond,
			@StandardWeekday = r.StandardDayOfWeek,
			@EffectiveDateTime = r.EffectiveDateTime
		FROM [AccessSystem].[TimeZoneRuleBase] AS r
		JOIN [AccessSystem].[TimeZoneDefinitionBase] AS d ON d.TimeZoneDefinitionId = r.TimeZoneDefinitionId
		WHERE r.EffectiveDateTime <= @ResultDateTime AND d.TimeZoneCode = @timezonecode
		ORDER BY r.TimeZoneRuleVersionNumber DESC, r.EffectiveDateTime DESC

		SELECT @ResultDateTime = AccessSystem.UTCToTzSpecificLocalTime(@UTCTime,
							@Bias,
							@DaylightBias,
							@DaylightYear, 
							@DaylightMonth,
							@DaylightDay,
							@DaylightHour,
							@DaylightMinute,
							@DaylightSecond,
							@DaylightMilliseconds,
							@DaylightWeekday,
							@StandardBias,
							@StandardYear, 
							@StandardMonth,
							@StandardDay,
							@StandardHour,
							@StandardMinute,
							@StandardSecond,
							@StandardMilliseconds,
							@StandardWeekday)
	END

	RETURN @ResultDateTime

END
GO

CREATE FUNCTION [AccessSystem].[UTCToTzSpecificLocalTime](
	@UTCTime  datetime2(3),
	@Bias int,
	@DaylightBias int,
	@DaylightYear int, 
	@DaylightMonth int,
	@DaylightDay int,
	@DaylightHour int,
	@DaylightMinute int,
	@DaylightSecond int,
	@DaylightMilliseconds int,
	@DaylightWeekday int,
	@StandardBias int,
	@StandardYear int, 
	@StandardMonth int,
	@StandardDay int,
	@StandardHour int,
	@StandardMinute int,
	@StandardSecond int,
	@StandardMilliseconds int,
	@StandardWeekday int )
RETURNS datetime2(3)
AS
BEGIN

    DECLARE @TimeZoneBias int
    DECLARE @NewTimeZoneBias int
    DECLARE @LocalCustomBias int
    DECLARE @StandardTime datetime2(3)
    DECLARE @DaylightTime datetime2(3)
    DECLARE @UtcStandardTime datetime2(3)
    DECLARE @UtcDaylightTime datetime2(3)
    DECLARE @ComputedLocalTime datetime2(3)
    DECLARE @bDaylightTimeZone bit

--    
--    
--    

--    
--    
--    

    SET @NewTimeZoneBias = @Bias

--    
--    
--    

	IF ( @StandardMonth <> 0 AND @DaylightMonth <> 0) 
	BEGIN

--        
--        
--        
--        
--        

        SET @StandardTime = AccessSystem.GetCutoverTime(	@UTCTime,
						@StandardYear, 
						@StandardMonth,
						@StandardDay,
						@StandardHour,
						@StandardMinute,
						@StandardSecond,
						@StandardMilliseconds,
						@StandardWeekday)

		IF ( @StandardTime is NULL)
		BEGIN
			RETURN NULL --- raise error here
		END

        SET @DaylightTime = AccessSystem.GetCutoverTime(	@UTCTime,
						@DaylightYear, 
						@DaylightMonth,
						@DaylightDay,
						@DaylightHour,
						@DaylightMinute,
						@DaylightSecond,
						@DaylightMilliseconds,
						@DaylightWeekday)

		IF ( @DaylightTime is NULL)
		BEGIN
			RETURN NULL --- raise error here
		END

--        
--        
--        

        SET @LocalCustomBias = @StandardBias
        SET @TimeZoneBias = @NewTimeZoneBias + @LocalCustomBias
        SET @UtcDaylightTime = DATEADD(mi, @TimeZoneBias, @DaylightTime)

        SET @LocalCustomBias = @DaylightBias
        SET @TimeZoneBias = @NewTimeZoneBias + @LocalCustomBias
        SET @UtcStandardTime = DATEADD(mi, @TimeZoneBias, @StandardTime)

--        
--        
--        
--        

        IF ( @UtcDaylightTime < @UtcStandardTime ) 
		BEGIN

--            
--            
--            
--            

            IF ( (@UTCTime >= @UtcDaylightTime) AND
                 (@UTCTime < @UtcStandardTime) ) 
			BEGIN
                SET @bDaylightTimeZone = 1
            END
			ELSE
			BEGIN
				SET @bDaylightTimeZone = 0
			END
        END
        ELSE 
		BEGIN

--            
--            
--            
--            

            IF ( (@UTCTime >= @UtcStandardTime ) AND
                 (@UTCTime < @UtcDaylightTime) ) 
			BEGIN

                SET @bDaylightTimeZone = 0
			END
            ELSE 
			BEGIN
                SET @bDaylightTimeZone = 1
            END
		 END

--        
--        
--        
--        

		IF ( @bDaylightTimeZone = 1)
		BEGIN
	        SET @LocalCustomBias = @DaylightBias
		END
		ELSE
		BEGIN
	        SET @LocalCustomBias = @StandardBias
		END

        SET @TimeZoneBias = @NewTimeZoneBias + @LocalCustomBias

    END
    ELSE 
	BEGIN
        SET @TimeZoneBias = @NewTimeZoneBias
    END

    SET @ComputedLocalTime = DATEADD(mi, - @TimeZoneBias, @UTCTime)

	RETURN @ComputedLocalTime
END
GO

GO

CREATE FUNCTION [AccessSystem].[NOW]()
RETURNS datetime2(3)
AS
BEGIN
	RETURN CAST(AccessSystem.UTCToLocalTime(SYSUTCDATETIME()) AS datetime2(3))
END
GO

CREATE FUNCTION [AccessSystem].[TODAY]()
RETURNS date
AS
BEGIN
	RETURN CAST(AccessSystem.NOW() AS date)
END
GO

