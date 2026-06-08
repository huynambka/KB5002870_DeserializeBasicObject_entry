namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.14.0")]
internal class MakeMSSSitesIndexUnique : SPSearchDatabaseAction
{
	public override string Description => "Make MSSSites Index Unique ";

	public override void Upgrade()
	{
		string sql = "IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[spsearch].[MSSSites]') AND name = 'IX_MSSSites_SiteID' AND is_unique = 0)        BEGIN            WITH DUPS AS (            SELECT TenantID, SiteID, rn = ROW_NUMBER() OVER (PARTITION BY TenantID, SiteID ORDER BY SiteID)            FROM [spsearch].[MSSSites])            DELETE FROM Dups WHERE rn > 1            DROP INDEX IX_MSSSites_SiteID ON [spsearch].[MSSSites]        END";
		ExecuteSql(sql, 0);
		sql = "IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[spsearch].[MSSSites]') AND name = 'IX_MSSSites_SiteID' AND is_unique = 1)                BEGIN                    CREATE UNIQUE CLUSTERED INDEX [IX_MSSSites_SiteID] ON [spsearch].[MSSSites] ([SiteID])                 END";
		ExecuteSql(sql, 0);
	}
}
