using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class UpdateTVFRestrictionsUpgradeAction : ISchemaUpgradeAction
{
	private string TableName { get; set; }

	private string TvfName { get; set; }

	private List<Restriction> Restrictions { get; set; }

	public UpdateTVFRestrictionsUpgradeAction(string tableName, string tvfName, List<Restriction> restrictions)
	{
		TableName = tableName;
		TvfName = tvfName;
		Restrictions = restrictions;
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
		Table table = null;
		try
		{
			table = schema.Tables[TableName];
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Table [{0}] does not exist", new object[1] { TableName }));
		}
		TVF tVF = null;
		try
		{
			tVF = table.TVFs[TvfName];
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "TVF [{0}] does not exist", new object[1] { TvfName }));
		}
		tVF.UpdateRestrictions(Restrictions);
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}
}
