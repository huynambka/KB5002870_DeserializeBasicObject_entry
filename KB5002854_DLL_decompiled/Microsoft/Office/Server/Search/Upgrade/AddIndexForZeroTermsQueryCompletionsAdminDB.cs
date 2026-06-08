using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.157.0")]
internal class AddIndexForZeroTermsQueryCompletionsAdminDB : SearchAdminDatabaseAction
{
	public override string Description => "Add index on searchcounts table for zero terms query suggestions by query volume.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(36570433u, string.Format(CultureInfo.InvariantCulture, "Adding index on searchcounts table by query count '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddIndexForZeroTermsQueryCompletions);
	}
}
