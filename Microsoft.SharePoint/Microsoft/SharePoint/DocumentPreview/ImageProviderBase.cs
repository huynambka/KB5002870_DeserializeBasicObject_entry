using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A0D RID: 6669
	internal class ImageProviderBase
	{
		// Token: 0x06010C76 RID: 68726 RVA: 0x0067E230 File Offset: 0x0067C430
		internal SPChunkedStream OpenBinaryStreamToSPChunkedStream(ISPFileAlternateStreamSource source, string ULSPrefix, out string etag, out string contentTag)
		{
			SPChunkedStream spchunkedStream;
			using (Stream stream = PreviewGenerationUtils.OpenBinaryStream(source, out etag, out contentTag))
			{
				if (stream.Length > 52428800L)
				{
					ULS.SendTraceTag(9027776U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Image stream length {1} exceeds the maximum allowed length {2}", new object[] { ULSPrefix, stream.Length, 52428800 });
					return null;
				}
				spchunkedStream = new SPChunkedStream((int)stream.Length);
				stream.CopyTo(spchunkedStream);
				spchunkedStream.Position = 0L;
			}
			return spchunkedStream;
		}

		// Token: 0x06010C77 RID: 68727 RVA: 0x0067E2D4 File Offset: 0x0067C4D4
		internal void WritePreviewImage(uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag, PreviewImage previewImage, PreviewImageSource previewImageSource, PreviewImageResolution resolution, bool extractImageMetadata)
		{
			string mimeType = PreviewGenerationUtils.GetMimeType(previewImage.PreviewImageFormat);
			string text;
			using (Stream stream = SPDocumentPreviewData.CreateDocumentPreviewStream(previewImage.PreviewImageStream, mimeType, previewImage.PreviewImageSize.Height, previewImage.PreviewImageSize.Width, previewImageSource, out text))
			{
				Dictionary<object, object> dictionary = null;
				if (resolution == PreviewImageResolution.Width300)
				{
					dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
					{
						new KeyValuePair<int, string>((int)PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex), text)
					});
				}
				if (extractImageMetadata)
				{
					if (dictionary == null)
					{
						dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
						{
							new KeyValuePair<int, string>((int)PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex), null)
						});
					}
					ImageProviderBase.AppendImageMetadata(previewImage.SourceImageProperties, dictionary);
				}
				alternateStreamWriter(streamIndex, stream, dictionary, contentTag);
			}
		}

		// Token: 0x06010C78 RID: 68728 RVA: 0x0067E3B8 File Offset: 0x0067C5B8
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

		// Token: 0x0400AC08 RID: 44040
		private const int MaxAllowedImageStreamLength = 52428800;
	}
}
