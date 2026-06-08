using System.Linq;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class DocumentPreviewProvider
{
	private enum PreviewImageSource
	{
		ImageSourceUnknown,
		ImageSourceExtraction,
		ImageSourceWAC
	}

	private static readonly string[] FullySupportedFileTypes = new string[13]
	{
		"docm", "docx", "bmp", "jpg", "jpeg", "tiff", "tif", "png", "gif", "emf",
		"wmf", "pptm", "pptx"
	};

	private static readonly string[] PartiallySupportedFileTypes = new string[23]
	{
		"wmv", "3gp", "3g2", "3gp2", "asf", "mts", "mts", "m2ts", "avi", "mod",
		"dv", "ts", "vob", "xesc", "mp4", "mpeg", "mpg", "m2v", "ismv", "mov",
		"pdf", "xlsm", "xlsx"
	};

	private readonly IPreviewUrlBuilder previewUrlBuilder;

	public DocumentPreviewProvider(IPreviewUrlBuilder previewUrlBuilder)
	{
		this.previewUrlBuilder = previewUrlBuilder;
	}

	public PreviewInfo GeneratePreviewInfo(string siteId, string webId, string uniqueId, ulong docId, string documentType, string contentTypeId, string pictureThumbnailUrl, string externalPreviewPath, string previewJson)
	{
		string token = string.Empty;
		int value = 0;
		int value2 = 0;
		if (!string.IsNullOrEmpty(previewJson))
		{
			MiddleTierUtils.DocumentPreviewMetadata documentPreviewMetadata = MiddleTierUtils.DeserializeJson<MiddleTierUtils.DocumentPreviewMetadata>(previewJson);
			if (documentPreviewMetadata != null)
			{
				token = documentPreviewMetadata.token;
				MiddleTierUtils.DocumentPreviewMetadataItem documentPreviewMetadataItem = documentPreviewMetadata.previews.FirstOrDefault();
				if (documentPreviewMetadataItem != null)
				{
					value = documentPreviewMetadataItem.w;
					value2 = documentPreviewMetadataItem.h;
				}
			}
		}
		string text = null;
		PreviewInfo.FileSupport fileTypeSupport = GetFileTypeSupport(documentType);
		if (GetFileTypeSupport(documentType) == PreviewInfo.FileSupport.None && !string.IsNullOrEmpty(externalPreviewPath))
		{
			text = externalPreviewPath;
		}
		else if (!string.IsNullOrEmpty(uniqueId) && !string.IsNullOrEmpty(siteId) && !string.IsNullOrEmpty(webId) && !IsCustomPreviewType(contentTypeId))
		{
			text = previewUrlBuilder.BuildPreviewUrl(siteId, webId, uniqueId, docId, token, null);
		}
		else if (!string.IsNullOrEmpty(contentTypeId) && contentTypeId.StartsWith("0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D"))
		{
			text = pictureThumbnailUrl;
		}
		if (!string.IsNullOrEmpty(text))
		{
			PreviewInfo previewInfo = new PreviewInfo();
			previewInfo.Address = text;
			previewInfo.Width = value;
			previewInfo.Height = value2;
			previewInfo.Support = fileTypeSupport;
			return previewInfo;
		}
		return null;
	}

	private static PreviewInfo.FileSupport GetFileTypeSupport(string fileType)
	{
		if (fileType == null)
		{
			fileType = string.Empty;
		}
		if (FullySupportedFileTypes.Contains(fileType.ToLowerInvariant()))
		{
			return PreviewInfo.FileSupport.Full;
		}
		if (!PartiallySupportedFileTypes.Contains(fileType.ToLowerInvariant()))
		{
			return PreviewInfo.FileSupport.None;
		}
		return PreviewInfo.FileSupport.Partial;
	}

	private static bool IsCustomPreviewType(string contentTypeId)
	{
		if (!string.IsNullOrEmpty(contentTypeId))
		{
			return contentTypeId.StartsWith("0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D");
		}
		return false;
	}
}
