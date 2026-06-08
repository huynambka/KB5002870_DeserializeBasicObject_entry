using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal;

internal sealed class SocialDeploymentFeatureReceiver : SPFeatureReceiver
{
	private static readonly PersonalSiteCapabilities capability = PersonalSiteCapabilities.Social;

	private static readonly string[] dependentSiteFeatureIDs = new string[4] { "F661430E-C155-438e-A7C6-C68648F1B119", "DFA42479-9531-4BAF-8873-FC65B22C9BD4", "FA8379C9-791A-4FB0-812E-D0CFCAC809C8", "915c240e-a6cc-49b8-8b2c-0bff8b553ed3" };

	private static readonly string[] dependentWebFeatureIDs = new string[1] { "EA23650B-0340-4708-B465-441A41C37AF7" };

	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1418656u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: SocialDeploymentFeatureReceiver...");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(5572481u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "FeatureActivated: SocialDeploymentFeatureReceiver: site is null");
		}
		try
		{
			CapabilitiesUtility capabilitiesUtility = new CapabilitiesUtility(val);
			string[] array = dependentSiteFeatureIDs;
			foreach (string text in array)
			{
				Guid guid = new Guid(text);
				if (val.Features[guid] == null)
				{
					val.Features.Add(guid, false);
					continue;
				}
				ULS.SendTraceTag(5572482u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "FeatureActivated: SocialDeploymentFeatureReceiver: feature {0} is already present", text);
			}
			SPWeb rootWeb = val.RootWeb;
			if (rootWeb == null)
			{
				ULS.SendTraceTag(5572483u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "FeatureActivated: SocialDeploymentFeatureReceiver: rootweb is null");
			}
			string[] array2 = dependentWebFeatureIDs;
			foreach (string g in array2)
			{
				rootWeb.Features.Add(new Guid(g), true);
			}
			capabilitiesUtility.Add(capability);
			if (!capabilitiesUtility.VerifyCapabilities(PersonalSiteCapabilities.Social))
			{
				ULS.SendTraceTag(5572484u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "FeatureActivated: SocialDeploymentFeatureReceiver: site does not have social capability");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5572485u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "FeatureActivated: SocialDeploymentFeatureReceiver: Exception on feature activation for site {0}: {1}", val.Url, ex);
			throw;
		}
		ULS.SendTraceTag(1418657u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: SocialDeploymentFeatureReceiver: My Site MicroBlog List FeatureActivated Site = [{0}]", val.Url);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1418658u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: SocialDeploymentFeatureReceiver Feature");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		CapabilitiesUtility capabilitiesUtility = new CapabilitiesUtility(val);
		capabilitiesUtility.Remove(capability);
		string[] array = dependentSiteFeatureIDs;
		foreach (string g in array)
		{
			val.Features.Remove(new Guid(g), true);
		}
		SPWeb rootWeb = val.RootWeb;
		if (rootWeb != null)
		{
			string[] array2 = dependentWebFeatureIDs;
			foreach (string g2 in array2)
			{
				rootWeb.Features.Remove(new Guid(g2), true);
			}
		}
		ULS.SendTraceTag(1418659u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: SocialDeploymentFeatureReceiver Feature DeActivation on Site = [{0}]", val.Url);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(2117714u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureUpgrading: SocialDeploymentFeatureReceiver upgrade action '{0}' starting.", upgradeActionName);
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (upgradeActionName.Equals("AddToPersonalSiteCapabilities", StringComparison.OrdinalIgnoreCase))
		{
			CapabilitiesUtility capabilitiesUtility = new CapabilitiesUtility(val);
			capabilitiesUtility.EnsureCapabilities(capability);
		}
		else if (upgradeActionName.Equals("UpgradeMicroBlogFeature", StringComparison.OrdinalIgnoreCase))
		{
			UpgradeUtility.DeactivateFeature(Log, val.Features, MySiteConstants.MySiteMicroBlogListFeatureGuid);
			UpgradeUtility.ReactivateFeature(Log, val.RootWeb.Features, MySiteConstants.MySiteMicroBlogListFeatureGuid, addIfMissing: true);
		}
		ULS.SendTraceTag(2117715u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureUpgrading: SocialDeploymentFeatureReceiver upgrade action '{0}' complete.", upgradeActionName);
	}
}
