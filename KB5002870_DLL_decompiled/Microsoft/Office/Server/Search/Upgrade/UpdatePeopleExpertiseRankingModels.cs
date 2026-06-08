using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.179.0")]
internal class UpdatePeopleExpertiseRankingModels : SearchAdminDatabaseAction
{
	public override string Description => "Update people expertise ranking models";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457635u, string.Format(CultureInfo.InvariantCulture, "Update people expertise ranking models in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.UpdatePeopleExpertiseRankingModels);
	}
}
