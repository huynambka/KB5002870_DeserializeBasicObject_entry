using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.99.0")]
internal class AddPersonalizedPeopleRankingModelV11Settings : SearchSettingsDatabaseAction
{
	public override string Description => "Add V1.1 personalized ranking content model and people model";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(35394015u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.PersonalizedModelV1Upgrade);
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.PersonalizedPeopleModelV1Upgrade);
	}
}
