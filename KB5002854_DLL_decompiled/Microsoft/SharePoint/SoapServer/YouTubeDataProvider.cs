using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.SoapServer;

public class YouTubeDataProvider : EmbeddableDataProvider
{
	private const string youTubeOEmbedServiceUrl = "http://www.youtube.com/oembed";

	private static object providerLock = new object();

	private static List<string> schemes = null;

	private static List<string> Schemes
	{
		get
		{
			lock (providerLock)
			{
				if (schemes != null)
				{
					return schemes;
				}
				schemes = new List<string>();
				schemes.Add("https://www.youtube.com/*");
				schemes.Add("https://youtu.be/*");
				return schemes;
			}
		}
	}

	public YouTubeDataProvider(string url)
		: base(url)
	{
	}

	public static bool ShouldHandleUrl(string urlDecoded)
	{
		if (!SPContext.Current.Site.IsScriptSafeUsingCustomizedDomain(urlDecoded))
		{
			return false;
		}
		foreach (string scheme in Schemes)
		{
			string pattern = "^" + scheme.Replace(".", "\\.").Replace("*", ".*");
			if (Regex.IsMatch(urlDecoded, pattern, RegexOptions.IgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public override SPEmbedData GetEmbedData()
	{
		EmbeddableDataProvider embeddableDataProvider = new OEmbedDataProvider("http://www.youtube.com/oembed", url);
		return embeddableDataProvider.GetEmbedData();
	}
}
