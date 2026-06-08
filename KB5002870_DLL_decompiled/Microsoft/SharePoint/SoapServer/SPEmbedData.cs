using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[DataContract]
public sealed class SPEmbedData
{
	public static string PhotoType = "photo";

	public static string VideoType = "video";

	public static string LinkType = "link";

	public static string RichType = "rich";

	[DataMember(IsRequired = true)]
	public string Type { get; set; }

	[DataMember(IsRequired = true)]
	public string Html { get; set; }

	[DataMember(IsRequired = true)]
	public bool AllowHttpsEmbed { get; set; }

	[DataMember(IsRequired = true)]
	public SPEmbedDataResponseCode ResponseCode { get; set; }

	[DataMember(IsRequired = false)]
	public HttpStatusCode EmbedServiceResponseCode { get; set; }

	[DataMember(IsRequired = false)]
	public string ErrorMessage { get; set; }

	[DataMember(IsRequired = false)]
	public SPEmbedMetadata EmbedMetadata { get; set; }

	public SPEmbedData()
	{
		Html = "";
		AllowHttpsEmbed = false;
		ResponseCode = SPEmbedDataResponseCode.OK;
		Type = RichType;
		EmbedMetadata = new SPEmbedMetadata();
	}

	public bool IsEmpty()
	{
		if (string.IsNullOrEmpty(Html) && string.IsNullOrEmpty(EmbedMetadata.Title) && string.IsNullOrEmpty(EmbedMetadata.Description))
		{
			return string.IsNullOrEmpty(EmbedMetadata.Thumbnail);
		}
		return false;
	}
}
