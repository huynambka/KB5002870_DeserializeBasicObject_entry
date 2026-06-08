using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public interface IParametersOutProvider
{
	event ParametersOutProviderInitEventHandler ParametersOutProviderInit;

	event ParametersOutReadyEventHandler ParametersOutReady;

	event NoParametersOutEventHandler NoParametersOut;
}
