using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.145.0")]
internal class SitePathUpgrade : SearchAdminDatabaseAction
{
	public override string Description => "Update the schema for the SitePath managed property.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457601u, string.Format(CultureInfo.InvariantCulture, "Update the schema for SitePath managed property in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SitePath");
	}
}
