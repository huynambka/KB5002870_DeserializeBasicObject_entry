using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.54.0")]
internal class AddPartitionKeyPropertyToSearchSettingsSB : SearchSettingsDatabaseAction
{
	private const string managedPropertyName = "PartitionKey";

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Add managed property {0}, to filter documents at query time.", new object[1] { "PartitionKey" });

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(19011229u, string.Format(CultureInfo.InvariantCulture, "Create managed property {0} in database '{1}'.", new object[2]
		{
			"PartitionKey",
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PartitionKey");
	}
}
