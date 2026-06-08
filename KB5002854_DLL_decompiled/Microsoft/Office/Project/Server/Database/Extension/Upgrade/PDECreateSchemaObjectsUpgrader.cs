using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

internal abstract class PDECreateSchemaObjectsUpgrader : PDEUpgraderAction
{
	private static ProjectDatabaseSqlScript ScriptContents => ProjectDatabaseSqlScript.GetProvisioningScript();

	public override void Upgrade()
	{
		Version restoredDatabaseVersion = PDEUpgradeSequence.GetRestoredDatabaseVersion();
		((SPAction)this).Log.WriteLog("Upgrading content database from a project sequence: creating project schema objects with schema version {0}.", (LogLevel)3, new object[1] { restoredDatabaseVersion });
		foreach (string batch in StatementBatchBuilder.GetBatches(ScriptContents.Lines, 40000, ScriptContents.IsDDL))
		{
			try
			{
				((SPContentDatabaseExtensionUpgradeAction)this).RunCommand(batch);
			}
			catch (Exception ex)
			{
				((SPAction)this).Log.ErrorTag(4281990u, "Exception upgrading project server database.{0} Exception: {1}{0} Sql Command: {2}", new object[3]
				{
					Environment.NewLine,
					ex.ToString(),
					batch
				});
				throw;
			}
		}
		SetLatestSchemaProvisioned();
		((SPAction)this).Log.WriteLog("Done upgrading content database from a project sequence: project schema objects were created with schema version {0}.", (LogLevel)3, new object[1] { restoredDatabaseVersion });
	}
}
