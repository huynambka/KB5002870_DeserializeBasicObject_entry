using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Project.Server.Capabilities;

internal sealed class EditProjectUtilizationInfoCapabilityProvider : IProjectServerCapabilityProvider
{
	ProjectServerCapability IProjectServerCapabilityProvider.Capability => new ProjectServerCapability(GetCapabilityName(), GetCapabilityId());

	private string GetCapabilityName()
	{
		Compat.featureId featureId = Compat.featureId.Compat_EditProjectUtilizationInfo;
		return featureId.ToString();
	}

	private Guid GetCapabilityId()
	{
		Compat.featureId eFeature = Compat.featureId.Compat_EditProjectUtilizationInfo;
		return Compat.GetFeatureGuid(eFeature);
	}

	bool IProjectServerCapabilityProvider.IsCapabilityEnabled(IPlatformContext context)
	{
		return Engagement.IsResourceEngagementsFeatureEnabled(context);
	}
}
