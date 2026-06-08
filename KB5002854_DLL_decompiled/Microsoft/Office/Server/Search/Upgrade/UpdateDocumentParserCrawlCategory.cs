using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.21.0")]
internal class UpdateDocumentParserCrawlCategory : SearchAdminDatabaseAction
{
	public override string Description => "Update Discover new property value for crawl property category table in schema database.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4825878u, string.Format(CultureInfo.InvariantCulture, "Update Discover new property value to 0 for crawl property category table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateDocparserDiscoverNewProperty);
	}
}
