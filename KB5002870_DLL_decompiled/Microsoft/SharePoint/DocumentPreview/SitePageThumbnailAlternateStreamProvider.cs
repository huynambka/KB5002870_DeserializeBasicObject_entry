using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class SitePageThumbnailAlternateStreamProvider : ImageProviderBase, ISPFileAlternateStreamProvider
{
	private const string ULSPrefix = "SitePageThumbnailProvider::";

	private const string PreviewSourceFieldName = "BannerImageUrl";

	private const string VideoPreviewMarkup = ".png?VideoPreview=1";

	private const int MaxThumbnailDownloadSizeInBytes = 5242880;

	public static readonly byte Version = 1;

	private static string LayoutImageFolder = SPUtility.ContextLayoutsFolder + "/IMAGES/";

	private static readonly Guid ResourcePathKillSwitch = new Guid("AA575E5B-569F-4043-8AC4-0BF0127F1B5D");

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
	{
		if (!(source is ISPFileAsDataSource))
		{
			ULS.SendTraceTag(20021975u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Cannot generate thumbnails if data source is not a SPFile");
			GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, string.Empty);
			return;
		}
		string contentTag = source.ContentTag;
		string previewSourceUrl = GetPreviewSourceUrl(source.Web, source);
		if (string.IsNullOrEmpty(previewSourceUrl))
		{
			ULS.SendTraceTag(19708128u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::No preview source url available");
			GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
			return;
		}
		if (IsLayoutsImage(previewSourceUrl, out var imageFileName))
		{
			ULS.SendTraceTag(19708129u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Generate preivew from layout image");
			GenerateStreamFromLayoutsImage(imageFileName, streamIndex, alternateStreamWriter, contentTag);
			return;
		}
		ULS.SendTraceTag(19708130u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Generate preivew from sharepoint file");
		SPFile previewSourceFile = null;
		try
		{
			Uri uri = new Uri(previewSourceUrl);
			Uri uri2 = new Uri(source.Web.Url);
			if (uri.AbsolutePath.EndsWith("getpreview.ashx", StringComparison.InvariantCultureIgnoreCase) && uri.Query != null)
			{
				ULS.SendTraceTag(20456602u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SitePageThumbnailProvider::Generate preview from site/web/file guids");
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
				try
				{
					Guid guid = Guid.Parse(nameValueCollection.Get("guidSite"));
					Guid guid2 = Guid.Parse(nameValueCollection.Get("guidWeb"));
					Guid uniqueId = Guid.Parse(nameValueCollection.Get("guidFile"));
					if (SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.ID == guid && SPContext.Current.Web != null && SPContext.Current.Web.ID == guid2)
					{
						previewSourceFile = SPContext.Current.Web.GetFile(uniqueId);
					}
					else if (source.Web.ID == guid2 && source.Web.Site.ID == guid)
					{
						previewSourceFile = source.Web.GetFile(uniqueId);
					}
					else
					{
						using SPSite sPSite = new SPSite(guid);
						using SPWeb sPWeb = sPSite.OpenWeb(guid2);
						previewSourceFile = sPWeb.GetFile(uniqueId);
					}
					GenerateStreamFromPreviewSource(previewSourceFile, streamIndex, force, alternateStreamReader, alternateStreamWriter, contentTag);
					return;
				}
				catch (ArgumentNullException ex)
				{
					GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
					ULS.SendTraceTag(20456603u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SitePageThumbnailProvider::Invalid query string format for preivew {0}. Exception is {1}", previewSourceUrl, ex.Message);
					return;
				}
				catch (FormatException ex2)
				{
					GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
					ULS.SendTraceTag(20456604u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SitePageThumbnailProvider::Invalid query string format for preivew {0}. Exception is {1}", previewSourceUrl, ex2.Message);
					return;
				}
			}
			if (uri2.IsBaseOf(uri))
			{
				ULS.SendTraceTag(19708131u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SitePageThumbnailProvider::Generate preview from item in local web");
				previewSourceFile = ((!UseResourcePath()) ? source.Web.GetFile(previewSourceUrl) : source.Web.GetFile(SPResourcePath.FromLegacyUrl(previewSourceUrl)));
				GenerateStreamFromPreviewSource(previewSourceFile, streamIndex, force, alternateStreamReader, alternateStreamWriter, contentTag);
				return;
			}
			if (uri.Host == uri2.Host)
			{
				ULS.SendTraceTag(19709952u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SitePageThumbnailProvider::Generate preview from item in remote web");
				using SPSite sPSite2 = new SPSite(previewSourceUrl);
				using SPWeb sPWeb2 = sPSite2.OpenWeb();
				previewSourceFile = ((!UseResourcePath()) ? sPWeb2.GetFile(previewSourceUrl) : sPWeb2.GetFile(SPResourcePath.FromLegacyUrl(previewSourceUrl)));
				GenerateStreamFromPreviewSource(previewSourceFile, streamIndex, force, alternateStreamReader, alternateStreamWriter, contentTag);
				return;
			}
			GenerateStreamFromRemoteUrl(uri, streamIndex, alternateStreamWriter, contentTag);
		}
		catch (UriFormatException ex3)
		{
			ULS.SendTraceTag(20456605u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SitePageThumbnailProvider::Invalid preview url format {0}. Exception is {1}", previewSourceUrl, ex3.Message);
			GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(19709954u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SitePageThumbnailProvider::Fail to retrieve preivew from file alternate stream of {0}. Exception is {1}", previewSourceUrl, ex4.Message);
		}
	}

	private void GenerateStreamFromPreviewSource(SPFile previewSourceFile, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag)
	{
		uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
		if (imageIndexFromStreamIndex != 0)
		{
			throw new NotSupportedException();
		}
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		if (previewSourceFile != null)
		{
			SPFileAlternateStreamStore sPFileAlternateStreamStore = SPFileAlternateStreamStore.Create(previewSourceFile);
			Stream stream = sPFileAlternateStreamStore.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D"), PreviewStreamConstants.GetPreviewStreamIndex(imageIndexFromStreamIndex, resolutionFromStreamIndex), force, throwOnWriteStreamFails: false);
			if (stream != null)
			{
				using (stream)
				{
					Dictionary<object, object> previewMetadataProperties = GetPreviewMetadataProperties(previewSourceFile);
					alternateStreamWriter(streamIndex, stream, previewMetadataProperties, contentTag);
					return;
				}
			}
		}
		GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
	}

	private static string GetPreviewSourceUrl(SPWeb web, ISPFileAlternateStreamSource source)
	{
		object obj = null;
		try
		{
			SPListItem listItemForSource = GetListItemForSource(web, source);
			obj = listItemForSource["BannerImageUrl"];
			if (!listItemForSource.ContentTypeId.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId))
			{
				ULS.SendTraceTag(20021976u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Content type isn't Site Page");
				return null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19709955u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SitePageThumbnailProvider::This should not happen: unable to retrieve file {0} with exception {1}", source.ServerRelativePath.DecodedUrl, ex.Message);
		}
		if (obj != null)
		{
			SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(obj as string);
			return sPFieldUrlValue.Url;
		}
		return null;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "A701C166-3819-46DF-9CB7-96A131ABD9E9" })]
	private static SPListItem GetListItemForSource(SPWeb web, ISPFileAlternateStreamSource source)
	{
		if (UseResourcePath())
		{
			return web.GetItem(source.ServerRelativePath, true, false, false, "BannerImageUrl");
		}
		return web.GetItem(source.ServerRelativeUrl, true, false, false, "BannerImageUrl");
	}

	private void GenerateStreamFromLayoutsImage(string fileName, uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag)
	{
		try
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath(Path.Combine("template\\images\\", fileName));
			GenerateStreamFromDiskOrUrl(currentGenericSetupPath, streamIndex, alternateStreamWriter, contentTag, isUri: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19709959u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SitePageThumbnailProvider::Fail to retrieve image {0} from layouts folder. Exception is {1}", fileName, ex.Message);
		}
	}

	private void GenerateStreamFromRemoteUrl(Uri uri, uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag)
	{
		try
		{
			GenerateStreamFromDiskOrUrl(uri.OriginalString, streamIndex, alternateStreamWriter, contentTag, isUri: true);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20985795u, ULSCat.msoulscat_WSS_Files, ex);
		}
	}

	private static void GenerateStreamFromDiskOrUrl(string path, uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag, bool isUri)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		SecurityContext.RunAsProcess(delegate
		{
			if (!isUri && !File.Exists(path))
			{
				ULS.SendTraceTag(19709956u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SitePageThumbnailProvider::File {0} not found in layouts folder", path);
				GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
				return;
			}
			using Stream stream = (isUri ? DownloadRemoteImageFile(path) : File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read));
			if (stream != null)
			{
				PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
				ULS.SendTraceTag(19709957u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Retrieved image from {0}", path);
				PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(stream, PreviewImageConstraint.None, resolutionFromStreamIndex, shouldExtractImageMetadata: false, cropImage: false);
				using (previewImage.PreviewImageStream)
				{
					string mimeType = PreviewGenerationUtils.GetMimeType(previewImage.PreviewImageFormat);
					string previewMetadataPropertyValue;
					using Stream data = SPDocumentPreviewData.CreateDocumentPreviewStream(previewImage.PreviewImageStream, mimeType, previewImage.PreviewImageSize.Height, previewImage.PreviewImageSize.Width, PreviewImageSource.ImageSourceExtraction, out previewMetadataPropertyValue);
					Dictionary<object, object> propChanges = null;
					if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
					{
						propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(1, new KeyValuePair<int, string>((int)PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex), previewMetadataPropertyValue));
					}
					alternateStreamWriter(streamIndex, data, propChanges, contentTag);
					return;
				}
			}
			ULS.SendTraceTag(19709958u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SitePageThumbnailProvider::Unable to retrieve image {0}{1}", path, isUri ? string.Empty : " from layouts folder");
			GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
		});
	}

	private static HttpWebResponse GetRemoteImageFetchResponse(string externalUrl, int moveCount = 0)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(externalUrl), SPContext.Current);
		httpWebRequest.ReadWriteTimeout = 5000;
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		bool flag = httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.Found;
		string text = null;
		if (flag && moveCount < 3)
		{
			text = httpWebResponse.Headers["Location"];
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return GetRemoteImageFetchResponse(text, ++moveCount);
		}
		return httpWebResponse;
	}

	private static Stream DownloadRemoteImageFile(string externalUrl)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageThumbnailProvider.DownloadRemoteImageFile", TaggingUtilities.ReserveTag(20985796u), TaggingUtilities.ReserveTag(20985797u), TaggingUtilities.ReserveTag(20985798u));
		string value = null;
		try
		{
			value = string.Format(CultureInfo.InvariantCulture, "<name>{0}</name>", new object[1] { externalUrl });
			HttpWebResponse remoteImageFetchResponse = GetRemoteImageFetchResponse(externalUrl);
			if (remoteImageFetchResponse.StatusCode == HttpStatusCode.OK && remoteImageFetchResponse.ContentType.StartsWith("image", StringComparison.OrdinalIgnoreCase))
			{
				using (Stream stream = remoteImageFetchResponse.GetResponseStream())
				{
					MemoryStream memoryStream = null;
					int num = (int)remoteImageFetchResponse.ContentLength;
					if (num > 5242880)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24479262u), "External image is above 5MB for pages thumbnail provider", new Dictionary<string, object>
						{
							{ "ExternalUrl", value },
							{
								"Size",
								num.ToString()
							}
						});
						return null;
					}
					memoryStream = new MemoryStream(new byte[num]);
					stream.CopyTo(memoryStream);
					memoryStream.Seek(0L, SeekOrigin.Begin);
					sPReliabilityMonitor.Success();
					return memoryStream;
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is WebException { Status: WebExceptionStatus.Timeout })
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20985799u), "Timed out downloading image for pages thumbnail provider", new Dictionary<string, object> { { "ExternalUrl", value } });
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20985800u), ex);
			}
			return null;
		}
		return null;
	}

	private static bool IsLayoutsImage(string sourceUrl, out string imageFileName)
	{
		imageFileName = null;
		if (sourceUrl != null)
		{
			int num = sourceUrl.IndexOf(LayoutImageFolder, StringComparison.InvariantCultureIgnoreCase);
			if (num > 0)
			{
				imageFileName = sourceUrl.Substring(num + LayoutImageFolder.Length);
			}
		}
		return imageFileName != null;
	}

	private static Dictionary<object, object> GetPreviewMetadataProperties(SPFile source, bool noSystemPrefix)
	{
		Dictionary<object, object> dictionary = null;
		if (source != null)
		{
			Hashtable properties = source.Properties;
			object obj = properties[SPDocumentPreviewData.GetFilePropertyNamePreviewMetadataCount(noSystemPrefix)];
			if (obj != null)
			{
				int num = Convert.ToInt32(obj);
				dictionary = new Dictionary<object, object>();
				dictionary[SPDocumentPreviewData.SPFilePropertyPreviewMetadataCount] = num;
				for (int i = 0; i < num; i++)
				{
					dictionary[SPDocumentPreviewData.GetFilePropertyNamePreviewMetadata(i, noSystemPrefix: false)] = properties[SPDocumentPreviewData.GetFilePropertyNamePreviewMetadata(i, noSystemPrefix)];
				}
			}
		}
		return dictionary;
	}

	private static Dictionary<object, object> GetPreviewMetadataProperties(SPFile source)
	{
		return GetPreviewMetadataProperties(source, noSystemPrefix: false) ?? GetPreviewMetadataProperties(source, noSystemPrefix: true);
	}

	private static void GenerateEmptyAlternateStream(uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag)
	{
		ULS.SendTraceTag(19709960u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::No preview available for this site page.");
		PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
		Dictionary<object, object> propChanges = null;
		if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
		{
			propChanges = SPDocumentPreviewData.CreatePreviewMetadataProperties(0, new KeyValuePair<int, string>(0, null));
		}
		using Stream data = new SPChunkedStream();
		alternateStreamWriter(streamIndex, data, propChanges, contentTag);
	}

	private static bool UseResourcePath()
	{
		return !SPKillSwitch.IsActivated(ResourcePathKillSwitch, "10/18/2016", "SitePageThumbnailAlternateStreamProviderResourcePath");
	}
}
