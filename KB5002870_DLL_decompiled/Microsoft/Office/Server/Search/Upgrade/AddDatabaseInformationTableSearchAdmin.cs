using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.158.0")]
internal class AddDatabaseInformationTableSearchAdmin : SearchAdminDatabaseAction
{
	public override string Description => "Adds the new table DatabaseInformation to the Search Admin database.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(36997012u, string.Format(CultureInfo.InvariantCulture, "Adding new table DatabaseInformation in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchCommonSqlScripts.AddDatabaseInformationTable);
	}
}
