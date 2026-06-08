using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EmailRoutingFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		CommonUtilities.ConfirmNotNull((object)properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		try
		{
			SPWeb currentWeb = (SPWeb)properties.Feature.Parent;
			if (currentWeb.Site.Features[DlcFeatureIds.DocumentRoutingResources] == null || currentWeb.Features[DlcFeatureIds.DocumentRouting] == null)
			{
				throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.NoPreReqFeatureForEmailRouting));
			}
			CultureUtility.RunWithWebCulture(currentWeb, delegate
			{
				EmailRecordsHandler.EnsureSetupSubmittedRecordsList(currentWeb);
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2004449386u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Email Routing: Failed to activate email routing feature. Exception: {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
