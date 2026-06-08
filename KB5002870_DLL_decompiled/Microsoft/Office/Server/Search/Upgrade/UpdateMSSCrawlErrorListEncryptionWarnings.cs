using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.36.0")]
internal class UpdateMSSCrawlErrorListEncryptionWarnings : SearchAdminDatabaseAction
{
	public override string Description => "Update the MSSCrawlErrorList table to include DocParser encryption warnings";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5812899u, string.Format(CultureInfo.InvariantCulture, "Added warning for encyption in MSSCrawlErrorList in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateMSSCrawlErrorListAddingDocParserEncyptionWarnings);
	}
}
