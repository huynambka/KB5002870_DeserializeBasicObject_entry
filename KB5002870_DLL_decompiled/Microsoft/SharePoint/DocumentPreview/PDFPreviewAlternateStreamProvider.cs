using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class PDFPreviewAlternateStreamProvider : ISPFileAlternateStreamProvider
{
	private const string ULSPrefix = "PDFPreviewAlternateStreamProvider::";

	public static readonly byte Version = 1;

	private readonly IRemotePreviewService service;

	private readonly HttpContext httpContext;

	public PDFPreviewAlternateStreamProvider()
	{
		service = (service = new MonitoredWrapperPreviewService(new WACPreviewService()));
		httpContext = HttpContext.Current;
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

	private void GenerateStreamWithoutOriginalPreview(ISPFileAlternateStreamSource file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (httpContext == null)
		{
			throw new InvalidOperationException("httpContext is null. Cannot get preview");
		}
		uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		if (imageIndexFromStreamIndex != 0)
		{
			throw new NotSupportedException();
		}
		Dictionary<object, object> propChanges = null;
		string previewMetadataPropertyValue;
		Stream stream = PreviewGenerationUtils.QueryRemotePreviewService(service, httpContext, file, false, false, resolutionFromStreamIndex, out previewMetadataPropertyValue);
		if (stream == null)
		{
			ULS.SendTraceTag(9273807u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PDFPreviewAlternateStreamProvider::Failed to retrieve a stream. returning nothing.");
			stream = new SPChunkedStream();
			if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
			{
				propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(0, new KeyValuePair<int, string>(0, null));
			}
		}
		else
		{
			stream.Position = 0L;
			if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
			{
				propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(1, new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, previewMetadataPropertyValue));
			}
		}
		using (stream)
		{
			alternateStreamWriter(streamIndex, stream, propChanges, file.ContentTag);
		}
	}

	private void GenerateStreamWithOriginalPreview(ISPFileAlternateStreamSource file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		if (imageIndexFromStreamIndex != 0)
		{
			throw new NotSupportedException();
		}
		if (httpContext == null)
		{
			throw new InvalidOperationException("httpContext is null. Cannot get preview");
		}
		string contentTag = file.ContentTag;
		if (resolutionFromStreamIndex != PreviewImageResolution.Original)
		{
			PreviewGenerationUtils.GeneratePreviewFromHighResolutionPreview(file, streamIndex, force, alternateStreamReader, alternateStreamWriter, this);
			return;
		}
		string previewMetadataPropertyValue;
		Stream stream = PreviewGenerationUtils.QueryRemotePreviewService(service, httpContext, file, false, false, PreviewImageResolution.Original, out previewMetadataPropertyValue);
		Dictionary<object, object> propChanges;
		if (stream == null)
		{
			ULS.SendTraceTag(6107284u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PDFPreviewAlternateStreamProvider::Failed to retrieve a stream. returning nothing.");
			stream = new SPChunkedStream();
			propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(0, new KeyValuePair<int, string>(0, null));
		}
		else
		{
			stream.Position = 0L;
			propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(1, new KeyValuePair<int, string>(0, null));
		}
		using (stream)
		{
			alternateStreamWriter(streamIndex, stream, propChanges, contentTag);
		}
	}
}
