using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.26.0")]
internal class AddLanguageResourcesTables : SearchSettingsDatabaseAction
{
	public override string Description => "Add MSSLanguageResources and MSSLanguageResourceUSN Tables";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8742301u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddLanguageResourcesTable);
	}
}
