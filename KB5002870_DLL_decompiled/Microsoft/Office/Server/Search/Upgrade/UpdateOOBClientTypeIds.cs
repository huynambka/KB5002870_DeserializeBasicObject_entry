using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.88.0")]
internal class UpdateOOBClientTypeIds : SearchAdminDatabaseAction
{
	public override string Description => "Update ids of OOB client types";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455698u, string.Format(CultureInfo.InvariantCulture, "Update ids of OOB client types on database on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateOOBClientTypeIds);
	}
}
