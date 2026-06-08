using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.108.0")]
internal class EntityExtractorsInManagedPropOverrides : SearchAdminDatabaseAction
{
	public override string Description => "Add entity extractor columns to the table MSSManagedPropOverrides";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455746u, string.Format(CultureInfo.InvariantCulture, "Add entity extractor columns to the table MSSManagedPropOverrides on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.EntityExtractionInManagedPropOverrides);
	}
}
