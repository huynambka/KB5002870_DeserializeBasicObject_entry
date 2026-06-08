using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.32.0")]
internal class AddRankingGraphOnlyModelToFastServer : SearchAdminDatabaseAction
{
	public override string Description => "Add a new model named GraphOnlyModel to fast server ranking model.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5595732u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.AddRankingGraphOnlyModelToFastServer);
	}
}
