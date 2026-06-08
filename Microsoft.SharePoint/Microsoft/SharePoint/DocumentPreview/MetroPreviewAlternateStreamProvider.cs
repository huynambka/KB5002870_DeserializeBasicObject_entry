using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019F4 RID: 6644
	internal class MetroPreviewAlternateStreamProvider : ISPFileAlternateStreamProvider
	{
		// Token: 0x06010BFA RID: 68602 RVA: 0x0067B2E7 File Offset: 0x006794E7
		public MetroPreviewAlternateStreamProvider()
		{
			this.service = new MonitoredWrapperPreviewService(new WACPreviewService());
			this.httpContext = HttpContext.Current;
		}

		// Token: 0x06010BFB RID: 68603 RVA: 0x0067B30C File Offset: 0x0067950C
		internal static PreviewGenerationAlgorithm GetAlgorithm(string filename)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename");
			}
			string text = Path.GetExtension(filename).TrimStart(new char[] { '.' });
			string text2;
			switch (text2 = text.ToUpperInvariant())
			{
			case "PPTX":
			case "PPTM":
			case "POTM":
			case "POTX":
			case "PPSM":
			case "PPSX":
				return PreviewGenerationAlgorithm.PGA_Powerpoint;
			case "DOCX":
			case "DOCM":
			case "DOTM":
			case "DOTX":
				return PreviewGenerationAlgorithm.PGA_Word;
			}
			return PreviewGenerationAlgorithm.PGA_Unknown;
		}

		// Token: 0x06010BFC RID: 68604 RVA: 0x0067B426 File Offset: 0x00679626
		public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
			{
				this.GenerateStreamWithoutOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
				return;
			}
			this.GenerateStreamWithOriginalPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}

		// Token: 0x06010BFD RID: 68605 RVA: 0x0067B44C File Offset: 0x0067964C
		private void GenerateStreamWithoutOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			ULS.SendTraceTag(9273810U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0} GetStream", new object[] { "MetroPreviewAlternateStreamProvider::" });
			if (this.httpContext == null)
			{
				throw new InvalidOperationException("httpContext is null. Cannot get preview");
			}
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			string text;
			string text2;
			PreviewGenerationUtils.OpenBinaryStream(source, out text, out text2);
			string text3;
			Stream stream = PreviewGenerationUtils.QueryRemotePreviewService(this.service, this.httpContext, source, false, false, resolutionFromStreamIndex, out text3, new string[0]);
			Dictionary<object, object> dictionary = null;
			if (stream == null)
			{
				ULS.SendTraceTag(9273812U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewAlternateStreamProvider::Failed to retrieve a stream, bailing out");
				throw new InvalidOperationException();
			}
			stream.Position = 0L;
			if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
			{
				dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
				{
					new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, text3)
				});
			}
			using (stream)
			{
				alternateStreamWriter(streamIndex, stream, dictionary, text2);
			}
		}

		// Token: 0x06010BFE RID: 68606 RVA: 0x0067B55C File Offset: 0x0067975C
		private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			ULS.SendTraceTag(5248858U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0} GetStream", new object[] { "MetroPreviewAlternateStreamProvider::" });
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			if (resolutionFromStreamIndex != PreviewImageResolution.Original)
			{
				PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(source, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
				return;
			}
			string text;
			string text2;
			PreviewGenerationUtils.OpenBinaryStream(source, out text, out text2);
			if (this.httpContext == null)
			{
				throw new InvalidOperationException("httpContext is null. Cannot get preview.");
			}
			string text3;
			Stream stream = PreviewGenerationUtils.QueryRemotePreviewService(this.service, this.httpContext, source, false, false, PreviewImageResolution.Original, out text3, new string[0]);
			if (stream == null)
			{
				ULS.SendTraceTag(5248859U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "MetroPreviewAlternateStreamProvider::Failed to retrieve a stream, bailing out");
				throw new InvalidOperationException();
			}
			stream.Position = 0L;
			Dictionary<object, object> dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
			{
				new KeyValuePair<int, string>(0, null)
			});
			using (stream)
			{
				alternateStreamWriter(streamIndex, stream, dictionary, text2);
			}
		}

		// Token: 0x0400ABBB RID: 43963
		private const string ULSPrefix = "MetroPreviewAlternateStreamProvider::";

		// Token: 0x0400ABBC RID: 43964
		private readonly IRemotePreviewService service;

		// Token: 0x0400ABBD RID: 43965
		private readonly HttpContext httpContext;

		// Token: 0x0400ABBE RID: 43966
		public static readonly byte Version = 3;
	}
}
