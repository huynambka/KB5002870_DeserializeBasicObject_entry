using Newtonsoft.Json;

namespace Microsoft.SharePoint;

public class ProxyRequestResponse<T>
{
	[JsonProperty("value")]
	public T value { get; set; }
}
