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

