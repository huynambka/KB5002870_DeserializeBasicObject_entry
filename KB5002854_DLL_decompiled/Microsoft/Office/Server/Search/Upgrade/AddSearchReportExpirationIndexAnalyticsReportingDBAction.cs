using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class AddSearchReportExpirationIndexAnalyticsReportingDBAction : SearchAnalyticsReportingDatabaseAction
{
	private const string UpdateIndicesSqlScript = "\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[SearchReportsData]') AND name = 'IX_SearchReportsData_Expiration_LastProcessingTime')\r\nBEGIN\r\n    CREATE NONCLUSTERED INDEX [IX_SearchReportsData_Expiration_LastProcessingTime] ON [dbo].[SearchReportsData] ([LastProcessingTime]) \r\nEND\r\nGO\r\n";

	public override string Description => "Add a new index to SearchReportData in AnalyticsReportingDatabase.";

	public override void Upgrade()
	{
		((SPDatabaseAction)this).ExecuteSql("\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[SearchReportsData]') AND name = 'IX_SearchReportsData_Expiration_LastProcessingTime')\r\nBEGIN\r\n    CREATE NONCLUSTERED INDEX [IX_SearchReportsData_Expiration_LastProcessingTime] ON [dbo].[SearchReportsData] ([LastProcessingTime]) \r\nEND\r\nGO\r\n");
	}
}
