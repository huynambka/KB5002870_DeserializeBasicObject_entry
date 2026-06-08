using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.Indicators;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.Store;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class IndicatorImgPage : LayoutsPageBase
{
	private TimeSpan imageCacheDuration = InitImageCacheDuration();

	private static TimeSpan InitImageCacheDuration()
	{
		int valueAsInt = AppSettings.GetValueAsInt("IndicatorImageCacheTime");
		return TimeSpan.FromSeconds(valueAsInt);
	}

	private void Page_Load(object sender, EventArgs e)
	{
		ServerUtils.SetThreadCultures();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		ServerUtils.SetThreadCultures();
		((UnsecuredLayoutsPageBase)this).Render(writer);
		((Page)this).Response.Buffer = true;
		try
		{
			ImageDataCacheItem imageData = GetImageData();
			try
			{
				string text = ((Page)this).Request.Headers["If-Modified-Since"];
				if (!string.IsNullOrEmpty(text) && DateTime.TryParse(text, out var result) && result - imageData.LastModified > TimeSpan.FromSeconds(-1.0))
				{
					((Page)this).Response.StatusCode = 304;
					((Page)this).Response.StatusDescription = "Not Modified";
					((Page)this).Response.AddHeader("Content-Length", "0");
				}
			}
			catch
			{
			}
			if (((Page)this).Response.StatusCode != 304)
			{
				((Page)this).Response.ContentType = imageData.ContentType;
				((Page)this).Response.OutputStream.Write(imageData.ImageData, 0, imageData.ImageData.Length);
			}
			if (imageData.IsBuiltIn)
			{
				((Page)this).Response.Cache.SetExpires(DateTime.UtcNow.AddYears(1));
			}
			else
			{
				((Page)this).Response.Cache.SetCacheability(HttpCacheability.Private);
				((Page)this).Response.Cache.SetMaxAge(imageCacheDuration);
				((Page)this).Response.Cache.SetLastModified(imageData.LastModified);
			}
			((Page)this).Response.Flush();
		}
		catch (Exception ex)
		{
			_ = "IndicatorImgPage unable to render data.\r\nQueryString: " + ((Page)this).Request.QueryString.ToString() + "\r\nException: " + ex.ToString();
			((Page)this).Response.ContentType = "image/gif";
		}
		((Page)this).Response.Flush();
		if (HttpContext.Current != null && HttpContext.Current.ApplicationInstance != null)
		{
			HttpContext.Current.ApplicationInstance.CompleteRequest();
		}
	}

	private ImageDataCacheItem GetImageData()
	{
		string text = ((Page)this).Request.QueryString["band"];
		string text2 = ((Page)this).Request.QueryString["itemUrl"];
		RepositoryLocation val = RepositoryLocation.CreateFromUriString(text2);
		int num = ((text == null) ? (-1) : (int.Parse(text, CultureInfo.InvariantCulture) - 1));
		string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { val, num });
		ImageDataCacheItem imageDataCacheItem = (ImageDataCacheItem)((Page)this).Cache[key];
		if (imageDataCacheItem == null)
		{
			Image image = null;
			Indicator indicator = SPDataStore.GlobalDataStore.GetIndicator(val);
			if (indicator != null)
			{
				IndicatorBand val2 = null;
				val2 = ((num < 0 || num >= ((CollectionBase)(object)indicator.IndicatorBands).Count) ? indicator.NoDataIndicatorBand : indicator.IndicatorBands[num]);
				if (val2 != null)
				{
					image = val2.Image;
				}
			}
			if (image == null)
			{
				image = ServerCommonResources.GetImage("Image.Blank");
			}
			MemoryStream memoryStream = new MemoryStream();
			ImageFormat format;
			string contentType;
			if (image.RawFormat.Guid == ImageFormat.Png.Guid)
			{
				format = ImageFormat.Png;
				contentType = "image/png";
			}
			else if (image.RawFormat.Guid == ImageFormat.Gif.Guid)
			{
				format = ImageFormat.Gif;
				contentType = "image/gif";
			}
			else
			{
				format = ImageFormat.Jpeg;
				contentType = "image/jpeg";
			}
			image.Save(memoryStream, format);
			memoryStream.Close();
			imageDataCacheItem = new ImageDataCacheItem();
			imageDataCacheItem.ImageData = memoryStream.GetBuffer();
			imageDataCacheItem.ContentType = contentType;
			imageDataCacheItem.LastModified = ((FirstClassElement)indicator).LastModified;
			imageDataCacheItem.IsBuiltIn = indicator.IsBuiltIn;
			((Page)this).Cache.Add(key, imageDataCacheItem, null, DateTime.UtcNow + imageCacheDuration, Cache.NoSlidingExpiration, CacheItemPriority.Normal, null);
		}
		return imageDataCacheItem;
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private void InitializeComponent()
	{
		((Control)this).Load += Page_Load;
	}
}
