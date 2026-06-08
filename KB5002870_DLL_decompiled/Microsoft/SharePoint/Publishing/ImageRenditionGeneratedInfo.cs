using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Windows.Media.Imaging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class ImageRenditionGeneratedInfo : BlobGeneratedInfo
{
	private const string JpgExtension = ".JPG";

	private const string PngExtension = ".PNG";

	private readonly BlobCache blobCache;

	private readonly ImageRendition rendition;

	private readonly string sourceExtension;

	private bool? isValid;

	private ImageRenditionGeneratedInfo(BlobCache blobCache, ImageRendition rendition, string sourceExtension)
	{
		this.blobCache = blobCache;
		this.rendition = rendition;
		this.sourceExtension = sourceExtension;
	}

	internal static ImageRenditionGeneratedInfo GetImageRenditionInfo(BlobCache cache, HttpContext context, Guid currentSiteId)
	{
		string extension = Path.GetExtension(context.Request.Path);
		if (string.IsNullOrEmpty(extension))
		{
			return null;
		}
		if (!ImageRendition.ImageExtensions.ContainsKey(extension))
		{
			return null;
		}
		ImageRendition renditionForRequest = GetRenditionForRequest(cache, context, currentSiteId);
		if (renditionForRequest == null)
		{
			return null;
		}
		return new ImageRenditionGeneratedInfo(cache, renditionForRequest, extension);
	}

	private static ImageRendition GetRenditionForRequest(BlobCache cache, HttpContext context, Guid currentSiteId)
	{
		string text = context.Request.QueryString["RenditionID"];
		if (!string.IsNullOrEmpty(text))
		{
			if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var result))
			{
				return null;
			}
			if (currentSiteId == Guid.Empty)
			{
				currentSiteId = GetRequestSiteId(SPAlternateUrl.ContextUri.ToString());
			}
			if (currentSiteId == Guid.Empty)
			{
				return null;
			}
			ImageRenditionCollection siteRenditions = GetSiteRenditions(cache, currentSiteId);
			if (siteRenditions != null)
			{
				ImageRendition renditionById = siteRenditions.GetRenditionById(result);
				if (renditionById == null)
				{
					ULS.SendTraceTag(1341135u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "An image rendition request was received for ID '{0}', but rendition was not found", text);
				}
				return renditionById;
			}
		}
		string group = context.Request.QueryString["Group"];
		string s = context.Request.QueryString["Width"];
		string s2 = context.Request.QueryString["Height"];
		int.TryParse(s, NumberStyles.Integer, CultureInfo.CurrentCulture, out var requestWidth);
		int.TryParse(s2, NumberStyles.Integer, CultureInfo.CurrentCulture, out var requestHeight);
		checked
		{
			if (requestHeight > 0 || requestWidth > 0)
			{
				if (currentSiteId == Guid.Empty)
				{
					currentSiteId = GetRequestSiteId(SPAlternateUrl.ContextUri.ToString());
				}
				if (currentSiteId == Guid.Empty)
				{
					return null;
				}
				ImageRenditionCollection siteRenditions2 = GetSiteRenditions(cache, currentSiteId);
				if (siteRenditions2 != null)
				{
					List<ImageRendition> list = siteRenditions2.ToList();
					if (group != null)
					{
						list = list.Where((ImageRendition rendition) => !string.IsNullOrEmpty(rendition.Group) && rendition.Group.Equals(group)).ToList();
					}
					if (requestWidth > 0)
					{
						list = FilterRenditions(list, requestHeight > 0, (ImageRendition r) => r.Width - requestWidth);
						if (requestHeight <= 0 || list.Count == 0)
						{
							return list.FirstOrDefault();
						}
						double num = ImageRendition.CalculateRatio(requestWidth, requestHeight);
						if (num == 0.0)
						{
							return null;
						}
						list = FilterRenditions(list, includeAllMatches: false, (ImageRendition r) => Math.Abs((double)requestWidth / r.Ratio - (double)requestHeight));
						if (list.Count > 1)
						{
							list = FilterRenditions(list, includeAllMatches: false, (ImageRendition r) => r.Width - requestWidth);
						}
						return list.FirstOrDefault();
					}
					list = FilterRenditions(list, includeAllMatches: false, (ImageRendition r) => r.Height - requestHeight);
					return list.FirstOrDefault();
				}
			}
			return null;
		}
	}

	private static List<ImageRendition> FilterRenditions(List<ImageRendition> renditions, bool includeAllMatches, Func<ImageRendition, double> filter)
	{
		List<ImageRendition> list = new List<ImageRendition>(renditions.Count);
		double num = -1.0;
		for (int i = 0; i < renditions.Count; i = checked(i + 1))
		{
			ImageRendition imageRendition = renditions[i];
			double num2 = filter(imageRendition);
			if (!(num2 >= 0.0))
			{
				continue;
			}
			if (!includeAllMatches)
			{
				if (num == -1.0 || num > num2)
				{
					list.Clear();
					num = num2;
				}
				if (num2 != num)
				{
					continue;
				}
			}
			list.Add(imageRendition);
		}
		return list;
	}

	private static ImageRenditionCollection GetSiteRenditions(BlobCache cache, Guid currentSiteId)
	{
		try
		{
			return cache.GetCachedImageRenditions(currentSiteId);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1341134u, ULSCat.msoulscat_CMS_Caching, ex, "An unexpected error occured when trying to read the image rendition information for site {0}. No renditions will be used", currentSiteId);
			return null;
		}
	}

	private static Guid GetRequestSiteId(string requestUrl)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ImageRendition.GetRequestSiteId : Get site ID for a site", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0) });
		try
		{
			SPSite val2 = new SPSite(requestUrl);
			try
			{
				return val2.ID;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal override string GenerateLocalPath(string requestLocalPath)
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}{1}_{2}", new object[3] { requestLocalPath, rendition.Id, rendition.Version });
	}

	internal override Stream GenerateFile(SPFile file)
	{
		return rendition.GenerateRendition(file, sourceExtension);
	}

	internal override bool IsValidFile(SPFile file)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		if (!isValid.HasValue)
		{
			isValid = file.Length <= blobCache.ImageRenditionMaxFileSize;
			if (isValid.Value)
			{
				try
				{
					SPMonitoredScope val = new SPMonitoredScope("Image Rendition: Calculate pixel count", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						using Stream stream = rendition.GetImageStream(file);
						if (stream.Length > blobCache.ImageRenditionMaxFileSize)
						{
							return false;
						}
						SPMonitoredScope val2 = new SPMonitoredScope("Image Rendition: Create BitmapDecoder", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						BitmapDecoder bitmapDecoder;
						try
						{
							bitmapDecoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.None);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
						SPMonitoredScope val3 = new SPMonitoredScope("Image Rendition: Calculate Source Image Frame Count", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						int count;
						try
						{
							count = bitmapDecoder.Frames.Count;
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
						if (bitmapDecoder == null || count == 0)
						{
							return false;
						}
						SPMonitoredScope val4 = new SPMonitoredScope("Image Rendition: Calculate Total Pixel Count", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						long num;
						try
						{
							num = checked(bitmapDecoder.Frames[0].PixelWidth * bitmapDecoder.Frames[0].PixelHeight);
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
						CommonUtilities.LogMemoryPressure();
						isValid = num <= blobCache.ImageRenditionMaxSourcePixels;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2404690u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Unable to open image file to validate width and height for rendition gneration: {0}", ex.ToString());
					isValid = false;
				}
			}
		}
		return isValid.Value;
	}

	internal override string GetMimeType()
	{
		ImageFormat outputFormat = ImageRendition.GetOutputFormat(sourceExtension);
		string fileName;
		if (outputFormat == ImageFormat.Png)
		{
			fileName = ".PNG";
			ULS.SendTraceTag(3539609u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "FeatureUsageEvent: Requested Creation of Png Image Rendition");
		}
		else
		{
			if (outputFormat != ImageFormat.Jpeg)
			{
				ULS.SendTraceTag(1341136u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Generated image file has unknown output format '{0}'", sourceExtension);
				return null;
			}
			fileName = ".JPG";
			ULS.SendTraceTag(3539610u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "FeatureUsageEvent: Requested Creation of Jpg Image Rendition");
		}
		return MimeMapping.GetMimeMapping(fileName);
	}

	internal override string GenerateEtag(string fileEtag)
	{
		return fileEtag.Substring(0, checked(fileEtag.Length - 1)) + "rend" + rendition.Id + "_" + rendition.Version + "\"";
	}

	internal override string GetObjectUrl(Uri requestUri)
	{
		return requestUri.LocalPath;
	}
}
