using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.156.0")]
internal class FixPersonalizedPeopleRankingModelV12 : SearchAdminDatabaseAction
{
	public override string Description => "Fix V1.1 to V1.2 personalized people model - [docid] issue";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(36234013u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.PersonalizedPeopleModelV1Upgrade);
	}
}
