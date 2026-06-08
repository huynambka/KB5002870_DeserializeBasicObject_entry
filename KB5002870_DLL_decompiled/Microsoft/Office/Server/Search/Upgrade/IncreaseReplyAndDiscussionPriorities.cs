using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.219.0")]
internal class IncreaseReplyAndDiscussionPriorities : SearchAdminDatabaseAction
{
	public override string Description => "Increase the priority of the Reply and Discussion result types.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2484437u, string.Format(CultureInfo.InvariantCulture, "Increasing the priority of the Reply and Discussion result types in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.ProvisionOOBResultTypes);
	}
}
