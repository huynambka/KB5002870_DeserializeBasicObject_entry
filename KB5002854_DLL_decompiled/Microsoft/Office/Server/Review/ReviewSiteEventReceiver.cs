using System;
using System.Security;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Review;

internal class ReviewSiteEventReceiver : SPWebEventReceiver
{
	public override void SiteDeleting(SPWebEventProperties properties)
	{
		try
		{
			if (properties != null && properties.Web != null && properties.FullUrl == SPComplianceUtility.GetReviewCenterUrl(properties.Web))
			{
				SPComplianceUtility.SetReviewCenterUrl(properties.Web.Site, null);
				ULS.SendTraceTag(21598624u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Review center site url property removed: {0}", properties.FullUrl);
			}
		}
		catch (SecurityException ex)
		{
			ULS.SendTraceTag(21598625u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Couldn't remove review center url property during site deleting event, for security reasons: {0}", ex.ToString());
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = ex.Message;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21598626u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Couldn't remove review center url property during site deleting event: {0}", ex2.ToString());
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ReviewCenterDeletingFailed);
		}
	}
}
