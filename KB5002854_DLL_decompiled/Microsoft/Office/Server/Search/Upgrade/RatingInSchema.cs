using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.191.0")]
internal class RatingInSchema : SearchAdminDatabaseAction
{
	public override string Description => "Creates Ratings properties.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457675u, string.Format(CultureInfo.InvariantCulture, "Creates Rating properties in the database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("AverageRating");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("RatingCount");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(Guid.Parse("00130329-0000-0130-C000-000000131346"), "ows_AverageRating");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(Guid.Parse("00130329-0000-0130-C000-000000131346"), "ows_RatingCount");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("AverageRating");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("RatingCount");
	}
}
