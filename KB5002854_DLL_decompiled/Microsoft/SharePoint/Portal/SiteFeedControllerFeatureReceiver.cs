using System;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal;

internal sealed class SiteFeedControllerFeatureReceiver : SPFeatureReceiver
{
	private static readonly string[] dependentSiteFeatureIDs = new string[1] { "15A572C6-E545-4D32-897A-BAB6F5846E18" };

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1958815u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: START: SiteFeedControllerFeatureReceiver");
		if (properties.Feature.Parent == null || !(properties.Feature.Parent is SPWeb))
		{
			throw new ArgumentException("Unable to get parent of the feature");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		SPServiceContext context = SPServiceContext.GetContext(val.Site);
		if (UserProfileApplicationProxy.IsAvailable(context))
		{
			string[] array = dependentSiteFeatureIDs;
			foreach (string g in array)
			{
				val.Features.Add(new Guid(g), false);
			}
		}
		ULS.SendTraceTag(1958816u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: END: SiteFeedControllerFeatureReceiver on Web = [{0}]", val.Url);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1958817u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: START: SiteFeedControllerFeatureReceiver");
		if (properties.Feature.Parent == null || !(properties.Feature.Parent is SPWeb))
		{
			throw new ArgumentException("Unable to get parent of the feature");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		string[] array = dependentSiteFeatureIDs;
		foreach (string g in array)
		{
			val.Features.Remove(new Guid(g), true);
		}
		ULS.SendTraceTag(1958818u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: END: SiteFeedControllerFeatureReceiver on Web = [{0}]", val.Url);
	}
}
