using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class AddClusteredIndexBDCUpgradeAction : BusinessDataCatalogDatabaseAction
{
	private const string sqlAddClusteredIndexes = "\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_SafetyNetProperties')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_SafetyNetProperties on AR_SafetyNetProperties (Id)\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_ImportProgress')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_ImportProgress on AR_ImportProgress (Id)\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_ApplicationRegistry')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_ApplicationRegistry on AR_ApplicationRegistry (Id)\r\n            END\r\n\r\n        ";

	public override string Description => "New action to add clustered indexes to BDC tables.";

	public override void Upgrade()
	{
		ExecuteSql("\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_SafetyNetProperties')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_SafetyNetProperties on AR_SafetyNetProperties (Id)\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_ImportProgress')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_ImportProgress on AR_ImportProgress (Id)\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_ApplicationRegistry')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_ApplicationRegistry on AR_ApplicationRegistry (Id)\r\n            END\r\n\r\n        ");
	}
}
