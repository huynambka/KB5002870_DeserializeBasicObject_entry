using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.118.0")]
internal class AddPersonalizedRankingModelV1 : SearchAdminDatabaseAction
{
	public override string Description => "Add V1 personalized doc ranking model";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(20992473u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.PersonalizedModelV1Upgrade);
	}
}
