using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.125.0")]
internal class AddDocparsingMaxInputWarning : SearchAdminDatabaseAction
{
	public override string Description => "Add SrchDOCPARSING_S_MAX_INPUT_ERROR error where parsers by design fail on large input.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(22823176u, string.Format(CultureInfo.InvariantCulture, "Adding warning for too large input documents in MSSCrawlErrorList in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddMaxInputSizeError);
	}
}
