using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Web;
using AbsBlobStore;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

public static class PreviewGenerationUtils
{
	internal class AlternateStreamBuffer : IDisposable
	{
		private SPFileAlternateStreamReader mChainedReader;

		private SPFileAlternateStreamWriter mChainedWriter;

		private Dictionary<uint, SPChunkedStream> mCache;

		internal AlternateStreamBuffer(SPFileAlternateStreamReader reader, SPFileAlternateStreamWriter writer)
		{
			if (reader == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120218u, ULSCat.msoulscat_WSS_Files, "reader", typeof(ArgumentNullException));
			}
			if (writer == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120219u, ULSCat.msoulscat_WSS_Files, "writer", typeof(ArgumentNullException));
			}
			mChainedReader = reader;
			mChainedWriter = writer;
			mCache = new Dictionary<uint, SPChunkedStream>();
		}

		internal Stream Read(uint streamIndex)
		{
			if (mCache.ContainsKey(streamIndex))
			{
				Stream stream = mCache[streamIndex];
				SPChunkedStream sPChunkedStream = new SPChunkedStream((int)stream.Length);
				stream.CopyTo(sPChunkedStream);
				sPChunkedStream.Position = 0L;
				return sPChunkedStream;
			}
			return mChainedReader(streamIndex);
		}

		internal void Write(uint streamIndex, Stream data, Dictionary<object, object> propChanges, string contentTag)
		{
			if (data == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120220u, ULSCat.msoulscat_WSS_Files, "data", typeof(ArgumentNullException));
			}
			SPChunkedStream sPChunkedStream = new SPChunkedStream((int)data.Length);
			data.CopyTo(sPChunkedStream);
			sPChunkedStream.Position = 0L;
			mChainedWriter(streamIndex, sPChunkedStream, propChanges, contentTag);
			sPChunkedStream.Position = 0L;
			if (mCache.ContainsKey(streamIndex))
			{
				mCache[streamIndex]?.Dispose();
			}
			mCache[streamIndex] = sPChunkedStream;
		}

		public void Dispose()
		{
			foreach (KeyValuePair<uint, SPChunkedStream> item in mCache)
			{
				try
				{
					item.Value.Dispose();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7120221u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Error disposing stream for streamIndex={0}. Exception={1}", item.Key, ex.ToString());
				}
			}
			mCache.Clear();
		}
	}

	private const string ULSPrefix = "PreviewGenerationUtils::";

	internal const double MinCandidateImageAspectRatio = 0.5;

	internal const double MaxCandidateImageAspectRatio = 2.0;

	internal const int MinCandidateImageWidth = 300;

	internal const int MaxCandidateImageWidth = 6000;

	internal const int MaxCandidateImageHeight = 6000;

	internal const long MaxCandidatePixelCount = 36000000L;

	internal const int InitialPreviewStreamCapacity = 65536;

	private static readonly ImageCodecInfo[] decoders = ImageCodecInfo.GetImageDecoders();

	internal static int MaxEmbeddedImageStreamLength => 20971520;

	internal static AbsServiceType GetAzureImagePreviewServiceType()
	{
		AbsHostRuntimeReadOnlyConfig absRuntimeConfig = AbsHostServices.Instance.GetAbsRuntimeConfig(ULS.CorrelationGetVisibleID());
		if (absRuntimeConfig == null)
		{
			ULS.SendTraceTag(9027777u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "{0}: AzureImagePreviewService: ABS store config is null", "PreviewGenerationUtils::");
			throw new ArgumentNullException("ABS store config is null");
		}
		GeoAndManagementInfo geoAndManagementInfo = absRuntimeConfig.GeoAndManagementInfo;
		if (geoAndManagementInfo == null)
		{
			ULS.SendTraceTag(9027778u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "{0}: AzureImagePreviewService: ABS Store config Geo and MAnagement info is null", "PreviewGenerationUtils::");
			throw new ArgumentNullException("ABS Store config Geo and Management info is null");
		}
		return geoAndManagementInfo.ServiceType;
	}

	internal static bool DoesImageFitSizeAndAspectRatio(Size size, bool checkMinimumWidth)
	{
		if (checkMinimumWidth && size.Width < 300)
		{
			return false;
		}
		long num = size.Width * size.Height;
		if (num > 36000000)
		{
			return false;
		}
		double num2 = (double)size.Height / (double)size.Width;
		if (num2 >= 0.5)
		{
			return num2 <= 2.0;
		}
		return false;
	}

	internal static void GetPreviewDimensions(Image image, int maxPreviewImageWidth, out int previewWidth, out int previewHeight)
	{
		if (image.Width < 300)
		{
			throw new ArgumentOutOfRangeException("image");
		}
		GetPreviewDimensions(image.Width, image.Height, maxPreviewImageWidth, out previewWidth, out previewHeight);
	}

	internal static void GetPreviewDimensions(int imageWidth, int imageHeight, int maxPreviewImageWidth, out int previewWidth, out int previewHeight)
	{
		if (imageWidth < 300 || imageWidth <= maxPreviewImageWidth)
		{
			previewWidth = imageWidth;
			previewHeight = imageHeight;
		}
		else
		{
			previewWidth = maxPreviewImageWidth;
			previewHeight = previewWidth * imageHeight / imageWidth;
		}
	}

	internal static string GetMimeType(ImageFormat format)
	{
		if (format == null)
		{
			throw new ArgumentNullException("format");
		}
		if (format.Equals(ImageFormat.MemoryBmp))
		{
			return GetMimeType(ImageFormat.Bmp);
		}
		ImageCodecInfo imageCodecInfo = decoders.FirstOrDefault((ImageCodecInfo x) => x.FormatID == format.Guid);
		if (imageCodecInfo == null)
		{
			ULS.SendTraceTag(5612800u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewGenerationUtils::Could not find decoder for image format:{0}", format);
			return null;
		}
		return imageCodecInfo.MimeType;
	}

	internal static Stream QueryRemotePreviewService(IRemotePreviewService previewService, HttpContext httpContext, ISPFileAlternateStreamSource source, bool checkAspectRatio, bool cropImage, PreviewImageResolution resolution, out string previewMetadataPropertyValue, params string[] args)
	{
		if (!(source is ISPFileAsDataSource { File: var file }))
		{
			throw new NotSupportedException("Cannot generate thumbnails for historical versions");
		}
		return QueryRemotePreviewService(previewService, httpContext, file, checkAspectRatio, cropImage, resolution, out previewMetadataPropertyValue, args);
	}

	internal static Stream QueryRemotePreviewService(IRemotePreviewService previewService, HttpContext httpContext, SPFile spfile, bool checkAspectRatio, bool cropImage, PreviewImageResolution resolution, out string previewMetadataPropertyValue, params string[] args)
	{
		SPChunkedStream preview;
		string mimeType;
		try
		{
			preview = previewService.GetPreview(httpContext, spfile, out mimeType, args);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4571214u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewGenerationUtils::Exception querying remote service: {0}", ex.GetType());
			throw;
		}
		if (preview == null)
		{
			ULS.SendTraceTag(4571215u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewGenerationUtils::Returned NULL preview blob");
			previewMetadataPropertyValue = null;
			return null;
		}
		using SPDocumentPreviewData sPDocumentPreviewData = CreateDocumentPreviewDataFromRemoteStream(preview, mimeType, checkAspectRatio, cropImage, resolution);
		if (sPDocumentPreviewData != null)
		{
			return SPDocumentPreviewData.CreateDocumentPreviewStream(sPDocumentPreviewData, out previewMetadataPropertyValue);
		}
		previewMetadataPropertyValue = null;
		return null;
	}

	internal static SPDocumentPreviewData CreateDocumentPreviewDataFromRemoteStream(Stream remoteImageStream, string mimeType, bool checkAspectRatio, bool cropImage, PreviewImageResolution resolution)
	{
		PreviewImageConstraint previewImageConstraint = ((cropImage && checkAspectRatio) ? PreviewImageConstraint.AspectRatioAndWidth : (checkAspectRatio ? PreviewImageConstraint.AspectRatio : PreviewImageConstraint.None));
		ULS.SendTraceTag(7878541u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Constraint is {1}", "PreviewGenerationUtils::", previewImageConstraint);
		PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(remoteImageStream, previewImageConstraint, resolution, shouldExtractImageMetadata: false, cropImage);
		if (previewImage.PreviewImageStream != null)
		{
			using (previewImage.PreviewImageStream)
			{
				return SPDocumentPreviewData.CreateDocumentPreviewData(previewImage.PreviewImageStream, mimeType, previewImage.PreviewImageSize.Height, previewImage.PreviewImageSize.Width, PreviewImageSource.ImageSourceWAC);
			}
		}
		ULS.SendTraceTag(5837254u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Returning NULL preview", "PreviewGenerationUtils::");
		return null;
	}

	internal static SPSite CreateSPSite(Uri uri)
	{
		return new SPSite(uri.AbsoluteUri);
	}

	internal static SPSite CreateSPSite(Guid guid)
	{
		return new SPSite(guid);
	}

	internal static bool IsSearchDocVizFeatureEnabled(SPContext spContext)
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(spContext, ExpFeatureId.SearchDocViz);
	}

	internal static bool IsSearchDocVizExcelImprovementsEnabled()
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.SearchDocVizExcelImprovements);
	}

	internal static bool IsSearchDocVizDontStoreOriginalPreviewEnabled()
	{
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SearchDocVizDontStoreOriginalPreview);
		ULS.SendTraceTag(9273808u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Flight IsSearchDocVizDontStoreOriginalPreviewEnabled is set to: {1}", "PreviewGenerationUtils::", flag);
		return flag;
	}

	internal static bool IsVectorImagePreviewEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VectorImagePreview);
		}
		return false;
	}

	internal static bool IsVectorImagePreviewBetaEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VectorImagePreviewBeta);
		}
		return false;
	}

	internal static bool IsSearchDocVizForceParameterEnabled()
	{
		SPFarm local = SPFarm.Local;
		if (local != null)
		{
			ISet<int> serverDebugFlags = local.ServerDebugFlags;
			if (serverDebugFlags.Contains(103))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsFileSavePostProcessingFlagEnabled()
	{
		SPFarm local = SPFarm.Local;
		if (local != null)
		{
			return !local.ServerDebugFlags.Contains(25029);
		}
		return false;
	}

	internal static Stream OpenBinaryStream(ISPFileAlternateStreamSource file, out string eTag, out string contentTag)
	{
		Stream stream = file.OpenBinaryStream(SPOpenBinaryOptions.Unprotected | SPOpenBinaryOptions.MinimizeProcessing, out eTag, out contentTag);
		bool flag = true;
		try
		{
			flag = EncryptedPackageEnvelope.IsEncryptedPackageEnvelope(stream);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6330442u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "{0}EncryptedPackageEnvelope.IsEncryptedPackageEnvelope has thrown an exception. Considering the stream encrypted. {1}", "PreviewGenerationUtils::", ex);
		}
		if (flag)
		{
			ULS.SendTraceTag(6324305u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}The document stream is encrypted, throwing UnauthorizedAccessException", "PreviewGenerationUtils::");
			stream.Close();
			throw new UnauthorizedAccessException();
		}
		stream.Position = 0L;
		return stream;
	}

	public static Stream OpenPreviewStream(SPFile file, PreviewImageResolution imageResolution)
	{
		return OpenPreviewStream(file, imageResolution, 0);
	}

	internal static Stream OpenPreviewStream(SPFile file, PreviewImageResolution imageResolution, int previewIndex)
	{
		if (previewIndex < 0)
		{
			throw new ArgumentOutOfRangeException("previewIndex");
		}
		SPFileAlternateStreamStore sPFileAlternateStreamStore = SPFileAlternateStreamStore.Create(file);
		uint previewStreamIndex = PreviewStreamConstants.GetPreviewStreamIndex((uint)previewIndex, imageResolution);
		return sPFileAlternateStreamStore.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D"), previewStreamIndex, forceGetStream: false, throwOnWriteStreamFails: false);
	}

	internal static void GeneratePreviewFromHighResolutionPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter, ISPFileAlternateStreamProvider provider)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		AlternateStreamBuffer alternateStreamBuffer = null;
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
		if (resolutionFromStreamIndex == PreviewImageResolution.Original)
		{
			throw new ArgumentOutOfRangeException("streamIndex");
		}
		uint previewStreamIndex = PreviewStreamConstants.GetPreviewStreamIndex(imageIndexFromStreamIndex, PreviewImageResolution.Original);
		try
		{
			string contentTag = source.ContentTag;
			using (Stream stream = alternateStreamReader(previewStreamIndex))
			{
				if (stream == null || force)
				{
					using (SPMonitoredScopeFactory.Create(0u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "GeneratePreviewFromHighResolutionPreview: Generating orignal resolution"))
					{
						if (IsFileSavePostProcessingFlagEnabled())
						{
							alternateStreamBuffer = new AlternateStreamBuffer(alternateStreamReader, alternateStreamWriter);
							alternateStreamReader = alternateStreamBuffer.Read;
							alternateStreamWriter = alternateStreamBuffer.Write;
						}
						provider.GenerateStream(source, previewStreamIndex, force, alternateStreamReader, alternateStreamWriter);
					}
				}
			}
			using Stream stream2 = alternateStreamReader(previewStreamIndex);
			if (stream2 == null)
			{
				ULS.SendTraceTag(6825430u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PreviewGenerationUtils::Failed to retrieve a stream, bailing out");
				return;
			}
			if (stream2.Length == 0)
			{
				using (Stream data = new SPChunkedStream())
				{
					Dictionary<object, object> propChanges = null;
					ULS.SendTraceTag(6825431u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PreviewGenerationUtils::Original resolution stream is null, returning null.");
					if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
					{
						propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(null, new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, null));
					}
					alternateStreamWriter(streamIndex, data, propChanges, contentTag);
					return;
				}
			}
			int height;
			int width;
			PreviewImageSource source2;
			string mimeType;
			using Stream sourceStream = SPDocumentPreviewData.ParseDocumentPreviewStream(stream2, out mimeType, out height, out width, out source2);
			PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(sourceStream, PreviewImageConstraint.None, resolutionFromStreamIndex, shouldExtractImageMetadata: false, cropImage: false);
			using (previewImage.PreviewImageStream)
			{
				mimeType = GetMimeType(previewImage.PreviewImageFormat);
				string previewMetadataPropertyValue;
				using Stream data2 = SPDocumentPreviewData.CreateDocumentPreviewStream(previewImage.PreviewImageStream, mimeType, previewImage.PreviewImageSize.Height, previewImage.PreviewImageSize.Width, source2, out previewMetadataPropertyValue);
				Dictionary<object, object> propChanges2 = null;
				ULS.SendTraceTag(6825432u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PreviewGenerationUtils::New stream created with resolution: {0} and image index: {1}.", resolutionFromStreamIndex.ToString(), imageIndexFromStreamIndex);
				if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
				{
					propChanges2 = SPDocumentPreviewData.CreatePreviewMetadataProperties(null, new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, previewMetadataPropertyValue));
				}
				alternateStreamWriter(streamIndex, data2, propChanges2, contentTag);
			}
		}
		finally
		{
			alternateStreamBuffer?.Dispose();
		}
	}
}
