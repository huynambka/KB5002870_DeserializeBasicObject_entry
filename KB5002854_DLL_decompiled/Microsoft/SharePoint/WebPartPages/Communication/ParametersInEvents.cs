using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
internal class ParametersInEvents
{
	public const string ParametersInReady = "ParametersInReady";

	public const string ParametersInConsumerInit = "ParametersInConsumerInit";

	public const string NoParametersIn = "NoParametersIn";
}
