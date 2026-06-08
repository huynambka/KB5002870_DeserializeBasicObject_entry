using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.210.0")]
internal class UpdateMicrofeedHashTagProperties : SearchAdminDatabaseAction
{
	public override string Description => "Update schema to remove existing tags managed property for Microfeed list, and add mapping for Tags property";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2482383u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_SearchTag1");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_SearchTag2");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_SearchTag3");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Tags");
	}
}
