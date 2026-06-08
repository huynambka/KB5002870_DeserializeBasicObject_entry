using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.74.0")]
internal class AddPersonalizedPeopleRankingModelV1Settings : SearchSettingsDatabaseAction
{
	public override string Description => "Add V1 personalized people ranking model";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(21606808u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.PersonalizedModelV1Upgrade);
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.PersonalizedPeopleModelV1Upgrade);
	}
}
