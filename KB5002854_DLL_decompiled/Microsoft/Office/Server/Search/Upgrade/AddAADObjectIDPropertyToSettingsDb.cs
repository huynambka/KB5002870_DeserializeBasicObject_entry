using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class AddAADObjectIDPropertyToSettingsDb : SearchSettingsDatabaseAction
{
	private const string UpaMsonlineObjectId = "msOnline-ObjectId";

	private const string ManagedPropertyAadObjectId = "AADObjectID";

	private const string CrawlPropertyPrefix = "urn:schemas-microsoft-com:sharepoint:portal:profile:";

	private readonly Guid _peoplePropertyCategory = new Guid("00110329-0000-0110-C000-000000111146");

	public override string Description => "Add new AADObjectID ManagedProperty and CrawlProperty with mapping.";

	public override void Upgrade()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "urn:schemas-microsoft-com:sharepoint:portal:profile:", "msOnline-ObjectId" });
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(6686174u, string.Format(CultureInfo.InvariantCulture, "Insert managed property '{0}', crawled property '{1}'.", new object[2] { "AADObjectID", text }));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("AADObjectID");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(_peoplePropertyCategory, text);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("AADObjectID");
	}
}
