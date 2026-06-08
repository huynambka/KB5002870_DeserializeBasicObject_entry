using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.147.0")]
internal class UpdatePeopleResultTypeAndNameActionBlock : SearchAdminDatabaseAction
{
	public override string Description => "Updates the People result type and People Name result action block.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457603u, string.Format(CultureInfo.InvariantCulture, "UpdatePeopleResultTypeAndNameActionBlock in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleResultTypeAndNameActionBlock);
	}
}
