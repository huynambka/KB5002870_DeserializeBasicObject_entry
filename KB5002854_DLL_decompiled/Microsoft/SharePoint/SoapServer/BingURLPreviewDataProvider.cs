using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public class BingURLPreviewDataProvider : EmbeddableServiceDataProvider
{
	[DataContract]
	private class BingURLPreviewJSONPayload
	{
		[DataMember(Name = "url")]
		public string Url { get; set; }

		[DataMember(Name = "description")]
		public string Description { get; set; }

		[DataMember(Name = "thumbnailUrl")]
		public string ThumbnailUrl { get; set; }

		[DataMember(Name = "headLine")]
		public string HeadLine { get; set; }

		[DataMember(Name = "video")]
		public VideoMetadata Video { get; set; }
	}

	[DataContract]
	private class VideoMetadata
	{
		[DataMember(Name = "name")]
		public string Name { get; set; }

		[DataMember(Name = "description")]
		public string Description { get; set; }

		[DataMember(Name = "thumbnailUrl")]
		public string ThumbnailUrl { get; set; }

		[DataMember(Name = "datePublished")]
		public string DatePublished { get; set; }

		[DataMember(Name = "publisher")]
		public List<Name> Publisher { get; set; }

		[DataMember(Name = "creator")]
		public Name Creator { get; set; }

		[DataMember(Name = "contentUrl")]
		public string ContentUrl { get; set; }

		[DataMember(Name = "hostPageUrl")]
		public string HostPageUrl { get; set; }

		[DataMember(Name = "hostPageUrlPingSuffix")]
		public string HostPageUrlPingSuffix { get; set; }

		[DataMember(Name = "encodingFormat")]
		public string EncodingFormat { get; set; }

		[DataMember(Name = "hostPageDisplayUrl")]
		public string HostPageDisplayUrl { get; set; }

		[DataMember(Name = "width")]
		public int Width { get; set; }

		[DataMember(Name = "height")]
		public int Height { get; set; }

		[DataMember(Name = "motionThumbnailUrl")]
		public string MotionThumbnailUrl { get; set; }

		[DataMember(Name = "duration")]
		public string Duration { get; set; }

		[DataMember(Name = "embedHtml")]
		public string EmbedHtml { get; set; }

		[DataMember(Name = "allowHttpsEmbed")]
		public bool AllowHttpsEmbed { get; set; }

		[DataMember(Name = "viewCount")]
		public int ViewCount { get; set; }

		[DataMember(Name = "thumbnail")]
		public Area Thumbnail { get; set; }

		[DataMember(Name = "videoId")]
		public string VideoId { get; set; }
	}

	[DataContract]
	private class Name
	{
		[DataMember]
		public string name { get; set; }
	}

	[DataContract]
	private class Area
	{
		[DataMember(Name = "width")]
		public int Width { get; set; }

		[DataMember(Name = "height")]
		public int Height { get; set; }
	}

	private static readonly Guid bingPreviewV7ServiceKillSwitch = new Guid("AB92A73F-7C78-46F4-A1E9-CFC5C0A8BDC1");

	private static string bingAppID = "D41D8CD98F00B204E9800998ECF8427E41861805";

	private static readonly string BingPreviewServiceURL = "https://www.bing.com/api/v5/webpagelookup";

	private static readonly string BingPreviewV7ServiceURL = "https://www.bing.com/api/v7/webpagelookup";

	private static readonly Regex powerBIHostnameReg = new Regex(".*powerbi.com", RegexOptions.IgnoreCase);

	private static readonly string IframeFormat = "<iframe width='100%' height='70%' src='{0}' allowfullscreen></iframe>";

	public BingURLPreviewDataProvider(string url)
		: base(GetBingPreviewServiceUrl(), url)
	{
	}

	public static bool ShouldHandleUrl(string url)
	{
		return false;
	}

	private static string GetBingPreviewServiceUrl()
	{
		if (SPKillSwitch.IsActivated(bingPreviewV7ServiceKillSwitch, "08/30/2017", "SOX_EmbedService_BingPreviewV7NewVersion"))
		{
			return BingPreviewServiceURL;
		}
		return BingPreviewV7ServiceURL;
	}

	protected override List<string> ConstructServiceURL()
	{
		List<string> list = new List<string>();
		string arg = SPHttpUtility.UrlKeyValueEncode(url);
		string item = $"{embedServiceURL}?appid={bingAppID}&q={arg}";
		list.Add(item);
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
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(BingURLPreviewJSONPayload));
			BingURLPreviewJSONPayload bingURLPreviewJSONPayload = new BingURLPreviewJSONPayload();
			bingURLPreviewJSONPayload = (BingURLPreviewJSONPayload)dataContractJsonSerializer.ReadObject(stream);
			SPEmbedData sPEmbedData = GenerateSPEmbedDataFromJson(bingURLPreviewJSONPayload);
			if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated() && sPEmbedData.ResponseCode != SPEmbedDataResponseCode.FailedGetProviderResult && string.IsNullOrEmpty(sPEmbedData.Html) && powerBIHostnameReg.IsMatch(url))
			{
				sPEmbedData.Html = string.Format(CultureInfo.InvariantCulture, IframeFormat, new object[1] { Uri.EscapeUriString(url) });
			}
			return sPEmbedData;
		}
		ULS.SendTraceTag(20047964u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not json and xml content-type, current content-type:{0}, from Embed serivce : {1}", new object[2]
		{
			response.ContentType,
			response.ResponseUri.AbsoluteUri
		});
		throw new NotSupportedException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_OnlySupportJsonHTTPResponse", new object[0]));
	}

	internal override SPReliabilityMonitor CreateSPReliabilityMonitor()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		return new SPReliabilityMonitor("SPEmbedService.GetEmbedDataForBingPreview", TaggingUtilities.ReserveTag(35168272u), TaggingUtilities.ReserveTag(35168273u), TaggingUtilities.ReserveTag(35168274u), (Enum)(object)(SPComponentId)35, (Enum)(object)(SPFeatureId)96, (Enum)(object)(SPOperationId)903, (SPLogType)0, (Dictionary<string, object>)null);
	}

	internal override uint GenerateExpectedTag()
	{
		return TaggingUtilities.ReserveTag(35168275u);
	}

	private SPEmbedData GenerateSPEmbedDataFromJson(BingURLPreviewJSONPayload jsonResponseResult)
	{
		SPEmbedData sPEmbedData = new SPEmbedData();
		bool flag = jsonResponseResult.Video != null;
		if (!flag && string.IsNullOrEmpty(jsonResponseResult.Url))
		{
			sPEmbedData.ResponseCode = SPEmbedDataResponseCode.FailedGetProviderResult;
			sPEmbedData.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "EmbeddableService_EmptyOrErrorResponseBingPreview", new object[0]);
			return sPEmbedData;
		}
		if (flag && !string.IsNullOrEmpty(jsonResponseResult.Video.VideoId))
		{
			sPEmbedData.Type = SPEmbedData.VideoType;
			sPEmbedData.EmbedMetadata.VideoId = jsonResponseResult.Video.VideoId;
		}
		else
		{
			sPEmbedData.Type = SPEmbedData.RichType;
		}
		if (flag && !string.IsNullOrEmpty(jsonResponseResult.Video.EmbedHtml))
		{
			sPEmbedData.Html = GetSafeHtml(jsonResponseResult.Video.EmbedHtml);
		}
		if (flag && jsonResponseResult.Video.Creator != null)
		{
			sPEmbedData.EmbedMetadata.CreatorName = jsonResponseResult.Video.Creator.name;
		}
		if (flag && jsonResponseResult.Video.Publisher.Count >= 1)
		{
			sPEmbedData.EmbedMetadata.PublisherName = jsonResponseResult.Video.Publisher[0].name;
		}
		if (flag && !string.IsNullOrEmpty(jsonResponseResult.Video.ThumbnailUrl))
		{
			sPEmbedData.EmbedMetadata.Thumbnail = jsonResponseResult.Video.ThumbnailUrl;
		}
		else
		{
			sPEmbedData.EmbedMetadata.Thumbnail = jsonResponseResult.ThumbnailUrl;
		}
		if (flag && !string.IsNullOrEmpty(jsonResponseResult.Video.Name))
		{
			sPEmbedData.EmbedMetadata.Title = jsonResponseResult.Video.Name;
		}
		else
		{
			sPEmbedData.EmbedMetadata.Title = jsonResponseResult.HeadLine;
		}
		if (flag && !string.IsNullOrEmpty(jsonResponseResult.Video.Description))
		{
			sPEmbedData.EmbedMetadata.Description = jsonResponseResult.Video.Description;
		}
		else
		{
			sPEmbedData.EmbedMetadata.Description = jsonResponseResult.Description;
		}
		if (flag && !string.IsNullOrEmpty(jsonResponseResult.Video.DatePublished))
		{
			sPEmbedData.EmbedMetadata.DatePublishedAt = jsonResponseResult.Video.DatePublished;
		}
		if (flag)
		{
			sPEmbedData.AllowHttpsEmbed = jsonResponseResult.Video.AllowHttpsEmbed;
			if (!jsonResponseResult.Video.AllowHttpsEmbed)
			{
				sPEmbedData.ResponseCode = SPEmbedDataResponseCode.NotAllowEmbed;
			}
		}
		return sPEmbedData;
	}
}
