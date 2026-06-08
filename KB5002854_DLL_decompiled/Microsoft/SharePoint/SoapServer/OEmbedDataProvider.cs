using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public class OEmbedDataProvider : EmbeddableServiceDataProvider
{
	[DataContract]
	private class EmbedJSONPayload
	{
		[DataMember(Name = "html")]
		public string Html { get; set; }

		[DataMember(Name = "type")]
		public string Type { get; set; }

		[DataMember(Name = "url")]
		public string Url { get; set; }

		[DataMember(Name = "width")]
		public string Width { get; set; }

		[DataMember(Name = "height")]
		public string Height { get; set; }

		[DataMember(Name = "title")]
		public string Title { get; set; }

		[DataMember(Name = "author_name")]
		public string AuthorName { get; set; }

		[DataMember(Name = "thumbnail_url")]
		public string Thumbnail { get; set; }

		[DataMember(Name = "provider_name")]
		public string ProviderName { get; set; }
	}

	private static object providerLock = new object();

	private static List<EmbedProvider> initialEmbedProviderList = null;

	private static List<EmbedProvider> InitialEmbedProviderList
	{
		get
		{
			lock (providerLock)
			{
				if (initialEmbedProviderList != null)
				{
					return initialEmbedProviderList;
				}
				initialEmbedProviderList = new List<EmbedProvider>();
				EmbedProvider embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://animoto.com/oembeds/create", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://animoto.com/play/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://animatron.com/oembed/json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.animatron.com/project/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://blackfire.io/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://blackfire.io/profiles/*/graph");
				embedProvider.Schemes.Add("https://blackfire.io/profiles/compare/*/graph");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://cacoo.com/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://cacoo.com/diagrams/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://embed.chartblocks.com/1.0/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://public.chartblocks.com/c/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://chirb.it/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://chirb.it/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.circuitlab.com/circuit/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.circuitlab.com/circuit/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://api.clyp.it/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://clyp.it/*");
				embedProvider.Schemes.Add("https://clyp.it/playlist/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://codepoints.net/api/v1/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://codepoints.net/*");
				embedProvider.Schemes.Add("https://codepoints.net/*");
				embedProvider.Schemes.Add("https://www.codepoints.net/*");
				embedProvider.Schemes.Add("https://www.codepoints.net/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.collegehumor.com/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.collegehumor.com/video/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://docs.com/api/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://docs.com/*");
				embedProvider.Schemes.Add("https://www.docs.com/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://dotsub.com/services/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://dotsub.com/view/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.flickr.com/services/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://*.flickr.com/photos/*");
				embedProvider.Schemes.Add("https://flic.kr/p/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.ifttt.com/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://ifttt.com/recipes/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.kickstarter.com/services/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.kickstarter.com/projects/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.mixcloud.com/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.mixcloud.com/*/*/");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.nfb.ca/remote/services/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://*.nfb.ca/film/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://mix.office.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://mix.office.com/watch/*");
				embedProvider.Schemes.Add("https://mix.office.com/embed/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.oumy.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.oumy.com/v/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://rapidengage.com/api/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://rapidengage.com/s/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.reverbnation.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.reverbnation.com/*");
				embedProvider.Schemes.Add("https://www.reverbnation.com/*/songs/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.shortnote.jp/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.shortnote.jp/view/notes/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://soundcloud.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://soundcloud.com/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://speakerdeck.com/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://speakerdeck.com/*/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://content.streamonecloud.net/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://content.streamonecloud.net/embed/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://sway.com/api/v1.0/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.sway.com/*");
				embedProvider.Schemes.Add("https://sway.com/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.ted.com/talks/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://ted.com/talks/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://vimeo.com/api/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://player.vimeo.com/video/*");
				embedProvider.Schemes.Add("https://vimeo.com/ondemand/*/*");
				embedProvider.Schemes.Add("https://vimeo.com/groups/*/videos/*");
				embedProvider.Schemes.Add("https://vimeo.com/channels/*/*");
				embedProvider.Schemes.Add("https://vimeo.com/album/*/video/*");
				embedProvider.Schemes.Add("https://vimeo.com/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://vine.co/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://vine.co/v/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://backend.deviantart.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://sta.sh/*");
				embedProvider.Schemes.Add("https://fav.me/*");
				embedProvider.Schemes.Add("https://*.deviantart.com/art/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://theysaidso.com/extensions/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://theysaidso.com/image/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://alpha-api.app.net/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://photos.app.net/*/*");
				embedProvider.Schemes.Add("https://alpha.app.net/*/post/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://api.dailymile.com/oembed?format=json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.dailymile.com/people/*/entries/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://api.gfycat.com/v1/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.gfycat.com/*");
				embedProvider.Schemes.Add("https://gfycat.com/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.ifttt.com/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://ifttt.com/recipes/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://infogr.am/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://infogr.am/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.kitchenbowl.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.kitchenbowl.com/recipe/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.pastery.net/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.pastery.net/*");
				embedProvider.Schemes.Add("https://pastery.net/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://api.portfolium.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://portfolium.com/entry/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://roomshare.jp/en/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://roomshare.jp/en/post/*");
				embedProvider.Schemes.Add("https://roomshare.jp/post/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.scribd.com/services/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.scribd.com/doc/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://showtheway.io/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://showtheway.io/to/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://sketchfab.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://sketchfab.com/*/folders/*");
				embedProvider.Schemes.Add("https://sketchfab.com/models/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://api.streamable.com/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://streamable.com/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://public-api.wordpress.com/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://*.wordpress.com/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.dipity.com/oembed/timeline/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.dipity.com/*/*/");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.funnyordie.com/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.funnyordie.com/videos/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://embed.gettyimages.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://gty.im/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://huffduffer.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://huffduffer.com/*/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.hulu.com/api/oembed.json", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.hulu.com/watch/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://learningapps.org/oembed.php", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://learningapps.org/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://api.meetup.com/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://meetu.ps/*");
				embedProvider.Schemes.Add("https://meetup.com/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://api.mobypicture.com/oEmbed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://moby.to/*");
				embedProvider.Schemes.Add("https://www.mobypicture.com/user/*/view/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://polldaddy.com/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://*.polldaddy.com/ratings/*");
				embedProvider.Schemes.Add("https://*.polldaddy.com/poll/*");
				embedProvider.Schemes.Add("https://*.polldaddy.com/s/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://videos.sapo.pt/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://videos.sapo.pt/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.slideshare.net/api/oembed/2", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://pt.slideshare.net/*/*");
				embedProvider.Schemes.Add("https://es.slideshare.net/*/*");
				embedProvider.Schemes.Add("https://de.slideshare.net/*/*");
				embedProvider.Schemes.Add("https://fr.slideshare.net/*/*");
				embedProvider.Schemes.Add("https://www.slideshare.net/*/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.topy.se/oembed/", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://www.topy.se/image/*");
				initialEmbedProviderList.Add(embedProvider);
				embedProvider = new EmbedProvider();
				embedProvider.ServiceUrl.Add("https://www.ustream.tv/oembed", DataProviderType.OEmbed);
				embedProvider.Schemes.Add("https://*.ustream.com/*");
				embedProvider.Schemes.Add("https://*.ustream.tv/*");
				initialEmbedProviderList.Add(embedProvider);
				return initialEmbedProviderList;
			}
		}
	}

	public OEmbedDataProvider(string embedServiceURL, string url)
		: base(embedServiceURL, url)
	{
	}

	public static bool ShouldHandleUrl(string urlDecoded, out EmbedProvider embedProvider)
	{
		if (!SPContext.Current.Site.IsScriptSafeUsingCustomizedDomain(urlDecoded))
		{
			embedProvider = null;
			return false;
		}
		foreach (EmbedProvider initialEmbedProvider in InitialEmbedProviderList)
		{
			foreach (string scheme in initialEmbedProvider.Schemes)
			{
				string pattern = "^" + scheme.Replace(".", "\\.").Replace("*", ".*");
				if (Regex.IsMatch(urlDecoded, pattern, RegexOptions.IgnoreCase))
				{
					embedProvider = initialEmbedProvider;
					return true;
				}
			}
		}
		embedProvider = null;
		return false;
	}

	protected override List<string> ConstructServiceURL()
	{
		List<string> list = new List<string>();
		string arg = SPHttpUtility.UrlKeyValueEncode(url);
		string text = "json";
		string item = string.Format("{0}?url={1}&format={2}", embedServiceURL.Replace("{format}", text), arg, text);
		list.Add(item);
		string text2 = "xml";
		string item2 = string.Format("{0}?url={1}&format={2}", embedServiceURL.Replace("{format}", text2), arg, text2);
		list.Add(item2);
		return list;
	}

	protected override SPEmbedData ParseHttpResponse(HttpWebResponse response)
	{
		if (response == null)
		{
			throw new ArgumentNullException("response");
		}
		using Stream stream = response.GetResponseStream();
		if (response.ContentType.StartsWith("application/json", StringComparison.InvariantCultureIgnoreCase))
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(EmbedJSONPayload));
			EmbedJSONPayload embedJSONPayload = new EmbedJSONPayload();
			embedJSONPayload = (EmbedJSONPayload)dataContractJsonSerializer.ReadObject(stream);
			return GenerateSPEmbedDataFromJson(embedJSONPayload);
		}
		if (response.ContentType.StartsWith("text/xml", StringComparison.InvariantCultureIgnoreCase) || response.ContentType.StartsWith("application/xml", StringComparison.InvariantCultureIgnoreCase))
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(stream);
			return GenerateSPEmbedDataFromXml(xmlDocument);
		}
		ULS.SendTraceTag(20047966u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not json and xml content-type, current content-type:{0}, from Embed serivce : {1}", new object[2]
		{
			response.ContentType,
			response.ResponseUri.AbsoluteUri
		});
		throw new NotSupportedException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_OnlySupportJsonAndXMLHTTPResponse", new object[0]));
	}

	internal override SPReliabilityMonitor CreateSPReliabilityMonitor()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		return new SPReliabilityMonitor("SPEmbedService.GetEmbedDataForOEmbed", TaggingUtilities.ReserveTag(35168276u), TaggingUtilities.ReserveTag(35168277u), TaggingUtilities.ReserveTag(35168278u), (Enum)(object)(SPComponentId)35, (Enum)(object)(SPFeatureId)96, (Enum)(object)(SPOperationId)902, (SPLogType)0, (Dictionary<string, object>)null);
	}

	internal override uint GenerateExpectedTag()
	{
		return TaggingUtilities.ReserveTag(35168279u);
	}

	private SPEmbedData GenerateSPEmbedDataFromJson(EmbedJSONPayload jsonResponseResult)
	{
		SPEmbedData sPEmbedData = new SPEmbedData();
		sPEmbedData.Type = jsonResponseResult.Type;
		if (string.IsNullOrEmpty(jsonResponseResult.Html) && jsonResponseResult.Type == SPEmbedData.PhotoType)
		{
			sPEmbedData.Html = GetSafeHtml($"<img src={jsonResponseResult.Url} width={jsonResponseResult.Width} height={jsonResponseResult.Height}></img>");
		}
		else
		{
			sPEmbedData.Html = GetSafeHtml(jsonResponseResult.Html);
		}
		sPEmbedData.EmbedMetadata.CreatorName = jsonResponseResult.AuthorName;
		sPEmbedData.EmbedMetadata.PublisherName = jsonResponseResult.ProviderName;
		sPEmbedData.EmbedMetadata.Thumbnail = jsonResponseResult.Thumbnail;
		sPEmbedData.EmbedMetadata.Title = jsonResponseResult.Title;
		return sPEmbedData;
	}

	private SPEmbedData GenerateSPEmbedDataFromXml(XmlDocument responseDoc)
	{
		SPEmbedData sPEmbedData = new SPEmbedData();
		try
		{
			sPEmbedData.Type = responseDoc.DocumentElement.SelectSingleNode("type").InnerText;
			string innerText = responseDoc.DocumentElement.SelectSingleNode("html").InnerText;
			if (string.IsNullOrEmpty(innerText) && sPEmbedData.Type == SPEmbedData.PhotoType)
			{
				sPEmbedData.Html = GetSafeHtml(string.Format("<img src={0} width={1} height={2}></img>", responseDoc.DocumentElement.SelectSingleNode("url").InnerText, responseDoc.DocumentElement.SelectSingleNode("width").InnerText, responseDoc.DocumentElement.SelectSingleNode("height").InnerText));
			}
			else
			{
				sPEmbedData.Html = GetSafeHtml(innerText);
			}
			sPEmbedData.EmbedMetadata.CreatorName = GetValueFromXmlDoc(responseDoc, "author_name");
			sPEmbedData.EmbedMetadata.PublisherName = GetValueFromXmlDoc(responseDoc, "provider_name");
			sPEmbedData.EmbedMetadata.Thumbnail = GetValueFromXmlDoc(responseDoc, "thumbnail_url");
			sPEmbedData.EmbedMetadata.Title = GetValueFromXmlDoc(responseDoc, "title");
			return sPEmbedData;
		}
		catch (Exception ex)
		{
			throw new XmlException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_ErrorXMLFormatOEmbed", new object[0]), new object[1] { ex.Message }));
		}
	}

	private string GetValueFromXmlDoc(XmlDocument responseDoc, string nodeName)
	{
		XmlNode xmlNode = responseDoc.DocumentElement.SelectSingleNode(nodeName);
		if (xmlNode == null)
		{
			return "";
		}
		return xmlNode.InnerText;
	}
}
