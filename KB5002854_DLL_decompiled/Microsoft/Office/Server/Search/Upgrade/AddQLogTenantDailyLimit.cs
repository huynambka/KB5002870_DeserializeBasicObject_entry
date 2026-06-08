using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.128.0")]
internal class AddQLogTenantDailyLimit : SearchAdminDatabaseAction
{
	public override string Description => "Add query logging tenant daily limit.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455766u, string.Format(CultureInfo.InvariantCulture, "Add query logging tenant daily limit on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddQLogTenantDailyLimit);
	}
}
