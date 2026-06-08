using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideComponentCapabilityManager
{
	private readonly SPContext context;

	public SPClientSideComponentCapabilityManager(SPContext context)
	{
		if (context == null)
		{
			ULS.SendTraceTag(33576964u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The `context` argument is null in SPClientSideComponentCapabilityManager constructor.");
			throw new ArgumentNullException("context");
		}
		this.context = context;
	}

	public IEnumerable<SPClientSideComponentQueryResult> FilterComponents(IEnumerable<SPClientSideComponentQueryResult> components)
	{
		return components.Where(CheckComponent);
	}

	public bool CheckComponent(SPClientSideComponentQueryResult component)
	{
		if (component == null)
		{
			ULS.SendTraceTag(33576965u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The `component` argument is null in CheckComponent method call.");
			throw new ArgumentNullException("component");
		}
		if (!(component.ManifestObject is SPClientSideWebPartManifest sPClientSideWebPartManifest))
		{
			ULS.SendTraceTag(33576966u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, $"The component {component.Id} is not a web part component, we don't check on its capabilities.");
			return true;
		}
		if (!sPClientSideWebPartManifest.IsInternal)
		{
			ULS.SendTraceTag(33576967u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"The component {component.Id} is not first-party web part, we don't check on its capabilities.");
			return true;
		}
		if (sPClientSideWebPartManifest.RequiredCapabilities == null)
		{
			ULS.SendTraceTag(35230529u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, $"The component {component.Id} is skipped because it does not declare any required capabilities.");
			return true;
		}
		if (!sPClientSideWebPartManifest.RequiredCapabilities.CheckRequirements(context.Web))
		{
			ULS.SendTraceTag(34964232u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"The component {component.Id} is skipped because the environment does not meet its capability requirements");
			return false;
		}
		ULS.SendTraceTag(34964233u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, $"The farm provides all capability requirements from the component {component.Id}.");
		return true;
	}
}
