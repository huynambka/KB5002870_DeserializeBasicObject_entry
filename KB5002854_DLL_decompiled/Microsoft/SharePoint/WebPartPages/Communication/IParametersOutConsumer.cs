using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public interface IParametersOutConsumer
{
	void ParametersOutProviderInit(object sender, ParametersOutProviderInitEventArgs parametersOutProviderInitEventArgs);

	void ParametersOutReady(object sender, ParametersOutReadyEventArgs parametersOutReadyEventArgs);

	void NoParametersOut(object sender, EventArgs e);
}
