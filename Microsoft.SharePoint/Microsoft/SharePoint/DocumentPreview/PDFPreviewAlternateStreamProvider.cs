using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019F1 RID: 6641
	internal class PDFPreviewAlternateStreamProvider : ISPFileAlternateStreamProvider
	{
		// Token: 0x06010BCF RID: 68559 RVA: 0x0067A4D4 File Offset: 0x006786D4
		public PDFPreviewAlternateStreamProvider()
		{
			this.service = (this.service = new MonitoredWrapperPreviewService(new WACPreviewService()));
			this.httpContext = HttpContext.Current;
		}

		// Token: 0x06010BD0 RID: 68560 RVA: 0x0067A50B File Offset: 0x0067870B
		public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
			{
				this.GenerateStreamWithoutOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
				return;
			}
			this.GenerateStreamWithOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}

		// Token: 0x06010BD1 RID: 68561 RVA: 0x0067A530 File Offset: 0x00678730
		private void GenerateStreamWithoutOriginalPreview(ISPFileAlternateStreamSource file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (this.httpContext == null)
			{
				throw new InvalidOperationException("httpContext is null. Cannot get preview");
			}
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			Dictionary<object, object> dictionary = null;
			string text;
			Stream stream = PreviewGenerationUtils.QueryRemotePreviewService(this.service, this.httpContext, file, false, false, resolutionFromStreamIndex, out text, new string[0]);
			if (stream == null)
			{
				ULS.SendTraceTag(9273807U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PDFPreviewAlternateStreamProvider::Failed to retrieve a stream. returning nothing.");
				stream = new SPChunkedStream();
				if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
				{
					dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(0), new KeyValuePair<int, string>[]
					{
						new KeyValuePair<int, string>(0, null)
					});
				}
			}
			else
			{
				stream.Position = 0L;
				if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
				{
					dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
					{
						new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, text)
					});
				}
			}
			using (stream)
			{
				alternateStreamWriter(streamIndex, stream, dictionary, file.ContentTag);
			}
		}

		// Token: 0x06010BD2 RID: 68562 RVA: 0x0067A644 File Offset: 0x00678844
		private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			if (this.httpContext == null)
			{
				throw new InvalidOperationException("httpContext is null. Cannot get preview");
			}
			string contentTag = file.ContentTag;
			if (resolutionFromStreamIndex != PreviewImageResolution.Original)
			{
				PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
				return;
			}
			string text;
			Stream stream = PreviewGenerationUtils.QueryRemotePreviewService(this.service, this.httpContext, file, false, false, PreviewImageResolution.Original, out text, new string[0]);
			Dictionary<object, object> dictionary;
			if (stream == null)
			{
				ULS.SendTraceTag(6107284U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PDFPreviewAlternateStreamProvider::Failed to retrieve a stream. returning nothing.");
				stream = new SPChunkedStream();
				dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(0), new KeyValuePair<int, string>[]
				{
					new KeyValuePair<int, string>(0, null)
				});
			}
			else
			{
				stream.Position = 0L;
				dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
				{
					new KeyValuePair<int, string>(0, null)
				});
			}
			using (stream)
			{
				alternateStreamWriter(streamIndex, stream, dictionary, contentTag);
			}
		}

		// Token: 0x0400ABAA RID: 43946
		private const string ULSPrefix = "PDFPreviewAlternateStreamProvider::";

		// Token: 0x0400ABAB RID: 43947
		public static readonly byte Version = 1;

		// Token: 0x0400ABAC RID: 43948
		private readonly IRemotePreviewService service;

		// Token: 0x0400ABAD RID: 43949
		private readonly HttpContext httpContext;
	}
}
