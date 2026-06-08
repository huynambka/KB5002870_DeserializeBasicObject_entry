using Microsoft.SharePoint.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ConnectorResult", ServerTypeId = "{d6ca3680-8029-441c-b872-75df2c2bc0a2}", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public class SPConnectorResult
{
	private string value;

	private string contextData;

	[ClientCallable(IsBeta = true)]
	public string Value => value;

	[ClientCallable(IsBeta = true)]
	public string ContextData => contextData;

	internal SPConnectorResult(object result, JObject contextData = null)
	{
		value = JsonConvert.SerializeObject(result);
		this.contextData = JsonConvert.SerializeObject((object)contextData);
	}
}
