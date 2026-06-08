using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ClientCallableType(ServerTypeId = "{B895E075-2C50-40B6-91C1-48B18EF130DD}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
internal class Section
{
	[ClientCallableProperty(Name = "heroImage")]
	[JsonProperty(PropertyName = "heroImage")]
	internal HeroImage HeroImage { get; set; }

	[ClientCallableProperty(Name = "activityTitle")]
	[JsonProperty(PropertyName = "activityTitle")]
	internal string ActivityTitle { get; set; }

	[ClientCallableProperty(Name = "startGroup")]
	[JsonProperty(PropertyName = "startGroup")]
	public bool StartGroup { get; set; }

	[ClientCallableProperty(Name = "activityImage")]
	[JsonProperty(PropertyName = "activityImage")]
	public string ActivityImage { get; set; }

	[ClientCallableProperty(Name = "activityImageStyle")]
	[JsonProperty(PropertyName = "activityImageStyle")]
	public string ActivityImageStyle { get; set; }

	[ClientCallableProperty(Name = "activityText")]
	[JsonProperty(PropertyName = "activityText")]
	public string ActivityText { get; set; }

	[ClientCallableProperty(Name = "text")]
	[JsonProperty(PropertyName = "text")]
	public string Text { get; set; }
}
