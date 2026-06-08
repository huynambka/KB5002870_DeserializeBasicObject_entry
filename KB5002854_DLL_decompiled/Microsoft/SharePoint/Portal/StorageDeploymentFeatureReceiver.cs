using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Portal;

internal sealed class StorageDeploymentFeatureReceiver : SPFeatureReceiver
{
	private static readonly PersonalSiteCapabilities capability = PersonalSiteCapabilities.Storage;

	private static readonly string[] dependentSiteFeatureIDs = new string[4] { "F661430E-C155-438e-A7C6-C68648F1B119", "E9C0FF81-D821-4771-8B4C-246AA7E5E9EB", "915c240e-a6cc-49b8-8b2c-0bff8b553ed3", "6928B0E5-5707-46a1-AE16-D6E52522D52B" };

	private static readonly string[] dependentWebFeatureIDs = new string[1] { "41BAA678-AD62-41ef-87E6-62C8917FC0AD" };

	private static Guid MySiteStorageDeploymentAsyncSettingsId = new Guid("65DC9A55-4124-4A98-BBA6-E3624A0E2688");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1418688u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: StorageDeploymentFeatureReceiver...");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(properties.Feature.DefinitionId);
		if ((int)effectiveFeatureActivationPhase != 2)
		{
			string[] array = dependentSiteFeatureIDs;
			foreach (string g in array)
			{
				Guid guid = new Guid(g);
				if (val.Features[guid] == null)
				{
					val.Features.Add(guid, false);
				}
			}
			SPWeb rootWeb = val.RootWeb;
			if (rootWeb != null)
			{
				string[] array2 = dependentWebFeatureIDs;
				foreach (string g2 in array2)
				{
					Guid guid2 = new Guid(g2);
					if (rootWeb.Features[guid2] == null)
					{
						rootWeb.Features.Add(guid2, false);
					}
				}
			}
		}
		if ((int)effectiveFeatureActivationPhase != 1)
		{
			CapabilitiesUtility capabilitiesUtility = new CapabilitiesUtility(val);
			capabilitiesUtility.Add(capability);
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MinODBMySiteStorageDeployment) && (int)effectiveFeatureActivationPhase != 0 && val.Features[MySiteStorageDeploymentAsyncSettingsId] == null)
		{
			val.Features.Add(MySiteStorageDeploymentAsyncSettingsId, false);
		}
		ULS.SendTraceTag(1418689u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: StorageDeploymentFeatureReceiver: My Site MicroBlog List FeatureActivated Site = [{0}]", val.Url);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1418690u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: StorageDeploymentFeatureReceiver DeActivating Feature");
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
		ULS.SendTraceTag(1418691u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: StorageDeploymentFeatureReceiver Feature DeActivation on Site = [{0}]", val.Url);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1716305u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureUpgrading: StorageDeploymentFeatureReceiver upgrade action '{0}' starting.", upgradeActionName);
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (upgradeActionName.Equals("EnableMySiteLayoutsFeature", StringComparison.OrdinalIgnoreCase))
		{
			val.Features.Add(new Guid("6928B0E5-5707-46a1-AE16-D6E52522D52B"), true);
		}
		if (upgradeActionName.Equals("AddToPersonalSiteCapabilities", StringComparison.OrdinalIgnoreCase))
		{
			CapabilitiesUtility capabilitiesUtility = new CapabilitiesUtility(val);
			capabilitiesUtility.EnsureCapabilities(capability);
		}
		ULS.SendTraceTag(1716306u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureUpgrading: StorageDeploymentFeatureReceiver upgrade action '{0}' complete.", upgradeActionName);
	}
}
