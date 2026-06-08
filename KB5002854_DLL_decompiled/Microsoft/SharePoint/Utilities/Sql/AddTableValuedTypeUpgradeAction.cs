using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class AddTableValuedTypeUpgradeAction : ISchemaUpgradeAction
{
	private TableValuedParameter TableValuedParameter { get; set; }

	public bool UpdateIfExisting { get; set; }

	public AddTableValuedTypeUpgradeAction(TableValuedParameter tvp)
	{
		TableValuedParameter = tvp;
		UpdateIfExisting = false;
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		SPDataAccessPermissionManager permMgr = new SPDataAccessPermissionManager(schema.SchemaName);
		schema.GenerateTVP(TableValuedParameter, tw, permMgr);
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		if (UpdateIfExisting)
		{
			schema.TVPs.Remove(TableValuedParameter.Name);
		}
		schema.TVPs.Add(TableValuedParameter.Name, TableValuedParameter);
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}
}
