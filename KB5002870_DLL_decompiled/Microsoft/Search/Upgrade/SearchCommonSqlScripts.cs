namespace Microsoft.Search.Upgrade;

internal class SearchCommonSqlScripts
{
	internal static readonly string AddDatabaseInformationTable = "\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DatabaseInformation'))\r\nBEGIN\r\n    CREATE TABLE dbo.DatabaseInformation(\r\n    [Name] [nvarchar](260) NOT NULL,\r\n    [Value] [nvarchar](max) NULL\r\n    ) ON [PRIMARY]\r\nEND\r\nGO\r\n";
}
