using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.13.0")]
internal class OptimizeQLogProcessing : SearchLinksDatabaseAction
{
	public override string Description => "Optimize query logging processing";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466500u, string.Format(CultureInfo.InvariantCulture, "Optimize query logging processing in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.OptimizeQueryLogging);
	}
}
