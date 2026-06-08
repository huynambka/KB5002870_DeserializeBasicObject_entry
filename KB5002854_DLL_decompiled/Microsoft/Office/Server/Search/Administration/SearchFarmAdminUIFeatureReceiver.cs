using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SearchFarmAdminUIFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824632u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Installed SearchFarmAdminUI feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824633u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Uninstalled SearchFarmAdminUI feature.");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824880u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activating SearchFarmAdminUI feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824883u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Done deactivating SearchFarmAdminUI feature.");
	}
}
