namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "15.0.139.0")]
internal class CleanUpSiteQuota : SPContentDatabaseAction
{
	public override string Description => "Clean up orphan rows in the SiteQuota table.";

	public override void Upgrade()
	{
		ExecuteDataDefinitionMethod(SqlSession, "DELETE SQ FROM SiteQuota AS SQ LEFT OUTER JOIN AllSites AS S ON SQ.SiteId = S.Id WHERE S.Id IS NULL");
	}
}
