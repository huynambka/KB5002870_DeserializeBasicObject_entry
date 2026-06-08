using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class UpdateIncrementalItemsAlgorithm : UpdateItemsAlgorithm
{
	internal UpdateIncrementalItemsAlgorithm()
	{
	}

	public override HybridTaxonomyStatus UpdateTaxonomyItems(RemoteDataPack remoteDataPack, UserPrincipalNameMapper userPrincipalNameMapper, bool isFullProperties, bool isFirstUpdate)
	{
		ULS.SendTraceTag(18932817u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to update incremental taxonomy items.");
		HybridTaxonomyStatus result = base.UpdateTaxonomyItems(remoteDataPack, userPrincipalNameMapper, isFullProperties, isFirstUpdate);
		ULS.SendTraceTag(18932818u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished updating incremental taxonomy items.");
		return result;
	}
}
