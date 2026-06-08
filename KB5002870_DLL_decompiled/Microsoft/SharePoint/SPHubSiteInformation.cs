using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

public class SPHubSiteInformation : SPHubSiteCreationInformation
{
	[JsonProperty("ID")]
	public Guid ID { get; set; }

	[JsonProperty("odata.etag")]
	internal string Version { get; private set; }
}
