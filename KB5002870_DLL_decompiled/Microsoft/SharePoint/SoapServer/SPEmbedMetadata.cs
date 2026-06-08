using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer;

public sealed class SPEmbedMetadata
{
	[DataMember(IsRequired = true)]
	public string Title { get; set; }

	[DataMember(IsRequired = true)]
	public string Description { get; set; }

	[DataMember(IsRequired = true)]
	public string Thumbnail { get; set; }

	[DataMember(IsRequired = false)]
	public string PublisherName { get; set; }

	[DataMember(IsRequired = false)]
	public string CreatorName { get; set; }

	[DataMember(IsRequired = false)]
	public string DatePublishedAt { get; set; }

	[DataMember(IsRequired = false)]
	public string VideoId { get; set; }

	[DataMember(IsRequired = false)]
	public string SiteId { get; set; }

	[DataMember(IsRequired = false)]
	public string WebId { get; set; }

	[DataMember(IsRequired = false)]
	public string ListId { get; set; }

	[DataMember(IsRequired = false)]
	public string UniqueId { get; set; }

	public SPEmbedMetadata()
	{
		Title = "";
		Description = "";
		Thumbnail = "";
		PublisherName = "";
		CreatorName = "";
		DatePublishedAt = "";
		SiteId = "";
		WebId = "";
		ListId = "";
		UniqueId = "";
	}
}
