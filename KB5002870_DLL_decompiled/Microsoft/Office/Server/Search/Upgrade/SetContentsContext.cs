using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.79.0")]
internal class SetContentsContext : SearchAdminDatabaseAction
{
	public override string Description => "Move the Content and ContentExcludeFromSummaries managed properties to context 7";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455690u, string.Format(CultureInfo.InvariantCulture, "Updates Contents to context 7 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Contents");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ContentExcludeFromSummaries");
	}
}
