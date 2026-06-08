using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.92.0")]
internal class UpgradeQueryTemplatesToIncludeOptionalSearchTerms : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade Query Templates to include optional SearchTerms";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455702u, string.Format(CultureInfo.InvariantCulture, "Upgrade Query Templates to include optional SearchTerms in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeQueryTemplatesToIncludeOptionalSearchTerms);
	}
}
