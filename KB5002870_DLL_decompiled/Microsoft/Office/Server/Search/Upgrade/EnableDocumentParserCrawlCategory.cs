using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.33.0")]
internal class EnableDocumentParserCrawlCategory : SearchAdminDatabaseAction
{
	public override string Description => "Re-Enable DiscoverNewProperties for Document parser category (Disabled by upgrade action 16.0.21.0).";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5608004u, string.Format(CultureInfo.InvariantCulture, "Re-Enable DiscoverNewProperties by setting DiscoverNewProperties flag to 1 for Document parser category in MSSCrawledPropCategory table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.EnableDiscoverNewPropertiesForDocumentParserCategory);
	}
}
