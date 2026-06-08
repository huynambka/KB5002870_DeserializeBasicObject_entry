using System;
using System.Globalization;
using System.IO;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class VectorImageThumbnailAlternateStreamProvider : ImageProviderBase, ISPFileAlternateStreamProvider
{
	private const string ULSPrefix = "VectorImageThumbnailAlternateStreamProvider::";

	public static readonly byte Version = 1;

	private readonly AzureImagePreviewService m_imagePreviewService;

	public VectorImageThumbnailAlternateStreamProvider()
	{
		AbsServiceType azureImagePreviewServiceType = PreviewGenerationUtils.GetAzureImagePreviewServiceType();
		string resourceEndpoint = GetResourceEndpoint(azureImagePreviewServiceType);
		m_imagePreviewService = new AzureImagePreviewService(resourceEndpoint);
	}

	public void GenerateStream(SPFile file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		GenerateStream(new SPFileAlternateStreamSource(file), streamIndex, force, alternateStreamReader, alternateStreamWriter);
	}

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
		if (!PreviewGenerationUtils.IsVectorImagePreviewEnabled())
		{
			throw new NotSupportedException("VectorImagePreview feature not enabled");
		}
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		if (PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex) != 0)
		{
			throw new NotSupportedException("Multiple previews not supported");
		}
		SPChunkedStream sPChunkedStream = null;
		MemoryStream memoryStream = null;
		try
		{
			string extension = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(source.ServerRelativeUrl));
			sPChunkedStream = OpenBinaryStreamToSPChunkedStream(source, "VectorImageThumbnailAlternateStreamProvider::", out var _, out var contentTag);
			memoryStream = new MemoryStream();
			sPChunkedStream.CopyTo(memoryStream);
			memoryStream.Position = 0L;
			PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(m_imagePreviewService.GetPreview(SPContext.Current, extension, memoryStream).PreviewImageStream, PreviewImageConstraint.None, resolutionFromStreamIndex, shouldExtractImageMetadata: false, cropImage: false);
			using (previewImage.PreviewImageStream)
			{
				WritePreviewImage(streamIndex, alternateStreamWriter, contentTag, previewImage, PreviewImageSource.ImageSourceExtraction, resolutionFromStreamIndex, extractImageMetadata: false);
			}
		}
		finally
		{
			sPChunkedStream?.Dispose();
			memoryStream?.Dispose();
		}
	}

	private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (!PreviewGenerationUtils.IsVectorImagePreviewEnabled())
		{
			throw new NotSupportedException("VectorImagePreview feature not enabled");
		}
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		if (PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex) != 0)
		{
			throw new NotSupportedException("Multiple previews not supported");
		}
		SPChunkedStream sPChunkedStream = null;
		MemoryStream memoryStream = null;
		try
		{
			if (resolutionFromStreamIndex != PreviewImageResolution.Original)
			{
				PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
				return;
			}
			string extension = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(source.ServerRelativeUrl));
			sPChunkedStream = OpenBinaryStreamToSPChunkedStream(source, "VectorImageThumbnailAlternateStreamProvider::", out var _, out var contentTag);
			memoryStream = new MemoryStream();
			sPChunkedStream.CopyTo(memoryStream);
			memoryStream.Position = 0L;
			PreviewImage preview = m_imagePreviewService.GetPreview(SPContext.Current, extension, memoryStream);
			using (preview.PreviewImageStream)
			{
				WritePreviewImage(streamIndex, alternateStreamWriter, contentTag, preview, PreviewImageSource.ImageSourceExtraction, resolutionFromStreamIndex, extractImageMetadata: false);
			}
		}
		finally
		{
			sPChunkedStream?.Dispose();
			memoryStream?.Dispose();
		}
	}

	private static string GetResourceEndpoint(AbsServiceType ServiceType)
	{
		bool flag = PreviewGenerationUtils.IsVectorImagePreviewBetaEnabled();
		if (ServiceType == AbsServiceType.PublicService)
		{
			string text = (flag ? "https://imagedsouthcentralus.cloudapp.net" : "http://imaged.trafficmanager.net");
			ULS.SendTraceTag(9027779u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}: GetResourceEndpoint: Service Type: {1}, Endpoint: {2}", "VectorImageThumbnailAlternateStreamProvider::", ServiceType, text);
			return text;
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "{0}: GetResourceEndpoint: Service type not supported: {1}", new object[2] { "VectorImageThumbnailAlternateStreamProvider::", ServiceType }));
	}
}
