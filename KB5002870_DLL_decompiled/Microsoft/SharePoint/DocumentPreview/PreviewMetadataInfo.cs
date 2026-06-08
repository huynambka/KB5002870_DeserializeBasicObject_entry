using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.DocumentPreview;

[DataContract]
public sealed class PreviewMetadataInfo
{
	[DataMember]
	private readonly PreviewImageMetadataInfo[] previewImages;

	[DataMember]
	private readonly string metadataToken;

	public IReadOnlyList<PreviewImageMetadataInfo> PreviewImages => previewImages;

	public string MetadataToken => metadataToken;

	public PreviewMetadataInfo(PreviewImageMetadataInfo[] previewImages, string metadataToken)
	{
		if (previewImages == null)
		{
			throw new ArgumentNullException("previewImages");
		}
		this.previewImages = previewImages;
		this.metadataToken = metadataToken;
	}
}
