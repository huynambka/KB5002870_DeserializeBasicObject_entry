using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.29.0")]
internal class ExpandSettingNameColumnSizeInThrottlingTableInSearchSettings : SearchSettingsDatabaseAction
{
	public override string Description => "Updates [SettingName] column max limit in [MSSQueryThrottlingSettings] table to 440 chars.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8765633u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.ExpandSettingNameColumnSizeInThrottlingRulesTable());
	}
}
