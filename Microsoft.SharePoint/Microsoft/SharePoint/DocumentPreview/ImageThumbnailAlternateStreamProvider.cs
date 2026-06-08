using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A0E RID: 6670
	internal class ImageThumbnailAlternateStreamProvider : ImageProviderBase, ISPFileAlternateStreamProvider
	{
		// Token: 0x06010C7A RID: 68730 RVA: 0x0067E3FA File Offset: 0x0067C5FA
		public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
			{
				this.GenerateStreamWithoutOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
				return;
			}
			this.GenerateStreamWithOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}

		// Token: 0x06010C7B RID: 68731 RVA: 0x0067E420 File Offset: 0x0067C620
		private void GenerateStreamWithoutOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			SPChunkedStream spchunkedStream = null;
			try
			{
				bool flag = source.Properties == null || source.Properties["vti_exif_DatePictureTaken"] == null;
				if (flag)
				{
					ULS.SendTraceTag(16852688U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Cannot get properties from source stream. Will push ImageMetadata again.", new object[] { "ImageThumbnailAlternateStreamProvider::" });
				}
				string text;
				string text2;
				spchunkedStream = base.OpenBinaryStreamToSPChunkedStream(source, "ImageThumbnailAlternateStreamProvider::", out text, out text2);
				ULS.SendTraceTag(9273804U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Should extract metadata for image: {1}", new object[] { "ImageThumbnailAlternateStreamProvider::", flag });
				PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(spchunkedStream, PreviewImageConstraint.None, resolutionFromStreamIndex, flag, false);
				using (previewImage.PreviewImageStream)
				{
					base.WritePreviewImage(streamIndex, alternateStreamWriter, text2, previewImage, PreviewImageSource.ImageSourceExtraction, resolutionFromStreamIndex, flag);
				}
			}
			finally
			{
				if (spchunkedStream != null)
				{
					spchunkedStream.Dispose();
				}
			}
		}

		// Token: 0x06010C7C RID: 68732 RVA: 0x0067E538 File Offset: 0x0067C738
		private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			SPChunkedStream spchunkedStream = null;
			try
			{
				if (resolutionFromStreamIndex != PreviewImageResolution.Original)
				{
					PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
				}
				else
				{
					string text;
					string text2;
					spchunkedStream = base.OpenBinaryStreamToSPChunkedStream(source, "ImageThumbnailAlternateStreamProvider::", out text, out text2);
					PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(spchunkedStream, PreviewImageConstraint.None, PreviewImageResolution.Original, true, false);
					using (previewImage.PreviewImageStream)
					{
						base.WritePreviewImage(streamIndex, alternateStreamWriter, text2, previewImage, PreviewImageSource.ImageSourceExtraction, resolutionFromStreamIndex, true);
					}
				}
			}
			finally
			{
				if (spchunkedStream != null)
				{
					spchunkedStream.Dispose();
				}
			}
		}

		// Token: 0x0400AC09 RID: 44041
		private const string ULSPrefix = "ImageThumbnailAlternateStreamProvider::";

		// Token: 0x0400AC0A RID: 44042
		public static readonly byte Version = 2;
	}
}
