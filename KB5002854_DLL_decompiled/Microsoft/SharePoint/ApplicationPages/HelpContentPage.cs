using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class HelpContentPage : Page
{
	private static Hashtable mimeTypesIndex;

	private uint m_lcid;

	protected override void OnLoad(EventArgs e)
	{
		//IL_02e7: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		base.OnLoad(e);
		LoadMimeTypes();
		string helpItemID = SPRequestParameterUtility.GetValue<string>(base.Request, "id");
		string fileExtension = SPRequestParameterUtility.GetValue<string>(base.Request, "ext");
		HelpContextManager.SetHelpSessionWeb();
		string assetKey = SPRequestParameterUtility.GetValue<string>(base.Request, "AssetKey");
		EnsureLocaleIdInitialized();
		try
		{
			CodeToRunElevated val = null;
			byte[] content = null;
			if (!string.IsNullOrEmpty(assetKey))
			{
				SPAssetKey key = new SPAssetKey(assetKey);
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					if (HelpContextManager.IsProductHelpAsset(key) || HelpContextManager.IsCurrentSiteCatalogAsset(key))
					{
						content = GetFileContentsAndExtension(m_lcid, assetKey, out fileExtension);
					}
				});
			}
			else
			{
				if (string.IsNullOrEmpty(helpItemID))
				{
					return;
				}
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						Uri hcLibraryUri = new Uri(HelpContextManager.ContextWebHelpUrl, UriKind.RelativeOrAbsolute);
						content = GetFileContentsAndExtension(hcLibraryUri, m_lcid, helpItemID, out fileExtension);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			string[] values = base.Request.Headers.GetValues("If-Modified-Since");
			string text = ((values != null) ? values[0] : null);
			int num = text?.IndexOf(";", StringComparison.OrdinalIgnoreCase) ?? (-1);
			if (num != -1)
			{
				text = text.Substring(0, num);
			}
			DateTime dateTime = DateTime.MinValue;
			try
			{
				dateTime = ((text == null) ? DateTime.Now : DateTime.Parse(text, CultureInfo.InvariantCulture));
			}
			catch (FormatException)
			{
			}
			DateTime dateTime2 = dateTime;
			if (dateTime2 > DateTime.Now)
			{
				dateTime2 = DateTime.Now;
			}
			DateTime now = DateTime.Now;
			DateTime dateTime3 = now.AddMonths(1);
			base.Response.Cache.VaryByParams["id ; lcid"] = true;
			base.Response.Cache.SetExpires(dateTime3);
			base.Response.Cache.SetMaxAge(dateTime3 - now);
			base.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
			if (content == null && dateTime2 < dateTime)
			{
				base.Response.StatusCode = 304;
			}
			else if (content != null && !string.IsNullOrEmpty(fileExtension))
			{
				string mimeType = GetMimeType(fileExtension);
				if (!string.IsNullOrEmpty(mimeType))
				{
					base.Response.ContentType = mimeType;
				}
				base.Response.Cache.SetLastModified(dateTime2.AddSeconds(-1.0));
				base.Response.ClearContent();
				base.Response.BinaryWrite(content);
			}
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(2623263u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ServerHelp, (ULSTraceLevel)20, "{0}", new object[1] { ex2.ToString() });
		}
		catch (IOException ex3)
		{
			ULS.SendTraceTag(913782066u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ServerHelp, (ULSTraceLevel)20, "{0}", new object[1] { ex3.ToString() });
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			ULS.SendTraceTag(913782067u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ServerHelp, (ULSTraceLevel)20, "{0}", new object[1] { "Will re-throw: " + ((object)ex5).ToString() });
		}
		finally
		{
			base.Response.Flush();
		}
	}

	private static byte[] GetFileContentsAndExtension(Uri hcLibraryUri, uint lcid, string helpItemID, out string fileExtension)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (hcLibraryUri == null)
		{
			throw new ArgumentNullException("hcLibraryUri");
		}
		byte[] result = null;
		fileExtension = null;
		try
		{
			SPQueryProvider val = new SPQueryProvider(hcLibraryUri, lcid);
			try
			{
				SPAssetKey asset = val.GetAsset(helpItemID);
				string helpAssetUrl = asset.HelpAssetUrl;
				fileExtension = Path.GetExtension(helpAssetUrl);
				result = val.GetAssetFileBytes(asset);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (ArgumentException)
		{
			if (string.Compare(hcLibraryUri.AbsoluteUri, HelpContextManager.ProductHelpLibraryUrl, StringComparison.OrdinalIgnoreCase) != 0)
			{
				SPQueryProvider val2 = new SPQueryProvider(new Uri(HelpContextManager.ProductHelpLibraryUrl), lcid);
				try
				{
					SPAssetKey asset2 = val2.GetAsset(helpItemID);
					string helpAssetUrl2 = asset2.HelpAssetUrl;
					fileExtension = Path.GetExtension(helpAssetUrl2);
					result = val2.GetAssetFileBytes(asset2);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		return result;
	}

	private static byte[] GetFileContentsAndExtension(uint lcid, string helpItemKey, out string fileExtension)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (helpItemKey == null)
		{
			throw new ArgumentNullException("helpItemKey");
		}
		byte[] array = null;
		fileExtension = null;
		SPAssetKey val = new SPAssetKey(helpItemKey);
		string helpAssetUrl = val.HelpAssetUrl;
		SPQueryProvider val2 = new SPQueryProvider(val, lcid);
		try
		{
			fileExtension = Path.GetExtension(helpAssetUrl);
			return val2.GetAssetFileBytes(val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	protected static string GetMimeType(string fileExtension)
	{
		string result = null;
		if (!string.IsNullOrEmpty(fileExtension))
		{
			fileExtension = fileExtension.TrimStart('.');
		}
		if (mimeTypesIndex.Contains(fileExtension))
		{
			result = mimeTypesIndex[fileExtension].ToString();
		}
		return result;
	}

	protected static void LoadMimeTypes()
	{
		mimeTypesIndex = new Hashtable();
		mimeTypesIndex.Add("css", "text/css");
		mimeTypesIndex.Add("gif", "image/gif");
		mimeTypesIndex.Add("js", "application/x-javascript");
		mimeTypesIndex.Add("avi", "video/x-msvideo");
		mimeTypesIndex.Add("bmp", "image/bmp");
		mimeTypesIndex.Add("htm", "text/html");
		mimeTypesIndex.Add("html", "text/html");
		mimeTypesIndex.Add("jpeg", "image/jpeg");
		mimeTypesIndex.Add("jpg", "image/jpeg");
		mimeTypesIndex.Add("mid", "audio/midi");
		mimeTypesIndex.Add("midi", "audio/midi");
		mimeTypesIndex.Add("movie", "video/x-sgi-movie");
		mimeTypesIndex.Add("mp2v", "video/mpeg-2");
		mimeTypesIndex.Add("mpv2", "video/mpeg-2");
		mimeTypesIndex.Add("mp3", "audio/mpeg");
		mimeTypesIndex.Add("m3u", "audio/x-mpegurl");
		mimeTypesIndex.Add("mpeg", "video/mpeg");
		mimeTypesIndex.Add("mpe", "video/mpeg");
		mimeTypesIndex.Add("mpg", "video/mpeg");
		mimeTypesIndex.Add("pdf", "application/pdf");
		mimeTypesIndex.Add("png", "image/png");
		mimeTypesIndex.Add("rtf", "application/rtf");
		mimeTypesIndex.Add("swf", "application/x-shockwave-flash");
		mimeTypesIndex.Add("tif", "image/tiff");
		mimeTypesIndex.Add("tiff", "image/tiff");
		mimeTypesIndex.Add("txt", "text/plain");
		mimeTypesIndex.Add("vbs", "text/vbscript");
		mimeTypesIndex.Add("wav", "audio/wave");
		mimeTypesIndex.Add("wax", "audio/x-ms-wax");
		mimeTypesIndex.Add("wma", "audio/x-ms-wma");
		mimeTypesIndex.Add("wmf", "application/x-msmetafile");
		mimeTypesIndex.Add("wmv", "video/x-ms-wmv");
	}

	private void EnsureLocaleIdInitialized()
	{
		uint? num = 0u;
		try
		{
			num = SPRequestParameterUtility.TryGetValue<uint?>(base.Request, "lcid");
			if (!num.HasValue)
			{
				num = (uint)CultureInfo.CurrentUICulture.LCID;
			}
			num = HelpContextManager.GetOverriddenHelpLocale(num.Value);
		}
		catch (ArgumentException)
		{
			num = (uint)SPGlobal.ServerCulture.LCID;
		}
		m_lcid = num.Value;
	}
}
