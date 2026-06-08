using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.106.0")]
internal class UpgradeOOTBSchemaRefinableProperties : SearchAdminDatabaseAction
{
	public override string Description => "Updates refinable OOTB managed properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455744u, string.Format(CultureInfo.InvariantCulture, "Updates refinable managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("AttachmentType");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CombinedUserProfileNames");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SPContentType");
		UpdateGenericProperties(oOTBSchemaDefinitionOSS, 100, "RefinableString");
		UpdateGenericProperties(oOTBSchemaDefinitionOSS, 50, "RefinableInt");
		UpdateGenericProperties(oOTBSchemaDefinitionOSS, 20, "RefinableDate");
		UpdateGenericProperties(oOTBSchemaDefinitionOSS, 10, "RefinableDecimal");
		UpdateGenericProperties(oOTBSchemaDefinitionOSS, 10, "RefinableDouble");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Text1");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Text2");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Text3");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SPVersion");
	}

	private static void UpdateGenericProperties(OOTBSchemaDefinition schema, int num, string name)
	{
		for (int i = 0; i < num; i++)
		{
			schema.UpgradeManagedProperty(name + i.ToString("D2"));
		}
	}
}
