using System;
using System.Globalization;
using System.IO;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A0F RID: 6671
	internal class VectorImageThumbnailAlternateStreamProvider : ImageProviderBase, ISPFileAlternateStreamProvider
	{
		// Token: 0x06010C7F RID: 68735 RVA: 0x0067E5F4 File Offset: 0x0067C7F4
		public VectorImageThumbnailAlternateStreamProvider()
		{
			AbsServiceType azureImagePreviewServiceType = PreviewGenerationUtils.GetAzureImagePreviewServiceType();
			string resourceEndpoint = VectorImageThumbnailAlternateStreamProvider.GetResourceEndpoint(azureImagePreviewServiceType);
			this.m_imagePreviewService = new AzureImagePreviewService(resourceEndpoint);
		}

		// Token: 0x06010C80 RID: 68736 RVA: 0x0067E620 File Offset: 0x0067C820
		public void GenerateStream(SPFile file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			this.GenerateStream(new SPFileAlternateStreamSource(file), streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}

		// Token: 0x06010C81 RID: 68737 RVA: 0x0067E634 File Offset: 0x0067C834
		public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
			{
				this.GenerateStreamWithoutOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
				return;
			}
			this.GenerateStreamWithOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}

		// Token: 0x06010C82 RID: 68738 RVA: 0x0067E658 File Offset: 0x0067C858
		private void GenerateStreamWithoutOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (!PreviewGenerationUtils.IsVectorImagePreviewEnabled())
			{
				throw new NotSupportedException("VectorImagePreview feature not enabled");
			}
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException("Multiple previews not supported");
			}
			SPChunkedStream spchunkedStream = null;
			MemoryStream memoryStream = null;
			try
			{
				string text = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(source.ServerRelativeUrl));
				string text2;
				string text3;
				spchunkedStream = base.OpenBinaryStreamToSPChunkedStream(source, "VectorImageThumbnailAlternateStreamProvider::", out text2, out text3);
				memoryStream = new MemoryStream();
				spchunkedStream.CopyTo(memoryStream);
				memoryStream.Position = 0L;
				PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(this.m_imagePreviewService.GetPreview(SPContext.Current, text, memoryStream).PreviewImageStream, PreviewImageConstraint.None, resolutionFromStreamIndex, false, false);
				using (previewImage.PreviewImageStream)
				{
					base.WritePreviewImage(streamIndex, alternateStreamWriter, text3, previewImage, PreviewImageSource.ImageSourceExtraction, resolutionFromStreamIndex, false);
				}
			}
			finally
			{
				if (spchunkedStream != null)
				{
					spchunkedStream.Dispose();
				}
				if (memoryStream != null)
				{
					memoryStream.Dispose();
				}
			}
		}

		// Token: 0x06010C83 RID: 68739 RVA: 0x0067E750 File Offset: 0x0067C950
		private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (!PreviewGenerationUtils.IsVectorImagePreviewEnabled())
			{
				throw new NotSupportedException("VectorImagePreview feature not enabled");
			}
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException("Multiple previews not supported");
			}
			SPChunkedStream spchunkedStream = null;
			MemoryStream memoryStream = null;
			try
			{
				if (resolutionFromStreamIndex != PreviewImageResolution.Original)
				{
					PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
				}
				else
				{
					string text = SPFileExtensionUtil.NormalizeFileType(Path.GetExtension(source.ServerRelativeUrl));
					string text2;
					string text3;
					spchunkedStream = base.OpenBinaryStreamToSPChunkedStream(source, "VectorImageThumbnailAlternateStreamProvider::", out text2, out text3);
					memoryStream = new MemoryStream();
					spchunkedStream.CopyTo(memoryStream);
					memoryStream.Position = 0L;
					PreviewImage preview = this.m_imagePreviewService.GetPreview(SPContext.Current, text, memoryStream);
					using (preview.PreviewImageStream)
					{
						base.WritePreviewImage(streamIndex, alternateStreamWriter, text3, preview, PreviewImageSource.ImageSourceExtraction, resolutionFromStreamIndex, false);
					}
				}
			}
			finally
			{
				if (spchunkedStream != null)
				{
					spchunkedStream.Dispose();
				}
				if (memoryStream != null)
				{
					memoryStream.Dispose();
				}
			}
		}

		// Token: 0x06010C84 RID: 68740 RVA: 0x0067E854 File Offset: 0x0067CA54
		private static string GetResourceEndpoint(AbsServiceType ServiceType)
		{
			bool flag = PreviewGenerationUtils.IsVectorImagePreviewBetaEnabled();
			if (ServiceType == AbsServiceType.PublicService)
			{
				string text = (flag ? "https://imagedsouthcentralus.cloudapp.net" : "http://imaged.trafficmanager.net");
				ULS.SendTraceTag(9027779U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}: GetResourceEndpoint: Service Type: {1}, Endpoint: {2}", new object[] { "VectorImageThumbnailAlternateStreamProvider::", ServiceType, text });
				return text;
			}
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "{0}: GetResourceEndpoint: Service type not supported: {1}", new object[] { "VectorImageThumbnailAlternateStreamProvider::", ServiceType }));
		}

		// Token: 0x0400AC0B RID: 44043
		private const string ULSPrefix = "VectorImageThumbnailAlternateStreamProvider::";

		// Token: 0x0400AC0C RID: 44044
		public static readonly byte Version = 1;

		// Token: 0x0400AC0D RID: 44045
		private readonly AzureImagePreviewService m_imagePreviewService;
	}
}
