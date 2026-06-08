using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A15 RID: 6677
	internal class SitePageThumbnailAlternateStreamProvider : ImageProviderBase, ISPFileAlternateStreamProvider
	{
		// Token: 0x06010C91 RID: 68753 RVA: 0x0067EE88 File Offset: 0x0067D088
		[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
		public void GenerateStream(ISPFileAlternateStreamSource source, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter)
		{
			if (!(source is ISPFileAsDataSource))
			{
				ULS.SendTraceTag(20021975U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Cannot generate thumbnails if data source is not a SPFile");
				SitePageThumbnailAlternateStreamProvider.GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, string.Empty);
				return;
			}
			string contentTag = source.ContentTag;
			string previewSourceUrl = SitePageThumbnailAlternateStreamProvider.GetPreviewSourceUrl(source.Web, source);
			if (string.IsNullOrEmpty(previewSourceUrl))
			{
				ULS.SendTraceTag(19708128U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::No preview source url available");
				SitePageThumbnailAlternateStreamProvider.GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
				return;
			}
			string text;
			if (SitePageThumbnailAlternateStreamProvider.IsLayoutsImage(previewSourceUrl, out text))
			{
				ULS.SendTraceTag(19708129U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Generate preivew from layout image");
				this.GenerateStreamFromLayoutsImage(text, streamIndex, alternateStreamWriter, contentTag);
				return;
			}
			ULS.SendTraceTag(19708130U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Generate preivew from sharepoint file");
			SPFile spfile = null;
			try
			{
				Uri uri = new Uri(previewSourceUrl);
				Uri uri2 = new Uri(source.Web.Url);
				if (uri.AbsolutePath.EndsWith("getpreview.ashx", StringComparison.InvariantCultureIgnoreCase) && uri.Query != null)
				{
					ULS.SendTraceTag(20456602U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SitePageThumbnailProvider::Generate preview from site/web/file guids");
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
					try
					{
						Guid guid = Guid.Parse(nameValueCollection.Get("guidSite"));
						Guid guid2 = Guid.Parse(nameValueCollection.Get("guidWeb"));
						Guid guid3 = Guid.Parse(nameValueCollection.Get("guidFile"));
						if (SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.ID == guid && SPContext.Current.Web != null && SPContext.Current.Web.ID == guid2)
						{
							spfile = SPContext.Current.Web.GetFile(guid3);
						}
						else if (source.Web.ID == guid2 && source.Web.Site.ID == guid)
						{
							spfile = source.Web.GetFile(guid3);
						}
						else
						{
							using (SPSite spsite = new SPSite(guid))
							{
								using (SPWeb spweb = spsite.OpenWeb(guid2))
								{
									spfile = spweb.GetFile(guid3);
								}
							}
						}
						this.GenerateStreamFromPreviewSource(spfile, streamIndex, force, alternateStreamReader, alternateStreamWriter, contentTag);
						goto IL_03AE;
					}
					catch (ArgumentNullException ex)
					{
						SitePageThumbnailAlternateStreamProvider.GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
						ULS.SendTraceTag(20456603U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SitePageThumbnailProvider::Invalid query string format for preivew {0}. Exception is {1}", new object[] { previewSourceUrl, ex.Message });
						goto IL_03AE;
					}
					catch (FormatException ex2)
					{
						SitePageThumbnailAlternateStreamProvider.GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
						ULS.SendTraceTag(20456604U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SitePageThumbnailProvider::Invalid query string format for preivew {0}. Exception is {1}", new object[] { previewSourceUrl, ex2.Message });
						goto IL_03AE;
					}
				}
				if (uri2.IsBaseOf(uri))
				{
					ULS.SendTraceTag(19708131U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SitePageThumbnailProvider::Generate preview from item in local web");
					if (SitePageThumbnailAlternateStreamProvider.UseResourcePath())
					{
						spfile = source.Web.GetFile(SPResourcePath.FromLegacyUrl(previewSourceUrl));
					}
					else
					{
						spfile = source.Web.GetFile(previewSourceUrl);
					}
					this.GenerateStreamFromPreviewSource(spfile, streamIndex, force, alternateStreamReader, alternateStreamWriter, contentTag);
				}
				else
				{
					if (uri.Host == uri2.Host)
					{
						ULS.SendTraceTag(19709952U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SitePageThumbnailProvider::Generate preview from item in remote web");
						using (SPSite spsite2 = new SPSite(previewSourceUrl))
						{
							using (SPWeb spweb2 = spsite2.OpenWeb())
							{
								if (SitePageThumbnailAlternateStreamProvider.UseResourcePath())
								{
									spfile = spweb2.GetFile(SPResourcePath.FromLegacyUrl(previewSourceUrl));
								}
								else
								{
									spfile = spweb2.GetFile(previewSourceUrl);
								}
								this.GenerateStreamFromPreviewSource(spfile, streamIndex, force, alternateStreamReader, alternateStreamWriter, contentTag);
							}
							goto IL_03AE;
						}
					}
					this.GenerateStreamFromRemoteUrl(uri, streamIndex, alternateStreamWriter, contentTag);
				}
				IL_03AE:;
			}
			catch (UriFormatException ex3)
			{
				ULS.SendTraceTag(20456605U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SitePageThumbnailProvider::Invalid preview url format {0}. Exception is {1}", new object[] { previewSourceUrl, ex3.Message });
				SitePageThumbnailAlternateStreamProvider.GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(19709954U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SitePageThumbnailProvider::Fail to retrieve preivew from file alternate stream of {0}. Exception is {1}", new object[] { previewSourceUrl, ex4.Message });
			}
		}

		// Token: 0x06010C92 RID: 68754 RVA: 0x0067F37C File Offset: 0x0067D57C
		private void GenerateStreamFromPreviewSource(SPFile previewSourceFile, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag)
		{
			uint imageIndexFromStreamIndex = PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex);
			if (imageIndexFromStreamIndex > 0U)
			{
				throw new NotSupportedException();
			}
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			if (previewSourceFile != null)
			{
				SPFileAlternateStreamStore spfileAlternateStreamStore = SPFileAlternateStreamStore.Create(previewSourceFile);
				Stream stream = spfileAlternateStreamStore.OpenAlternateStream(PartitionDefinition.DocVizPreview.Id.ToString("D"), PreviewStreamConstants.GetPreviewStreamIndex(imageIndexFromStreamIndex, resolutionFromStreamIndex), force, false);
				if (stream != null)
				{
					using (stream)
					{
						Dictionary<object, object> previewMetadataProperties = SitePageThumbnailAlternateStreamProvider.GetPreviewMetadataProperties(previewSourceFile);
						alternateStreamWriter(streamIndex, stream, previewMetadataProperties, contentTag);
						return;
					}
				}
			}
			SitePageThumbnailAlternateStreamProvider.GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
		}

		// Token: 0x06010C93 RID: 68755 RVA: 0x0067F418 File Offset: 0x0067D618
		private static string GetPreviewSourceUrl(SPWeb web, ISPFileAlternateStreamSource source)
		{
			object obj = null;
			try
			{
				SPListItem listItemForSource = SitePageThumbnailAlternateStreamProvider.GetListItemForSource(web, source);
				obj = listItemForSource["BannerImageUrl"];
				if (!listItemForSource.ContentTypeId.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId))
				{
					ULS.SendTraceTag(20021976U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Content type isn't Site Page");
					return null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19709955U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SitePageThumbnailProvider::This should not happen: unable to retrieve file {0} with exception {1}", new object[]
				{
					source.ServerRelativePath.DecodedUrl,
					ex.Message
				});
			}
			if (obj != null)
			{
				SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(obj as string);
				return spfieldUrlValue.Url;
			}
			return null;
		}

		// Token: 0x06010C94 RID: 68756 RVA: 0x0067F4DC File Offset: 0x0067D6DC
		[SuppressPoundPercentUnsafeRef(new string[] { "A701C166-3819-46DF-9CB7-96A131ABD9E9" })]
		private static SPListItem GetListItemForSource(SPWeb web, ISPFileAlternateStreamSource source)
		{
			if (SitePageThumbnailAlternateStreamProvider.UseResourcePath())
			{
				return web.GetItem(source.ServerRelativePath, true, false, false, new string[] { "BannerImageUrl" });
			}
			return web.GetItem(source.ServerRelativeUrl, true, false, false, new string[] { "BannerImageUrl" });
		}

		// Token: 0x06010C95 RID: 68757 RVA: 0x0067F530 File Offset: 0x0067D730
		private void GenerateStreamFromLayoutsImage(string fileName, uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag)
		{
			try
			{
				string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath(Path.Combine("template\\images\\", fileName));
				SitePageThumbnailAlternateStreamProvider.GenerateStreamFromDiskOrUrl(currentGenericSetupPath, streamIndex, alternateStreamWriter, contentTag, false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19709959U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SitePageThumbnailProvider::Fail to retrieve image {0} from layouts folder. Exception is {1}", new object[] { fileName, ex.Message });
			}
		}

		// Token: 0x06010C96 RID: 68758 RVA: 0x0067F59C File Offset: 0x0067D79C
		private void GenerateStreamFromRemoteUrl(Uri uri, uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag)
		{
			try
			{
				SitePageThumbnailAlternateStreamProvider.GenerateStreamFromDiskOrUrl(uri.OriginalString, streamIndex, alternateStreamWriter, contentTag, true);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20985795U, ULSCat.msoulscat_WSS_Files, ex);
			}
		}

		// Token: 0x06010C97 RID: 68759 RVA: 0x0067F81C File Offset: 0x0067DA1C
		private static void GenerateStreamFromDiskOrUrl(string path, uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag, bool isUri)
		{
			if (!string.IsNullOrEmpty(path))
			{
				SecurityContext.RunAsProcess(delegate
				{
					if (!isUri && !File.Exists(path))
					{
						ULS.SendTraceTag(19709956U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SitePageThumbnailProvider::File {0} not found in layouts folder", new object[] { path });
						SitePageThumbnailAlternateStreamProvider.GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
						return;
					}
					using (Stream stream = (isUri ? SitePageThumbnailAlternateStreamProvider.DownloadRemoteImageFile(path) : File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read)))
					{
						if (stream != null)
						{
							PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
							ULS.SendTraceTag(19709957U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::Retrieved image from {0}", new object[] { path });
							PreviewImage previewImage = ImageExtractionUtil.GetPreviewImage(stream, PreviewImageConstraint.None, resolutionFromStreamIndex, false, false);
							using (previewImage.PreviewImageStream)
							{
								string mimeType = PreviewGenerationUtils.GetMimeType(previewImage.PreviewImageFormat);
								string text;
								using (Stream stream2 = SPDocumentPreviewData.CreateDocumentPreviewStream(previewImage.PreviewImageStream, mimeType, previewImage.PreviewImageSize.Height, previewImage.PreviewImageSize.Width, PreviewImageSource.ImageSourceExtraction, out text))
								{
									Dictionary<object, object> dictionary = null;
									if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
									{
										dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(1), new KeyValuePair<int, string>[]
										{
											new KeyValuePair<int, string>((int)PreviewStreamConstants.GetImageIndexFromStreamIndex(streamIndex), text)
										});
									}
									alternateStreamWriter(streamIndex, stream2, dictionary, contentTag);
								}
								goto IL_01CE;
							}
						}
						ULS.SendTraceTag(19709958U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SitePageThumbnailProvider::Unable to retrieve image {0}{1}", new object[]
						{
							path,
							isUri ? string.Empty : " from layouts folder"
						});
						SitePageThumbnailAlternateStreamProvider.GenerateEmptyAlternateStream(streamIndex, alternateStreamWriter, contentTag);
						IL_01CE:;
					}
				});
			}
		}

		// Token: 0x06010C98 RID: 68760 RVA: 0x0067F878 File Offset: 0x0067DA78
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
				return SitePageThumbnailAlternateStreamProvider.GetRemoteImageFetchResponse(text, ++moveCount);
			}
			return httpWebResponse;
		}

		// Token: 0x06010C99 RID: 68761 RVA: 0x0067F910 File Offset: 0x0067DB10
		private static Stream DownloadRemoteImageFile(string externalUrl)
		{
			Stream stream;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitePageThumbnailProvider.DownloadRemoteImageFile", TaggingUtilities.ReserveTag(20985796U), TaggingUtilities.ReserveTag(20985797U), TaggingUtilities.ReserveTag(20985798U), SPLogType.Engagement, null))
			{
				string text = null;
				try
				{
					text = string.Format(CultureInfo.InvariantCulture, "<name>{0}</name>", new object[] { externalUrl });
					HttpWebResponse remoteImageFetchResponse = SitePageThumbnailAlternateStreamProvider.GetRemoteImageFetchResponse(externalUrl, 0);
					if (remoteImageFetchResponse.StatusCode == HttpStatusCode.OK && remoteImageFetchResponse.ContentType.StartsWith("image", StringComparison.OrdinalIgnoreCase))
					{
						using (Stream responseStream = remoteImageFetchResponse.GetResponseStream())
						{
							int num = (int)remoteImageFetchResponse.ContentLength;
							if (num > 5242880)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24479262U), "External image is above 5MB for pages thumbnail provider", new Dictionary<string, object>
								{
									{ "ExternalUrl", text },
									{
										"Size",
										num.ToString()
									}
								});
								return null;
							}
							MemoryStream memoryStream = new MemoryStream(new byte[num]);
							responseStream.CopyTo(memoryStream);
							memoryStream.Seek(0L, SeekOrigin.Begin);
							spreliabilityMonitor.Success(null);
							return memoryStream;
						}
					}
				}
				catch (Exception ex)
				{
					WebException ex2 = ex as WebException;
					if (ex2 != null && ex2.Status == WebExceptionStatus.Timeout)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20985799U), "Timed out downloading image for pages thumbnail provider", new Dictionary<string, object> { { "ExternalUrl", text } });
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20985800U), ex, null);
					}
					return null;
				}
				stream = null;
			}
			return stream;
		}

		// Token: 0x06010C9A RID: 68762 RVA: 0x0067FAF0 File Offset: 0x0067DCF0
		private static bool IsLayoutsImage(string sourceUrl, out string imageFileName)
		{
			imageFileName = null;
			if (sourceUrl != null)
			{
				int num = sourceUrl.IndexOf(SitePageThumbnailAlternateStreamProvider.LayoutImageFolder, StringComparison.InvariantCultureIgnoreCase);
				if (num > 0)
				{
					imageFileName = sourceUrl.Substring(num + SitePageThumbnailAlternateStreamProvider.LayoutImageFolder.Length);
				}
			}
			return imageFileName != null;
		}

		// Token: 0x06010C9B RID: 68763 RVA: 0x0067FB30 File Offset: 0x0067DD30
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
						dictionary[SPDocumentPreviewData.GetFilePropertyNamePreviewMetadata(i, false)] = properties[SPDocumentPreviewData.GetFilePropertyNamePreviewMetadata(i, noSystemPrefix)];
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06010C9C RID: 68764 RVA: 0x0067FBA4 File Offset: 0x0067DDA4
		private static Dictionary<object, object> GetPreviewMetadataProperties(SPFile source)
		{
			return SitePageThumbnailAlternateStreamProvider.GetPreviewMetadataProperties(source, false) ?? SitePageThumbnailAlternateStreamProvider.GetPreviewMetadataProperties(source, true);
		}

		// Token: 0x06010C9D RID: 68765 RVA: 0x0067FBB8 File Offset: 0x0067DDB8
		private static void GenerateEmptyAlternateStream(uint streamIndex, SPFileAlternateStreamWriter alternateStreamWriter, string contentTag)
		{
			ULS.SendTraceTag(19709960U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SitePageThumbnailProvider::No preview available for this site page.");
			PreviewImageResolution resolutionFromStreamIndex = PreviewStreamConstants.GetResolutionFromStreamIndex(streamIndex);
			Dictionary<object, object> dictionary = null;
			if (resolutionFromStreamIndex == PreviewImageResolution.Width300)
			{
				dictionary = SPDocumentPreviewData.CreatePreviewMetadataProperties(new int?(0), new KeyValuePair<int, string>[]
				{
					new KeyValuePair<int, string>(0, null)
				});
			}
			using (Stream stream = new SPChunkedStream())
			{
				alternateStreamWriter(streamIndex, stream, dictionary, contentTag);
			}
		}

		// Token: 0x06010C9E RID: 68766 RVA: 0x0067FC3C File Offset: 0x0067DE3C
		private static bool UseResourcePath()
		{
			return !SPKillSwitch.IsActivated(SitePageThumbnailAlternateStreamProvider.ResourcePathKillSwitch, "10/18/2016", "SitePageThumbnailAlternateStreamProviderResourcePath");
		}

		// Token: 0x0400AC2D RID: 44077
		private const string ULSPrefix = "SitePageThumbnailProvider::";

		// Token: 0x0400AC2E RID: 44078
		private const string PreviewSourceFieldName = "BannerImageUrl";

		// Token: 0x0400AC2F RID: 44079
		private const string VideoPreviewMarkup = ".png?VideoPreview=1";

		// Token: 0x0400AC30 RID: 44080
		private const int MaxThumbnailDownloadSizeInBytes = 5242880;

		// Token: 0x0400AC31 RID: 44081
		public static readonly byte Version = 1;

		// Token: 0x0400AC32 RID: 44082
		private static string LayoutImageFolder = SPUtility.ContextLayoutsFolder + "/IMAGES/";

		// Token: 0x0400AC33 RID: 44083
		private static readonly Guid ResourcePathKillSwitch = new Guid("AA575E5B-569F-4043-8AC4-0BF0127F1B5D");
	}
}
