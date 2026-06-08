using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032CA RID: 13002
	[TargetSchemaVersion("16.0.14.0")]
	internal class MakeMSSSitesIndexUnique : SPSearchDatabaseAction
	{
		// Token: 0x17009E63 RID: 40547
		// (get) Token: 0x0601EA88 RID: 125576 RVA: 0x00A896AF File Offset: 0x00A878AF
		public override string Description
		{
			get
			{
				return "Make MSSSites Index Unique ";
			}
		}

		// Token: 0x0601EA89 RID: 125577 RVA: 0x00A896B8 File Offset: 0x00A878B8
		public override void Upgrade()
		{
			string text = "IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[spsearch].[MSSSites]') AND name = 'IX_MSSSites_SiteID' AND is_unique = 0)        BEGIN            WITH DUPS AS (            SELECT TenantID, SiteID, rn = ROW_NUMBER() OVER (PARTITION BY TenantID, SiteID ORDER BY SiteID)            FROM [spsearch].[MSSSites])            DELETE FROM Dups WHERE rn > 1            DROP INDEX IX_MSSSites_SiteID ON [spsearch].[MSSSites]        END";
			base.ExecuteSql(text, 0);
			text = "IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[spsearch].[MSSSites]') AND name = 'IX_MSSSites_SiteID' AND is_unique = 1)                BEGIN                    CREATE UNIQUE CLUSTERED INDEX [IX_MSSSites_SiteID] ON [spsearch].[MSSSites] ([SiteID])                 END";
			base.ExecuteSql(text, 0);
		}
	}
}
