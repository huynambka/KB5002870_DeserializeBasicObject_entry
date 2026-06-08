using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.94.0")]
internal class UpdateEntityExtractionMPs : SearchAdminDatabaseAction
{
	public override string Description => "Update the EntityExtractorBitMap and NoWordbreaker managed properties for entity extraction";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455704u, string.Format(CultureInfo.InvariantCulture, "Update the EntityExtractorBitMap and NoWordbreaker managed properties for database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Title");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Notes");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("companies");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner1");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner2");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner3");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner4");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner5");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordExactCustomRefiner");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner1");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner2");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner3");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner4");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner5");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartExactCustomRefiner");
	}
}
