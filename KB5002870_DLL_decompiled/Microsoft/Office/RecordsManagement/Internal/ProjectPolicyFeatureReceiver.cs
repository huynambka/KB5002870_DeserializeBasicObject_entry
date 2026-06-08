using System.Security.Permissions;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ProjectPolicyFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		ULS.SendTraceTag(816917u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureActivating: start.");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(816918u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureActivating: early return because the site is null.");
			return;
		}
		SPFeatureCollection features = val.Features;
		if (features != null)
		{
			if (features[DlcFeatureIds.ListPolicy] == null)
			{
				features.Add(DlcFeatureIds.ListPolicy);
				ULS.SendTraceTag(885320u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureActivating: successfully activate List Policy feature.");
			}
			else
			{
				ULS.SendTraceTag(885321u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ProjectBasedRetention FeatureActivating: no need to activate List Policy feature since it is already on.");
			}
		}
		ProjectPolicyItemListUtility.CreateProjectPolicyItemList(val);
		ULS.SendTraceTag(816919u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureActivating: successfully create the Project Policy Item List.");
		CommonUtility.AddEventHandler(val.EventReceivers, ProjectRetentionWebEventReceiver.ReceiverName, typeof(ProjectRetentionWebEventReceiver), (SPEventReceiverType)10202, ProjectRetentionWebEventReceiver.SequenceNumber, (SPEventReceiverSynchronization)1);
		ULS.SendTraceTag(885322u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureActivating: successfully add WebDeleted Event Receiver.");
		ULS.SendTraceTag(816920u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureActivating: end.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		ULS.SendTraceTag(816921u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureDeactivating: start.");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(816922u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureDeactivating: early return because the site is null.");
			return;
		}
		ProjectPolicyItemListUtility.RemoveProjectPolicyItemList(val);
		ULS.SendTraceTag(816923u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureDeactivating: successfully remove the Project Policy Item List.");
		CommonUtility.RemoveEventHandler(val.EventReceivers, ProjectRetentionWebEventReceiver.ReceiverName, (SPEventReceiverType)10202);
		ULS.SendTraceTag(885323u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureDeactivating: successfully remove WebDeleted Event Receiver.");
		ULS.SendTraceTag(816924u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ProjectBasedRetention FeatureDeactivating: end.");
	}
}
