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

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A08 RID: 6664
	public static class PreviewGenerationUtils
	{
		// Token: 0x17005307 RID: 21255
		// (get) Token: 0x06010C4C RID: 68684 RVA: 0x0067CD44 File Offset: 0x0067AF44
		internal static int MaxEmbeddedImageStreamLength
		{
			get
			{
				return 20971520;
			}
		}

		// Token: 0x06010C4D RID: 68685 RVA: 0x0067CD4C File Offset: 0x0067AF4C
		internal static AbsServiceType GetAzureImagePreviewServiceType()
		{
			AbsHostRuntimeReadOnlyConfig absRuntimeConfig = AbsHostServices.Instance.GetAbsRuntimeConfig(ULS.CorrelationGetVisibleID());
			if (absRuntimeConfig == null)
			{
				ULS.SendTraceTag(9027777U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "{0}: AzureImagePreviewService: ABS store config is null", new object[] { "PreviewGenerationUtils::" });
				throw new ArgumentNullException("ABS store config is null");
			}
			GeoAndManagementInfo geoAndManagementInfo = absRuntimeConfig.GeoAndManagementInfo;
			if (geoAndManagementInfo == null)
			{
				ULS.SendTraceTag(9027778U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "{0}: AzureImagePreviewService: ABS Store config Geo and MAnagement info is null", new object[] { "PreviewGenerationUtils::" });
				throw new ArgumentNullException("ABS Store config Geo and Management info is null");
			}
			return geoAndManagementInfo.ServiceType;
		}

		// Token: 0x06010C4E RID: 68686 RVA: 0x0067CDE0 File Offset: 0x0067AFE0
		internal static bool DoesImageFitSizeAndAspectRatio(Size size, bool checkMinimumWidth)
		{
			if (checkMinimumWidth && size.Width < 300)
			{
				return false;
			}
			long num = (long)(size.Width * size.Height);
			if (num > 36000000L)
			{
				return false;
			}
			double num2 = (double)size.Height / (double)size.Width;
			return num2 >= 0.5 && num2 <= 2.0;
		}

		// Token: 0x06010C4F RID: 68687 RVA: 0x0067CE4B File Offset: 0x0067B04B
		internal static void GetPreviewDimensions(Image image, int maxPreviewImageWidth, out int previewWidth, out int previewHeight)
		{
			if (image.Width < 300)
			{
				throw new ArgumentOutOfRangeException("image");
			}
			PreviewGenerationUtils.GetPreviewDimensions(image.Width, image.Height, maxPreviewImageWidth, out previewWidth, out previewHeight);
		}

		// Token: 0x06010C50 RID: 68688 RVA: 0x0067CE79 File Offset: 0x0067B079
		internal static void GetPreviewDimensions(int imageWidth, int imageHeight, int maxPreviewImageWidth, out int previewWidth, out int previewHeight)
		{
			if (imageWidth < 300 || imageWidth <= maxPreviewImageWidth)
			{
				previewWidth = imageWidth;
				previewHeight = imageHeight;
				return;
			}
			previewWidth = maxPreviewImageWidth;
			previewHeight = previewWidth * imageHeight / imageWidth;
		}

		// Token: 0x06010C51 RID: 68689 RVA: 0x0067CEBC File Offset: 0x0067B0BC
		internal static string GetMimeType(ImageFormat format)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (format.Equals(ImageFormat.MemoryBmp))
			{
				return PreviewGenerationUtils.GetMimeType(ImageFormat.Bmp);
			}
			ImageCodecInfo imageCodecInfo = PreviewGenerationUtils.decoders.FirstOrDefault<ImageCodecInfo>((ImageCodecInfo x) => x.FormatID == format.Guid);
			if (imageCodecInfo == null)
			{
				ULS.SendTraceTag(5612800U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewGenerationUtils::Could not find decoder for image format:{0}", new object[] { format });
				return null;
			}
			return imageCodecInfo.MimeType;
		}

		// Token: 0x06010C52 RID: 68690 RVA: 0x0067CF50 File Offset: 0x0067B150
		internal static Stream QueryRemotePreviewService(IRemotePreviewService previewService, HttpContext httpContext, ISPFileAlternateStreamSource source, bool checkAspectRatio, bool cropImage, PreviewImageResolution resolution, out string previewMetadataPropertyValue, params string[] args)
		{
			ISPFileAsDataSource ispfileAsDataSource = source as ISPFileAsDataSource;
			if (ispfileAsDataSource == null)
			{
				throw new NotSupportedException("Cannot generate thumbnails for historical versions");
			}
			SPFile file = ispfileAsDataSource.File;
			return PreviewGenerationUtils.QueryRemotePreviewService(previewService, httpContext, file, checkAspectRatio, cropImage, resolution, out previewMetadataPropertyValue, args);
		}

		// Token: 0x06010C53 RID: 68691 RVA: 0x0067CF8C File Offset: 0x0067B18C
		internal static Stream QueryRemotePreviewService(IRemotePreviewService previewService, HttpContext httpContext, SPFile spfile, bool checkAspectRatio, bool cropImage, PreviewImageResolution resolution, out string previewMetadataPropertyValue, params string[] args)
		{
			string text;
			SPChunkedStream preview;
			try
			{
				preview = previewService.GetPreview(httpContext, spfile, out text, args);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4571214U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewGenerationUtils::Exception querying remote service: {0}", new object[] { ex.GetType() });
				throw;
			}
			if (preview == null)
			{
				ULS.SendTraceTag(4571215U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewGenerationUtils::Returned NULL preview blob");
				previewMetadataPropertyValue = null;
				return null;
			}
			Stream stream;
			using (SPDocumentPreviewData spdocumentPreviewData = PreviewGenerationUtils.CreateDocumentPreviewDataFromRemoteStream(preview, text, checkAspectRatio, cropImage, resolution))
			{
				if (spdocumentPreviewData != null)
				{
					stream = SPDocumentPreviewData.CreateDocumentPreviewStream(spdocumentPreviewData, out previewMetadataPropertyValue);
				}
				else
				{
					previewMetadataPropertyValue = null;
					stream = null;
				}
			}
			return stream;
		}

		// Token: 0x06010C54 RID: 68692 RVA: 0x0067D044 File Offset: 0x0067B244
		internal static SPDocumentPreviewData CreateDocumentPreviewDataFromRemoteStream(Stream remoteImageStream, string mimeType, bool checkAspectRatio, bool cropImage, PreviewImageResolution resolution)
		{
			PreviewImageConstraint previewImageConstraint;
			if (cropImage && checkAspectRatio)
			{
				previewImageConstraint = PreviewImageConstraint.AspectRatioAndWidth;
			}
			else if (checkAspectRatio)
			{
				previewImageConstraint = PreviewImageConstraint.AspectRatio;
			}
			else
			{
				previewImageConstraint = PreviewImageConstraint.None;
			}
			ULS.SendTraceTag(7878541U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Constraint is {1}", new object[] { "PreviewGenerationUtils::", previewImageConstraint });
			PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(remoteImageStream, previewImageConstraint, resolution, false, cropImage);
			if (previewImage.PreviewImageStream != null)
			{
				using (previewImage.PreviewImageStream)
				{
					return SPDocumentPreviewData.CreateDocumentPreviewData(previewImage.PreviewImageStream, mimeType, previewImage.PreviewImageSize.Height, previewImage.PreviewImageSize.Width, PreviewImageSource.ImageSourceWAC);
				}
			}
			ULS.SendTraceTag(5837254U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}Returning NULL preview", new object[] { "PreviewGenerationUtils::" });
			return null;
		}

		// Token: 0x06010C55 RID: 68693 RVA: 0x0067D124 File Offset: 0x0067B324
		internal static SPSite CreateSPSite(Uri uri)
		{
			return new SPSite(uri.AbsoluteUri);
		}

		// Token: 0x06010C56 RID: 68694 RVA: 0x0067D131 File Offset: 0x0067B331
		internal static SPSite CreateSPSite(Guid guid)
		{
			return new SPSite(guid);
		}

		// Token: 0x06010C57 RID: 68695 RVA: 0x0067D139 File Offset: 0x0067B339
		internal static bool IsSearchDocVizFeatureEnabled(SPContext spContext)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(spContext, ExpFeatureId.SearchDocViz);
		}

		// Token: 0x06010C58 RID: 68696 RVA: 0x0067D148 File Offset: 0x0067B348
		internal static bool IsSearchDocVizExcelImprovementsEnabled()
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.SearchDocVizExcelImprovements);
		}

		// Token: 0x06010C59 RID: 68697 RVA: 0x0067D16C File Offset: 0x0067B36C
		internal static bool IsSearchDocVizDontStoreOriginalPreviewEnabled()
		{
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SearchDocVizDontStoreOriginalPreview);
			ULS.SendTraceTag(9273808U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}Flight IsSearchDocVizDontStoreOriginalPreviewEnabled is set to: {1}", new object[] { "PreviewGenerationUtils::", flag });
			return flag;
		}

		// Token: 0x06010C5A RID: 68698 RVA: 0x0067D1B4 File Offset: 0x0067B3B4
		internal static bool IsVectorImagePreviewEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VectorImagePreview);
		}

		// Token: 0x06010C5B RID: 68699 RVA: 0x0067D1CE File Offset: 0x0067B3CE
		internal static bool IsVectorImagePreviewBetaEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VectorImagePreviewBeta);
		}

		// Token: 0x06010C5C RID: 68700 RVA: 0x0067D1E8 File Offset: 0x0067B3E8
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

		// Token: 0x06010C5D RID: 68701 RVA: 0x0067D218 File Offset: 0x0067B418
		internal static bool IsFileSavePostProcessingFlagEnabled()
		{
			SPFarm local = SPFarm.Local;
			return local != null && !local.ServerDebugFlags.Contains(25029);
		}

		// Token: 0x06010C5E RID: 68702 RVA: 0x0067D24C File Offset: 0x0067B44C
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
				ULS.SendTraceTag(6330442U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "{0}EncryptedPackageEnvelope.IsEncryptedPackageEnvelope has thrown an exception. Considering the stream encrypted. {1}", new object[] { "PreviewGenerationUtils::", ex });
			}
			if (flag)
			{
				ULS.SendTraceTag(6324305U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "{0}The document stream is encrypted, throwing UnauthorizedAccessException", new object[] { "PreviewGenerationUtils::" });
				stream.Close();
				throw new UnauthorizedAccessException();
			}
			stream.Position = 0L;
			return stream;
		}

		// Token: 0x06010C5F RID: 68703 RVA: 0x0067D2EC File Offset: 0x0067B4EC
		public static Stream OpenPreviewStream(SPFile file, PreviewImageResolution imageResolution)
		{
			return PreviewGenerationUtils.OpenPreviewStream(file, imageResolution, 0);
		}

		// Token: 0x06010C60 RID: 68704 RVA: 0x0067D2F8 File Offset: 0x0067B4F8
		internal static Stream OpenPreviewStream(SPFile file, PreviewImageResolution imageResolution, int previewIndex)
		{
			if (previewIndex < 0)
			{
				throw new ArgumentOutOfRangeException("previewIndex");
			}
			SPFileAlternateStreamStore spfileAlternateStreamStore = SPFileAlternateStreamStore.Create(file);
			uint previewStreamIndex = PreviewStreamConstants.GetPreviewStreamIndex((uint)previewIndex, imageResolution);
			return spfileAlternateStreamStore.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D"), previewStreamIndex, false, false);
		}

		// Token: 0x06010C61 RID: 68705 RVA: 0x0067D344 File Offset: 0x0067B544
		internal static void GeneratePreviewFromHighResolutionPreview(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter, ISPFileAlternateStreamProvider provider)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			PreviewGenerationUtils.AlternateStreamBuffer alternateStreamBuffer = null;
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
						using (SPMonitoredScopeFactory.Create(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "GeneratePreviewFromHighResolutionPreview: Generating orignal resolution"))
						{
							if (PreviewGenerationUtils.IsFileSavePostProcessingFlagEnabled())
							{
								alternateStreamBuffer = new PreviewGenerationUtils.AlternateStreamBuffer(alternateStreamReader, alternateStreamWriter);
								alternateStreamReader = new SPFileAlternateStreamReader(alternateStreamBuffer.Read);
								alternateStreamWriter = new SPFileAlternateStreamWriter(alternateStreamBuffer.Write);
							}
							provider.GenerateStream(source, previewStreamIndex, force, alternateStreamReader, alternateStreamWriter);
						}
					}
				}
				using (Stream stream2 = alternateStreamReader(previewStreamIndex))
				{
					if (stream2 == null)
					{
						ULS.SendTraceTag(6825430U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PreviewGenerationUtils::Failed to retrieve a stream, bailing out");
					}
					else
					{
						if (stream2.Length == 0L)
						{
							using (Stream stream3 = new SPChunkedStream())
							{
								Dictionary<object, object> dictionary = null;
								ULS.SendTraceTag(6825431U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PreviewGenerationUtils::Original resolution stream is null, returning null.");
								if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
								{
									dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(null, new KeyValuePair<int, string>[]
									{
										new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, null)
									});
								}
								alternateStreamWriter(streamIndex, stream3, dictionary, contentTag);
								return;
							}
						}
						string mimeType;
						int num;
						int num2;
						PreviewImageSource previewImageSource;
						using (Stream stream4 = SPDocumentPreviewData.ParseDocumentPreviewStream(stream2, out mimeType, out num, out num2, out previewImageSource))
						{
							PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(stream4, PreviewImageConstraint.None, resolutionFromStreamIndex, false, false);
							using (previewImage.PreviewImageStream)
							{
								mimeType = PreviewGenerationUtils.GetMimeType(previewImage.PreviewImageFormat);
								string text;
								using (Stream stream5 = SPDocumentPreviewData.CreateDocumentPreviewStream(previewImage.PreviewImageStream, mimeType, previewImage.PreviewImageSize.Height, previewImage.PreviewImageSize.Width, previewImageSource, out text))
								{
									Dictionary<object, object> dictionary2 = null;
									ULS.SendTraceTag(6825432U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PreviewGenerationUtils::New stream created with resolution: {0} and image index: {1}.", new object[]
									{
										resolutionFromStreamIndex.ToString(),
										imageIndexFromStreamIndex
									});
									if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
									{
										dictionary2 = SPDocumentPreviewData.CreatePreviewMetadataProperties(null, new KeyValuePair<int, string>[]
										{
											new KeyValuePair<int, string>((int)imageIndexFromStreamIndex, text)
										});
									}
									alternateStreamWriter(streamIndex, stream5, dictionary2, contentTag);
								}
							}
						}
					}
				}
			}
			finally
			{
				if (alternateStreamBuffer != null)
				{
					alternateStreamBuffer.Dispose();
				}
			}
		}

		// Token: 0x0400ABED RID: 44013
		private const string ULSPrefix = "PreviewGenerationUtils::";

		// Token: 0x0400ABEE RID: 44014
		internal const double MinCandidateImageAspectRatio = 0.5;

		// Token: 0x0400ABEF RID: 44015
		internal const double MaxCandidateImageAspectRatio = 2.0;

		// Token: 0x0400ABF0 RID: 44016
		internal const int MinCandidateImageWidth = 300;

		// Token: 0x0400ABF1 RID: 44017
		internal const int MaxCandidateImageWidth = 6000;

		// Token: 0x0400ABF2 RID: 44018
		internal const int MaxCandidateImageHeight = 6000;

		// Token: 0x0400ABF3 RID: 44019
		internal const long MaxCandidatePixelCount = 36000000L;

		// Token: 0x0400ABF4 RID: 44020
		internal const int InitialPreviewStreamCapacity = 65536;

		// Token: 0x0400ABF5 RID: 44021
		private static readonly ImageCodecInfo[] decoders = ImageCodecInfo.GetImageDecoders();

		// Token: 0x02001A09 RID: 6665
		internal class AlternateStreamBuffer : IDisposable
		{
			// Token: 0x06010C63 RID: 68707 RVA: 0x0067D6A0 File Offset: 0x0067B8A0
			internal AlternateStreamBuffer(SPFileAlternateStreamReader reader, SPFileAlternateStreamWriter writer)
			{
				if (reader == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120218U, ULSCat.msoulscat_WSS_Files, "reader", typeof(ArgumentNullException));
				}
				if (writer == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120219U, ULSCat.msoulscat_WSS_Files, "writer", typeof(ArgumentNullException));
				}
				this.mChainedReader = reader;
				this.mChainedWriter = writer;
				this.mCache = new Dictionary<uint, SPChunkedStream>();
			}

			// Token: 0x06010C64 RID: 68708 RVA: 0x0067D710 File Offset: 0x0067B910
			internal Stream Read(uint streamIndex)
			{
				if (this.mCache.ContainsKey(streamIndex))
				{
					Stream stream = this.mCache[streamIndex];
					SPChunkedStream spchunkedStream = new SPChunkedStream((int)stream.Length);
					stream.CopyTo(spchunkedStream);
					spchunkedStream.Position = 0L;
					return spchunkedStream;
				}
				return this.mChainedReader(streamIndex);
			}

			// Token: 0x06010C65 RID: 68709 RVA: 0x0067D764 File Offset: 0x0067B964
			internal void Write(uint streamIndex, Stream data, Dictionary<object, object> propChanges, string contentTag)
			{
				if (data == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120220U, ULSCat.msoulscat_WSS_Files, "data", typeof(ArgumentNullException));
				}
				SPChunkedStream spchunkedStream = new SPChunkedStream((int)data.Length);
				data.CopyTo(spchunkedStream);
				spchunkedStream.Position = 0L;
				this.mChainedWriter(streamIndex, spchunkedStream, propChanges, contentTag);
				spchunkedStream.Position = 0L;
				if (this.mCache.ContainsKey(streamIndex))
				{
					SPChunkedStream spchunkedStream2 = this.mCache[streamIndex];
					if (spchunkedStream2 != null)
					{
						spchunkedStream2.Dispose();
					}
				}
				this.mCache[streamIndex] = spchunkedStream;
			}

			// Token: 0x06010C66 RID: 68710 RVA: 0x0067D7F8 File Offset: 0x0067B9F8
			public void Dispose()
			{
				foreach (KeyValuePair<uint, SPChunkedStream> keyValuePair in this.mCache)
				{
					try
					{
						keyValuePair.Value.Dispose();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7120221U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Error disposing stream for streamIndex={0}. Exception={1}", new object[]
						{
							keyValuePair.Key,
							ex.ToString()
						});
					}
				}
				this.mCache.Clear();
			}

			// Token: 0x0400ABF6 RID: 44022
			private SPFileAlternateStreamReader mChainedReader;

			// Token: 0x0400ABF7 RID: 44023
			private SPFileAlternateStreamWriter mChainedWriter;

			// Token: 0x0400ABF8 RID: 44024
			private Dictionary<uint, SPChunkedStream> mCache;
		}
	}
}
