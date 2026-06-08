using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.159.0")]
internal class AddTermTitleCrawledProperty : SearchAdminDatabaseAction
{
	public override string Description => "Add a title property for friendly url pages that will override ootb page title.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457615u, string.Format(CultureInfo.InvariantCulture, "Adds TermTitle property in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "TermTitle");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Title");
	}
}
