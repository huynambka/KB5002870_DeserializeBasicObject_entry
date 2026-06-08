using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Translation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TranslationTimerJobsFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull((object)receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull((object)receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(1639392u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobsFeatureHandler.FeatureActivating: Feature activating.");
		try
		{
			object parent = receiverProperties.Feature.Parent;
			SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
			if (val is SPAdministrationWebApplication)
			{
				ULS.SendTraceTag(1639393u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobsFeatureHandler.FeatureActivating: Omitting registration of translation timer jobs because this is an administration web application.");
			}
			else
			{
				Provisioner.ProvisionTranslationTimerJobs(val);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639394u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslationTimerJobsFeatureHandler.FeatureActivating: Feature activation failed due to unexpected exception.  (Exception: {0})", ex);
			throw;
		}
		ULS.SendTraceTag(1639395u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobsFeatureHandler.FeatureActivating: Feature activated.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
		ULS.SendTraceTag(1639424u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobsFeatureHandler.FeatureDeactivating: Feature deactivated.");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1639425u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobsFeatureHandler.FeatureInstalled: Feature installed.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1639426u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobsFeatureHandler.FeatureUninstalling: Feature uninstalled.");
	}
}
