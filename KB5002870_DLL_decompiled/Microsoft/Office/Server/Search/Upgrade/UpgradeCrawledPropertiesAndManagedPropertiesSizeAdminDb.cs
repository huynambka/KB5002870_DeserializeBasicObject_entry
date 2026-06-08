using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.89.0")]
internal class UpgradeCrawledPropertiesAndManagedPropertiesSizeAdminDb : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade MaxResultSize and MaxNumberOfValues for CrawledProperties and ManagedProperties managed properties";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CrawledProperties");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ManagedProperties");
	}
}
