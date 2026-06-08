using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "EmbedDataV1", ServerTypeId = "{67742FF3-8503-4EE9-9364-54673D9D73B4}", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class EmbedDataV1 : IEmbedData
{
	public static string PhotoType = "photo";

	public static string VideoType = "video";

	public static string LinkType = "link";

	public static string RichType = "rich";

	[ClientCallableProperty]
	public string Url { get; set; }

	[ClientCallableProperty]
	public string Type { get; set; }

	[ClientCallableProperty]
	public string Html { get; set; }

	[ClientCallableProperty]
	public bool AllowHttpsEmbed { get; set; }

	[ClientCallableProperty]
	public int ResponseCode { get; set; }

	[ClientCallableProperty]
	public int EmbedServiceResponseCode { get; set; }

	[ClientCallableProperty]
	public string ErrorMessage { get; set; }

	[ClientCallableProperty]
	public string Title { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public string ThumbnailUrl { get; set; }

	[ClientCallableProperty]
	public string PublisherName { get; set; }

	[ClientCallableProperty]
	public string CreatorName { get; set; }

	[ClientCallableProperty]
	public string DatePublishedAt { get; set; }

	[ClientCallableProperty]
	public string VideoId { get; set; }

	[ClientCallableProperty]
	public string SiteId { get; set; }

	[ClientCallableProperty]
	public string WebId { get; set; }

	[ClientCallableProperty]
	public string ListId { get; set; }

	[ClientCallableProperty]
	public string UniqueId { get; set; }
}
