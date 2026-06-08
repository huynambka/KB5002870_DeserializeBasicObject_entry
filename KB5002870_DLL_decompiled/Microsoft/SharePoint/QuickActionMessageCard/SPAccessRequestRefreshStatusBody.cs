using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ClientCallableType(ServerTypeId = "{A02B2338-C933-4364-98F1-D3D9BE85B3BE}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
internal class SPAccessRequestRefreshStatusBody
{
	[ClientCallableProperty(Name = "refreshStatus")]
	[JsonProperty(PropertyName = "refreshStatus")]
	public SPAccessRequestRefreshStatus RefreshStatus { get; set; }
}
