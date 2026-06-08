using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MasterJobFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		FSMasterJobDefinition.RegisterJob();
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		FSMasterJobDefinition.UnRegisterJob();
	}
}
