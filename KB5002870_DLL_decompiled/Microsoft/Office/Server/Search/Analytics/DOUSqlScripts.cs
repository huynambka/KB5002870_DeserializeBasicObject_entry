namespace Microsoft.Office.Server.Search.Analytics;

internal static class DOUSqlScripts
{
	internal const string SprocDOU = "proc_MSS_RecreatedAnalyticsSprocsAfterDOU";

	internal const string DOUSprocExists = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_RecreatedAnalyticsSprocsAfterDOU') AND type = 'P')\r\n            SELECT 1\r\n            ELSE\r\n            SELECT 0\r\n            ";

	internal const string CreateDOUSproc = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'proc_MSS_RecreatedAnalyticsSprocsAfterDOU') AND type = 'P')\r\n            exec('\r\n                CREATE PROCEDURE [dbo].[proc_MSS_RecreatedAnalyticsSprocsAfterDOU]\r\n                AS\r\n                BEGIN\r\n                    SELECT 1\r\n                END\r\n            ')";
}
