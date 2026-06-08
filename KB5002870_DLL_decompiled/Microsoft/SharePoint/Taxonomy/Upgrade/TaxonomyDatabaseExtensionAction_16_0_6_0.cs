using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class TaxonomyDatabaseExtensionAction_16_0_6_0 : TaxonomyDatabaseExtensionAction
{
	public override void Upgrade()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		ULS.SendTraceTag(7135712u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyDatabaseExtensionAction_16_0_6_0.Upgrade() called");
		SPContentDatabase contentDatabase = (SPContentDatabase)((SPAction)this).UpgradableObject;
		TaxonomyDatabaseAdapter adapterForContentDatabase = TaxonomyDatabaseMapperBase.GetAdapterForContentDatabase(contentDatabase);
		TaxonomyDatabaseExtension.ProvisionSchema(adapterForContentDatabase, ((SPDatabaseAction)this).SqlSession);
		ULS.SendTraceTag(7135713u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TaxonomyDatabaseExtensionAction_16_0_6_0.Upgrade() completed successfully");
	}
}
