using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019F6 RID: 6646
	internal class PowerPointMultiSlidePreviewAlternateStreamProvider : ISPFileAlternateStreamProvider
	{
		// Token: 0x06010C00 RID: 68608 RVA: 0x0067B688 File Offset: 0x00679888
		public PowerPointMultiSlidePreviewAlternateStreamProvider()
		{
			this.service = new MonitoredWrapperPreviewService(new WACPreviewService());
			this.httpContext = HttpContext.Current;
		}

		// Token: 0x06010C01 RID: 68609 RVA: 0x0067B6AC File Offset: 0x006798AC
		internal static string ReplaceHttpHandlerInPath(Uri wopiAppUri)
		{
			if (wopiAppUri.Segments[wopiAppUri.Segments.Length - 1].IndexOf('.') < 0)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < wopiAppUri.Segments.Length - 1; i++)
			{
				string text = wopiAppUri.Segments[i];
				stringBuilder.Append(text);
			}
			stringBuilder.Append("mImageHandlerA.ashx");
			return stringBuilder.ToString();
		}

		// Token: 0x06010C02 RID: 68610 RVA: 0x0067B714 File Offset: 0x00679914
		private void GetMobileImageHandlerUriPath(SPFile file, out Uri wopiAppUri, out string imageHandlerPath, out string wopiDocEndpointUrlParams)
		{
			SPContext context = SPContext.GetContext(this.httpContext);
			SPWOPIAction spwopiaction = SPWOPIAction.Default;
			SPWeb web = file.Web;
			object obj = file;
			string text;
			string text2;
			string text3;
			long num;
			string text4;
			string text5;
			SPWOPIHost.GetWOPITargetInternal(this.httpContext, web, ref obj, ref spwopiaction, context.RegionalSettings, string.Empty, out text, out text2, out text3, out num, out text4, out text5);
			wopiDocEndpointUrlParams = string.Format(CultureInfo.InvariantCulture, "{0}={1}&{2}={3}&{4}={5}", new object[]
			{
				"WOPISrc",
				SPWOPIHost.GetWOPISrc(file),
				"access_token",
				text3,
				"access_token_ttl",
				num
			});
			ULS.SendTraceTag(6295560U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::WOPI endpoint:{0}", new object[] { "<PII HttpUtility.UrlEncode(wopiDocEndpointUrlParams)>" });
			wopiAppUri = new Uri(text);
			imageHandlerPath = PowerPointMultiSlidePreviewAlternateStreamProvider.ReplaceHttpHandlerInPath(wopiAppUri);
		}

		// Token: 0x06010C03 RID: 68611 RVA: 0x0067B7F0 File Offset: 0x006799F0
		private static Stream RequestSlideImage(SPContext spContext, Uri wopiAppUri, string imageHandlerPath, string wopiDocEndpointUrlParams, string slideId, out string mimeType)
		{
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Scheme = wopiAppUri.Scheme;
			uriBuilder.Host = wopiAppUri.Host;
			uriBuilder.Port = wopiAppUri.Port;
			uriBuilder.Path = imageHandlerPath;
			string text = string.Format(CultureInfo.InvariantCulture, "pid={0}&rid=img{1}.png", new object[]
			{
				HttpUtility.UrlEncode(wopiDocEndpointUrlParams),
				HttpUtility.UrlEncode(slideId)
			});
			uriBuilder.Query = text;
			ULS.SendTraceTag(6295561U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Image handler Url:{0}", new object[] { "<PII uriBuilder.Uri.AbsoluteUri>" });
			int num;
			Stream stream2;
			using (Stream stream = WACPreviewService.ReadWACResponseStream(uriBuilder.Uri, spContext, out num, out mimeType))
			{
				SPChunkedStream spchunkedStream = new SPChunkedStream(num);
				stream.CopyTo(spchunkedStream);
				stream2 = spchunkedStream;
			}
			return stream2;
		}

		// Token: 0x06010C04 RID: 68612 RVA: 0x0067B8D0 File Offset: 0x00679AD0
		private SPDocumentPreviewData CreateDocumentPreviewDataFromSlide(Uri wopiAppUri, string imageHandlerPath, string wopiDocEndpointUrlParams, string slideId, PreviewImageResolution resolution)
		{
			SPContext context = SPContext.GetContext(this.httpContext);
			string text;
			SPDocumentPreviewData spdocumentPreviewData;
			using (Stream stream = PowerPointMultiSlidePreviewAlternateStreamProvider.RequestSlideImage(context, wopiAppUri, imageHandlerPath, wopiDocEndpointUrlParams, slideId, out text))
			{
				if (stream != null)
				{
					ULS.SendTraceTag(6295562U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Retrieved image for slide:{0}", new object[] { slideId });
					spdocumentPreviewData = PreviewGenerationUtils.CreateDocumentPreviewDataFromRemoteStream(stream, text, true, false, resolution);
				}
				else
				{
					ULS.SendTraceTag(6295563U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PowerPointMultiSlidePreviewAlternateStreamProvider::Failed toretrieve image for slide:{0}", new object[] { slideId });
					spdocumentPreviewData = null;
				}
			}
			return spdocumentPreviewData;
		}

		// Token: 0x06010C05 RID: 68613 RVA: 0x0067B974 File Offset: 0x00679B74
		private static void WriteSlideIdList(Stream fileStreamMetadata, IList<string> slideIds)
		{
			ULS.SendTraceTag(6295564U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Writing slideIds to the stream");
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStreamMetadata, Encoding.UTF8, true))
			{
				binaryWriter.Write(slideIds.Count);
				foreach (string text in slideIds)
				{
					binaryWriter.Write(text);
				}
			}
		}

		// Token: 0x06010C06 RID: 68614 RVA: 0x0067BA04 File Offset: 0x00679C04
		private static string[] GetSlideIdList(Stream fileStreamMetadata)
		{
			if (fileStreamMetadata == null)
			{
				throw new ArgumentNullException("fileStreamMetadata");
			}
			ULS.SendTraceTag(6295565U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Reading slideIds from the stream");
			string[] array;
			using (BinaryReader binaryReader = new BinaryReader(fileStreamMetadata, Encoding.UTF8, true))
			{
				try
				{
					int num = binaryReader.ReadInt32();
					array = new string[num];
					for (int i = 0; i < num; i++)
					{
						array[i] = binaryReader.ReadString();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6295566U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PowerPointMultiSlidePreviewAlternateStreamProvider::Can't read slideId list, details:{0}", new object[] { ex });
					throw;
				}
			}
			ULS.SendTraceTag(6295567U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Found valid slideId list, count:{0}", new object[] { array.Length });
			return array;
		}

		// Token: 0x06010C07 RID: 68615 RVA: 0x0067BAE8 File Offset: 0x00679CE8
		private SPDocumentPreviewData GetSlideData(SPFile file, string[] slideIds, uint slideIndex, PreviewImageResolution resolution)
		{
			if (this.httpContext == null)
			{
				throw new InvalidOperationException();
			}
			Uri uri;
			string text;
			string text2;
			this.GetMobileImageHandlerUriPath(file, out uri, out text, out text2);
			if ((ulong)slideIndex >= (ulong)((long)slideIds.Length))
			{
				ULS.SendTraceTag(6295568U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Slide index {0} exceeds the number of slides {1}", new object[] { slideIndex, slideIds.Length });
				return null;
			}
			string text3 = slideIds[(int)((UIntPtr)slideIndex)];
			return this.CreateDocumentPreviewDataFromSlide(uri, text, text2, text3, resolution);
		}

		// Token: 0x06010C08 RID: 68616 RVA: 0x0067BB64 File Offset: 0x00679D64
		private void GenerateStreamWithoutOriginalPreview(SPFile file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter, PreviewImageResolution resolution)
		{
			ULS.SendTraceTag(9273805U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0} GetStream", new object[] { "PowerPointMultiSlidePreviewAlternateStreamProvider::" });
			if (streamIndex == 4294967295U)
			{
				this.GenerateMainPreviewAndSlideIds(file, alternateStreamWriter, resolution);
				return;
			}
			resolution = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex == 0U)
			{
				this.GenerateMainPreviewAndSlideIds(file, alternateStreamWriter, resolution);
				return;
			}
			if (imageIndexFromStreamIndex > 0U)
			{
				this.GenerateSlidePreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter, resolution);
			}
		}

		// Token: 0x06010C09 RID: 68617 RVA: 0x0067BBD8 File Offset: 0x00679DD8
		private void GenerateStreamWithOriginalPreview(SPFile file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			ULS.SendTraceTag(9273806U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0} GetStream", new object[] { "PowerPointMultiSlidePreviewAlternateStreamProvider::" });
			if (streamIndex == 4294967295U)
			{
				this.GenerateMainPreviewAndSlideIds(file, alternateStreamWriter, PreviewImageResolution.Original);
				return;
			}
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (resolutionFromStreamIndex != PreviewImageResolution.Original)
			{
				PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(new SPFileAlternateStreamSource(file), streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
				return;
			}
			if (imageIndexFromStreamIndex == 0U)
			{
				this.GenerateMainPreviewAndSlideIds(file, alternateStreamWriter, PreviewImageResolution.Original);
				return;
			}
			if (imageIndexFromStreamIndex > 0U)
			{
				this.GenerateSlidePreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter, PreviewImageResolution.Original);
			}
		}

		// Token: 0x06010C0A RID: 68618 RVA: 0x0067BC60 File Offset: 0x00679E60
		public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			ISPFileAsDataSource ispfileAsDataSource = source as ISPFileAsDataSource;
			if (ispfileAsDataSource == null)
			{
				throw new NotSupportedException("Cannot generate thumbnails for historical versions");
			}
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			SPFile file = ispfileAsDataSource.File;
			if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
			{
				this.GenerateStreamWithoutOriginalPreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter, resolutionFromStreamIndex);
				return;
			}
			this.GenerateStreamWithOriginalPreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}

		// Token: 0x06010C0B RID: 68619 RVA: 0x0067BCB4 File Offset: 0x00679EB4
		private void GenerateSlidePreview(SPFile file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter, PreviewImageResolution resolution)
		{
			Stream stream = (force ? null : alternateStreamReader(uint.MaxValue));
			if (stream == null)
			{
				this.GenerateStream(new SPFileAlternateStreamSource(file), uint.MaxValue, force, alternateStreamReader, alternateStreamWriter);
				stream = alternateStreamReader(uint.MaxValue);
			}
			if (stream == null)
			{
				throw new InvalidOperationException();
			}
			string[] slideIdList;
			using (stream)
			{
				slideIdList = PowerPointMultiSlidePreviewAlternateStreamProvider.GetSlideIdList(stream);
			}
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			uint num = imageIndexFromStreamIndex - 1U;
			using (SPDocumentPreviewData slideData = this.GetSlideData(file, slideIdList, num, resolution))
			{
				if (slideData != null)
				{
					string text;
					using (Stream stream3 = SPDocumentPreviewData.CreateDocumentPreviewStream(slideData, out text))
					{
						Dictionary<object, object> dictionary = null;
						if (resolution == PreviewImageResolution.Width300)
						{
							dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(null, new KeyValuePair<int, string>[]
							{
								new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, text)
							});
						}
						if (resolution == PreviewImageResolution.Original && !PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
						{
							dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(null, new KeyValuePair<int, string>[]
							{
								new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, null)
							});
						}
						alternateStreamWriter(streamIndex, stream3, dictionary, file.ContentTag);
						goto IL_013D;
					}
				}
				ULS.SendTraceTag(6295570U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0} Could not produce slide preview for slide {1}", new object[] { "PowerPointMultiSlidePreviewAlternateStreamProvider::", num });
				IL_013D:;
			}
		}

		// Token: 0x06010C0C RID: 68620 RVA: 0x0067BE40 File Offset: 0x0067A040
		private void GenerateMainPreviewAndSlideIds(SPFile file, SPFileAlternateStreamWriter alternateStreamWriter, PreviewImageResolution resolution)
		{
			int num = -1;
			string text;
			string text2;
			IList<string> list;
			string text3;
			Stream stream2;
			using (Stream stream = PreviewGenerationUtils.OpenBinaryStream(new SPFileAlternateStreamSource(file), out text, out text2))
			{
				stream2 = MetroPreviewImageExtractor.ExtractDocumentPreviewFromStream(stream, PreviewGenerationAlgorithm.PGA_Powerpoint, resolution, out list, out text3);
			}
			if (list != null)
			{
				list = list.Take<string>(20).ToList<string>();
				num = list.Count + 1;
				using (Stream stream3 = new SPChunkedStream((list.Count + 1) * 4))
				{
					PowerPointMultiSlidePreviewAlternateStreamProvider.WriteSlideIdList(stream3, list);
					stream3.Position = 0L;
					alternateStreamWriter(uint.MaxValue, stream3, null, text2);
					goto IL_00AE;
				}
			}
			ULS.SendTraceTag(6295571U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "{0} Unexpected null list of SlideIDs", new object[] { "PowerPointMultiSlidePreviewAlternateStreamProvider::" });
			IL_00AE:
			if (stream2 != null)
			{
				ULS.SendTraceTag(6295572U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "PowerPointMultiSlidePreviewAlternateStreamProvider::Produced preview stream of {0} bytes", new object[] { stream2.Length });
			}
			else
			{
				if (this.httpContext == null)
				{
					throw new InvalidOperationException("httpContext is null. Cannot get preview.");
				}
				stream2 = PreviewGenerationUtils.QueryRemotePreviewService(this.service, this.httpContext, file, false, false, resolution, out text3, new string[0]);
			}
			if (stream2 == null)
			{
				ULS.SendTraceTag(6295573U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Failed to retrieve a stream, bailing out");
				throw new InvalidOperationException();
			}
			if (num < 0)
			{
				num = 1;
			}
			stream2.Position = 0L;
			using (stream2)
			{
				ULS.SendTraceTag(6295574U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Writing the main preview stream of {0} bytes, number of preview images:{1}", new object[] { stream2.Length, num });
				List<KeyValuePair<int, string>> list2 = (from i in Enumerable.Range(1, 20)
					select new KeyValuePair<int, string>(i, null)).ToList<KeyValuePair<int, string>>();
				if (resolution == PreviewImageResolution.Width300)
				{
					list2.Add(new KeyValuePair<int, string>(0, text3));
				}
				if (resolution == PreviewImageResolution.Original && !PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
				{
					list2.Add(new KeyValuePair<int, string>(0, null));
				}
				Dictionary<object, object> dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(num), list2.ToArray());
				alternateStreamWriter(PreviewStreamConstants.GetPreviewStreamIndex(0U, resolution), stream2, dictionary, text2);
			}
		}

		// Token: 0x0400ABC4 RID: 43972
		public const byte Version = 1;

		// Token: 0x0400ABC5 RID: 43973
		private const string ULSPrefix = "PowerPointMultiSlidePreviewAlternateStreamProvider::";

		// Token: 0x0400ABC6 RID: 43974
		private const int NumSlidesInPreview = 20;

		// Token: 0x0400ABC7 RID: 43975
		private const uint StreamIndexSlideIdList = 4294967295U;

		// Token: 0x0400ABC8 RID: 43976
		private readonly IRemotePreviewService service;

		// Token: 0x0400ABC9 RID: 43977
		private readonly HttpContext httpContext;
	}
}
