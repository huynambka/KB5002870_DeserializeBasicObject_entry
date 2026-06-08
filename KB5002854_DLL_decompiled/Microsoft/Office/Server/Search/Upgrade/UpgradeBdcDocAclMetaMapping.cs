using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.212.0")]
internal class UpgradeBdcDocAclMetaMapping : SearchAdminDatabaseAction
{
	public override string Description => "Create crawled property mapping for docaclmeta field.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2482968u, string.Format(CultureInfo.InvariantCulture, "Creating crawled property for docaclmeta in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("2EDEBA9A-0FA8-4020-8A8B-30C3CDF34CCD"), "docaclmeta");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("docaclmeta");
	}
}
