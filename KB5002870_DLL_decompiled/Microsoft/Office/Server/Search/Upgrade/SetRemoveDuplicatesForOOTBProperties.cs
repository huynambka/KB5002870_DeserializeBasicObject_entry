using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.83.0")]
internal class SetRemoveDuplicatesForOOTBProperties : SearchAdminDatabaseAction
{
	public override string Description => "Set the RemoveDuplicates flag to the default value of true for all OOTB managed properties.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455694u, string.Format(CultureInfo.InvariantCulture, "Set the RemoveDuplicates flag to the default value of true for all OOTB managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.SetRemoveDuplicatesForOOTBProperties);
	}
}
