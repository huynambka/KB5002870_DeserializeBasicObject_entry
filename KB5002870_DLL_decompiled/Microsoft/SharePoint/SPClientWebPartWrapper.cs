using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ClientWebPart", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{4FED2270-C9A3-4E64-BB3B-011C54A3784C}")]
internal sealed class SPClientWebPartWrapper
{
	private WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem item;

	private static readonly string ClientWebPartRendererClassName = "SPClientWebPartRenderer";

	[ClientCallable]
	internal Guid Id => item.ComponentId;

	[ClientCallable]
	internal string Name => item.Name;

	internal SPClientWebPartWrapper(WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem item)
	{
		this.item = item;
	}

	[ClientCallableMethod]
	internal string Render([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.QueryString)] Dictionary<string, string> properties)
	{
		using (new SPMonitoredScope("Render ClientWebPart from API", TraceSeverity.Medium))
		{
			SPWeb web = SPContext.Current.Web;
			ClientWebPart clientWebPart = item.StandaloneInstantiate();
			if (clientWebPart != null)
			{
				clientWebPart.Web = web;
				IClientWebPartRenderer clientWebPartRenderer = null;
				clientWebPartRenderer = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientWebPartRenderer() : RacerUtility.Instantiate<IClientWebPartRenderer>(ClientWebPartRendererClassName, "SPClientWebPartWrapper.Render"));
				return clientWebPartRenderer.Render(clientWebPart, properties);
			}
			ULS.SendTraceTag(19752845u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientWebPartWrapper.Render] Item is not a Client Web Part");
			throw new InvalidOperationException("Item is not a Client Web Part");
		}
	}

	public override bool Equals(object obj)
	{
		if (obj is SPClientWebPartWrapper sPClientWebPartWrapper)
		{
			return Id.Equals(sPClientWebPartWrapper.Id);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}
}
