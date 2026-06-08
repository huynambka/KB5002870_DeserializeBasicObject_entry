using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class ImageProviderBase
{
	private const int MaxAllowedImageStreamLength = 52428800;

	internal SPChunkedStream OpenBinaryStreamToSPChunkedStream(ISPFileAlternateStreamSource source, string ULSPrefix, out string etag, out string contentTag)
	{
		using Stream stream = PreviewGenerationUtils.OpenBinaryStream(source, out etag, out contentTag);
		if (stream.Length > 52428800)
		{
			ULS.SendTraceTag(9027776u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Image stream length {1} exceeds the maximum allowed length {2}", ULSPrefix, stream.Length, 52428800);
			return null;
		}
		SPChunkedStream sPChunkedStream = new SPChunkedStream((int)stream.Length);
		stream.CopyTo(sPChunkedStream);
		sPChunkedStream.Position = 0L;
		return sPChunkedStream;
	}

	internal void WritePreviewImage(uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag, PreviewImage previewImage, PreviewImageSource previewImageSource, PreviewImageResolution resolution, bool extractImageMetadata)
	{
		string mimeType = PreviewGenerationUtils.GetMimeType(previewImage.PreviewImageFormat);
		string previewMetadataPropertyValue;
		using Stream data = SPDocumentPreviewData.CreateDocumentPreviewStream(previewImage.PreviewImageStream, mimeType, previewImage.PreviewImageSize.Height, previewImage.PreviewImageSize.Width, previewImageSource, out previewMetadataPropertyValue);
		Dictionary<object, object> dictionary = null;
		if (resolution == PreviewImageResolution.Width300)
		{
			dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(1, new KeyValuePair<int, string>((int)PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex), previewMetadataPropertyValue));
		}
		if (extractImageMetadata)
		{
			if (dictionary == null)
			{
				dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(1, new KeyValuePair<int, string>((int)PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex), null));
			}
			AppendImageMetadata(previewImage.SourceImageProperties, dictionary);
		}
		alternateStreamWriter(streamIndex, data, dictionary, contentTag);
	}

	private static void AppendImageMetadata(ImageProperties from, Dictionary<object, object> to)
	{
		if (to == null)
		{
			throw new ArgumentNullException("to");
		}
		if (from.DatePictureTaken != DateTime.MinValue)
		{
			to["vti_exif_DatePictureTaken"] = from.DatePictureTaken;
		}
	}
}
