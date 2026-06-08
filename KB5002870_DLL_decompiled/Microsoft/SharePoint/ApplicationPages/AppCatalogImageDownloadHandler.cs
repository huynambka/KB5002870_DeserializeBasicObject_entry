using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppCatalogImageDownloadHandler : IHttpHandler
{
	private const string ImageUrlKeyName = "ImageUrl";

	private const int FileNotChanged = -2147024878;

	private static readonly Dictionary<string, string> ImageExtensionMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ ".bmp", "image/bmp" },
		{ ".dib", "image/bmp" },
		{ ".gif", "image/gif" },
		{ ".jpe", "image/jpeg" },
		{ ".jpeg", "image/jpeg" },
		{ ".jpg", "image/jpeg" },
		{ ".png", "image/png" }
	};

	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_018e: Expected O, but got Unknown
		//IL_0218: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("AppCatalogImageDownloadHandler: ProcessRequest");
		try
		{
			string text = SPHttpUtility.UrlKeyValueDecode(SPRequestParameterUtility.GetValue<string>(context.Request, "ImageUrl"));
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(2483787u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Image URL is not specified.");
				SPUtilityInternal.SendResponse(context, 400, (string)null, (string)null, (Dictionary<string, string>)null, false);
				return;
			}
			string contentType = GetContentType(text);
			if (contentType == null)
			{
				SPUtilityInternal.Send403(context, false);
				return;
			}
			try
			{
				SPSite val2 = new SPSite(text);
				try
				{
					SPWeb val3 = val2.OpenWeb();
					try
					{
						context.Response.Cache.SetMaxAge(TimeSpan.FromDays(1.0));
						context.Response.Cache.SetCacheability(HttpCacheability.Public);
						string text2 = context.Request.Headers["If-None-Match"];
						string empty = string.Empty;
						try
						{
							SPFile val4 = (SPKillSwitch.IsActivated(new Guid("D76440D1-4B18-4891-BA75-7F044B20CAFE"), "09/05/2016", "Use SPResourcePath KillSwitch") ? val3.GetFile(text) : val3.GetFile(SPResourcePath.FromDecodedUrl(text)));
							using Stream stream = val4.OpenBinaryStream((SPOpenBinaryOptions)0, text2, ref empty);
							if (DoSitesBelongToTheSameTenant(val2, SPContext.Current.Site))
							{
								context.Response.ContentType = contentType;
								context.Response.Headers["ETag"] = empty;
								stream.CopyTo(context.Response.OutputStream);
							}
							else
							{
								ULS.SendTraceTag(2483788u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Image {0} belongs to another tenant.", new object[1] { text });
								SPUtilityInternal.Send403(context, false);
							}
						}
						catch (SPException ex)
						{
							SPException ex2 = ex;
							if (ex2.ErrorCode == -2147024878)
							{
								context.Response.Headers["ETag"] = text2;
								SPUtilityInternal.SendResponse(context, 304, (string)null, (string)null, (Dictionary<string, string>)null, false);
								return;
							}
							throw;
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(2483789u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Cannot open site from url {0}", new object[1] { text });
				SPUtilityInternal.Send404(context);
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				if (ex5.ErrorCode == -2130247151)
				{
					ULS.SendTraceTag(2483790u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Cannot open file {0}. Error: {1}", new object[2] { text, ex5 });
					SPUtilityInternal.Send404(context);
					return;
				}
				ULS.SendTraceTag(2483791u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Caught an exception while downloading image from url {0}: {1} ", new object[2] { text, ex5 });
				throw;
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(2483792u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Caught an exception while downloading image from url {0}: {1} ", new object[2] { text, ex6 });
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool DoSitesBelongToTheSameTenant(SPSite site1, SPSite site2)
	{
		if (site1 != null && site2 != null)
		{
			if ((site1.SiteSubscription == null && site2.SiteSubscription == null) || (site1.SiteSubscription != null && site2.SiteSubscription != null && site1.SiteSubscription.Id == site2.SiteSubscription.Id))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private static string GetContentType(string imageUrl)
	{
		string value = null;
		Uri uri = new Uri(imageUrl, UriKind.RelativeOrAbsolute);
		string extension = Path.GetExtension(uri.LocalPath);
		if (string.IsNullOrWhiteSpace(extension) || !ImageExtensionMap.TryGetValue(extension, out value))
		{
			value = null;
			ULS.SendTraceTag(2483793u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Unsupported file extension '{0}'", new object[1] { extension });
		}
		return value;
	}
}
