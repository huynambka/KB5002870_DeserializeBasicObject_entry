using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.55.0")]
internal class AddSettingsRankingModel2016a : SearchSettingsDatabaseAction
{
	public override string Description => "Add a new default 2016a ranking model and move O16 ranking model to new guid.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(19256391u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.RankingModelUpgrade2016a);
	}
}
