using System;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class InPlaceRecordsFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (properties != null && properties.Feature != null && properties.Feature.Parent != null)
		{
			SPSite val = (SPSite)properties.Feature.Parent;
			if (Records.GetRecordDefinitionForSite(val) == RecordRestrictions.None)
			{
				Records.SetRecordDefinitionForSite(val, val.RootWeb.WebTemplate.Equals("OFFILE", StringComparison.OrdinalIgnoreCase) ? RecordRestrictions.BlockDelete : (RecordRestrictions.BlockDelete | RecordRestrictions.BlockEdit));
			}
			CommonUtility.AddEventHandler(val.EventReceivers, ListTemplateProvisioningEventReceiver.ReceiverName, typeof(ListTemplateProvisioningEventReceiver), (SPEventReceiverType)10104, 1000);
			CommonUtility.AddEventHandler(val.EventReceivers, "ECM_HoldRecordPropertyPurgeEventReceiver", typeof(HoldRecordSiteEventReceiver), (SPEventReceiverType)1, 1000);
			ULS.SendTraceTag(1698195248u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "List event receiver for records library(ListAdded) & Purge Records and Holds Properties (ItemAdding) event handlers added to SPSite : {0}", val.Url);
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (properties != null && properties.Feature != null && properties.Feature.Parent != null)
		{
			SPSite val = (SPSite)properties.Feature.Parent;
			CommonUtility.RemoveEventHandler(val.EventReceivers, ListTemplateProvisioningEventReceiver.ReceiverName, (SPEventReceiverType)10104);
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
