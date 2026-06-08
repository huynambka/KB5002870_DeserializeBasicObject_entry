using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class XmlSitemapFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(1594890u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SEO feature activating.");
		((SPFeatureReceiver)this).FeatureActivated(properties);
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(1594891u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Failed to retrieve site to write robots.txt.");
		}
		else
		{
			RobotsTxtWriter robotsTxtWriter = new RobotsTxtWriter(val);
			robotsTxtWriter.WriteRobotsTxt();
		}
		ULS.SendTraceTag(1594892u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "XmlSitemap feature activation event handled successfully.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		ULS.SendTraceTag(1594893u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SEO Feature deactivation event handled.");
	}
}
