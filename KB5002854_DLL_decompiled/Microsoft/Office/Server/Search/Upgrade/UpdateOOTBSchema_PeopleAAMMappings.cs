using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.111.0")]
internal class UpdateOOTBSchema_PeopleAAMMappings : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB schema for specific People properties to trigger Alternate Access Mappings.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455749u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema for People managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("OrgUrls");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("HierarchyUrl");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("OrgParentUrls");
	}
}
