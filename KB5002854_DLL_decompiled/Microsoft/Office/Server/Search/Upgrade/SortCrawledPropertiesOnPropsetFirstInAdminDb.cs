using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.74.0")]
internal class SortCrawledPropertiesOnPropsetFirstInAdminDb : SearchAdminDatabaseAction
{
	public override string Description => "Sort crawled properties by propset first when retrieved";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8791574u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
	}
}
