using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class TemplateAssetInfo
{
	[DataMember]
	public string AssetId;

	[DataMember]
	public string Description;

	[DataMember]
	public string TemplateBinaryUrl;

	[DataMember]
	public int RecsMod;

	[DataMember]
	public string Title;

	[DataMember]
	public ThumbnailInfo[] Thumbnails;

	[DataMember]
	public CategoryInfo[] Categories;

	[DataMember]
	public MessagesInfo Messages;
}
