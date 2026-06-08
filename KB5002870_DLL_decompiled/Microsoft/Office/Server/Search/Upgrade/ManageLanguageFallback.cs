using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.166.0")]
internal class ManageLanguageFallback : SearchAdminDatabaseAction
{
	public override string Description => "Creates a crawl property and a managed property for handling Language fallback. Maps the crawled property to managed property.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457622u, string.Format(CultureInfo.InvariantCulture, "Creates a crawl and managed property mapping for handling Language fallback in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(Guid.Parse("012357BD-1113-171D-1F25-292BB0B0B0B0"), "107");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("FallbackLanguage");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("FallbackLanguage");
	}
}
