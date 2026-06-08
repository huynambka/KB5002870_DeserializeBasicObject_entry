using System.IO;

namespace Microsoft.Office.Server.Data.Sql;

internal class CompositeSchemaUpgradeAction : ISchemaUpgradeAction
{
	public ISchemaUpgradeAction[] ChildUpgradeActions { get; private set; }

	public CompositeSchemaUpgradeAction(params ISchemaUpgradeAction[] upgradeActions)
	{
		int num = ((upgradeActions != null) ? upgradeActions.Length : 0);
		ChildUpgradeActions = new ISchemaUpgradeAction[num];
		for (int i = 0; i < num; i = checked(i + 1))
		{
			ChildUpgradeActions[i] = upgradeActions[i];
		}
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		ISchemaUpgradeAction[] childUpgradeActions = ChildUpgradeActions;
		foreach (ISchemaUpgradeAction schemaUpgradeAction in childUpgradeActions)
		{
			schemaUpgradeAction.UpdateSchema(schema, tw);
		}
	}
}
