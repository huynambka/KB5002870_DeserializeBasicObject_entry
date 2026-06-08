using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.223.0")]
internal class UpdateSharePointAndPeopleSourceTransformQueryTemplate : SearchAdminDatabaseAction
{
	public override string Description => "Updates the source transform query template for SharePoint and People Search sources";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2630370u, string.Format(CultureInfo.InvariantCulture, "Updates the source transform query template for SharePoint and People Search sources in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateSharePointAndPeopleSourceTransformQueryTemplate);
	}
}
