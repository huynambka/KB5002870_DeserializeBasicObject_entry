using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.23.0")]
internal class AddCrawledPropertiesProperty : SearchAdminDatabaseAction
{
	public override string Description => "Add CrawledProperties property with latent refinement.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4850711u, string.Format(CultureInfo.InvariantCulture, "Add CrawledProperties property with latent refinement in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CrawledProperties");
	}
}
