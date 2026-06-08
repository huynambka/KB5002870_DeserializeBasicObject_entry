using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Project.Server.Capabilities;

internal sealed class ProjectCustomFieldLossMitigationCapabilityProvider : IProjectServerCapabilityProvider
{
	ProjectServerCapability IProjectServerCapabilityProvider.Capability => new ProjectServerCapability(GetCapabilityName(), GetCapabilityId());

	private string GetCapabilityName()
	{
		Compat.featureId featureId = Compat.featureId.Compat_CustomFieldLossMitigation;
		return featureId.ToString();
	}

	private Guid GetCapabilityId()
	{
		Compat.featureId eFeature = Compat.featureId.Compat_CustomFieldLossMitigation;
		return Compat.GetFeatureGuid(eFeature);
	}

	bool IProjectServerCapabilityProvider.IsCapabilityEnabled(IPlatformContext context)
	{
		return Flighting.IsFlightEnabled(context, ExpFeatureId.ProjectServer_ProjectCustomFieldLossMitigation);
	}
}
