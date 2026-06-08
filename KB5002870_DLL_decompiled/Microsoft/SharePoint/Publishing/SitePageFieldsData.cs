using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SitePageFieldsData", ServerTypeId = "1cd13100-0afe-4014-be26-fdcb2b10eba5", ValueObject = true)]
[DataContract]
public class SitePageFieldsData
{
	[ClientCallable(Name = "Title", IsBeta = true)]
	[DataMember]
	public string Title { get; set; }

	[ClientCallable(Name = "CanvasContent1", IsBeta = true)]
	[DataMember]
	public string CanvasContent1 { get; set; }

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	[DataMember]
	public string CanvasJson1 { get; set; }

	[ClientCallable(Name = "BannerImageUrl", IsBeta = true)]
	[DataMember]
	public string BannerImageUrl { get; set; }

	[ClientCallable(Name = "Modified", IsBeta = true)]
	[DataMember]
	public DateTime Modified { get; set; }

	[ClientCallable(Name = "LayoutWebpartsContent", IsBeta = true)]
	[DataMember]
	public string LayoutWebpartsContent { get; set; }
}
