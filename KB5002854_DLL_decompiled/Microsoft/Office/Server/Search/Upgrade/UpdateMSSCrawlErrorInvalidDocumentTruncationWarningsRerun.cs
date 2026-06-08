using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.143.0")]
internal class UpdateMSSCrawlErrorInvalidDocumentTruncationWarningsRerun : SearchAdminDatabaseAction
{
	public override string Description => "Rerun update the MSSCrawlErrorList table to include DocParser warnings for invalid document truncations";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(24971083u, string.Format(CultureInfo.InvariantCulture, "Added warnings for invalid document truncations in MSSCrawlErrorList in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateMSSCrawlErrorListAddingInvalidDocumentTruncationWarnings);
	}
}
