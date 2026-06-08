using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.SharePoint.ClientSideComponent.Capability;

[JsonConverter(typeof(StringEnumConverter))]
public enum AuthenticationModel
{
	OpenIDConnect,
	Federated
}
