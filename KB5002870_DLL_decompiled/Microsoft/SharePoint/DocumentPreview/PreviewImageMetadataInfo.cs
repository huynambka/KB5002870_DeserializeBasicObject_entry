using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.DocumentPreview;

[DataContract]
public sealed class PreviewImageMetadataInfo
{
	internal const char PreviewImageMetadataSeparator = 'y';

	[DataMember]
	private readonly int previewImageHeight;

	[DataMember]
	private readonly int previewImageWidth;

	[DataMember]
	private readonly PreviewImageSource previewImageSource;

	private string hash;

	internal static readonly PreviewImageMetadataInfo NoPreviewMetadata = new PreviewImageMetadataInfo(-1, -1, PreviewImageSource.ImageSourceUnknown);

	public int PreviewImageHeight => previewImageHeight;

	public int PreviewImageWidth => previewImageWidth;

	public PreviewImageSource PreviewImageSource => previewImageSource;

	internal PreviewImageMetadataInfo(int previewImageWidth, int previewImageHeight, PreviewImageSource previewImageSource)
	{
		this.previewImageHeight = previewImageHeight;
		this.previewImageWidth = previewImageWidth;
		this.previewImageSource = previewImageSource;
	}

	public string GetHashAsBase64String()
	{
		if (hash == null)
		{
			hash = GetHashAsBase64String(PreviewImageWidth, PreviewImageHeight, PreviewImageSource);
		}
		return hash;
	}

	internal static string GetNoPreviewMetadataToken()
	{
		return GetHashAsBase64String(NoPreviewMetadata.PreviewImageWidth, NoPreviewMetadata.PreviewImageHeight, NoPreviewMetadata.PreviewImageSource);
	}

	internal static string GetHashAsBase64String(int width, int height, PreviewImageSource source)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}x{1}x{2}", new object[3]
		{
			width,
			height,
			(int)source
		});
	}

	internal static PreviewImageMetadataInfo[] FromString(string s)
	{
		string[] array = s.Split('y');
		PreviewImageMetadataInfo[] array2 = new PreviewImageMetadataInfo[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			if (string.IsNullOrEmpty(array[i]))
			{
				array2[i] = NoPreviewMetadata;
				continue;
			}
			string[] array3 = array[i].Split('x');
			array2[i] = new PreviewImageMetadataInfo(Convert.ToInt32(array3[0]), Convert.ToInt32(array3[1]), (PreviewImageSource)Enum.Parse(typeof(PreviewImageSource), array3[2]));
		}
		return array2;
	}
}
