using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.64.0")]
internal class EditorialControlResultSourcesAndQueryRules : SearchAdminDatabaseAction
{
	public override string Description => "Add Result Sources and Query Rules according to Editorial Control spec.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455648u, string.Format(CultureInfo.InvariantCulture, "EditorialControlResultSourcesAndQueryRules in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GetEditorialControlDataProvisioningScript());
	}
}
