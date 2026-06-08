using System;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.SoapServer;

internal class CrossGeoHelper
{
	private static readonly string FetchingRemoteSPFileRelativedUrl = "/_api/SP.RemoteWeb(@remoteWeb)/GetFileByUrl(@url)?@remoteWeb=%27{0}%27&@url=%27{1}%27&$expand=WebId,SiteId,UniqueId,Title,Name,ListItemAllFields";

	private static readonly string FetchingCrossGeoVideoRelativedUrl = "/portals/hub/_api/VideoService/Channels(guid'{0}')/Videos(guid'{1}')?$Select=DefaultEmbedCode,Description,Title,FileName,CreatedDate,ThumbnailUrl";

	internal static O365VideoItemJSONPayload GetO365VideoByGuid(string crossGeoVideoHostnameUrl, string channelGuid, string videoGuid)
	{
		O365VideoItemJSONPayload o365VideoItemJSONPayload = new O365VideoItemJSONPayload();
		string format = SPUrlUtility.CombineUrl(crossGeoVideoHostnameUrl, FetchingCrossGeoVideoRelativedUrl);
		HttpWebRequest httpWebRequest = WebRequest.CreateHttp(string.Format(format, channelGuid, videoGuid));
		httpWebRequest.Accept = "application/json";
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
		httpWebRequest.Headers.Add("return-client-request-id", "true");
		httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create();
		using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
		{
			using Stream stream = httpWebResponse.GetResponseStream();
			string contentType = httpWebResponse.ContentType;
			if (!string.IsNullOrEmpty(contentType) && contentType.StartsWith("application/json", StringComparison.InvariantCultureIgnoreCase))
			{
				StreamReader streamReader = new StreamReader(stream);
				JObject val = JObject.Parse(streamReader.ReadToEnd());
				if (val != null)
				{
					o365VideoItemJSONPayload.CreatedDate = ((val["CreatedDate"] != null) ? ((object)val["CreatedDate"]).ToString() : string.Empty);
					o365VideoItemJSONPayload.DefaultEmbedCode = ((val["DefaultEmbedCode"] != null) ? ((object)val["DefaultEmbedCode"]).ToString() : string.Empty);
					o365VideoItemJSONPayload.Description = ((val["Description"] != null) ? ((object)val["Description"]).ToString() : string.Empty);
					o365VideoItemJSONPayload.FileName = ((val["FileName"] != null) ? ((object)val["FileName"]).ToString() : string.Empty);
					o365VideoItemJSONPayload.ThumbnailUrl = ((val["ThumbnailUrl"] != null) ? ((object)val["ThumbnailUrl"]).ToString() : string.Empty);
					o365VideoItemJSONPayload.Title = ((val["Title"] != null) ? ((object)val["Title"]).ToString() : string.Empty);
				}
			}
		}
		return o365VideoItemJSONPayload;
	}

	internal static RemoteSPFileJSONPayload GetSPFileJsonDataByUrl(string url)
	{
		RemoteSPFileJSONPayload remoteSPFileJSONPayload = new RemoteSPFileJSONPayload();
		string format = SPUrlUtility.CombineUrl(EmbeddableDataProvider.GetHostUrl(url), FetchingRemoteSPFileRelativedUrl);
		HttpWebRequest httpWebRequest = WebRequest.CreateHttp(string.Format(format, SPHttpUtility.UrlKeyValueEncode(url), SPHttpUtility.UrlKeyValueEncode(url)));
		httpWebRequest.Accept = "application/json;odata=verbose";
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
		httpWebRequest.Headers.Add("return-client-request-id", "true");
		httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create();
		using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
		{
			using Stream stream = httpWebResponse.GetResponseStream();
			string contentType = httpWebResponse.ContentType;
			if (!string.IsNullOrEmpty(contentType) && contentType.StartsWith("application/json", StringComparison.InvariantCultureIgnoreCase))
			{
				StreamReader streamReader = new StreamReader(stream);
				JObject val = JObject.Parse(streamReader.ReadToEnd());
				if (val != null && val["d"] != null)
				{
					JToken obj = val["d"];
					JObject val2 = (JObject)(object)((obj is JObject) ? obj : null);
					remoteSPFileJSONPayload.WebId = ((val2["WebId"] != null) ? ((object)val2["WebId"]).ToString() : string.Empty);
					remoteSPFileJSONPayload.SiteId = ((val2["SiteId"] != null) ? ((object)val2["SiteId"]).ToString() : string.Empty);
					if (!EmbeddableDataProvider.IsImproveICEKillSwitchActivated())
					{
						remoteSPFileJSONPayload.ListId = ((val2["ListId"] != null) ? ((object)val2["ListId"]).ToString() : string.Empty);
					}
					remoteSPFileJSONPayload.UniqueId = ((val2["UniqueId"] != null) ? ((object)val2["UniqueId"]).ToString() : string.Empty);
					remoteSPFileJSONPayload.Title = ((val2["Title"] != null) ? ((object)val2["Title"]).ToString() : string.Empty);
					remoteSPFileJSONPayload.Name = ((val2["Name"] != null) ? ((object)val2["Name"]).ToString() : string.Empty);
					remoteSPFileJSONPayload.ServerRelativeUrl = ((val2["ServerRelativeUrl"] != null) ? ((object)val2["ServerRelativeUrl"]).ToString() : string.Empty);
					if (val2["ListItemAllFields"] != null)
					{
						remoteSPFileJSONPayload.Description = ((val2["ListItemAllFields"][(object)"Description"] != null) ? ((object)val2["ListItemAllFields"][(object)"Description"]).ToString() : string.Empty);
						remoteSPFileJSONPayload.ServerRedirectedEmbedUrl = ((val2["ListItemAllFields"][(object)"ServerRedirectedEmbedUrl"] != null) ? ((object)val2["ListItemAllFields"][(object)"ServerRedirectedEmbedUrl"]).ToString() : string.Empty);
					}
				}
			}
		}
		return remoteSPFileJSONPayload;
	}
}
