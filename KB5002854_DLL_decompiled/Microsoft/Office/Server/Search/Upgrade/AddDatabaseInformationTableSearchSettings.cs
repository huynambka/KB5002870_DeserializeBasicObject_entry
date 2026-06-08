using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.104.0")]
internal class AddDatabaseInformationTableSearchSettings : SearchSettingsDatabaseAction
{
	public override string Description => "Adds the new table DatabaseInformation to the Search Settings database.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(36997015u, string.Format(CultureInfo.InvariantCulture, "Adding new table DatabaseInformation in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchCommonSqlScripts.AddDatabaseInformationTable);
	}
}
