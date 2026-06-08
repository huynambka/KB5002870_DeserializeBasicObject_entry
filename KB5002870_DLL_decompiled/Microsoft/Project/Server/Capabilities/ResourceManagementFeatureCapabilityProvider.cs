using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Project.Server.Capabilities;

internal sealed class ResourceManagementFeatureCapabilityProvider : IProjectServerCapabilityProvider
{
	ProjectServerCapability IProjectServerCapabilityProvider.Capability => new ProjectServerCapability(GetCapabilityName(), GetCapabilityId());

	private string GetCapabilityName()
	{
		Compat.featureId featureId = Compat.featureId.Compat_ResourceMgmt;
		return featureId.ToString();
	}

	private Guid GetCapabilityId()
	{
		Compat.featureId eFeature = Compat.featureId.Compat_ResourceMgmt;
		return Compat.GetFeatureGuid(eFeature);
	}

	bool IProjectServerCapabilityProvider.IsCapabilityEnabled(IPlatformContext context)
	{
		return Engagement.IsResourceEngagementsFeatureEnabled(context);
	}
}
