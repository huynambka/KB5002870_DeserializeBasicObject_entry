using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class UpdateTVFLockHintsUpgradeAction : ISchemaUpgradeAction
{
	private string TableName { get; set; }

	private string TvfName { get; set; }

	private TVF.LockHint LockHints { get; set; }

	public UpdateTVFLockHintsUpgradeAction(string tableName, string tvfName, TVF.LockHint lockHints)
	{
		TableName = tableName;
		TvfName = tvfName;
		LockHints = lockHints;
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		Table table = null;
		try
		{
			table = schema.Tables[TableName];
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Table [{0}] does not exist", new object[1] { TableName }));
		}
		try
		{
			table.TVFs[TvfName].LockHints = LockHints;
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "TVF [{0}] does not exist", new object[1] { TvfName }));
		}
	}
}
