using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.WebControls;

[ClientCallableType(Name = "ResourceManifestInformation", ServerTypeId = "{4FAA3FED-379C-4F9F-B0C7-FE0451DDAB7E}", IsBeta = true)]
internal class ResourceManifestInformation
{
	[ClientCallableProperty(SetProperty = false)]
	public string RequireJsScriptBlock { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public IDictionary<string, string> ScenarioMapping { get; internal set; }

	internal string BaseUrl { get; set; }
}
