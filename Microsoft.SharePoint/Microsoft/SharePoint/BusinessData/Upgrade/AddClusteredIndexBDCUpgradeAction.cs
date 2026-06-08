using System;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030DC RID: 12508
	[TargetSchemaVersion("15.0.2.0")]
	internal class AddClusteredIndexBDCUpgradeAction : BusinessDataCatalogDatabaseAction
	{
		// Token: 0x17009B8C RID: 39820
		// (get) Token: 0x0601E43E RID: 123966 RVA: 0x00A78549 File Offset: 0x00A76749
		public override string Description
		{
			get
			{
				return "New action to add clustered indexes to BDC tables.";
			}
		}

		// Token: 0x0601E43F RID: 123967 RVA: 0x00A78550 File Offset: 0x00A76750
		public override void Upgrade()
		{
			base.ExecuteSql("\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_SafetyNetProperties')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_SafetyNetProperties on AR_SafetyNetProperties (Id)\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_ImportProgress')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_ImportProgress on AR_ImportProgress (Id)\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_ApplicationRegistry')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_ApplicationRegistry on AR_ApplicationRegistry (Id)\r\n            END\r\n\r\n        ");
		}

		// Token: 0x040192FC RID: 103164
		private const string sqlAddClusteredIndexes = "\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_SafetyNetProperties')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_SafetyNetProperties on AR_SafetyNetProperties (Id)\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_ImportProgress')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_ImportProgress on AR_ImportProgress (Id)\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT name FROM dbo.sysindexes where name = N'IX_AR_ApplicationRegistry')\r\n            BEGIN\r\n                CREATE CLUSTERED INDEX IX_AR_ApplicationRegistry on AR_ApplicationRegistry (Id)\r\n            END\r\n\r\n        ";
	}
}
