using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.163.0")]
internal class UpdateHeadQueryTableIndexes : SearchAdminDatabaseAction
{
	public override string Description => "UpdateHeadQueryTableIndexes";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457619u, string.Format(CultureInfo.InvariantCulture, "UpdateHeadQueryTableIndexes in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateHeadQueryTableIndexes);
	}
}
