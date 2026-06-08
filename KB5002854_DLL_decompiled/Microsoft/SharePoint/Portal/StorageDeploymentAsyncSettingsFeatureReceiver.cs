using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.SharePoint.Portal;

internal sealed class StorageDeploymentAsyncSettingsFeatureReceiver : SPFeatureReceiver
{
	private static readonly PersonalSiteCapabilities capability = PersonalSiteCapabilities.Storage;

	private static readonly string dependentSiteFeatureID = "0EE1129F-A2F3-41A9-9E9C-C7EE619A8C33";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(19251801u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: StorageDeploymentAsyncSettingsFeatureReceiver...");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		Guid guid = new Guid(dependentSiteFeatureID);
		if (val.Features[guid] == null)
		{
			throw new InvalidOperationException("Dependent Feature MySiteStorageDeployment is Not Activated!!");
		}
		CapabilitiesUtility capabilitiesUtility = new CapabilitiesUtility(val);
		capabilitiesUtility.Add(capability);
		ULS.SendTraceTag(19251802u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: StorageDeploymentAsyncSettingsFeatureReceiver: FeatureActivated on Site = [{0}]", val.Url);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(19251803u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: StorageDeploymentAsyncSettingsFeatureReceiver DeActivating Feature");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		CapabilitiesUtility capabilitiesUtility = new CapabilitiesUtility(val);
		capabilitiesUtility.Remove(capability);
		ULS.SendTraceTag(19251804u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: StorageDeploymentAsyncSettingsFeatureReceiver Feature DeActivation on Site = [{0}]", val.Url);
	}
}
