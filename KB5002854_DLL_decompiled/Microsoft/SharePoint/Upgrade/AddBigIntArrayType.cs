namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.18.0")]
internal class AddBigIntArrayType : SPSearchDatabaseAction
{
	public override string Description => "Add BigInt table type";

	public override void Upgrade()
	{
		string sql = "IF NOT EXISTS (SELECT TOP 1 1 FROM sys.types as t WHERE SCHEMA_NAME(t.schema_id) = 'spsearch' AND t.name = 'BigIntArray')BEGIN CREATE TYPE [spsearch].[BigIntArray] AS TABLE ([ID] bigint ) END";
		ExecuteSql(sql, 0);
	}
}
