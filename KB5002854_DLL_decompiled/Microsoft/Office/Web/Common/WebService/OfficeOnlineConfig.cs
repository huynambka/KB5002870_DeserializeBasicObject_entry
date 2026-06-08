using System;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public class OfficeOnlineConfig
{
	private static object _lock = new object();

	private static OfficeOnlineConfig _instance;

	private static Uri _proxy;

	private const string c_ClipartServiceConfigString = "AwsDglx2";

	private const string c_GenerationDateConfigString = "GenerationDate";

	private const string c_GenerationTimeConfigString = "GenerationTime";

	private const string c_ExpirationConfigString = "ExpireMinutes";

	private const string c_AssetQueryConfigString = "WacAssetQuery";

	private const string c_SeeSimilaQueryConfigString = "WacSeeSimilarQuery";

	private string _clipartService;

	private string _assetQuery;

	private string _seeSimilarQuery;

	private DateTime _expiration;

	public static OfficeOnlineConfig Current
	{
		get
		{
			lock (_lock)
			{
				if (_instance == null)
				{
					_instance = DownloadConfig();
				}
				if (_instance != null && _instance.IsExpired)
				{
					_instance = DownloadConfig();
				}
				return _instance;
			}
		}
	}

	public string ClipArtServiceUrl => _clipartService;

	public string ClipArtImageUrl => _assetQuery;

	public string ClipArtSeeSimilarUrl => _seeSimilarQuery;

	private bool IsExpired => _expiration <= DateTime.Now;

	public static bool HasProxy => ProxyUrl != null;

	public static Uri ProxyUrl
	{
		get
		{
			if (_proxy == null)
			{
				string value = Config.GetValue<string>("Proxy", null);
				if (!string.IsNullOrEmpty(value))
				{
					_proxy = new Uri(value);
				}
			}
			return _proxy;
		}
	}

	private OfficeOnlineConfig(string configXML)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[1] { "AwsDglx2" });
		checked
		{
			int num = configXML.IndexOf(text, StringComparison.OrdinalIgnoreCase) + text.Length;
			int num2 = configXML.IndexOf(string.Format(CultureInfo.InvariantCulture, "</{0}>", new object[1] { "AwsDglx2" }), StringComparison.OrdinalIgnoreCase);
			if (num < 1 || num2 < num)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Configuration XML does not contain {0} value.", new object[1] { "AwsDglx2" }), "configXML");
			}
			_clipartService = configXML.Substring(num, num2 - num);
			string text2 = string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[1] { "WacAssetQuery" });
			num = configXML.IndexOf(text2, StringComparison.OrdinalIgnoreCase) + text2.Length;
			num2 = configXML.IndexOf(string.Format(CultureInfo.InvariantCulture, "</{0}>", new object[1] { "WacAssetQuery" }), StringComparison.OrdinalIgnoreCase);
			if (num < 1 || num2 < num)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Configuration XML does not contain {0} value.", new object[1] { "WacAssetQuery" }), "configXML");
			}
			_assetQuery = MsoSpHttpUtility.HtmlDecode(configXML.Substring(num, num2 - num));
			string text3 = string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[1] { "WacSeeSimilarQuery" });
			num = configXML.IndexOf(text3, StringComparison.OrdinalIgnoreCase) + text3.Length;
			num2 = configXML.IndexOf(string.Format(CultureInfo.InvariantCulture, "</{0}>", new object[1] { "WacSeeSimilarQuery" }), StringComparison.OrdinalIgnoreCase);
			if (num < 1 || num2 < num)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Configuration XML does not contain {0} value.", new object[1] { "WacSeeSimilarQuery" }), "configXML");
			}
			_seeSimilarQuery = MsoSpHttpUtility.HtmlDecode(configXML.Substring(num, num2 - num));
			string configAttr = GetConfigAttr(configXML, "GenerationDate");
			string configAttr2 = GetConfigAttr(configXML, "GenerationTime");
			if (!DateTime.TryParse(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { configAttr, configAttr2 }), out _expiration))
			{
				_expiration = DateTime.Now;
			}
			if (!double.TryParse(GetConfigAttr(configXML, "ExpireMinutes"), out var result))
			{
				result = 10080.0;
			}
			_expiration += TimeSpan.FromMinutes(result);
		}
	}

	private static string GetConfigAttr(string configXML, string attr)
	{
		string format = "{0}=";
		string text = string.Format(CultureInfo.InvariantCulture, format, new object[1] { attr });
		checked
		{
			int num = configXML.IndexOf(text, StringComparison.OrdinalIgnoreCase) + text.Length + 1;
			return configXML.Substring(num, configXML.IndexOf("\"", num + 1, StringComparison.OrdinalIgnoreCase) - num);
		}
	}

	private static OfficeOnlineConfig DownloadConfig()
	{
		try
		{
			WebRequest webRequest = WebRequest.Create(Config.GetValue<string>("OfficeOnlineConfigURL", null));
			if (webRequest is HttpWebRequest httpWebRequest)
			{
				httpWebRequest.UserAgent = "WACClipArt";
				httpWebRequest.Method = "GET";
				httpWebRequest.KeepAlive = false;
				if (HasProxy)
				{
					httpWebRequest.Proxy = new WebProxy(ProxyUrl);
				}
			}
			string configXML;
			using (StreamReader streamReader = new StreamReader(webRequest.GetResponse().GetResponseStream()))
			{
				configXML = streamReader.ReadToEnd();
			}
			return new OfficeOnlineConfig(configXML);
		}
		catch (Exception ex)
		{
			Log.ShipAssertTag(1752119656u, (LogCategory)686, false, "Office Online configuration download failed: {0}", ex.Message);
			return null;
		}
	}
}
