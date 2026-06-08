using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

public sealed class SPFeatureActivationContext
{
	private readonly Guid id;

	private readonly Guid taxonomyFieldAddedFeatureId = new Guid("73EF14B1-13A9-416b-A9B5-ECECA2B0604C");

	public static SPFeatureActivationContext Current
	{
		get
		{
			SPFeatureActivationContext sPFeatureActivationContext = SPThreadContext.Get<SPFeatureActivationContext>();
			ULS.SendTraceWithCallStackTag(4579617u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx, "Returning activation context {0} with phase {1}", sPFeatureActivationContext.id, sPFeatureActivationContext.ActivationPhase);
			return sPFeatureActivationContext;
		}
	}

	internal SPFeatureActivationPhase ActivationPhase { get; set; }

	internal bool IsAsynchronousFeatureActivationPhase { get; set; }

	internal bool DelayActivateCTypesFeature { get; set; }

	internal string WebTemplate { get; set; }

	internal SPFeatureActivationInfoCollection FeaturesToActivateOnCopy { get; set; }

	internal SPFeatureActivationInfoCollection FeaturesToActivateAsync { get; set; }

	internal Guid SiteMasterId { get; set; }

	public SPFeatureActivationContext()
	{
		id = Guid.NewGuid();
		ActivationPhase = SPFeatureActivationPhase.None;
		FeaturesToActivateOnCopy = new SPFeatureActivationInfoCollection();
		FeaturesToActivateAsync = new SPFeatureActivationInfoCollection();
	}

	internal void Clear()
	{
		ULS.SendTraceTag(4579618u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Clearing feature activation context. Current phase = {0}, Features to activate on copy = {1}, Features to activate asynchronously = {2}", ActivationPhase, FeaturesToActivateOnCopy.Count, FeaturesToActivateAsync.Count);
		ActivationPhase = SPFeatureActivationPhase.None;
		FeaturesToActivateOnCopy.Clear();
		FeaturesToActivateAsync.Clear();
		IsAsynchronousFeatureActivationPhase = false;
		DelayActivateCTypesFeature = false;
		WebTemplate = "INVALID";
	}

	public SPFeatureActivationPhase GetEffectiveFeatureActivationPhase(Guid featureId)
	{
		if (ActivationPhase != SPFeatureActivationPhase.CopyingSiteFromSiteMaster)
		{
			return ActivationPhase;
		}
		if (!IsTwoPhaseFeatureActivationEnabled(featureId))
		{
			return SPFeatureActivationPhase.None;
		}
		foreach (SPFeatureActivationInfo item in FeaturesToActivateOnCopy)
		{
			if (item.FeatureId == featureId)
			{
				return ActivationPhase;
			}
		}
		return SPFeatureActivationPhase.None;
	}

	public bool IsTwoPhaseFeatureActivationEnabled(Guid featureId)
	{
		bool isEnabled = false;
		DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.TwoPhaseFeatureActivationCallOut, null, Guid.Empty, out isEnabled);
		if (isEnabled && featureId == taxonomyFieldAddedFeatureId)
		{
			DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.TwoPhaseFeatureActivationCallOutTaxonomy, null, Guid.Empty, out isEnabled);
		}
		return isEnabled;
	}

	internal bool IsAsyncFeatureActivationEnabled(string template)
	{
		switch (template)
		{
		case "SPSPERS":
			return true;
		case "GROUP":
			return true;
		case "STS":
			return true;
		case "SITEPAGEPUBLISHING":
			return true;
		default:
			ULS.SendTraceTag(17367695u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Async Feature is not enabled for Template {0}", template);
			return false;
		}
	}
}
