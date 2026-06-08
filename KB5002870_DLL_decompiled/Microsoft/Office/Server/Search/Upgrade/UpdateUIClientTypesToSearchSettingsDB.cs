using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.56.0")]
internal class UpdateUIClientTypesToSearchSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Update ids of OOB UI client types";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(19436441u, string.Format(CultureInfo.InvariantCulture, "Update ids of OOB UI client types on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateUIClientTypes());
	}
}
