using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class AddPagedTVFUpgradeAction : ISchemaUpgradeAction
{
	private string TvfName { get; set; }

	private string IndexName { get; set; }

	private string TableName { get; set; }

	private Restriction[] Restrictions { get; set; }

	private TVF.LockHint LockHints { get; set; }

	public AddPagedTVFUpgradeAction(string tableName, string indexName, string tvfName, params Restriction[] restricts)
		: this(tableName, indexName, tvfName, TVF.LockHint.None, restricts)
	{
	}

	public AddPagedTVFUpgradeAction(string tableName, string indexName, string tvfName, TVF.LockHint lockHints, params Restriction[] restricts)
	{
		TvfName = tvfName;
		IndexName = indexName;
		TableName = tableName;
		Restrictions = restricts;
		LockHints = lockHints;
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		TVF tVF = schema.Tables[TableName].TVFs[TvfName];
		SPDataAccessPermissionManager permMgr = new SPDataAccessPermissionManager(schema.SchemaName);
		tVF.GenerateTVF(tw, addForceSeek: true, dropExisting: true, permMgr, schema.SchemaName);
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		schema.AddPagedTVF(TvfName, schema.Tables[TableName].Indicies[IndexName], LockHints, Restrictions);
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}
}
