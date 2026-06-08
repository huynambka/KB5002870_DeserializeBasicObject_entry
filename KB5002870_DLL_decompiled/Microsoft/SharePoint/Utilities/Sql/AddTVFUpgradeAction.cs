using System;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class AddTVFUpgradeAction : ISchemaUpgradeAction
{
	private Restriction[] Params;

	private string TvfName { get; set; }

	private string IndexName { get; set; }

	private string TableName { get; set; }

	private TVF.LockHint LockHints { get; set; }

	private ForceSeekOptions FsOptions { get; set; }

	public AddTVFUpgradeAction(string tableName, string indexName, string tvfName, TVF.LockHint lockHints, ForceSeekOptions fsOption, params Restriction[] args)
	{
		FsOptions = fsOption;
		TvfName = tvfName;
		IndexName = indexName;
		TableName = tableName;
		LockHints = lockHints;
		Params = args;
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		TVF tVF = null;
		try
		{
			tVF = schema.Tables[TableName].TVFs[TvfName];
		}
		catch (Exception)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "TVF [{0}] does not exist", new object[1] { TvfName }));
		}
		SPDataAccessPermissionManager permMgr = new SPDataAccessPermissionManager(schema.SchemaName);
		tVF.GenerateTVF(tw, addForceSeek: true, dropExisting: true, permMgr, schema.SchemaName);
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		schema.AddTVF(TvfName, schema.Tables[TableName].Indicies[IndexName], LockHints, FsOptions, ColumnCollection.AllColumns, Params);
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}
}
