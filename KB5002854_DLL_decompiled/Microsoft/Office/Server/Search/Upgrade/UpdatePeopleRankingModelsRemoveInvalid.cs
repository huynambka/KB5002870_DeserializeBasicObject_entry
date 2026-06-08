using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.133.0")]
internal class UpdatePeopleRankingModelsRemoveInvalid : SearchAdminDatabaseAction
{
	public override string Description => "Removes special characters from people ranking models which was causing them to fail validation";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455771u, string.Format(CultureInfo.InvariantCulture, "UpdatePeopleRankingModelsRemoveInvalid in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.UpdatePeopleRankingModels);
	}
}
