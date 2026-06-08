using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class PowerPointMultiSlidePreviewAlternateStreamProvider : ISPFileAlternateStreamProvider
{
	public const byte Version = 1;

	private const string ULSPrefix = "PowerPointMultiSlidePreviewAlternateStreamProvider::";

	private const int NumSlidesInPreview = 20;

	private const uint StreamIndexSlideIdList = uint.MaxValue;

	private readonly IRemotePreviewService service;

	private readonly HttpContext httpContext;

	public PowerPointMultiSlidePreviewAlternateStreamProvider()
	{
		service = new MonitoredWrapperPreviewService(new WACPreviewService());
		httpContext = HttpContext.Current;
	}

	internal static string ReplaceHttpHandlerInPath(Uri wopiAppUri)
	{
		if (wopiAppUri.Segments[wopiAppUri.Segments.Length - 1].IndexOf('.') < 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < wopiAppUri.Segments.Length - 1; i++)
		{
			string value = wopiAppUri.Segments[i];
			stringBuilder.Append(value);
		}
		stringBuilder.Append("mImageHandlerA.ashx");
		return stringBuilder.ToString();
	}

	private void GetMobileImageHandlerUriPath(SPFile file, out Uri wopiAppUri, out string imageHandlerPath, out string wopiDocEndpointUrlParams)
	{
		SPContext context = SPContext.GetContext(httpContext);
		SPWOPIAction requestedAction = SPWOPIAction.Default;
		SPWeb web = file.Web;
		object spPrimeObject = file;
		SPWOPIHost.GetWOPITargetInternal(httpContext, web, ref spPrimeObject, ref requestedAction, context.RegionalSettings, string.Empty, out var wopiAppUrl, out var _, out var wopiAccessToken, out var wopiAccessTokenTtl, out var _, out var _);
		wopiDocEndpointUrlParams = string.Format(CultureInfo.InvariantCulture, "{0}={1}&{2}={3}&{4}={5}", "WOPISrc", SPWOPIHost.GetWOPISrc(file), "access_token", wopiAccessToken, "access_token_ttl", wopiAccessTokenTtl);
		ULS.SendTraceTag(6295560u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::WOPI endpoint:{0}", "<PII HttpUtility.UrlEncode(wopiDocEndpointUrlParams)>");
		wopiAppUri = new Uri(wopiAppUrl);
		imageHandlerPath = ReplaceHttpHandlerInPath(wopiAppUri);
	}

	private static Stream RequestSlideImage(SPContext spContext, Uri wopiAppUri, string imageHandlerPath, string wopiDocEndpointUrlParams, string slideId, out string mimeType)
	{
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = wopiAppUri.Scheme;
		uriBuilder.Host = wopiAppUri.Host;
		uriBuilder.Port = wopiAppUri.Port;
		uriBuilder.Path = imageHandlerPath;
		string query = string.Format(CultureInfo.InvariantCulture, "pid={0}&rid=img{1}.png", new object[2]
		{
			HttpUtility.UrlEncode(wopiDocEndpointUrlParams),
			HttpUtility.UrlEncode(slideId)
		});
		uriBuilder.Query = query;
		ULS.SendTraceTag(6295561u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Image handler Url:{0}", "<PII uriBuilder.Uri.AbsoluteUri>");
		int contentLength;
		using Stream stream = WACPreviewService.ReadWACResponseStream(uriBuilder.Uri, spContext, out contentLength, out mimeType);
		SPChunkedStream sPChunkedStream = new SPChunkedStream(contentLength);
		stream.CopyTo(sPChunkedStream);
		return sPChunkedStream;
	}

	private SPDocumentPreviewData CreateDocumentPreviewDataFromSlide(Uri wopiAppUri, string imageHandlerPath, string wopiDocEndpointUrlParams, string slideId, PreviewImageResolution resolution)
	{
		SPContext context = SPContext.GetContext(httpContext);
		string mimeType;
		using Stream stream = RequestSlideImage(context, wopiAppUri, imageHandlerPath, wopiDocEndpointUrlParams, slideId, out mimeType);
		if (stream != null)
		{
			ULS.SendTraceTag(6295562u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Retrieved image for slide:{0}", slideId);
			return PreviewGenerationUtils.CreateDocumentPreviewDataFromRemoteStream(stream, mimeType, checkAspectRatio: true, cropImage: false, resolution);
		}
		ULS.SendTraceTag(6295563u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PowerPointMultiSlidePreviewAlternateStreamProvider::Failed toretrieve image for slide:{0}", slideId);
		return null;
	}

	private static void WriteSlideIdList(Stream fileStreamMetadata, IList<string> slideIds)
	{
		ULS.SendTraceTag(6295564u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Writing slideIds to the stream");
		using BinaryWriter binaryWriter = new BinaryWriter(fileStreamMetadata, Encoding.UTF8, leaveOpen: true);
		binaryWriter.Write(slideIds.Count);
		foreach (string slideId in slideIds)
		{
			binaryWriter.Write(slideId);
		}
	}

	private static string[] GetSlideIdList(Stream fileStreamMetadata)
	{
		if (fileStreamMetadata == null)
		{
			throw new ArgumentNullException("fileStreamMetadata");
		}
		ULS.SendTraceTag(6295565u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Reading slideIds from the stream");
		string[] array;
		using (BinaryReader binaryReader = new BinaryReader(fileStreamMetadata, Encoding.UTF8, leaveOpen: true))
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
				ULS.SendTraceTag(6295566u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PowerPointMultiSlidePreviewAlternateStreamProvider::Can't read slideId list, details:{0}", ex);
				throw;
			}
		}
		ULS.SendTraceTag(6295567u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Found valid slideId list, count:{0}", array.Length);
		return array;
	}

	private SPDocumentPreviewData GetSlideData(SPFile file, string[] slideIds, uint slideIndex, PreviewImageResolution resolution)
	{
		if (httpContext == null)
		{
			throw new InvalidOperationException();
		}
		GetMobileImageHandlerUriPath(file, out var wopiAppUri, out var imageHandlerPath, out var wopiDocEndpointUrlParams);
		if (slideIndex >= slideIds.Length)
		{
			ULS.SendTraceTag(6295568u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Slide index {0} exceeds the number of slides {1}", slideIndex, slideIds.Length);
			return null;
		}
		string slideId = slideIds[slideIndex];
		return CreateDocumentPreviewDataFromSlide(wopiAppUri, imageHandlerPath, wopiDocEndpointUrlParams, slideId, resolution);
	}

	private void GenerateStreamWithoutOriginalPreview(SPFile file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter, PreviewImageResolution resolution)
	{
		ULS.SendTraceTag(9273805u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0} GetStream", "PowerPointMultiSlidePreviewAlternateStreamProvider::");
		if (streamIndex == uint.MaxValue)
		{
			GenerateMainPreviewAndSlideIds(file, alternateStreamWriter, resolution);
			return;
		}
		resolution = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
		if (imageIndexFromStreamIndex == 0)
		{
			GenerateMainPreviewAndSlideIds(file, alternateStreamWriter, resolution);
		}
		else if (imageIndexFromStreamIndex != 0)
		{
			GenerateSlidePreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter, resolution);
		}
	}

	private void GenerateStreamWithOriginalPreview(SPFile file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		ULS.SendTraceTag(9273806u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0} GetStream", "PowerPointMultiSlidePreviewAlternateStreamProvider::");
		if (streamIndex == uint.MaxValue)
		{
			GenerateMainPreviewAndSlideIds(file, alternateStreamWriter, PreviewImageResolution.Original);
			return;
		}
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
		if (resolutionFromStreamIndex != PreviewImageResolution.Original)
		{
			PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(new SPFileAlternateStreamSource(file), streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
		}
		else if (imageIndexFromStreamIndex == 0)
		{
			GenerateMainPreviewAndSlideIds(file, alternateStreamWriter, PreviewImageResolution.Original);
		}
		else if (imageIndexFromStreamIndex != 0)
		{
			GenerateSlidePreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter, PreviewImageResolution.Original);
		}
	}

	public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (!(source is ISPFileAsDataSource iSPFileAsDataSource))
		{
			throw new NotSupportedException("Cannot generate thumbnails for historical versions");
		}
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		SPFile file = iSPFileAsDataSource.File;
		if (PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
		{
			GenerateStreamWithoutOriginalPreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter, resolutionFromStreamIndex);
		}
		else
		{
			GenerateStreamWithOriginalPreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter);
		}
	}

	private void GenerateSlidePreview(SPFile file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter, PreviewImageResolution resolution)
	{
		Stream stream = (force ? null : alternateStreamReader(uint.MaxValue));
		if (stream == null)
		{
			GenerateStream(new SPFileAlternateStreamSource(file), uint.MaxValue, force, alternateStreamReader, alternateStreamWriter);
			stream = alternateStreamReader(uint.MaxValue);
		}
		if (stream == null)
		{
			throw new InvalidOperationException();
		}
		string[] slideIdList;
		using (stream)
		{
			slideIdList = GetSlideIdList(stream);
		}
		uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
		uint num = imageIndexFromStreamIndex - 1;
		using SPDocumentPreviewData sPDocumentPreviewData = GetSlideData(file, slideIdList, num, resolution);
		string previewMetadataPropertyValue;
		if (sPDocumentPreviewData != null)
		{
			using (Stream data = SPDocumentPreviewData.CreateDocumentPreviewStream(sPDocumentPreviewData, out previewMetadataPropertyValue))
			{
				Dictionary<object, object> propChanges = null;
				if (resolution == PreviewImageResolution.Width300)
				{
					propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(null, new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, previewMetadataPropertyValue));
				}
				if (resolution == PreviewImageResolution.Original && !PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
				{
					propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(null, new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, null));
				}
				alternateStreamWriter(streamIndex, data, propChanges, file.ContentTag);
				return;
			}
		}
		ULS.SendTraceTag(6295570u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0} Could not produce slide preview for slide {1}", "PowerPointMultiSlidePreviewAlternateStreamProvider::", num);
	}

	private void GenerateMainPreviewAndSlideIds(SPFile file, SPFileAlternateStreamWriter alternateStreamWriter, PreviewImageResolution resolution)
	{
		int num = -1;
		string eTag;
		string contentTag;
		Stream stream;
		string previewMetadataPropertyValue;
		IList<string> slideIDs;
		using (Stream contentStream = PreviewGenerationUtils.OpenBinaryStream(new SPFileAlternateStreamSource(file), out eTag, out contentTag))
		{
			stream = MetroPreviewImageExtractor.ExtractDocumentPreviewFromStream(contentStream, PreviewGenerationAlgorithm.PGA_Powerpoint, resolution, out slideIDs, out previewMetadataPropertyValue);
		}
		if (slideIDs != null)
		{
			slideIDs = slideIDs.Take(20).ToList();
			num = slideIDs.Count + 1;
			using Stream stream2 = new SPChunkedStream((slideIDs.Count + 1) * 4);
			WriteSlideIdList(stream2, slideIDs);
			stream2.Position = 0L;
			alternateStreamWriter(uint.MaxValue, stream2, null, contentTag);
		}
		else
		{
			ULS.SendTraceTag(6295571u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "{0} Unexpected null list of SlideIDs", "PowerPointMultiSlidePreviewAlternateStreamProvider::");
		}
		if (stream != null)
		{
			ULS.SendTraceTag(6295572u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "PowerPointMultiSlidePreviewAlternateStreamProvider::Produced preview stream of {0} bytes", stream.Length);
		}
		else
		{
			if (httpContext == null)
			{
				throw new InvalidOperationException("httpContext is null. Cannot get preview.");
			}
			stream = PreviewGenerationUtils.QueryRemotePreviewService(service, httpContext, file, false, false, resolution, out previewMetadataPropertyValue);
		}
		if (stream == null)
		{
			ULS.SendTraceTag(6295573u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Failed to retrieve a stream, bailing out");
			throw new InvalidOperationException();
		}
		if (num < 0)
		{
			num = 1;
		}
		stream.Position = 0L;
		using (stream)
		{
			ULS.SendTraceTag(6295574u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PowerPointMultiSlidePreviewAlternateStreamProvider::Writing the main preview stream of {0} bytes, number of preview images:{1}", stream.Length, num);
			List<KeyValuePair<int, string>> list = (from i in Enumerable.Range(1, 20)
				select new KeyValuePair<int, string>(i, null)).ToList();
			if (resolution == PreviewImageResolution.Width300)
			{
				list.Add(new KeyValuePair<int, string>(0, previewMetadataPropertyValue));
			}
			if (resolution == PreviewImageResolution.Original && !PreviewGenerationUtils.IsSearchDocVizDontStoreOriginalPreviewEnabled())
			{
				list.Add(new KeyValuePair<int, string>(0, null));
			}
			Dictionary<object, object> propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(num, list.ToArray());
			alternateStreamWriter(PreviewStreamConstants.GetPreviewStreamIndex(0u, resolution), stream, propChanges, contentTag);
		}
	}
}
