using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.40.0")]
internal class EnsureTableLockEscalationSetting : SPContentDatabaseAction
{
	public override string Description => "Ensure table lock escalation setting for Azure and on-prem.";

	public override void Upgrade()
	{
		SqlSchema currentSqlSchema = base.DatabaseWssSequence.CurrentSqlSchema;
		foreach (Table value in currentSqlSchema.Tables.Values)
		{
			using StringWriter stringWriter = new StringWriter();
			currentSqlSchema.GenerateTableOption(value, stringWriter, emitGo: false);
			ExecuteDataDefinitionMethod(SqlSession, stringWriter.ToString());
		}
	}
}
