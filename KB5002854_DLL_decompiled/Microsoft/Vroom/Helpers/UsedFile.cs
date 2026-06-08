using System;
using System.Runtime.Serialization;

namespace Microsoft.Vroom.Helpers;

[DataContract]
[Serializable]
public sealed class UsedFile
{
	[DataMember]
	public string Id { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "ty")]
	public string Type { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "ti")]
	public string Title { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "fe")]
	public string FileExtension { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "fs")]
	public long FileSize { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "we")]
	public string WebUrl { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "co")]
	public string ContainerWebUrl { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "la")]
	public DateTimeOffset LastModifiedTime { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "ct")]
	public DocumentContainerType ContainerType { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "cd")]
	public string ContainerDisplayName { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "is")]
	public bool IsPrivate { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "do")]
	public string DownloadUrl { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "pr")]
	public string PreviewImageUrl { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "fp")]
	public string FullPreviewImageUrl { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "si")]
	public string SitePath { get; set; }

	[DataMember]
	[JsonCachePropertyName(PropertyName = "ui")]
	public Guid SharePointUniqueId { get; set; }
}
