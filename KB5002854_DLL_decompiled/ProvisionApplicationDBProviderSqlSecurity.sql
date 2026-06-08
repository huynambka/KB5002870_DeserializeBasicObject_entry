SET NOCOUNT ON;

GO

CREATE ROLE [Reader];
GRANT
	SELECT,
	VIEW DEFINITION
ON SCHEMA ::[Access] TO [Reader];
GRANT
	SELECT,
	VIEW DEFINITION
ON SCHEMA ::[AccessSystem] TO [Reader];
GRANT
	SELECT,
	VIEW DEFINITION
ON SCHEMA ::[AccessRuntime] TO [Reader];
GRANT
	SELECT,
	VIEW DEFINITION,
	REFERENCES
ON SCHEMA ::[AccessExternal] TO [Reader];

CREATE ROLE [Writer];
GRANT
	SELECT, INSERT, UPDATE, DELETE,
	VIEW DEFINITION,
	EXECUTE
ON SCHEMA ::[Access] TO [Writer];
GRANT
	SELECT,
	VIEW DEFINITION
ON SCHEMA ::[AccessSystem] TO [Writer];
GRANT
	SELECT, INSERT, UPDATE, DELETE,
	VIEW DEFINITION
ON SCHEMA ::[AccessRuntime] TO [Writer];
GRANT
	SELECT, INSERT, UPDATE, DELETE,
	VIEW DEFINITION,
	EXECUTE,
	REFERENCES
ON SCHEMA ::[AccessExternal] TO [Writer];

CREATE ROLE [Author];
GRANT
	SELECT, INSERT, UPDATE, DELETE,
	ALTER,
	VIEW DEFINITION,
	EXECUTE,
	REFERENCES
ON SCHEMA ::[Access] TO [Author];
GRANT
	SELECT,
	VIEW DEFINITION,
	EXECUTE
ON SCHEMA ::[AccessSystem] TO [Author];
GRANT
	SELECT, INSERT, UPDATE, DELETE,
	ALTER,
	VIEW DEFINITION,
	EXECUTE,
	REFERENCES
ON SCHEMA ::[AccessRuntime] TO [Author];
GRANT
	SELECT, INSERT, UPDATE, DELETE,
	ALTER,
	VIEW DEFINITION,
	EXECUTE,
	REFERENCES
ON SCHEMA ::[AccessExternal] TO [Author];

GRANT
	CREATE SCHEMA, CREATE TABLE, CREATE VIEW, CREATE PROCEDURE, CREATE FUNCTION, CREATE TYPE, CREATE DEFAULT, CREATE RULE,
	SHOWPLAN
TO [Author];

GRANT EXECUTE ON [AccessSystem].[ApplicationPropertiesSelect] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[DatabaseCollationInfoSelect] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[DatabaseCollationSelect] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[GetObjects] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[GetAccessObject] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[GetEntityTypeMetadata] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[GetUserTableSchema] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[LogActionTrace] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[ColumnExists] TO [Reader];
GRANT EXECUTE ON [AccessSystem].[ObjectDefinitionSelect] TO [Reader];
GRANT EXECUTE, REFERENCES ON [AccessSystem].[NOW] TO [Reader];
GRANT EXECUTE, REFERENCES ON [AccessSystem].[TODAY] TO [Reader];
GRANT EXECUTE ON TYPE::[AccessSystem].[ObjectIdentityTable] TO [Reader];
GRANT EXECUTE ON TYPE::[AccessSystem].[ObjectNameList] TO [Reader];

GRANT EXECUTE ON [AccessSystem].[ApplicationPropertiesSelect] TO [Writer];
GRANT EXECUTE ON [AccessSystem].[DatabaseCollationInfoSelect] TO [Writer];
GRANT EXECUTE ON [AccessSystem].[DatabaseCollationSelect] TO [Writer];
GRANT EXECUTE ON [AccessSystem].[GetObjects] TO [Writer];
GRANT EXECUTE ON [AccessSystem].[GetAccessObject] TO [Writer];
GRANT EXECUTE ON [AccessSystem].[GetEntityTypeMetadata] TO [Writer];
GRANT EXECUTE ON [AccessSystem].[GetUserTableSchema] TO [Writer];
GRANT EXECUTE ON [AccessSystem].[LogActionTrace] TO [Writer];
GRANT EXECUTE, REFERENCES ON [AccessSystem].[NOW] TO [Writer];
GRANT EXECUTE, REFERENCES ON [AccessSystem].[TODAY] TO [Writer];
GRANT EXECUTE ON TYPE::[AccessSystem].[ObjectIdentityTable] TO [Writer];
GRANT EXECUTE ON TYPE::[AccessSystem].[ObjectNameList] TO [Writer];
GRANT EXECUTE ON [AccessSystem].[OfficeAppSettingsUpdate] TO [Writer];

GRANT EXECUTE, REFERENCES ON [AccessSystem].[NOW] TO [Author];
GRANT EXECUTE, REFERENCES ON [AccessSystem].[TODAY] TO [Author];
GO

CREATE USER [AccessAnonymousReader] WITHOUT LOGIN WITH DEFAULT_SCHEMA = [Access];
GO

CREATE USER [AccessReader] WITHOUT LOGIN WITH DEFAULT_SCHEMA = [Access];
GO

CREATE USER [AccessWriter] WITHOUT LOGIN WITH DEFAULT_SCHEMA = [Access];
GO

CREATE USER [AccessAuthor] WITHOUT LOGIN WITH DEFAULT_SCHEMA = [Access];
GO

EXEC sp_addrolemember [Reader], [AccessAnonymousReader];
EXEC sp_addrolemember [Reader], [AccessReader];
EXEC sp_addrolemember [Reader], [AccessExternalReader];
EXEC sp_addrolemember [Writer], [AccessWriter];
EXEC sp_addrolemember [Author], [AccessAuthor];

GRANT IMPERSONATE ON USER ::[AccessWriter] TO [AccessAuthor];

GO

IF NOT EXISTS (SELECT 1 FROM sys.sysusers WHERE name = 'AccessAnonymousReader') CREATE USER [AccessAnonymousReader] WITHOUT LOGIN WITH DEFAULT_SCHEMA = [Access];
GO

IF NOT EXISTS (SELECT 1 FROM sys.sysusers WHERE name = 'AccessReader') CREATE USER [AccessReader] WITHOUT LOGIN WITH DEFAULT_SCHEMA = [Access];
GO

IF NOT EXISTS (SELECT 1 FROM sys.sysusers WHERE name = 'AccessWriter') CREATE USER [AccessWriter] WITHOUT LOGIN WITH DEFAULT_SCHEMA = [Access];
GO

IF NOT EXISTS (SELECT 1 FROM sys.sysusers WHERE name = 'AccessAuthor') CREATE USER [AccessAuthor] WITHOUT LOGIN WITH DEFAULT_SCHEMA = [Access];
GO

GRANT IMPERSONATE ON USER ::[AccessAnonymousReader] TO [DatabaseProvider];
GRANT IMPERSONATE ON USER ::[AccessReader] TO [DatabaseProvider];
GRANT IMPERSONATE ON USER ::[AccessWriter] TO [DatabaseProvider];
GRANT IMPERSONATE ON USER ::[AccessAuthor] TO [DatabaseProvider];

GO

