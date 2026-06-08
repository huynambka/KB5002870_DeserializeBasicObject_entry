using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.74.0")]
internal class UpdateToFriendlierAutoCreatedPropertyNames : SearchAdminDatabaseAction
{
	public override string Description => "Update the OOTB schema properties to new auto created property naming scheme.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455685u, string.Format(CultureInfo.InvariantCulture, "Updating property names according to new naming rules for auto created managed properties in database '{0}'", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateToFriendlierAutoCreatedPropertyNames);
	}
}
