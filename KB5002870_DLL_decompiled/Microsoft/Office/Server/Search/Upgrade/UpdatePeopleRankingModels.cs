using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.101.0")]
internal class UpdatePeopleRankingModels : SearchAdminDatabaseAction
{
	public override string Description => "Update the OOB People Ranking Models to use dynamic primitives for social distance and change normalization for LevelsToTop";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455711u, string.Format(CultureInfo.InvariantCulture, "UpdatePeopleRankingModels in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.UpdatePeopleRankingModels);
	}
}
