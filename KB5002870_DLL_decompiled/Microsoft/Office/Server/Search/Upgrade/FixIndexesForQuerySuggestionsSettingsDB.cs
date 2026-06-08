using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.75.0")]
internal class FixIndexesForQuerySuggestionsSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add IGNORE_DUP_KEY to some of the indexes that cause query completions timer job to fail.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(21606809u, string.Format(CultureInfo.InvariantCulture, "Setting ignore_dup_key=on for query suggestions tables  '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.FixIndexesForQuerySuggestions);
	}
}
