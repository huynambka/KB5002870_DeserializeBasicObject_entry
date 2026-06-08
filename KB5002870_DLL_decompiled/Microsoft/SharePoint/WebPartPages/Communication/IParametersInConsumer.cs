using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public interface IParametersInConsumer
{
	event ParametersInConsumerInitEventHandler ParametersInConsumerInit;

	void ParametersInReady(object sender, ParametersInReadyEventArgs parametersInReadyEventArgs);

	void NoParametersIn(object sender, EventArgs e);
}
