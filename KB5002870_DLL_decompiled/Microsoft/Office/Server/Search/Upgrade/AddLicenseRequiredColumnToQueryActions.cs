using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.124.0")]
internal class AddLicenseRequiredColumnToQueryActions : SearchAdminDatabaseAction
{
	public override string Description => "Add LicenseRequired column to MSSQueryActions table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455762u, string.Format(CultureInfo.InvariantCulture, "Add LicenseRequired column to MSSQueryActions table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.AddLicenseRequiredColumnToQueryActions);
	}
}
