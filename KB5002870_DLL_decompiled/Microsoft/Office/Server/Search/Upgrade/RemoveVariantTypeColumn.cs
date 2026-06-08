using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.82.0")]
internal class RemoveVariantTypeColumn : SearchAdminDatabaseAction
{
	public override string Description => "Remove the VariantType column from MSSCrawledProperties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455693u, string.Format(CultureInfo.InvariantCulture, "Remove the VariantType column from MSSCrawledProperties '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		SchemaSqlScripts.RemoveVariantTypeColumn(((SPDatabaseAction)this).SqlSession);
	}
}
