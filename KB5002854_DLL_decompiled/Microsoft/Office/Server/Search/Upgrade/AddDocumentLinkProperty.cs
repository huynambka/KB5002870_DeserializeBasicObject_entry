using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.113.0")]
internal class AddDocumentLinkProperty : SearchAdminDatabaseAction
{
	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private readonly string[] property = new string[2] { "DocumentLink", "ows_DocumentLink" };

	public override string Description => "Add DocumentLink managed property and map it to ows_DocumentLink crawl property.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(20525722u, string.Format(CultureInfo.InvariantCulture, "Adding DocumentLink managed property '{0}' and mapping from '{1}'.", new object[2]
		{
			property[0],
			property[1]
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(property[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, property[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(property[0]);
	}
}
