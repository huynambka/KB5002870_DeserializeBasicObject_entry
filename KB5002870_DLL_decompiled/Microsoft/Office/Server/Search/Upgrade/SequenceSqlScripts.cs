namespace Microsoft.Office.Server.Search.Upgrade;

internal class SequenceSqlScripts
{
	internal static string CheckForProfileTable = "\r\n            SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[PersonalSite]') AND OBJECTPROPERTY(id, N'IsTable') = 1";

	internal static string CheckForServiceTable = "\r\n            SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[srch_GathererLog_1]') AND OBJECTPROPERTY(id, N'IsTable') = 1";
}
