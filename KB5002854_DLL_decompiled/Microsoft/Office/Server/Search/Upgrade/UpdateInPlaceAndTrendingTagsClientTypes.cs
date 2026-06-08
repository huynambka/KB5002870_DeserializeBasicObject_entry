using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.174.0")]
internal class UpdateInPlaceAndTrendingTagsClientTypes : SearchAdminDatabaseAction
{
	public override string Description => "Update ids of OOB client types InplaceListSearch and TrendingTagsQuery";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457630u, string.Format(CultureInfo.InvariantCulture, "Update ids of OOB client types InplaceListSearch and TrendingTagsQuery on database on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateInPlaceAndTrendingTagsClientTypes);
	}
}
