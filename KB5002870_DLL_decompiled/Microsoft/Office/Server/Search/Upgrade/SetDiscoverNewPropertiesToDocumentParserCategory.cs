using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.148.0")]
internal class SetDiscoverNewPropertiesToDocumentParserCategory : SearchAdminDatabaseAction
{
	public override string Description => "Upgrades related to Document Parser category; set DiscoverNewProperties flag to 1";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457604u, string.Format(CultureInfo.InvariantCulture, "Changes for DocumentParser category on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.EnableDiscoverNewPropertiesForDocumentParserCategory);
	}
}
