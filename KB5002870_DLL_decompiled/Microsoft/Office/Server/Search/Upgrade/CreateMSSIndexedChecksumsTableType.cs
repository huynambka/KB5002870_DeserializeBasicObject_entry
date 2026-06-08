using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.19.0")]
internal class CreateMSSIndexedChecksumsTableType : SearchLinksDatabaseAction
{
	public override string Description => "Create table type used by MSSSearchAnalytics table checksum batch updates";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466506u, string.Format(CultureInfo.InvariantCulture, "Create table type MSSIndexedChecksumsTableType used by checksum batch updates to MSSSearchAnalytics table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.CreateMSSIndexedChecksumsTableType);
	}
}
