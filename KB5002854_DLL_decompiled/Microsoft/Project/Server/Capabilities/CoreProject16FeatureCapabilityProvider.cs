using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Project.Server.Capabilities;

internal sealed class CoreProject16FeatureCapabilityProvider : IProjectServerCapabilityProvider
{
	ProjectServerCapability IProjectServerCapabilityProvider.Capability => new ProjectServerCapability(GetCapabilityName(), GetCapabilityId());

	private string GetCapabilityName()
	{
		Compat.featureId featureId = Compat.featureId.Compat_CoreProject16;
		return featureId.ToString();
	}

	private Guid GetCapabilityId()
	{
		Compat.featureId eFeature = Compat.featureId.Compat_CoreProject16;
		return Compat.GetFeatureGuid(eFeature);
	}

	bool IProjectServerCapabilityProvider.IsCapabilityEnabled(IPlatformContext context)
	{
		try
		{
			SPWeb val = context.Site.OpenWeb(context.PWAWebId);
			try
			{
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ProjectServer_Core16Capability, val))
				{
					return true;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return false;
		}
		catch (Exception ex)
		{
			string output = $"IsCapabilityEnabled failed with an exception: {ex.GetStringForULS()}";
			ULS.SendTraceTag(5248392u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, output);
			return false;
		}
	}
}
