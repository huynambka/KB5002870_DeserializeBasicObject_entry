using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.173.0")]
internal class UpdateOOTBSchema_TagsMappings : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB schema to add the mapping between the MetadataAllTagsInfo and Tags.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457629u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema to add the mapping between the MetadataAllTagsInfo and Tags in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Tags");
	}
}
