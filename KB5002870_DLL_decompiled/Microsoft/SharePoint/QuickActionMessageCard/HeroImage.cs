using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ClientCallableType(ServerTypeId = "{EDB2B3C0-1B2F-4F67-B2A8-C350007E4712}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
internal class HeroImage
{
	[ClientCallableProperty(Name = "image")]
	[JsonProperty(PropertyName = "image")]
	internal string Image { get; set; }
}
