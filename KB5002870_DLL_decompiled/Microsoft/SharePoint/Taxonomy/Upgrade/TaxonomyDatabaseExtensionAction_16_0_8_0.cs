using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.8.0")]
internal class TaxonomyDatabaseExtensionAction_16_0_8_0 : TaxonomyDatabaseExtensionAction
{
	public override string Description => "Grant [tax] schema permissions to database roles";

	public override void Upgrade()
	{
		ULS.SendTraceTag(7702546u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyDatabaseExtensionAction_16_0_8_0.Upgrade() called");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF EXISTS (SELECT * FROM sys.database_principals WHERE '[' + name + ']' = N'[SPDataAccess]' AND type = 'R')\r\n    GRANT SELECT,DELETE,UPDATE,EXECUTE,INSERT ON SCHEMA :: [tax] TO [SPDataAccess];\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sys.database_principals WHERE '[' + name + ']' = N'[SPReadOnly]' AND type = 'R')\r\n    GRANT SELECT ON SCHEMA :: [tax] TO [SPReadOnly];\r\nGO\r\n", 300);
		ULS.SendTraceTag(7702547u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyDatabaseExtensionAction_16_0_8_0.Upgrade() completed successfully");
	}
}
