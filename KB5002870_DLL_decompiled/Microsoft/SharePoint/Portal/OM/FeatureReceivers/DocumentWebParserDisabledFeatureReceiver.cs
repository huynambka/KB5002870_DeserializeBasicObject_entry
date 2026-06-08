using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.OM.FeatureReceivers;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class DocumentWebParserDisabledFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(6063971u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "DocumentWebParserDisabledFeatureReceiver. Activation begins");
		if (properties == null || properties.Feature == null)
		{
			ULS.SendTraceTag(6064000u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "DocumentWebParserDisabledFeatureReceiver null properties or Feature. Activation skipped");
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(6064001u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "DocumentWebParserDisabledFeatureReceiver null web object. Activation skipped");
			return;
		}
		MySiteDocumentParserHelpers.SetNewValueForDocumentsLibraryParserDisabledFlag(val, value: true);
		ULS.SendTraceTag(6064002u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "DocumentWebParserDisabledFeatureReceiver. Activation finishes");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(6064003u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "DocumentWebParserDisabledFeatureReceiver. Deactivation begins");
		if (properties == null || properties.Feature == null)
		{
			ULS.SendTraceTag(6064004u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "DocumentWebParserDisabledFeatureReceiver null properties or null Feature. Deactivation skipped");
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(6064005u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "DocumentWebParserDisabledFeatureReceiver null web object. Deactivation skipped");
			return;
		}
		MySiteDocumentParserHelpers.SetNewValueForDocumentsLibraryParserDisabledFlag(val, value: false);
		ULS.SendTraceTag(6064006u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "DocumentWebParserDisabledFeatureReceiver. Deactivation finishes");
	}
}
