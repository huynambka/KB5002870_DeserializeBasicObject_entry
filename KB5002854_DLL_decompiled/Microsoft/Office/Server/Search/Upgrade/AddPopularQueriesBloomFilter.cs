using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.221.0")]
internal class AddPopularQueriesBloomFilter : SearchAdminDatabaseAction
{
	public override string Description => "Add popular queries bloom filter";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2487813u, string.Format(CultureInfo.InvariantCulture, "Addding popular queries bloom filter in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddPopularQueriesBloomFilter);
	}
}
