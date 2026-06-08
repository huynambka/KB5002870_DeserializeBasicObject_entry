using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PhoneNotificationsFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		base.FeatureActivated(properties);
		SQM.DpIncrementOne(SQMDP.DATAID_NOSITESNOTIFICATIONACTIVATED);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope"));
		}
		ULS.SendTraceTag(889889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Upgrading PhonePNSubscriber feature at {0}. Current version: {1}, Target version: {2}", sPWeb.Url, feature.Version, feature.Definition.Version);
		ULS.SendTraceTag(889921u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully upgraded PhonePNSubscriber feature at {0}.", sPWeb.Url);
	}
}
