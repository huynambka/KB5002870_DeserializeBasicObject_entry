namespace Microsoft.Office.Server.Upgrade;

internal class ActionSqlScripts
{
	internal const string UpdateScheduledJobAssemblyInformation = "\r\n            UPDATE dbo.MIPScheduledJob \r\n            Set Assembly=replace(Assembly, '12.0.0.0', '16.0.0.0')";

	internal const string BackupDatabase = "  \r\n            DECLARE @query nvarchar(2000)\r\n\r\n            IF @Database IS NOT NULL\r\n            BEGIN\r\n                SET @query = N'BACKUP DATABASE ' + @Database + ' TO DISK = ' + QUOTENAME(@BackupFile, '''') + 'WITH INIT'\r\n                EXEC (@query)\r\n            END\r\n            RESTORE HEADERONLY FROM DISK = @BackupFile\r\n\r\n            SET @query = N'RESTORE FILELISTONLY FROM DISK = ' + QUOTENAME(@BackupFile , '''')\r\n            EXEC (@query)\r\n            ";

	internal const string RestoreDatabase = "\r\n            DECLARE @query nvarchar(2000)\r\n        \r\n            IF EXISTS(SELECT * FROM [master].[dbo].sysdatabases WHERE name = @NewDatabase)\r\n            BEGIN\r\n                SET @query = N'DROP DATABASE ' + @NewDatabase\r\n                EXEC (@query)\r\n            END\r\n\r\n            SET @query = N'RESTORE DATABASE ' + @NewDatabase + ' FROM DISK = ' + QUOTENAME(@BackupFile, '''') + N'{0}' + ' FILE = ' + CONVERT(nvarchar, @File)\r\n            EXEC (@query)\r\n            ";
}
