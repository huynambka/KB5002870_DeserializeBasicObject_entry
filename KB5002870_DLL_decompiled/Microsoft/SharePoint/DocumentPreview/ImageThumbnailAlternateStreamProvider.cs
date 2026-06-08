using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class ImageThumbnailAlternateStreamProvider : ImageProviderBase, ISPFileAlternateStreamProvider
{
	private const string ULSPrefix = "ImageThumbnailAlternateStreamProvider::";

	public static readonly byte Version = 2;

	public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
		{
			GenerateStreamWithoutOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}
		else
		{
			GenerateStreamWithOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}
	}

	private void GenerateStreamWithoutOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		if (PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex) != 0)
		{
			throw new NotSupportedException();
		}
		SPChunkedStream sPChunkedStream = null;
		try
		{
			bool flag = source.Properties == null || source.Properties["vti_exif_DatePictureTaken"] == null;
			if (flag)
			{
				ULS.SendTraceTag(16852688u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Cannot get properties from source stream. Will push ImageMetadata again.", "ImageThumbnailAlternateStreamProvider::");
			}
			sPChunkedStream = OpenBinaryStreamToSPChunkedStream(source, "ImageThumbnailAlternateStreamProvider::", out var _, out var contentTag);
			ULS.SendTraceTag(9273804u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Should extract metadata for image: {1}", "ImageThumbnailAlternateStreamProvider::", flag);
			PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(sPChunkedStream, PreviewImageConstraint.None, resolutionFromStreamIndex, flag, cropImage: false);
			using (previewImage.PreviewImageStream)
			{
				WritePreviewImage(streamIndex, alternateStreamWriter, contentTag, previewImage, PreviewImageSource.ImageSourceExtraction, resolutionFromStreamIndex, flag);
			}
		}
		finally
		{
			sPChunkedStream?.Dispose();
		}
	}

	private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		if (PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex) != 0)
		{
			throw new NotSupportedException();
		}
		SPChunkedStream sPChunkedStream = null;
		try
		{
			if (resolutionFromStreamIndex != PreviewImageResolution.Original)
			{
				PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
				return;
			}
			sPChunkedStream = OpenBinaryStreamToSPChunkedStream(source, "ImageThumbnailAlternateStreamProvider::", out var _, out var contentTag);
			PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(sPChunkedStream, PreviewImageConstraint.None, PreviewImageResolution.Original, shouldExtractImageMetadata: true, cropImage: false);
			using (previewImage.PreviewImageStream)
			{
				WritePreviewImage(streamIndex, alternateStreamWriter, contentTag, previewImage, PreviewImageSource.ImageSourceExtraction, resolutionFromStreamIndex, extractImageMetadata: true);
			}
		}
		finally
		{
			sPChunkedStream?.Dispose();
		}
	}
}
