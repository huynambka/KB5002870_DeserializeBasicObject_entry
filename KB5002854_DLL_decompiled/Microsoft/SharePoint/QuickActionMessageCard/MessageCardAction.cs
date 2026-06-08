using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ClientCallableType(ServerTypeId = "{7EE91CD1-E281-48CA-B5A7-06D7036FAC3F}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
internal class MessageCardAction
{
	[ClientCallableProperty(Name = "type")]
	[JsonProperty(PropertyName = "@type")]
	public string Type => "HttpPOST";

	[ClientCallableProperty(Name = "bodyContentType")]
	[JsonProperty(PropertyName = "bodyContentType")]
	public string BodyContentType => "application/json";

	[ClientCallableProperty(Name = "name")]
	[JsonProperty(PropertyName = "name")]
	public string Name { get; set; }

	[ClientCallableProperty(Name = "target")]
	[JsonProperty(PropertyName = "target")]
	public string Target { get; set; }

	[ClientCallableProperty(Name = "body")]
	[JsonProperty(PropertyName = "body")]
	public string Body { get; set; }
}
