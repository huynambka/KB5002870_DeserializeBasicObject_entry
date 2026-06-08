using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.225.0")]
internal class RemovingAuthorManagedPropertyFromAlertSigntaure : SearchAdminDatabaseAction
{
	public override string Description => "Removing the Author managed psroperty from the search alert signtaure";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2741920u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Author");
	}
}
