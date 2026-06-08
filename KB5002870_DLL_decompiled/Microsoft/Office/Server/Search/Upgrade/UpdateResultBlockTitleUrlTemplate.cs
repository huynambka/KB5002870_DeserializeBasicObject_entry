using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.95.0")]
internal class UpdateResultBlockTitleUrlTemplate : SearchAdminDatabaseAction
{
	public override string Description => "Update result block action title url template";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455705u, string.Format(CultureInfo.InvariantCulture, "Update result block action title url template in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateResultBlockTitleUrlTemplate);
	}
}
