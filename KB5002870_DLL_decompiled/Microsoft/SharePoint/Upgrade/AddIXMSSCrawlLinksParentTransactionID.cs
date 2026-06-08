namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.15.0")]
internal class AddIXMSSCrawlLinksParentTransactionID : SPSearchDatabaseAction
{
	public override string Description => "Add (potentially) missing IX_MSSCrawlLinks_ParentTransactionID ";

	public override void Upgrade()
	{
		string sql = "IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = object_id(N'spsearch.' + N'MSSCrawlLinks') AND name = N'IX_MSSCrawlLinks_ParentTransactionID')CREATE INDEX IX_MSSCrawlLinks_ParentTransactionID ON spsearch.MSSCrawlLinks([ParentTransactionID]) ON [PRIMARY]";
		ExecuteSql(sql, 0);
	}
}
