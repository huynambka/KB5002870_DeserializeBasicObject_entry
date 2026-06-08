using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.27.0")]
internal class UpdateCrawledPropertiesRefinerTypeInSearchSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Update CrawledProperties managed property refiner type to deep";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8754712u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CrawledProperties");
	}
}
