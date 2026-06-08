using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class DelveControlsHostFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(8261765u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Installed Delve Controls Host feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(8261766u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Uninstalled Delve Controls Host feature.");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(8261767u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activated Delve Controls Host feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(8261768u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivated Delve Controls Host feature.");
	}
}
