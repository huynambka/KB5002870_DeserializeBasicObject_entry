using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.0.2")]
internal class ChangeAllImplicitConstrainsToNamingConstraints : SearchAdminDatabaseAction
{
	public override string Description => "Change all implicitly created constrains (PRIMARY KEYs or UNIQUEs) to naming constraints";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455517u, string.Format(CultureInfo.InvariantCulture, "Change all implicitly created constrains (PRIMARY KEYs or UNIQUEs) to naming constraints in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.ChangeAllImplicitConstrainsToNamingConstraints());
	}
}
