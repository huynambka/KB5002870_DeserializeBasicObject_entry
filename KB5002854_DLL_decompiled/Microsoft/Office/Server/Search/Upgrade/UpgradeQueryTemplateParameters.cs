using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.182.0")]
internal class UpgradeQueryTemplateParameters : SearchAdminDatabaseAction
{
	public override string Description => "Update QueryTemplateParameters table to include tokens used by OOTB result sources";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457666u, string.Format(CultureInfo.InvariantCulture, "Update QueryTemplateParameters table to include tokens used by OOTB result sources in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeQueryTemplateParameters());
	}
}
