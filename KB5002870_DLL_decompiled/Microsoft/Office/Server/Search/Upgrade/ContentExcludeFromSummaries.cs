using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.156.0")]
internal class ContentExcludeFromSummaries : SearchAdminDatabaseAction
{
	public override string Description => "Map several crawled properties to the managed property ContentExcludeFromSummaries.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457612u, string.Format(CultureInfo.InvariantCulture, "Map several crawled properties to the managed property ContentExcludeFromSummaries in database {0}.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(Guid.Parse("64AE120F-487D-445A-8D5A-5258F99CB970"), "Content-Type");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(Guid.Parse("00130329-0000-0130-C000-000000131346"), "ows_DocumentLink");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(Guid.Parse("0B63E343-9CCC-11D0-BCDB-00805FCCCE04"), "36");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ContentExcludeFromSummaries");
	}
}
