using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Administration;

internal sealed class SharedServicesFeature : SPFeatureReceiver
{
	private const string BasicTasksViewId = "8";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(913338228u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Installing Shared Services feature.");
		ApplicationServerJob.Register();
		ApplicationServerAdministrationServiceJob.Register();
		LicensingJob.Register();
		Licensing.SyncConfigurationDatabase();
		StaticSqmDataCollectionJob.Register();
		OSSVssDiscoveryHelper.Register();
		ULS.SendTraceTag(913338229u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Shared Services feature installed.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(913338230u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Uninstalling Shared Services feature.");
		ApplicationServerJob.Unregister();
		LicensingJob.Unregister();
		StaticSqmDataCollectionJob.Unregister();
		ULS.SendTraceTag(913338231u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Shared Services feature uninstalled.");
	}
}
